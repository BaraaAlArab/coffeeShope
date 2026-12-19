using Microsoft.Data.Sqlite;

namespace CoffeeShope.Data;

/// <summary>
/// Resolves the shared SQLite database location and ensures the schema exists.
/// Both the MVC website and the WPF POS program use the same database file.
/// </summary>
public static class Database
{
    private static readonly object InitLock = new();
    private static bool _initialized;

    /// <summary>
    /// Path of the shared database. Resolution order:
    /// 1. COFFEESHOPE_DB environment variable (useful for tests)
    /// 2. data/coffeeshope.db next to CoffeeShope.sln (found by walking up from the app directory)
    /// 3. %LOCALAPPDATA%\CoffeeShope\coffeeshope.db
    /// </summary>
    public static string DbPath
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("COFFEESHOPE_DB");
            if (!string.IsNullOrWhiteSpace(env))
            {
                return env;
            }

            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "CoffeeShope.sln")))
                {
                    return Path.Combine(dir.FullName, "data", "coffeeshope.db");
                }

                dir = dir.Parent;
            }

            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(local, "CoffeeShope", "coffeeshope.db");
        }
    }

    public static SqliteConnection OpenConnection()
    {
        EnsureInitialized();
        var connection = new SqliteConnection($"Data Source={DbPath};Foreign Keys=True");
        connection.Open();
        return connection;
    }

    private static void EnsureInitialized()
    {
        if (_initialized)
        {
            return;
        }

        lock (InitLock)
        {
            if (_initialized)
            {
                return;
            }

            var path = DbPath;
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var connection = new SqliteConnection($"Data Source={path};Foreign Keys=True");
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = """
                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Price REAL NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Sales (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleNumber INTEGER NOT NULL UNIQUE,
                        CreatedAt TEXT NOT NULL,
                        BranchName TEXT NOT NULL,
                        PaymentMethod TEXT NOT NULL,
                        AmountPaid REAL NOT NULL,
                        Change REAL NOT NULL,
                        Total REAL NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS SaleLines (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleId INTEGER NOT NULL,
                        ProductName TEXT NOT NULL,
                        UnitPrice REAL NOT NULL,
                        Quantity INTEGER NOT NULL,
                        FOREIGN KEY (SaleId) REFERENCES Sales(Id) ON DELETE CASCADE
                    );
                    """;
                command.ExecuteNonQuery();
            }

            SeedProducts(connection);
            _initialized = true;
        }
    }

    private static void SeedProducts(SqliteConnection connection)
    {
        var seed = new (string Name, string Category, decimal Price)[]
        {
            ("Espresso", "Hot Coffee", 3.00m),
            ("Latte", "Hot Coffee", 4.50m),
            ("Cappuccino", "Hot Coffee", 4.25m),
            ("Turkish Coffee", "Hot Coffee", 3.50m),
            ("Arabic Coffee", "Hot Coffee", 3.75m),
            ("Mocha", "Hot Coffee", 4.75m),
            ("Americano", "Hot Coffee", 3.25m),
            ("Iced Coffee", "Cold Coffee", 4.00m),
            ("Iced Latte", "Cold Coffee", 5.00m),
            ("Iced Mocha", "Cold Coffee", 5.25m),
            ("Croissant", "Bakery", 2.50m),
            ("Muffin", "Bakery", 2.75m),
            ("Cheesecake", "Bakery", 4.25m),
            ("Water", "Drinks", 1.50m),
            ("Orange Juice", "Drinks", 3.00m)
        };

        using var transaction = connection.BeginTransaction();

        using (var check = connection.CreateCommand())
        {
            check.Transaction = transaction;
            check.CommandText = "SELECT COUNT(*) FROM Products";
            var count = Convert.ToInt64(check.ExecuteScalar());
            if (count > 0)
            {
                return;
            }
        }

        foreach (var item in seed)
        {
            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = "INSERT INTO Products (Name, Category, Price) VALUES ($name, $category, $price)";
            insert.Parameters.AddWithValue("$name", item.Name);
            insert.Parameters.AddWithValue("$category", item.Category);
            insert.Parameters.AddWithValue("$price", (double)item.Price);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
