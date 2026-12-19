using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using CoffeeShope.Data;
using CoffeeShope.Data.Models;

namespace CoffeeShope.Pos;

public partial class MainWindow : Window
{
    private const string AllCategories = "All Categories";
    private static readonly Brush NormalStatusBrush = new SolidColorBrush(Color.FromRgb(0x5C, 0x4A, 0x3B));
    private static readonly Brush ErrorStatusBrush = new SolidColorBrush(Color.FromRgb(0xB0, 0x3A, 0x2A));

    private readonly CoffeeShopeRepository _repository = new();
    private readonly ObservableCollection<CartLine> _cart = new();
    private readonly DispatcherTimer _refreshTimer;
    private List<Product> _allProducts = new();
    private Sale? _currentReceiptSale;
    private string _lastProductSignature = string.Empty;
    private bool _suppressCategoryFilter;

    public MainWindow()
    {
        InitializeComponent();

        CartItemsControl.ItemsSource = _cart;
        foreach (var branch in new[] { "Main Branch", "Downtown Branch", "Airport Branch" })
        {
            BranchCombo.Items.Add(branch);
        }
        BranchCombo.Text = "Main Branch";

        _suppressCategoryFilter = true;
        CategoryFilter.Items.Add(AllCategories);
        CategoryFilter.SelectedIndex = 0;
        _suppressCategoryFilter = false;

        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _refreshTimer.Tick += (_, _) => AutoRefreshFromSharedDatabase();

        Loaded += MainWindow_Loaded;
        Closed += (_, _) => _refreshTimer.Stop();
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            LoadProducts();
            UpdateCartUi();
            _refreshTimer.Start();
            SetStatus("Ready. Products and sales are shared with CoffeeShope.Mvc through SQLite.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not open the shared database: " + ex.Message);
            MessageBox.Show(this, "Could not open the shared database.\n\n" + ex.Message,
                "Coffee Shope POS", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ---------- Navigation ----------

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void NavRegister_Checked(object sender, RoutedEventArgs e)
    {
        if (RegisterView is null)
        {
            return;
        }

        RegisterView.Visibility = Visibility.Visible;
        SalesView.Visibility = Visibility.Collapsed;
        ProductsView.Visibility = Visibility.Collapsed;
    }

    private void NavSales_Checked(object sender, RoutedEventArgs e)
    {
        if (SalesView is null)
        {
            return;
        }

        ShowSalesView();
    }

    private void NavProducts_Checked(object sender, RoutedEventArgs e)
    {
        if (ProductsView is null)
        {
            return;
        }

        ShowProductsView();
    }

    private void ShowSalesView()
    {
        RegisterView.Visibility = Visibility.Collapsed;
        SalesView.Visibility = Visibility.Visible;
        ProductsView.Visibility = Visibility.Collapsed;

        try
        {
            LoadSales();
        }
        catch (Exception ex)
        {
            ShowError("Could not load sales: " + ex.Message);
        }
    }

    private void ShowProductsView()
    {
        RegisterView.Visibility = Visibility.Collapsed;
        SalesView.Visibility = Visibility.Collapsed;
        ProductsView.Visibility = Visibility.Visible;

        try
        {
            LoadProducts();
        }
        catch (Exception ex)
        {
            ShowError("Could not load products: " + ex.Message);
        }
    }

    // ---------- Products (register grid, shared with MVC) ----------

    private void LoadProducts()
    {
        _allProducts = _repository.GetProducts();
        _lastProductSignature = ProductSignature(_allProducts);
        RefreshProductViews();
    }

    private void RefreshProductViews()
    {
        UpdateCategoryFilter();
        ApplyProductFilter();

        ProductsDataGrid.ItemsSource = _allProducts
            .Select(p => new ProductRow { Id = p.Id, Name = p.Name, Category = p.Category, Price = p.Price })
            .ToList();

        var typedCategory = NewProductCategory.Text;
        NewProductCategory.ItemsSource = _allProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        NewProductCategory.Text = typedCategory;

        // Drop cart lines whose product was removed from the shared catalog (e.g. from MVC).
        var removedLines = _cart.Where(l => _allProducts.All(p => p.Id != l.ProductId)).ToList();
        if (removedLines.Count > 0)
        {
            foreach (var line in removedLines)
            {
                _cart.Remove(line);
            }

            UpdateCartUi();
        }
    }

    private void UpdateCategoryFilter()
    {
        var selected = CategoryFilter.SelectedItem as string ?? AllCategories;
        _suppressCategoryFilter = true;
        CategoryFilter.Items.Clear();
        CategoryFilter.Items.Add(AllCategories);
        foreach (var category in _allProducts.Select(p => p.Category).Distinct().OrderBy(c => c))
        {
            CategoryFilter.Items.Add(category);
        }

        CategoryFilter.SelectedItem = CategoryFilter.Items.Contains(selected) ? selected : AllCategories;
        _suppressCategoryFilter = false;
    }

    private void ApplyProductFilter()
    {
        var selected = CategoryFilter.SelectedItem as string;
        IEnumerable<Product> filtered = _allProducts;
        if (!string.IsNullOrEmpty(selected) && selected != AllCategories)
        {
            filtered = filtered.Where(p => p.Category.Equals(selected, StringComparison.OrdinalIgnoreCase));
        }

        ProductsGrid.ItemsSource = filtered.Select(ProductCard.From).ToList();
    }

    private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressCategoryFilter)
        {
            return;
        }

        ApplyProductFilter();
    }

    private void RefreshProducts_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            LoadProducts();
            SetStatus("Product catalog refreshed from the shared database.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not refresh products: " + ex.Message);
        }
    }

    private void AutoRefreshFromSharedDatabase()
    {
        try
        {
            var latest = _repository.GetProducts();
            var signature = ProductSignature(latest);
            if (signature == _lastProductSignature)
            {
                return;
            }

            _allProducts = latest;
            _lastProductSignature = signature;
            RefreshProductViews();
            SetStatus("Product catalog updated from the shared database (CoffeeShope.Mvc).", false);
        }
        catch
        {
            // Ignore transient SQLite lock errors; the next tick will retry.
        }
    }

    private static string ProductSignature(IEnumerable<Product> products) =>
        string.Join("|", products.Select(p => $"{p.Id}:{p.Name}:{p.Category}:{p.Price.ToString(CultureInfo.InvariantCulture)}"));

    // ---------- Cart ----------

    private void Product_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: ProductCard card })
        {
            var existing = _cart.FirstOrDefault(l => l.ProductId == card.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                _cart.Add(new CartLine
                {
                    ProductId = card.Id,
                    Name = card.Name,
                    UnitPrice = card.Price,
                    Quantity = 1
                });
            }

            UpdateCartUi();
        }
    }

    private void Increase_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: CartLine line })
        {
            line.Quantity++;
            UpdateCartUi();
        }
    }

    private void Decrease_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: CartLine line })
        {
            if (line.Quantity > 1)
            {
                line.Quantity--;
            }
            else
            {
                _cart.Remove(line);
            }

            UpdateCartUi();
        }
    }

    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: CartLine line })
        {
            _cart.Remove(line);
            UpdateCartUi();
        }
    }

    private void ClearCart_Click(object sender, RoutedEventArgs e)
    {
        _cart.Clear();
        AmountPaidBox.Text = string.Empty;
        UpdateCartUi();
        SetStatus("Cart cleared.", false);
    }

    private void UpdateCartUi()
    {
        if (TotalText is null)
        {
            return;
        }

        var count = _cart.Sum(l => l.Quantity);
        var total = _cart.Sum(l => l.LineTotal);

        CartCountText.Text = count == 1 ? "1 item" : $"{count} items";
        TotalItemsText.Text = count.ToString(CultureInfo.InvariantCulture);
        TotalText.Text = MoneyFormat.Format(total);
        EmptyCartText.Visibility = _cart.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        UpdateChange();
    }

    private void UpdateChange()
    {
        if (ChangeText is null)
        {
            return;
        }

        var total = _cart.Sum(l => l.LineTotal);
        if (CardRadio?.IsChecked == true || !TryParseMoney(AmountPaidBox?.Text, out var paid) || paid < total)
        {
            ChangeText.Text = MoneyFormat.Format(0);
            return;
        }

        ChangeText.Text = MoneyFormat.Format(paid - total);
    }

    private void AmountPaidBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateChange();
    }

    private void Payment_Changed(object sender, RoutedEventArgs e)
    {
        if (CashPanel is null)
        {
            return;
        }

        CashPanel.Visibility = CardRadio.IsChecked == true ? Visibility.Collapsed : Visibility.Visible;
        UpdateChange();
    }

    private void CompleteSale_Click(object sender, RoutedEventArgs e)
    {
        if (_cart.Count == 0)
        {
            ShowError("Cart is empty. Add a product first.");
            return;
        }

        var branch = (BranchCombo.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(branch))
        {
            ShowError("Enter a branch name before completing the sale.");
            return;
        }

        var total = _cart.Sum(l => l.LineTotal);
        var isCard = CardRadio.IsChecked == true;
        decimal amountPaid;

        if (isCard)
        {
            amountPaid = total;
        }
        else
        {
            if (!TryParseMoney(AmountPaidBox.Text, out amountPaid))
            {
                ShowError("Enter the amount of cash received.");
                return;
            }

            if (amountPaid < total)
            {
                ShowError($"Amount paid must be at least {MoneyFormat.Format(total)}.");
                return;
            }
        }

        try
        {
            var lines = _cart
                .Select(l => new SaleLine { ProductName = l.Name, UnitPrice = l.UnitPrice, Quantity = l.Quantity })
                .ToList();

            var sale = _repository.CreateSale(branch, isCard ? "Card" : "Cash", amountPaid, lines);

            _cart.Clear();
            AmountPaidBox.Text = string.Empty;
            UpdateCartUi();

            _currentReceiptSale = sale;
            NavSales.IsChecked = true; // switches to Sales History and shows the new receipt
            SetStatus($"Sale #{sale.SaleNumber} completed at {sale.BranchName}. Total {MoneyFormat.Format(sale.Total)}, change {MoneyFormat.Format(sale.Change)}.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not save the sale: " + ex.Message);
        }
    }

    // ---------- Sales history & receipts ----------

    private void RefreshSales_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            LoadSales();
            SetStatus("Sales refreshed from the shared database.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not refresh sales: " + ex.Message);
        }
    }

    private void LoadSales()
    {
        var sales = _repository.GetSales();

        SalesGrid.ItemsSource = sales.Select(s => new SaleRow
        {
            SaleNumber = s.SaleNumber,
            DateText = s.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            BranchName = s.BranchName,
            PaymentMethod = s.PaymentMethod,
            ItemsText = string.Join(", ", s.Lines.Select(l => $"{l.Quantity}× {l.ProductName}")),
            TotalText = MoneyFormat.Format(s.Total)
        }).ToList();

        var selectedNumber = _currentReceiptSale?.SaleNumber ?? sales.FirstOrDefault()?.SaleNumber;
        var row = SalesGrid.Items.OfType<SaleRow>().FirstOrDefault(r => r.SaleNumber == selectedNumber);
        if (row != null)
        {
            SalesGrid.SelectedItem = row;
            SalesGrid.ScrollIntoView(row);
        }

        var selectedSale = sales.FirstOrDefault(s => s.SaleNumber == selectedNumber);
        if (selectedSale != null)
        {
            _currentReceiptSale = selectedSale;
            ReceiptText.Text = BuildReceipt(selectedSale);
        }
        else
        {
            _currentReceiptSale = null;
            ReceiptText.Text = "No sales yet. Complete a sale from the Register tab.";
        }
    }

    private void SalesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SalesGrid.SelectedItem is SaleRow row)
        {
            try
            {
                var sale = _repository.GetSaleByNumber(row.SaleNumber);
                if (sale != null)
                {
                    _currentReceiptSale = sale;
                    ReceiptText.Text = BuildReceipt(sale);
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not load the receipt: " + ex.Message);
            }
        }
    }

    private void PrintReceipt_Click(object sender, RoutedEventArgs e)
    {
        if (_currentReceiptSale == null)
        {
            ShowError("Select a sale first.");
            return;
        }

        try
        {
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            var document = new FlowDocument(new Paragraph(new Run(ReceiptText.Text)))
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                PagePadding = new Thickness(32)
            };
            document.PageWidth = dialog.PrintableAreaWidth;
            document.PageHeight = dialog.PrintableAreaHeight;
            dialog.PrintDocument(((IDocumentPaginatorSource)document).DocumentPaginator, $"Receipt #{_currentReceiptSale.SaleNumber}");
            SetStatus($"Receipt #{_currentReceiptSale.SaleNumber} sent to the printer.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not print the receipt: " + ex.Message);
        }
    }

    private static string BuildReceipt(Sale sale)
    {
        var sb = new StringBuilder();
        sb.AppendLine("==============================================");
        sb.AppendLine("               COFFEE SHOPE POS               ");
        sb.AppendLine("==============================================");
        sb.AppendLine($"Sale # : {sale.SaleNumber}");
        sb.AppendLine($"Date   : {sale.CreatedAt:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"Branch : {sale.BranchName}");
        sb.AppendLine($"Payment: {sale.PaymentMethod}");
        sb.AppendLine("----------------------------------------------");
        sb.AppendLine("Item                  Qty    Price    Amount");
        sb.AppendLine("----------------------------------------------");

        foreach (var line in sale.Lines)
        {
            var name = line.ProductName.Length > 20 ? line.ProductName[..20] : line.ProductName;
            sb.AppendLine($"{name,-20} {line.Quantity,3} {MoneyFormat.Format(line.UnitPrice),8} {MoneyFormat.Format(line.LineTotal),9}");
        }

        sb.AppendLine("----------------------------------------------");
        var paidLabel = "Paid (" + sale.PaymentMethod + ")";
        sb.AppendLine($"{"Total",-34} {MoneyFormat.Format(sale.Total),10}");
        sb.AppendLine($"{paidLabel,-34} {MoneyFormat.Format(sale.AmountPaid),10}");
        sb.AppendLine($"{"Change",-34} {MoneyFormat.Format(sale.Change),10}");
        sb.AppendLine("==============================================");
        sb.AppendLine("           Thank you for your visit!          ");
        return sb.ToString();
    }

    // ---------- Products management tab ----------

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        var name = NewProductName.Text.Trim();
        var category = (NewProductCategory.Text ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Product name is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            ShowError("Category is required.");
            return;
        }

        if (!TryParseMoney(NewProductPrice.Text, out var price) || price <= 0)
        {
            ShowError("Enter a valid price greater than 0.");
            return;
        }

        try
        {
            var product = _repository.AddProduct(name, category, price);
            NewProductName.Text = string.Empty;
            NewProductPrice.Text = string.Empty;
            LoadProducts();
            SetStatus($"Product '{product.Name}' added. It is now available in the POS and in CoffeeShope.Mvc.", false);
        }
        catch (Exception ex)
        {
            ShowError("Could not add the product: " + ex.Message);
        }
    }

    private void RemoveProduct_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsDataGrid.SelectedItem is not ProductRow row)
        {
            ShowError("Select a product to remove.");
            return;
        }

        var confirm = MessageBox.Show(this, $"Remove '{row.Name}' from the shared catalog?", "Remove Product",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            if (_repository.RemoveProduct(row.Id))
            {
                var line = _cart.FirstOrDefault(l => l.ProductId == row.Id);
                if (line != null)
                {
                    _cart.Remove(line);
                    UpdateCartUi();
                }

                LoadProducts();
                SetStatus($"Product '{row.Name}' removed from the shared catalog.", false);
            }
        }
        catch (Exception ex)
        {
            ShowError("Could not remove the product: " + ex.Message);
        }
    }

    // ---------- Helpers ----------

    private static bool TryParseMoney(string? text, out decimal value)
    {
        var cleaned = (text ?? string.Empty).Trim().Replace("$", string.Empty).Replace(",", string.Empty);
        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    private void SetStatus(string message, bool isError)
    {
        if (StatusText is null)
        {
            return;
        }

        StatusText.Text = message;
        StatusText.Foreground = isError ? ErrorStatusBrush : NormalStatusBrush;
    }

    private void ShowError(string message)
    {
        SetStatus(message, true);
    }
}
