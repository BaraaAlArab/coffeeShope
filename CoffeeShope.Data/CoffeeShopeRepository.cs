using System.Globalization;
using CoffeeShope.Data.Models;
using Microsoft.Data.Sqlite;

namespace CoffeeShope.Data;

/// <summary>
/// Shared data access for products and sales. Used by both the MVC website and the WPF POS program.
/// Every method opens its own short-lived SQLite connection so both processes always see fresh data.
/// </summary>
public class CoffeeShopeRepository
{
    // ---------- Products ----------

    public List<Product> GetProducts()
    {
        var products = new List<Product>();
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Category, Price FROM Products ORDER BY Category, Name";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = reader.GetString(2),
                Price = (decimal)reader.GetDouble(3)
            });
        }

        return products;
    }

    public Product? GetProduct(int id)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Category, Price FROM Products WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new Product
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Category = reader.GetString(2),
            Price = (decimal)reader.GetDouble(3)
        };
    }

    public List<string> GetCategories()
    {
        var categories = new List<string>();
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT Category FROM Products ORDER BY Category";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(reader.GetString(0));
        }

        return categories;
    }

    public Product AddProduct(string name, string category, decimal price)
    {
        var product = new Product
        {
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? "Other" : category.Trim(),
            Price = Math.Round(price, 2)
        };

        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Products (Name, Category, Price) VALUES ($name, $category, $price);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$name", product.Name);
        command.Parameters.AddWithValue("$category", product.Category);
        command.Parameters.AddWithValue("$price", (double)product.Price);
        product.Id = Convert.ToInt32(command.ExecuteScalar());
        return product;
    }

    public bool RemoveProduct(int id)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    // ---------- Sales ----------

    public Sale CreateSale(string branchName, string paymentMethod, decimal amountPaid, IReadOnlyList<SaleLine> lines)
    {
        if (lines == null || lines.Count == 0)
        {
            throw new ArgumentException("A sale must contain at least one line.", nameof(lines));
        }

        if (string.IsNullOrWhiteSpace(branchName))
        {
            throw new ArgumentException("Branch name is required.", nameof(branchName));
        }

        var method = paymentMethod == "Card" ? "Card" : "Cash";
        var trimmedBranch = branchName.Trim();
        var total = lines.Sum(l => l.UnitPrice * l.Quantity);
        var change = Math.Max(0, amountPaid - total);
        var createdAt = DateTime.Now;

        using var connection = Database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        int saleNumber;
        using (var nextNumber = connection.CreateCommand())
        {
            nextNumber.Transaction = transaction;
            nextNumber.CommandText = "SELECT COALESCE(MAX(SaleNumber), 1000) + 1 FROM Sales";
            saleNumber = Convert.ToInt32(nextNumber.ExecuteScalar());
        }

        int saleId;
        using (var insertSale = connection.CreateCommand())
        {
            insertSale.Transaction = transaction;
            insertSale.CommandText = """
                INSERT INTO Sales (SaleNumber, CreatedAt, BranchName, PaymentMethod, AmountPaid, Change, Total)
                VALUES ($number, $createdAt, $branch, $payment, $paid, $change, $total);
                SELECT last_insert_rowid();
                """;
            insertSale.Parameters.AddWithValue("$number", saleNumber);
            insertSale.Parameters.AddWithValue("$createdAt", createdAt.ToString("o", CultureInfo.InvariantCulture));
            insertSale.Parameters.AddWithValue("$branch", trimmedBranch);
            insertSale.Parameters.AddWithValue("$payment", method);
            insertSale.Parameters.AddWithValue("$paid", (double)Math.Round(amountPaid, 2));
            insertSale.Parameters.AddWithValue("$change", (double)Math.Round(change, 2));
            insertSale.Parameters.AddWithValue("$total", (double)Math.Round(total, 2));
            saleId = Convert.ToInt32(insertSale.ExecuteScalar());
        }

        foreach (var line in lines)
        {
            using var insertLine = connection.CreateCommand();
            insertLine.Transaction = transaction;
            insertLine.CommandText = "INSERT INTO SaleLines (SaleId, ProductName, UnitPrice, Quantity) VALUES ($saleId, $name, $price, $qty)";
            insertLine.Parameters.AddWithValue("$saleId", saleId);
            insertLine.Parameters.AddWithValue("$name", line.ProductName);
            insertLine.Parameters.AddWithValue("$price", (double)line.UnitPrice);
            insertLine.Parameters.AddWithValue("$qty", line.Quantity);
            insertLine.ExecuteNonQuery();
        }

        transaction.Commit();

        return new Sale
        {
            Id = saleId,
            SaleNumber = saleNumber,
            CreatedAt = createdAt,
            BranchName = trimmedBranch,
            PaymentMethod = method,
            AmountPaid = Math.Round(amountPaid, 2),
            Change = Math.Round(change, 2),
            Total = Math.Round(total, 2),
            Lines = lines.Select(l => new SaleLine
            {
                ProductName = l.ProductName,
                UnitPrice = l.UnitPrice,
                Quantity = l.Quantity
            }).ToList()
        };
    }

    public List<Sale> GetSales()
    {
        var sales = new List<Sale>();
        using var connection = Database.OpenConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT Id, SaleNumber, CreatedAt, BranchName, PaymentMethod, AmountPaid, Change, Total
                FROM Sales
                ORDER BY CreatedAt DESC, SaleNumber DESC
                """;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                sales.Add(ReadSale(reader));
            }
        }

        foreach (var sale in sales)
        {
            sale.Lines = GetSaleLines(connection, sale.Id);
        }

        return sales;
    }

    public Sale? GetSaleByNumber(int saleNumber)
    {
        using var connection = Database.OpenConnection();

        Sale? sale = null;
        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT Id, SaleNumber, CreatedAt, BranchName, PaymentMethod, AmountPaid, Change, Total
                FROM Sales
                WHERE SaleNumber = $number
                """;
            command.Parameters.AddWithValue("$number", saleNumber);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                sale = ReadSale(reader);
            }
        }

        if (sale != null)
        {
            sale.Lines = GetSaleLines(connection, sale.Id);
        }

        return sale;
    }

    private static Sale ReadSale(SqliteDataReader reader)
    {
        return new Sale
        {
            Id = reader.GetInt32(0),
            SaleNumber = reader.GetInt32(1),
            CreatedAt = DateTime.Parse(reader.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            BranchName = reader.GetString(3),
            PaymentMethod = reader.GetString(4),
            AmountPaid = (decimal)reader.GetDouble(5),
            Change = (decimal)reader.GetDouble(6),
            Total = (decimal)reader.GetDouble(7)
        };
    }

    private static List<SaleLine> GetSaleLines(SqliteConnection connection, int saleId)
    {
        var lines = new List<SaleLine>();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ProductName, UnitPrice, Quantity FROM SaleLines WHERE SaleId = $saleId ORDER BY Id";
        command.Parameters.AddWithValue("$saleId", saleId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            lines.Add(new SaleLine
            {
                ProductName = reader.GetString(0),
                UnitPrice = (decimal)reader.GetDouble(1),
                Quantity = reader.GetInt32(2)
            });
        }

        return lines;
    }
}
