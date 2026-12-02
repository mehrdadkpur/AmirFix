using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AmirFix.Desktop;

public partial class MainWindow : Window
{
    private static readonly HttpClient ApiClient = new()
    {
        BaseAddress = new Uri(
            Environment.GetEnvironmentVariable("AMIRFIX_API_URL")
            ?? "http://localhost:5231/")
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private List<SalesCustomerLookup> _financeCustomers = [];
    private List<LookupItem> _financeSuppliers = [];
    private List<FinanceBalanceLookup> _financeReceivables = [];
    private List<FinanceBalanceLookup> _financePayables = [];
    private List<FinancePaymentRow> _financePaymentRows = [];
    private List<FinanceBalanceRow> _financeBalanceRows = [];

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        InvoiceDateInput.SelectedDate = DateTime.Today;
        SalesInvoiceDateInput.SelectedDate = DateTime.Today;
        SalesReportFromDate.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        SalesReportToDate.SelectedDate = DateTime.Today;
        FinanceDateInput.SelectedDate = DateTime.Today;
        FinanceExpenseDateInput.SelectedDate = DateTime.Today;
        FinanceIncomeDateInput.SelectedDate = DateTime.Today;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDashboardAsync();
    }

    private async Task LoadDashboardAsync()
    {
        ApiStatusText.Text = "در حال دریافت اطلاعات از سرور...";
        ApiStatusText.Foreground = Brushes.DarkGoldenrod;

        try
        {
            var customersTask = ApiClient.GetFromJsonAsync<List<CustomerSummary>>(
                "api/customers", JsonOptions);
            var stocksTask = ApiClient.GetFromJsonAsync<List<StockSummary>>(
                "api/stocks", JsonOptions);
            var productsTask = ApiClient.GetFromJsonAsync<List<ProductSummary>>(
                "api/products", JsonOptions);
            var repairsTask = ApiClient.GetFromJsonAsync<List<RepairSummary>>(
                "api/repair-orders", JsonOptions);

            await Task.WhenAll(customersTask!, stocksTask!, productsTask!, repairsTask!);

            var customers = await customersTask ?? [];
            var allStocks = await stocksTask ?? [];
            var products = await productsTask ?? [];
            var lowStocks = allStocks
                .Where(x => x.Quantity <= x.MinimumQuantity)
                .ToList();
            var repairs = await repairsTask ?? [];

            var activeRepairs = repairs
                .Where(x => x.Status is not 7 and not 8)
                .ToList();

            ActiveRepairsValue.Text = ToPersianDigits(activeRepairs.Count);
            CustomersValue.Text = ToPersianDigits(customers.Count);
            StockQuantityValue.Text = ToPersianDigits(
                allStocks.Sum(x => x.Quantity).ToString("N0"));

            WaitingRepairsValue.Text = ToPersianDigits(
                activeRepairs.Count(x => x.Status is 1 or 2 or 3));
            InProgressRepairsValue.Text = ToPersianDigits(
                activeRepairs.Count(x => x.Status is 4 or 5));
            ReadyRepairsValue.Text = ToPersianDigits(
                activeRepairs.Count(x => x.Status == 6));

            PopulateLowStockRows(lowStocks, products);

            ApiStatusText.Text = "● اتصال به API برقرار است";
            ApiStatusText.Foreground = Brushes.SeaGreen;
        }
        catch (HttpRequestException ex) when (ex.StatusCode.HasValue)
        {
            SetApiUnavailable(
                $"API پاسخ داده اما خطای سمت سرور دریافت شد (HTTP {(int)ex.StatusCode.Value}). " +
                "وضعیت اتصال SQL Server و اجرای Migrationهای دیتابیس را بررسی کنید.");
        }
        catch (HttpRequestException)
        {
            SetApiUnavailable("ارتباط با API برقرار نشد؛ مطمئن شوید پروژه AmirFix.Api در حال اجراست.");
        }
        catch (TaskCanceledException)
        {
            SetApiUnavailable("پاسخی از API دریافت نشد؛ لطفاً وضعیت اجرای سرور را بررسی کنید.");
        }
        catch (JsonException)
        {
            SetApiUnavailable("ساختار پاسخ API قابل خواندن نیست؛ نسخه API را بررسی کنید.");
        }
    }

    private void SetApiUnavailable(string message)
    {
        ApiStatusText.Text = "● عدم اتصال به API";
        ApiStatusText.Foreground = Brushes.IndianRed;
        MessageBox.Show(message, "اتصال به سرور", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void PopulateLowStockRows(
        IReadOnlyList<StockSummary> stocks,
        IReadOnlyList<ProductSummary> products)
    {
        var rows = stocks.Take(3).ToList();
        var targets = new[]
        {
            (LowStockName1, LowStockCode1, LowStockQuantity1, LowStockMinimum1),
            (LowStockName2, LowStockCode2, LowStockQuantity2, LowStockMinimum2),
            (LowStockName3, LowStockCode3, LowStockQuantity3, LowStockMinimum3)
        };

        for (var i = 0; i < targets.Length; i++)
        {
            if (i < rows.Count)
            {
                var item = rows[i];
                var product = products.FirstOrDefault(x => x.Id == item.ProductId);
                targets[i].Item1.Text = product?.Name ?? "کالای بدون نام";
                targets[i].Item2.Text = product?.Code ?? "—";
                targets[i].Item3.Text = ToPersianDigits(item.Quantity.ToString("N0")) + " عدد";
                targets[i].Item4.Text = ToPersianDigits(item.MinimumQuantity.ToString("N0")) + " عدد";
            }
            else
            {
                targets[i].Item1.Text = i == 0 && rows.Count == 0
                    ? "موردی برای هشدار وجود ندارد"
                    : "—";
                targets[i].Item2.Text = "—";
                targets[i].Item3.Text = "—";
                targets[i].Item4.Text = "—";
            }
        }
    }

    private static string ToPersianDigits(object value)
    {
        var text = Convert.ToString(value) ?? "0";
        return text
            .Replace('0', '۰').Replace('1', '۱').Replace('2', '۲')
            .Replace('3', '۳').Replace('4', '۴').Replace('5', '۵')
            .Replace('6', '۶').Replace('7', '۷').Replace('8', '۸')
            .Replace('9', '۹');
    }

    private void Navigation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page)
            return;

        var title = page switch
        {
            "dashboard" => "داشبورد",
            "repairs" => "مدیریت تعمیرات",
            "sales" => "فروش و فاکتورها",
            "inventory" => "انبار و کالا",
            "purchases" => "خرید و تأمین‌کنندگان",
            "customers" => "مشتریان",
            "finance" => "امور مالی",
            "reports" => "گزارش‌ها",
            "settings" => "تنظیمات",
            _ => "امیر فیکس"
        };

        ShowPage(title, page == "dashboard", page == "purchases", page == "inventory", page == "sales", page == "finance");
        if (page == "inventory") _ = LoadInventoryDataAsync();
        if (page == "purchases") _ = LoadPurchaseDataAsync();
        if (page == "sales") _ = LoadSalesDataAsync();
        if (page == "finance") _ = LoadFinanceDataAsync();
    }

    private void QuickAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string action)
        {
            if (action == "ثبت فاکتور فروش")
            {
                ShowPage("فروش و فاکتورها", false, false, false, true);
                _ = LoadSalesDataAsync();
                return;
            }
            if (action == "ثبت خرید جدید")
            {
                ShowPage("خرید و تأمین‌کنندگان", false, true);
                _ = LoadPurchaseDataAsync();
                return;
            }
            if (action is "فهرست کالاها" or "افزودن کالای جدید")
            {
                ShowPage("انبار و کالا", false, false, true);
                _ = LoadInventoryDataAsync();
                return;
            }

            MessageBox.Show(
                $"«{action}» هنوز به عملیات واقعی متصل نشده است.",
                "امیر فیکس",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void ShowPage(string title, bool isDashboard, bool isPurchases = false, bool isInventory = false, bool isSales = false, bool isFinance = false)
    {
        PageTitle.Text = title;
        PageSubtitle.Text = isDashboard
            ? "نمای کلی عملکرد مجموعه در یک نگاه"
            : isPurchases
                ? "ثبت و مدیریت فاکتورهای خرید و ورود کالا به انبار"
                : $"مدیریت و پیگیری بخش {title}";

        DashboardPanel.Visibility = isDashboard ? Visibility.Visible : Visibility.Collapsed;
        PurchasePanel.Visibility = isPurchases ? Visibility.Visible : Visibility.Collapsed;
        InventoryPanel.Visibility = isInventory ? Visibility.Visible : Visibility.Collapsed;
        SalesPanel.Visibility = isSales ? Visibility.Visible : Visibility.Collapsed;
        FinancePanel.Visibility = isFinance ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPanel.Visibility = isDashboard || isPurchases || isInventory || isSales || isFinance ? Visibility.Collapsed : Visibility.Visible;
        PlaceholderTitle.Text = $"صفحه «{title}» در حال طراحی است";
    }

    private async Task LoadPurchaseDataAsync()
    {
        PurchaseMessageText.Text = "در حال دریافت اطلاعات خرید...";
        try
        {
            var suppliersTask = ApiClient.GetFromJsonAsync<List<LookupItem>>("api/suppliers", JsonOptions);
            var warehousesTask = ApiClient.GetFromJsonAsync<List<LookupItem>>("api/warehouses", JsonOptions);
            var productsTask = ApiClient.GetFromJsonAsync<List<ProductSummary>>("api/products/active", JsonOptions);
            var invoicesTask = ApiClient.GetFromJsonAsync<List<PurchaseInvoiceSummary>>("api/purchase-invoices", JsonOptions);

            await Task.WhenAll(suppliersTask!, warehousesTask!, productsTask!, invoicesTask!);

            SupplierCombo.ItemsSource = (await suppliersTask ?? []).Where(x => x.IsActive).ToList();
            WarehouseCombo.ItemsSource = (await warehousesTask ?? []).Where(x => x.IsActive).ToList();
            ProductCombo.ItemsSource = await productsTask ?? [];
            PurchaseInvoicesGrid.ItemsSource = await invoicesTask ?? [];

            if (SupplierCombo.SelectedIndex < 0 && SupplierCombo.Items.Count > 0) SupplierCombo.SelectedIndex = 0;
            if (WarehouseCombo.SelectedIndex < 0 && WarehouseCombo.Items.Count > 0) WarehouseCombo.SelectedIndex = 0;
            if (ProductCombo.SelectedIndex < 0 && ProductCombo.Items.Count > 0) ProductCombo.SelectedIndex = 0;

            PurchaseMessageText.Text = "اطلاعات فاکتورها و فهرست‌های پایه دریافت شد.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            PurchaseMessageText.Text = "خطا در دریافت اطلاعات از API: " + ex.Message;
        }
    }


    private List<InventoryStockSummary> _inventoryStocks = [];

    private async Task LoadInventoryDataAsync()
    {
        InventoryMessageText.Text = "در حال دریافت موجودی و فهرست‌ها...";
        try
        {
            var warehousesTask = ApiClient.GetFromJsonAsync<List<LookupItem>>("api/warehouses", JsonOptions);
            var productsTask = ApiClient.GetFromJsonAsync<List<ProductSummary>>("api/products", JsonOptions);
            var stocksTask = ApiClient.GetFromJsonAsync<List<InventoryStockSummary>>("api/stocks", JsonOptions);
            var summaryTask = ApiClient.GetFromJsonAsync<InventoryStockReportSummary>("api/stocks/summary", JsonOptions);
            await Task.WhenAll(warehousesTask!, productsTask!, stocksTask!, summaryTask!);
            var warehouses = await warehousesTask ?? [];
            var products = await productsTask ?? [];
            _inventoryStocks = await stocksTask ?? [];
            var stockSummary = await summaryTask ?? new InventoryStockReportSummary();
            InventoryStockCountText.Text = ToPersianDigits(stockSummary.StockItemCount);
            InventoryLowStockCountText.Text = ToPersianDigits(stockSummary.LowStockCount);
            InventoryOutOfStockCountText.Text = ToPersianDigits(stockSummary.OutOfStockCount);
            InventoryEstimatedValueText.Text = ToPersianDigits(stockSummary.EstimatedInventoryValue.ToString("N0"));
            InventoryFifoValueText.Text = ToPersianDigits(stockSummary.FifoInventoryValue.ToString("N0"));
            InventoryAlertsGrid.ItemsSource = stockSummary.Alerts;
            InventoryWarehouseFilter.ItemsSource = warehouses;
            InventoryProductFilter.ItemsSource = products;
            TransferSourceWarehouse.ItemsSource = warehouses.Where(x => x.IsActive).ToList();
            TransferDestinationWarehouse.ItemsSource = warehouses.Where(x => x.IsActive).ToList();
            TransferProductCombo.ItemsSource = products.Where(x => x.IsActive).ToList();
            if (TransferSourceWarehouse.SelectedIndex < 0 && TransferSourceWarehouse.Items.Count > 0) TransferSourceWarehouse.SelectedIndex = 0;
            if (TransferDestinationWarehouse.SelectedIndex < 0 && TransferDestinationWarehouse.Items.Count > 1) TransferDestinationWarehouse.SelectedIndex = 1;
            if (TransferProductCombo.SelectedIndex < 0 && TransferProductCombo.Items.Count > 0) TransferProductCombo.SelectedIndex = 0;
            var warehouseNames = warehouses.ToDictionary(x => x.Id, x => x.DisplayName ?? "—");
            var productMap = products.ToDictionary(x => x.Id);
            foreach (var stock in _inventoryStocks)
            {
                stock.WarehouseName = warehouseNames.GetValueOrDefault(stock.WarehouseId, "—");
                if (productMap.TryGetValue(stock.ProductId, out var product))
                {
                    stock.ProductName = product.Name ?? "—";
                    stock.ProductCode = product.Code ?? "—";
                }
            }
            ApplyInventoryFilter();
            InventoryMessageText.Text = "موجودی و فهرست کالاها و انبارها دریافت شد.";
        }
        catch (Exception ex) { InventoryMessageText.Text = "دریافت اطلاعات انبار ناموفق بود: " + ex.Message; }
    }

    private void ApplyInventoryFilter()
    {
        var rows = _inventoryStocks.AsEnumerable();
        if (InventoryWarehouseFilter.SelectedValue is Guid warehouseId) rows = rows.Where(x => x.WarehouseId == warehouseId);
        if (InventoryProductFilter.SelectedValue is Guid productId) rows = rows.Where(x => x.ProductId == productId);
        if (BelowMinimumCheck.IsChecked == true) rows = rows.Where(x => x.Quantity <= x.MinimumQuantity);
        InventoryStocksGrid.ItemsSource = rows.OrderBy(x => x.WarehouseName).ThenBy(x => x.ProductName).ToList();
    }

    private void InventoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    private void InventoryFilter_Changed(object sender, RoutedEventArgs e) { }
    private void ApplyInventoryFilters_Click(object sender, RoutedEventArgs e) => ApplyInventoryFilter();
    private async void RefreshInventory_Click(object sender, RoutedEventArgs e) => await LoadInventoryDataAsync();

    private void InventoryStocksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (InventoryStocksGrid.SelectedItem is not InventoryStockSummary stock)
        {
            SelectedStockText.Text = "یک ردیف از موجودی را انتخاب کنید.";
            MinimumQuantityInput.Clear();
            return;
        }
        SelectedStockText.Text = stock.ProductName + " · " + stock.WarehouseName + " · موجودی فعلی: " + ToPersianDigits(stock.Quantity.ToString("N3"));
        MinimumQuantityInput.Text = stock.MinimumQuantity.ToString(CultureInfo.InvariantCulture);
    }

    private async void ApplyStockAdjustment_Click(object sender, RoutedEventArgs e)
    {
        if (InventoryStocksGrid.SelectedItem is not InventoryStockSummary stock ||
            !decimal.TryParse(AdjustmentQuantityInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity) || quantity <= 0)
        {
            InventoryMessageText.Text = "یک ردیف موجودی انتخاب و مقدار مثبت وارد کنید.";
            return;
        }
        try
        {
            var payload = new { warehouseId = stock.WarehouseId, productId = stock.ProductId, quantity, isIncrease = AdjustmentTypeCombo.SelectedIndex == 0, reason = AdjustmentReasonInput.Text };
            using var response = await ApiClient.PostAsJsonAsync("api/stock-adjustments", payload);
            await EnsureSuccessAsync(response);
            InventoryMessageText.Text = "اصلاح موجودی ثبت شد و گردش انبار ایجاد شد.";
            AdjustmentReasonInput.Clear();
            await LoadInventoryDataAsync();
        }
        catch (Exception ex) { InventoryMessageText.Text = "ثبت اصلاح موجودی ناموفق بود: " + ex.Message; }
    }

    private async void SaveMinimumQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (InventoryStocksGrid.SelectedItem is not InventoryStockSummary stock ||
            !decimal.TryParse(MinimumQuantityInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var minimum) || minimum < 0)
        {
            InventoryMessageText.Text = "یک ردیف موجودی انتخاب و حداقل موجودی معتبر وارد کنید.";
            return;
        }
        try
        {
            using var response = await ApiClient.PutAsJsonAsync("api/stocks/" + stock.Id + "/minimum-quantity", new { minimumQuantity = minimum });
            await EnsureSuccessAsync(response);
            InventoryMessageText.Text = "حداقل موجودی بروزرسانی شد.";
            await LoadInventoryDataAsync();
        }
        catch (Exception ex) { InventoryMessageText.Text = "ذخیره حداقل موجودی ناموفق بود: " + ex.Message; }
    }

    private async void CreateStockTransfer_Click(object sender, RoutedEventArgs e)
    {
        if (TransferSourceWarehouse.SelectedValue is not Guid sourceId ||
            TransferDestinationWarehouse.SelectedValue is not Guid destinationId ||
            TransferProductCombo.SelectedValue is not Guid productId || sourceId == destinationId ||
            !decimal.TryParse(TransferQuantityInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity) || quantity <= 0)
        {
            InventoryMessageText.Text = "انبار مبدأ و مقصد متفاوت، کالا و مقدار انتقال معتبر را انتخاب کنید.";
            return;
        }
        try
        {
            var payload = new { sourceWarehouseId = sourceId, destinationWarehouseId = destinationId, productId, quantity, description = TransferDescriptionInput.Text };
            using var response = await ApiClient.PostAsJsonAsync("api/stock-transfers", payload);
            await EnsureSuccessAsync(response);
            InventoryMessageText.Text = "انتقال بین انبارها با موفقیت ثبت شد.";
            TransferDescriptionInput.Clear();
            await LoadInventoryDataAsync();
            await LoadInventoryTransactionsAsync();
        }
        catch (Exception ex) { InventoryMessageText.Text = "ثبت انتقال ناموفق بود: " + ex.Message; }
    }

    private async void LoadInventoryTransactions_Click(object sender, RoutedEventArgs e) => await LoadInventoryTransactionsAsync();

    private async Task LoadInventoryTransactionsAsync()
    {
        try
        {
            var transactions = await ApiClient.GetFromJsonAsync<List<InventoryTransactionSummary>>("api/inventory-transactions/report", JsonOptions) ?? [];
            var warehouses = await ApiClient.GetFromJsonAsync<List<LookupItem>>("api/warehouses", JsonOptions) ?? [];
            var products = await ApiClient.GetFromJsonAsync<List<ProductSummary>>("api/products", JsonOptions) ?? [];
            var warehouseNames = warehouses.ToDictionary(x => x.Id, x => x.DisplayName ?? "—");
            var productMap = products.ToDictionary(x => x.Id);
            foreach (var transaction in transactions)
            {
                transaction.WarehouseName = warehouseNames.GetValueOrDefault(transaction.WarehouseId, "—");
                if (productMap.TryGetValue(transaction.ProductId, out var product)) transaction.ProductName = product.Name ?? "—";
            }
            InventoryTransactionsGrid.ItemsSource = transactions;
            InventoryMessageText.Text = ToPersianDigits(transactions.Count) + " رکورد گردش کالا دریافت شد.";
        }
        catch (Exception ex) { InventoryMessageText.Text = "دریافت گردش کالا ناموفق بود: " + ex.Message; }
    }


    private async Task LoadFinanceDataAsync()
    {
        FinanceMessageText.Text = "در حال دریافت اطلاعات مالی...";
        try
        {
            var customersTask = ApiClient.GetFromJsonAsync<List<SalesCustomerLookup>>("api/customers", JsonOptions);
            var suppliersTask = ApiClient.GetFromJsonAsync<List<LookupItem>>("api/suppliers", JsonOptions);
            var methodsTask = ApiClient.GetFromJsonAsync<List<PaymentMethodLookup>>("api/paymentmethods", JsonOptions);
            var receivablesTask = ApiClient.GetFromJsonAsync<List<FinanceBalanceLookup>>("api/receivables", JsonOptions);
            var payablesTask = ApiClient.GetFromJsonAsync<List<FinanceBalanceLookup>>("api/payables", JsonOptions);
            var paymentsTask = ApiClient.GetFromJsonAsync<List<FinancePaymentLookup>>("api/payments", JsonOptions);
            var accountsTask = ApiClient.GetFromJsonAsync<List<FinanceAccountLookup>>("api/finance-accounts", JsonOptions);
            await Task.WhenAll(customersTask!, suppliersTask!, methodsTask!, receivablesTask!, payablesTask!, paymentsTask!, accountsTask!);

            _financeCustomers = (await customersTask ?? []).Where(x => x.IsActive).ToList();
            _financeSuppliers = (await suppliersTask ?? []).Where(x => x.IsActive).ToList();
            var methods = (await methodsTask ?? []).Where(x => x.IsActive).ToList();
            _financeReceivables = await receivablesTask ?? [];
            _financePayables = await payablesTask ?? [];
            var accounts = (await accountsTask ?? []).OrderBy(x => x.Name).ToList();
            var accountOptions = accounts.Where(x => x.IsActive).Select(x => new FinanceAccountOption
            {
                Id = x.Id, DisplayName = $"{x.Name} · {ToPersianDigits(x.CurrentBalance.ToString("N0"))} ریال"
            }).ToList();
            FinancePaymentAccountCombo.ItemsSource = accountOptions;
            FinanceExpenseAccountCombo.ItemsSource = accountOptions;
            FinanceIncomeAccountCombo.ItemsSource = accountOptions;
            if (accountOptions.Count > 0)
            {
                if (FinancePaymentAccountCombo.SelectedIndex < 0) FinancePaymentAccountCombo.SelectedIndex = 0;
                if (FinanceExpenseAccountCombo.SelectedIndex < 0) FinanceExpenseAccountCombo.SelectedIndex = 0;
                if (FinanceIncomeAccountCombo.SelectedIndex < 0) FinanceIncomeAccountCombo.SelectedIndex = 0;
            }
            FinanceTransferFromCombo.ItemsSource = accountOptions;
            FinanceTransferToCombo.ItemsSource = accountOptions;
            FinanceLedgerAccountCombo.ItemsSource = accountOptions;
            FinanceAccountsGrid.ItemsSource = accounts.Select(x => new FinanceAccountRow
            {
                Id = x.Id, Name = x.Name, Type = x.Type, TypeTitle = x.Type == 1 ? "صندوق نقدی" : "حساب بانکی",
                BankName = x.BankName, AccountNumber = x.AccountNumber, Iban = x.Iban,
                OpeningBalance = x.OpeningBalance, CurrentBalance = x.CurrentBalance, IsActive = x.IsActive,
                StatusTitle = x.IsActive ? "فعال" : "غیرفعال"
            }).ToList();
            if (FinanceTransferFromCombo.SelectedIndex < 0 && accountOptions.Count > 0) FinanceTransferFromCombo.SelectedIndex = 0;
            if (FinanceTransferToCombo.SelectedIndex < 0 && accountOptions.Count > 1) FinanceTransferToCombo.SelectedIndex = 1;
            if (FinanceLedgerAccountCombo.SelectedIndex < 0 && accountOptions.Count > 0) FinanceLedgerAccountCombo.SelectedIndex = 0;

            FinanceMethodCombo.ItemsSource = methods;
            if (FinanceMethodCombo.SelectedIndex < 0 && methods.Count > 0)
                FinanceMethodCombo.SelectedIndex = 0;

            FinanceReceivableTotal.Text = ToPersianDigits(_financeReceivables.Sum(x => Math.Max(0, x.Amount - x.PaidAmount)).ToString("N0")) + " ریال";
            FinancePayableTotal.Text = ToPersianDigits(_financePayables.Sum(x => Math.Max(0, x.Amount - x.PaidAmount)).ToString("N0")) + " ریال";

            var customerNames = _financeCustomers.ToDictionary(x => x.Id, x => x.DisplayName);
            var supplierNames = _financeSuppliers.ToDictionary(x => x.Id, x => x.DisplayName ?? "تأمین‌کننده");
            var methodNames = methods.ToDictionary(x => x.Id, x => x.DisplayName);
            _financePaymentRows = (await paymentsTask ?? [])
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new FinancePaymentRow
                {
                    Direction = x.Direction,
                    DirectionTitle = x.Direction == 1 ? "دریافت از مشتری" : "پرداخت به تأمین‌کننده",
                    PartyName = x.CustomerId is Guid customerId && customerNames.TryGetValue(customerId, out var customerName)
                        ? customerName
                        : x.SupplierId is Guid supplierId && supplierNames.TryGetValue(supplierId, out var supplierName)
                            ? supplierName : "—",
                    Amount = x.Amount,
                    PaymentDate = x.PaymentDate,
                    ReferenceNumber = x.ReferenceNumber,
                    Description = x.Description,
                    PaymentMethodName = methodNames.TryGetValue(x.PaymentMethodId, out var methodName) ? methodName : "—"
                }).ToList();

            _financeBalanceRows = _financeReceivables
                .Where(x => x.Amount > x.PaidAmount)
                .Select(x => new FinanceBalanceRow
                {
                    PartyType = "مشتری",
                    PartyName = customerNames.GetValueOrDefault(x.CustomerId, "—"),
                    OriginalAmount = x.Amount,
                    PaidAmount = x.PaidAmount,
                    RemainingAmount = x.Amount - x.PaidAmount
                })
                .Concat(_financePayables.Where(x => x.Amount > x.PaidAmount).Select(x => new FinanceBalanceRow
                {
                    PartyType = "تأمین‌کننده",
                    PartyName = supplierNames.GetValueOrDefault(x.SupplierId, "—"),
                    OriginalAmount = x.Amount,
                    PaidAmount = x.PaidAmount,
                    RemainingAmount = x.Amount - x.PaidAmount
                }))
                .GroupBy(x => new { x.PartyType, x.PartyName })
                .Select(group => new FinanceBalanceRow
                {
                    PartyType = group.Key.PartyType,
                    PartyName = group.Key.PartyName,
                    OriginalAmount = group.Sum(x => x.OriginalAmount),
                    PaidAmount = group.Sum(x => x.PaidAmount),
                    RemainingAmount = group.Sum(x => x.RemainingAmount)
                })
                .OrderByDescending(x => x.RemainingAmount)
                .ToList();

            ApplyFinanceFilters();
            FinanceBalancesGrid.ItemsSource = _financeBalanceRows;
            await LoadOperationalFinanceAsync();
            await LoadCashFlowReportAsync();
            RefreshFinancePartyOptions();
            FinanceMessageText.Text = "اطلاعات دریافت‌ها، پرداخت‌ها و مانده حساب‌ها به‌روزرسانی شد.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            FinanceMessageText.Text = "دریافت اطلاعات مالی ناموفق بود: " + ex.Message;
        }
    }

    private void ApplyFinanceFilters_Click(object sender, RoutedEventArgs e)
    {
        ApplyFinanceFilters();
    }

    private void ApplyFinanceFilters()
    {
        var from = FinanceFromDateFilter?.SelectedDate?.Date;
        var to = FinanceToDateFilter?.SelectedDate?.Date;
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            FinanceMessageText.Text = "تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.";
            return;
        }

        var direction = FinanceHistoryDirectionFilter?.SelectedIndex ?? 0;
        FinancePaymentsGrid.ItemsSource = _financePaymentRows
            .Where(x => !from.HasValue || x.PaymentDate.Date >= from.Value)
            .Where(x => !to.HasValue || x.PaymentDate.Date <= to.Value)
            .Where(x => direction == 0 || x.Direction == direction)
            .OrderByDescending(x => x.PaymentDate)
            .ToList();

        FinanceMessageText.Text = $"{ToPersianDigits(FinancePaymentsGrid.Items.Count)} تراکنش مطابق فیلتر نمایش داده شد.";
    }

    private async void LoadCashFlowReport_Click(object sender, RoutedEventArgs e)
    {
        await LoadCashFlowReportAsync();
    }

    private async Task LoadCashFlowReportAsync()
    {
        var from = CashFlowFromDate.SelectedDate;
        var to = CashFlowToDate.SelectedDate;
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
        {
            CashFlowMessageText.Text = "تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.";
            return;
        }

        try
        {
            var query = new List<string>();
            if (from.HasValue) query.Add("fromDate=" + Uri.EscapeDataString(from.Value.ToString("yyyy-MM-dd")));
            if (to.HasValue) query.Add("toDate=" + Uri.EscapeDataString(to.Value.ToString("yyyy-MM-dd")));
            var url = "api/financial-reports/cash-flow" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
            var report = await ApiClient.GetFromJsonAsync<CashFlowReportLookup>(url, JsonOptions)
                ?? throw new InvalidOperationException("گزارش گردش نقدی دریافت نشد.");

            CashFlowInflowsText.Text = ToPersianDigits(report.TotalInflows.ToString("N0")) + " ریال";
            CashFlowOutflowsText.Text = ToPersianDigits(report.TotalOutflows.ToString("N0")) + " ریال";
            CashFlowNetText.Text = ToPersianDigits(report.NetCashFlow.ToString("N0")) + " ریال";
            CashFlowBreakdownGrid.ItemsSource = report.Breakdown;
            CashFlowTransactionsGrid.ItemsSource = report.Transactions
                .OrderByDescending(x => x.TransactionDate).ToList();
            CashFlowMessageText.Text = $"{ToPersianDigits(report.Transactions.Count.ToString())} گردش در بازه انتخاب‌شده";
        }
        catch (Exception ex)
        {
            CashFlowMessageText.Text = "دریافت گزارش گردش نقدی ناموفق بود: " + ex.Message;
        }
    }

    private async void LoadFinancialDashboard_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var query = new List<string>();
            if (CashFlowFromDate.SelectedDate is DateTime from)
                query.Add("fromDate=" + Uri.EscapeDataString(from.ToString("yyyy-MM-dd")));
            if (CashFlowToDate.SelectedDate is DateTime to)
                query.Add("toDate=" + Uri.EscapeDataString(to.ToString("yyyy-MM-dd")));
            var url = "api/financial-reports/dashboard" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
            var dashboard = await ApiClient.GetFromJsonAsync<FinancialDashboardLookup>(url, JsonOptions)
                ?? throw new InvalidOperationException("داشبورد مالی دریافت نشد.");
            FinanceDashboardCashText.Text = ToPersianDigits(dashboard.CashFlow.NetCashFlow.ToString("N0")) + " ریال";
            FinanceDashboardProfitText.Text = ToPersianDigits(dashboard.ProfitLoss.OperatingResultBeforeCostOfGoods.ToString("N0")) + " ریال";
            FinanceDashboardOverdueText.Text = ToPersianDigits((dashboard.Due.OverdueReceivable + dashboard.Due.OverduePayable).ToString("N0")) + " ریال";
            FinanceDashboardAccountsGrid.ItemsSource = dashboard.FinanceAccounts.Select(x => new FinanceDashboardAccountRow
            {
                Name = x.Name,
                TypeTitle = x.Type == 1 ? "صندوق" : x.Type == 2 ? "بانک" : "نامشخص",
                CurrentBalance = x.CurrentBalance
            }).ToList();
        }
        catch (Exception ex) { FinanceDashboardCashText.Text = "خطا: " + ex.Message; }
    }

    private async void LoadProfitLossReport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var query = new List<string>();
            if (CashFlowFromDate.SelectedDate is DateTime from)
                query.Add("fromDate=" + Uri.EscapeDataString(from.ToString("yyyy-MM-dd")));
            if (CashFlowToDate.SelectedDate is DateTime to)
                query.Add("toDate=" + Uri.EscapeDataString(to.ToString("yyyy-MM-dd")));
            var url = "api/financial-reports/profit-loss" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
            var report = await ApiClient.GetFromJsonAsync<ProfitLossReportLookup>(url, JsonOptions)
                ?? throw new InvalidOperationException("گزارش سود و زیان دریافت نشد.");
            ProfitSalesText.Text = ToPersianDigits(report.SalesRevenue.ToString("N0")) + " ریال";
            ProfitOtherIncomeText.Text = ToPersianDigits(report.OtherIncome.ToString("N0")) + " ریال";
            ProfitExpensesText.Text = ToPersianDigits(report.OperatingExpenses.ToString("N0")) + " ریال";
            ProfitCostOfGoodsText.Text = ToPersianDigits(report.CostOfGoodsSold.ToString("N0")) + " ریال";
            ProfitGrossProfitText.Text = ToPersianDigits(report.GrossProfit.ToString("N0")) + " ریال";
            ProfitResultText.Text = ToPersianDigits(report.OperatingResult.ToString("N0")) + " ریال";
            ProfitLossNoteText.Text = report.Note;
        }
        catch (Exception ex) { ProfitLossNoteText.Text = "دریافت گزارش سود و زیان ناموفق بود: " + ex.Message; }
    }

    private async void LoadDueReport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var report = await ApiClient.GetFromJsonAsync<DueReportLookup>(
                "api/financial-reports/due", JsonOptions)
                ?? throw new InvalidOperationException("گزارش سررسیدها دریافت نشد.");
            DueReceivableTotalText.Text = ToPersianDigits(report.TotalReceivable.ToString("N0")) + " ریال";
            DuePayableTotalText.Text = ToPersianDigits(report.TotalPayable.ToString("N0")) + " ریال";
            DueOverdueReceivableText.Text = ToPersianDigits(report.OverdueReceivable.ToString("N0")) + " ریال";
            DueOverduePayableText.Text = ToPersianDigits(report.OverduePayable.ToString("N0")) + " ریال";
            DueItemsGrid.ItemsSource = report.Items;
            DueReportMessageText.Text = $"{ToPersianDigits(report.Items.Count)} مورد باز دریافت شد.";
        }
        catch (Exception ex) { DueReportMessageText.Text = "دریافت گزارش سررسیدها ناموفق بود: " + ex.Message; }
    }

    private async Task LoadOperationalFinanceAsync()
    {
        var expensesTask = ApiClient.GetFromJsonAsync<List<OperationalFinanceLookup>>("api/expenses", JsonOptions);
        var incomesTask = ApiClient.GetFromJsonAsync<List<OperationalFinanceLookup>>("api/incomes", JsonOptions);
        await Task.WhenAll(expensesTask!, incomesTask!);

        var expenses = await expensesTask ?? [];
        var incomes = await incomesTask ?? [];
        FinanceExpenseTotal.Text = ToPersianDigits(expenses.Sum(x => x.Amount).ToString("N0")) + " ریال";
        FinanceIncomeTotal.Text = ToPersianDigits(incomes.Sum(x => x.Amount).ToString("N0")) + " ریال";
        FinanceNetTotal.Text = ToPersianDigits((incomes.Sum(x => x.Amount) - expenses.Sum(x => x.Amount)).ToString("N0")) + " ریال";

        FinanceOperationalGrid.ItemsSource = expenses.Select(x => new OperationalFinanceRow
        {
            TypeTitle = "هزینه", Title = x.Title, Amount = x.Amount,
            EntryDate = x.ExpenseDate, Description = x.Description
        }).Concat(incomes.Select(x => new OperationalFinanceRow
        {
            TypeTitle = "درآمد متفرقه", Title = x.Title, Amount = x.Amount,
            EntryDate = x.IncomeDate, Description = x.Description
        })).OrderByDescending(x => x.EntryDate).ToList();
    }

    private async void RefreshOperationalFinance_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await LoadOperationalFinanceAsync();
            FinanceMessageText.Text = "فهرست هزینه‌ها و درآمدها به‌روزرسانی شد.";
        }
        catch (Exception ex) { FinanceMessageText.Text = "دریافت هزینه‌ها و درآمدها ناموفق بود: " + ex.Message; }
    }

    private async void SaveFinanceExpense_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FinanceExpenseTitleInput.Text) ||
            !decimal.TryParse(FinanceExpenseAmountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
        {
            FinanceMessageText.Text = "عنوان هزینه و مبلغ معتبرِ بزرگ‌تر از صفر را وارد کنید.";
            return;
        }
        var answer = MessageBox.Show(
            $"هزینه «{FinanceExpenseTitleInput.Text.Trim()}» به مبلغ {ToPersianDigits(amount.ToString("N0"))} ریال ثبت شود؟",
            "تأیید ثبت هزینه", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        try
        {
            var payload = new { title = FinanceExpenseTitleInput.Text.Trim(), amount,
                expenseDate = FinanceExpenseDateInput.SelectedDate ?? DateTime.Today,
                description = FinanceExpenseDescriptionInput.Text,
                financeAccountId = FinanceExpenseAccountCombo.SelectedValue is Guid expenseAccountId ? expenseAccountId : (Guid?)null };
            using var response = await ApiClient.PostAsJsonAsync("api/expenses", payload);
            await EnsureSuccessAsync(response);
            FinanceExpenseTitleInput.Clear(); FinanceExpenseAmountInput.Clear(); FinanceExpenseDescriptionInput.Clear();
            await LoadFinanceDataAsync();
            FinanceMessageText.Text = "هزینه با موفقیت ثبت شد.";
        }
        catch (Exception ex) { FinanceMessageText.Text = "ثبت هزینه ناموفق بود: " + ex.Message; }
    }

    private async void SaveFinanceIncome_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FinanceIncomeTitleInput.Text) ||
            !decimal.TryParse(FinanceIncomeAmountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
        {
            FinanceMessageText.Text = "عنوان درآمد و مبلغ معتبرِ بزرگ‌تر از صفر را وارد کنید.";
            return;
        }
        var answer = MessageBox.Show(
            $"درآمد «{FinanceIncomeTitleInput.Text.Trim()}» به مبلغ {ToPersianDigits(amount.ToString("N0"))} ریال ثبت شود؟",
            "تأیید ثبت درآمد", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        try
        {
            var payload = new { title = FinanceIncomeTitleInput.Text.Trim(), amount,
                incomeDate = FinanceIncomeDateInput.SelectedDate ?? DateTime.Today,
                description = FinanceIncomeDescriptionInput.Text,
                financeAccountId = FinanceIncomeAccountCombo.SelectedValue is Guid incomeAccountId ? incomeAccountId : (Guid?)null };
            using var response = await ApiClient.PostAsJsonAsync("api/incomes", payload);
            await EnsureSuccessAsync(response);
            FinanceIncomeTitleInput.Clear(); FinanceIncomeAmountInput.Clear(); FinanceIncomeDescriptionInput.Clear();
            await LoadFinanceDataAsync();
            FinanceMessageText.Text = "درآمد متفرقه با موفقیت ثبت شد.";
        }
        catch (Exception ex) { FinanceMessageText.Text = "ثبت درآمد ناموفق بود: " + ex.Message; }
    }

    private void RefreshFinancePartyOptions()
    {
        if (FinanceDirectionCombo.SelectedIndex == 1)
        {
            FinancePartyLabel.Text = "تأمین‌کننده";
            FinanceBalanceLabel.Text = "بدهی قابل تسویه";
            FinancePartyCombo.ItemsSource = _financeSuppliers;
            FinanceBalanceCombo.ItemsSource = null;
        }
        else
        {
            FinancePartyLabel.Text = "مشتری";
            FinanceBalanceLabel.Text = "طلب قابل تسویه";
            FinancePartyCombo.ItemsSource = _financeCustomers;
            FinanceBalanceCombo.ItemsSource = null;
        }

        if (FinancePartyCombo.Items.Count > 0 && FinancePartyCombo.SelectedIndex < 0)
            FinancePartyCombo.SelectedIndex = 0;
        RefreshFinanceBalances();
    }

    private void RefreshFinanceBalances()
    {
        if (FinancePartyCombo.SelectedValue is not Guid partyId)
        {
            FinanceBalanceCombo.ItemsSource = null;
            return;
        }

        var balances = FinanceDirectionCombo.SelectedIndex == 1
            ? _financePayables.Where(x => x.SupplierId == partyId)
            : _financeReceivables.Where(x => x.CustomerId == partyId);

        FinanceBalanceCombo.ItemsSource = balances
            .Where(x => x.Amount > x.PaidAmount)
            .Select(x => new FinanceBalanceOption
            {
                Id = x.Id,
                DisplayText = $"{x.Description ?? "مانده حساب"} · مانده: {ToPersianDigits((x.Amount - x.PaidAmount).ToString("N0"))} ریال"
            }).ToList();

        if (FinanceBalanceCombo.Items.Count > 0)
            FinanceBalanceCombo.SelectedIndex = 0;
    }

    private void FinanceDirection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FinancePartyCombo is null) return;
        RefreshFinancePartyOptions();
    }

    private void FinanceParty_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FinanceBalanceCombo is null) return;
        RefreshFinanceBalances();
    }

    private async void RefreshFinance_Click(object sender, RoutedEventArgs e)
        => await LoadFinanceDataAsync();

    private void FinanceAccountsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FinanceAccountsGrid.SelectedItem is not FinanceAccountRow account) return;
        FinanceAccountNameInput.Text = account.Name;
        FinanceAccountTypeCombo.SelectedIndex = account.Type == 2 ? 1 : 0;
        FinanceAccountBankInput.Text = account.BankName ?? "";
        FinanceAccountNumberInput.Text = account.AccountNumber ?? "";
        FinanceAccountIbanInput.Text = account.Iban ?? "";
        FinanceAccountOpeningInput.Text = account.OpeningBalance.ToString(CultureInfo.CurrentCulture);
    }

    private async void UpdateFinanceAccount_Click(object sender, RoutedEventArgs e)
    {
        if (FinanceAccountsGrid.SelectedItem is not FinanceAccountRow account)
        { FinanceAccountMessageText.Text = "ابتدا حسابی را برای ویرایش انتخاب کنید."; return; }
        try
        {
            var isBank = FinanceAccountTypeCombo.SelectedIndex == 1;
            using var response = await ApiClient.PutAsJsonAsync($"api/finance-accounts/{account.Id}", new {
                name = FinanceAccountNameInput.Text.Trim(),
                type = isBank ? 2 : 1,
                bankName = isBank ? FinanceAccountBankInput.Text : null,
                accountNumber = isBank ? FinanceAccountNumberInput.Text : null,
                iban = isBank ? FinanceAccountIbanInput.Text : null
            });
            await EnsureSuccessAsync(response);
            FinanceAccountMessageText.Text = "اطلاعات حساب به‌روزرسانی شد.";
            await LoadFinanceDataAsync();
        }
        catch (Exception ex) { FinanceAccountMessageText.Text = "ویرایش حساب ناموفق بود: " + ex.Message; }
    }

    private async void ToggleFinanceAccountActive_Click(object sender, RoutedEventArgs e)
    {
        if (FinanceAccountsGrid.SelectedItem is not FinanceAccountRow account)
        { FinanceAccountMessageText.Text = "ابتدا حسابی را انتخاب کنید."; return; }
        try
        {
            using var response = await ApiClient.PatchAsJsonAsync($"api/finance-accounts/{account.Id}/active", new { isActive = !account.IsActive });
            await EnsureSuccessAsync(response);
            FinanceAccountMessageText.Text = account.IsActive ? "حساب غیرفعال شد." : "حساب فعال شد.";
            await LoadFinanceDataAsync();
        }
        catch (Exception ex) { FinanceAccountMessageText.Text = "تغییر وضعیت حساب ناموفق بود: " + ex.Message; }
    }

    private async void CreateFinanceAccount_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FinanceAccountNameInput.Text) ||
            !decimal.TryParse(FinanceAccountOpeningInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var openingBalance))
        { FinanceAccountMessageText.Text = "نام حساب و موجودی اولیه معتبر را وارد کنید."; return; }
        var isBank = FinanceAccountTypeCombo.SelectedIndex == 1;
        try
        {
            var payload = new { name = FinanceAccountNameInput.Text.Trim(), type = isBank ? 2 : 1, openingBalance,
                bankName = isBank ? FinanceAccountBankInput.Text : null,
                accountNumber = isBank ? FinanceAccountNumberInput.Text : null,
                iban = isBank ? FinanceAccountIbanInput.Text : null };
            using var response = await ApiClient.PostAsJsonAsync("api/finance-accounts", payload);
            await EnsureSuccessAsync(response);
            FinanceAccountNameInput.Clear(); FinanceAccountBankInput.Clear(); FinanceAccountNumberInput.Clear();
            FinanceAccountIbanInput.Clear(); FinanceAccountOpeningInput.Text = "0";
            FinanceAccountMessageText.Text = "حساب مالی ایجاد شد.";
            await LoadFinanceDataAsync();
        }
        catch (Exception ex) { FinanceAccountMessageText.Text = "ایجاد حساب ناموفق بود: " + ex.Message; }
    }

    private async void TransferFinanceAccount_Click(object sender, RoutedEventArgs e)
    {
        if (FinanceTransferFromCombo.SelectedValue is not Guid fromId || FinanceTransferToCombo.SelectedValue is not Guid toId ||
            !decimal.TryParse(FinanceTransferAmountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) ||
            amount <= 0 || fromId == toId)
        { FinanceAccountMessageText.Text = "حساب مبدأ، مقصد متفاوت و مبلغ معتبر را انتخاب کنید."; return; }
        try
        {
            using var response = await ApiClient.PostAsJsonAsync("api/finance-accounts/transfer", new {
                fromAccountId = fromId, toAccountId = toId, amount, transferDate = DateTime.Today, description = "انتقال وجه داخلی" });
            await EnsureSuccessAsync(response);
            FinanceTransferAmountInput.Clear();
            FinanceAccountMessageText.Text = "انتقال وجه ثبت شد؛ این عملیات درآمد یا هزینه محسوب نمی‌شود.";
            await LoadFinanceDataAsync();
        }
        catch (Exception ex) { FinanceAccountMessageText.Text = "انتقال وجه ناموفق بود: " + ex.Message; }
    }

    private async void LoadFinanceAccountLedger_Click(object sender, RoutedEventArgs e)
    {
        if (FinanceLedgerAccountCombo.SelectedValue is not Guid accountId)
        { FinanceAccountMessageText.Text = "حساب موردنظر را انتخاب کنید."; return; }
        try
        {
            var filters = new List<string>();
            if (FinanceLedgerFromDate.SelectedDate is DateTime from) filters.Add("fromDate=" + Uri.EscapeDataString(from.ToString("yyyy-MM-dd")));
            if (FinanceLedgerToDate.SelectedDate is DateTime to) filters.Add("toDate=" + Uri.EscapeDataString(to.ToString("yyyy-MM-dd")));
            var query = filters.Count == 0 ? "" : "?" + string.Join("&", filters);
            var ledger = await ApiClient.GetFromJsonAsync<FinanceAccountLedgerLookup>($"api/finance-accounts/{accountId}/ledger{query}", JsonOptions)
                ?? throw new InvalidOperationException("گردش حساب دریافت نشد.");
            FinanceAccountLedgerGrid.ItemsSource = ledger.Transactions.Select(x => new FinanceAccountLedgerRow {
                TransactionDate = x.TransactionDate, Amount = x.Amount, Balance = x.Balance, Description = x.Description,
                TypeTitle = x.Type switch { 1 => "موجودی اولیه", 2 => "دریافت مشتری", 3 => "پرداخت تأمین‌کننده", 4 => "درآمد متفرقه", 5 => "هزینه", 6 => "انتقال ورودی", 7 => "انتقال خروجی", _ => "سایر" }
            }).ToList();
            FinanceAccountMessageText.Text = $"گردش حساب {ledger.AccountName} · مانده جاری {ToPersianDigits(ledger.CurrentBalance.ToString("N0"))} ریال";
        }
        catch (Exception ex) { FinanceAccountMessageText.Text = "دریافت گردش حساب ناموفق بود: " + ex.Message; }
    }

    private async void SaveFinancePayment_Click(object sender, RoutedEventArgs e)
    {
        var inbound = FinanceDirectionCombo.SelectedIndex == 0;
        if (FinancePartyCombo.SelectedValue is not Guid partyId ||
            FinanceBalanceCombo.SelectedValue is not Guid balanceId ||
            FinanceMethodCombo.SelectedValue is not Guid methodId)
        {
            FinanceMessageText.Text = "طرف حساب، بدهی/طلب و روش پرداخت را انتخاب کنید.";
            return;
        }

        if (!decimal.TryParse(FinanceAmountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
        {
            FinanceMessageText.Text = "مبلغ باید عددی بزرگ‌تر از صفر باشد.";
            return;
        }

        var selectedBalance = inbound
            ? _financeReceivables.FirstOrDefault(x => x.Id == balanceId)
            : _financePayables.FirstOrDefault(x => x.Id == balanceId);
        if (selectedBalance is null || amount > selectedBalance.Amount - selectedBalance.PaidAmount)
        {
            FinanceMessageText.Text = "مبلغ واردشده از مانده قابل تسویه بیشتر است.";
            return;
        }

        var answer = MessageBox.Show(
            $"تراکنش به مبلغ {ToPersianDigits(amount.ToString("N0"))} ریال ثبت نهایی شود؟ پس از ثبت امکان ویرایش یا حذف وجود ندارد.",
            "تأیید ثبت مالی", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            var payload = new
            {
                customerId = inbound ? partyId : (Guid?)null,
                supplierId = inbound ? (Guid?)null : partyId,
                amount,
                paymentDate = FinanceDateInput.SelectedDate ?? DateTime.Today,
                direction = inbound ? 1 : 2,
                paymentMethodId = methodId,
                referenceNumber = FinanceReferenceInput.Text,
                description = FinanceDescriptionInput.Text,
                receivableId = inbound ? balanceId : (Guid?)null,
                payableId = inbound ? (Guid?)null : balanceId,
                financeAccountId = FinancePaymentAccountCombo.SelectedValue is Guid accountId ? accountId : (Guid?)null
            };
            using var response = await ApiClient.PostAsJsonAsync("api/payments", payload);
            await EnsureSuccessAsync(response);
            FinanceAmountInput.Clear();
            FinanceReferenceInput.Clear();
            FinanceDescriptionInput.Clear();
            FinanceMessageText.Text = "تراکنش با موفقیت ثبت شد.";
            await LoadFinanceDataAsync();
        }
        catch (Exception ex)
        {
            FinanceMessageText.Text = "ثبت تراکنش ناموفق بود: " + ex.Message;
        }
    }

    private async Task LoadSalesDataAsync()
    {
        SalesMessageText.Text = "در حال دریافت اطلاعات فروش...";
        try
        {
            var customersTask = ApiClient.GetFromJsonAsync<List<SalesCustomerLookup>>("api/customers", JsonOptions);
            var warehousesTask = ApiClient.GetFromJsonAsync<List<LookupItem>>("api/warehouses", JsonOptions);
            var productsTask = ApiClient.GetFromJsonAsync<List<ProductSummary>>("api/products/active", JsonOptions);
            var invoicesTask = ApiClient.GetFromJsonAsync<List<SalesInvoiceSummary>>("api/sales-invoices", JsonOptions);
            await Task.WhenAll(customersTask!, warehousesTask!, productsTask!, invoicesTask!);
            SalesCustomerCombo.ItemsSource = (await customersTask ?? []).Where(x => x.IsActive).ToList();
            SalesWarehouseCombo.ItemsSource = (await warehousesTask ?? []).Where(x => x.IsActive).ToList();
            SalesProductCombo.ItemsSource = await productsTask ?? [];
            SalesInvoicesGrid.ItemsSource = await invoicesTask ?? [];
            if (SalesCustomerCombo.SelectedIndex < 0 && SalesCustomerCombo.Items.Count > 0) SalesCustomerCombo.SelectedIndex = 0;
            if (SalesWarehouseCombo.SelectedIndex < 0 && SalesWarehouseCombo.Items.Count > 0) SalesWarehouseCombo.SelectedIndex = 0;
            if (SalesProductCombo.SelectedIndex < 0 && SalesProductCombo.Items.Count > 0) SalesProductCombo.SelectedIndex = 0;
            SalesMessageText.Text = "فهرست مشتریان، کالاها، انبارها و فاکتورهای فروش دریافت شد.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            SalesMessageText.Text = "دریافت اطلاعات فروش ناموفق بود: " + ex.Message;
        }
    }

    private async void LoadSalesPerformanceReport_Click(object sender, RoutedEventArgs e)
        => await LoadSalesPerformanceReportAsync();

    private async Task LoadSalesPerformanceReportAsync()
    {
        var from = SalesReportFromDate.SelectedDate;
        var to = SalesReportToDate.SelectedDate;
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
        {
            SalesPerformanceMessageText.Text = "تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.";
            return;
        }

        try
        {
            var query = new List<string>();
            if (from.HasValue) query.Add("fromDate=" + Uri.EscapeDataString(from.Value.ToString("yyyy-MM-dd")));
            if (to.HasValue) query.Add("toDate=" + Uri.EscapeDataString(to.Value.ToString("yyyy-MM-dd")));
            var url = "api/sales-invoices/report/performance" +
                      (query.Count == 0 ? "" : "?" + string.Join("&", query));
            var report = await ApiClient.GetFromJsonAsync<SalesPerformanceReportLookup>(url, JsonOptions)
                ?? throw new InvalidOperationException("گزارش عملکرد فروش دریافت نشد.");

            SalesReportTotalText.Text = ToPersianDigits(report.TotalSales.ToString("N0")) + " ریال";
            SalesReportInvoiceCountText.Text = ToPersianDigits(report.InvoiceCount);
            SalesReportAverageText.Text = ToPersianDigits(report.AverageInvoiceAmount.ToString("N0")) + " ریال";
            SalesReportQuantityText.Text = ToPersianDigits(report.TotalQuantitySold.ToString("N2"));
            SalesReportDiscountText.Text = ToPersianDigits(report.TotalDiscount.ToString("N0")) + " ریال";
            SalesReportCostText.Text = ToPersianDigits(report.CostOfGoodsSold.ToString("N0")) + " ریال";
            SalesReportGrossProfitText.Text = ToPersianDigits(report.GrossProfit.ToString("N0")) + " ریال";
            SalesReportUncostedText.Text = ToPersianDigits(report.UncostedSalesItemCount);
            SalesTopProductsGrid.ItemsSource = report.TopProducts;
            SalesTopCustomersGrid.ItemsSource = report.TopCustomers;
            SalesDailyReportGrid.ItemsSource = report.DailySales;
            SalesPerformanceMessageText.Text = report.Note;
        }
        catch (Exception ex)
        {
            SalesPerformanceMessageText.Text = "دریافت گزارش عملکرد فروش ناموفق بود: " + ex.Message;
        }
    }

    private async void RefreshSales_Click(object sender, RoutedEventArgs e) => await LoadSalesDataAsync();

    private async void CreateSalesInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (SalesCustomerCombo.SelectedValue is not Guid customerId ||
            SalesWarehouseCombo.SelectedValue is not Guid warehouseId ||
            string.IsNullOrWhiteSpace(SalesInvoiceNumberInput.Text))
        {
            SalesMessageText.Text = "مشتری، انبار و شماره فاکتور را مشخص کنید.";
            return;
        }
        try
        {
            var payload = new
            {
                customerId,
                warehouseId,
                invoiceNumber = SalesInvoiceNumberInput.Text.Trim(),
                invoiceDate = SalesInvoiceDateInput.SelectedDate ?? DateTime.Today,
                notes = SalesInvoiceNotesInput.Text
            };
            using var response = await ApiClient.PostAsJsonAsync("api/sales-invoices", payload);
            await EnsureSuccessAsync(response);
            SalesInvoiceNumberInput.Clear();
            SalesInvoiceNotesInput.Clear();
            SalesMessageText.Text = "فاکتور فروش پیش‌نویس ایجاد شد.";
            await LoadSalesDataAsync();
        }
        catch (Exception ex) { SalesMessageText.Text = "ایجاد فاکتور فروش ناموفق بود: " + ex.Message; }
    }

    private async void SalesInvoicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SalesInvoicesGrid.SelectedItem is not SalesInvoiceSummary invoice)
        {
            SalesItemsGrid.ItemsSource = null;
            AddSalesItemPanel.Visibility = Visibility.Collapsed;
            ConfirmSalesButton.IsEnabled = false;
            CancelSalesButton.IsEnabled = false;
            return;
        }
        SalesSelectedInvoiceInfo.Text = $"فاکتور {invoice.InvoiceNumber} · {invoice.StatusTitle} · مبلغ {ToPersianDigits(invoice.TotalAmount.ToString("N0"))}";
        AddSalesItemPanel.Visibility = invoice.Status == 1 ? Visibility.Visible : Visibility.Collapsed;
        ConfirmSalesButton.IsEnabled = false;
        CancelSalesButton.IsEnabled = invoice.Status == 1;
        try
        {
            await RefreshSelectedSalesInvoiceAsync(invoice);
            ConfirmSalesButton.IsEnabled = invoice.Status == 1 && SalesItemsGrid.Items.Count > 0;
            CancelSalesButton.IsEnabled = invoice.Status == 1;
        }
        catch (Exception ex) { SalesMessageText.Text = "دریافت اقلام فاکتور ناموفق بود: " + ex.Message; }
    }

    private async void AddSalesItem_Click(object sender, RoutedEventArgs e)
    {
        if (SalesInvoicesGrid.SelectedItem is not SalesInvoiceSummary invoice ||
            invoice.Status != 1 || SalesProductCombo.SelectedValue is not Guid productId)
        {
            SalesMessageText.Text = "ابتدا یک فاکتور پیش‌نویس و کالا را انتخاب کنید.";
            return;
        }
        if (!decimal.TryParse(SalesItemQuantityInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity) ||
            !decimal.TryParse(SalesItemUnitPriceInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var unitPrice) ||
            !decimal.TryParse(SalesItemDiscountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var discount))
        {
            SalesMessageText.Text = "تعداد، قیمت واحد و تخفیف باید عدد معتبر باشند.";
            return;
        }
        try
        {
            var payload = new { salesInvoiceId = invoice.Id, productId, quantity, unitPrice, discount };
            using var response = await ApiClient.PostAsJsonAsync("api/sales-invoices/" + invoice.Id + "/items", payload);
            await EnsureSuccessAsync(response);
            SalesMessageText.Text = "قلم به فاکتور فروش اضافه شد.";
            await RefreshSelectedSalesInvoiceAsync(invoice);
            ConfirmSalesButton.IsEnabled = SalesItemsGrid.Items.Count > 0;
            CancelSalesButton.IsEnabled = true;
        }
        catch (Exception ex) { SalesMessageText.Text = "افزودن قلم ناموفق بود: " + ex.Message; }
    }

    private async void ConfirmSales_Click(object sender, RoutedEventArgs e)
    {
        if (SalesInvoicesGrid.SelectedItem is not SalesInvoiceSummary invoice ||
            invoice.Status != 1 || SalesItemsGrid.Items.Count == 0)
        {
            SalesMessageText.Text = "برای تأیید، یک فاکتور پیش‌نویس دارای قلم انتخاب کنید.";
            return;
        }
        var answer = MessageBox.Show(
            "با تأیید فاکتور، موجودی انبار کاهش می‌یابد و طلب مشتری ثبت می‌شود. این عملیات قابل ویرایش نیست. ادامه می‌دهید؟",
            "تأیید فاکتور فروش", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        try
        {
            using var response = await ApiClient.PostAsync("api/sales-invoices/" + invoice.Id + "/confirm", null);
            await EnsureSuccessAsync(response);
            SalesMessageText.Text = "فاکتور تأیید شد؛ موجودی انبار و حساب دریافتنی بروزرسانی شدند.";
            await LoadSalesDataAsync();
        }
        catch (Exception ex) { SalesMessageText.Text = "تأیید فاکتور ناموفق بود: " + ex.Message; }
    }


    private async void CancelSales_Click(object sender, RoutedEventArgs e)
    {
        if (SalesInvoicesGrid.SelectedItem is not SalesInvoiceSummary invoice || invoice.Status != 1)
            return;

        var answer = MessageBox.Show(
            "فاکتور پیش‌نویس لغو شود؟ پس از لغو امکان ویرایش آن وجود ندارد.",
            "لغو فاکتور فروش", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            using var response = await ApiClient.PostAsync("api/sales-invoices/" + invoice.Id + "/cancel", null);
            await EnsureSuccessAsync(response);
            SalesMessageText.Text = "فاکتور پیش‌نویس لغو شد.";
            await LoadSalesDataAsync();
        }
        catch (Exception ex) { SalesMessageText.Text = "لغو فاکتور ناموفق بود: " + ex.Message; }
    }

    private async Task RefreshSelectedSalesInvoiceAsync(SalesInvoiceSummary invoice)
    {
        SalesItemsGrid.ItemsSource = await ApiClient.GetFromJsonAsync<List<SalesInvoiceItemSummary>>(
            "api/sales-invoices/" + invoice.Id + "/items", JsonOptions) ?? [];
    }

    private async void RefreshPurchases_Click(object sender, RoutedEventArgs e) => await LoadPurchaseDataAsync();

    private async void CreatePurchaseInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (SupplierCombo.SelectedValue is not Guid supplierId ||
            WarehouseCombo.SelectedValue is not Guid warehouseId ||
            string.IsNullOrWhiteSpace(InvoiceNumberInput.Text))
        {
            PurchaseMessageText.Text = "تأمین‌کننده، انبار و شماره فاکتور را مشخص کنید.";
            return;
        }

        try
        {
            var payload = new
            {
                supplierId,
                warehouseId,
                invoiceNumber = InvoiceNumberInput.Text.Trim(),
                invoiceDate = (InvoiceDateInput.SelectedDate ?? DateTime.Today).ToString("O"),
                notes = InvoiceNotesInput.Text
            };
            using var response = await ApiClient.PostAsJsonAsync("api/purchase-invoices", payload);
            await EnsureSuccessAsync(response);
            InvoiceNumberInput.Clear();
            InvoiceNotesInput.Clear();
            PurchaseMessageText.Text = "فاکتور پیش‌نویس با موفقیت ایجاد شد.";
            await LoadPurchaseDataAsync();
        }
        catch (Exception ex) { PurchaseMessageText.Text = "ایجاد فاکتور ناموفق بود: " + ex.Message; }
    }

    private async void PurchaseInvoicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PurchaseInvoicesGrid.SelectedItem is not PurchaseInvoiceSummary invoice)
        {
            PurchaseItemsGrid.ItemsSource = null;
            AddPurchaseItemPanel.Visibility = Visibility.Collapsed;
            ConfirmPurchaseButton.IsEnabled = false;
            return;
        }

        SelectedInvoiceInfo.Text = $"فاکتور {invoice.InvoiceNumber} · {invoice.StatusTitle} · مبلغ {ToPersianDigits(invoice.TotalAmount.ToString("N0"))}";
        AddPurchaseItemPanel.Visibility = invoice.Status == 1 ? Visibility.Visible : Visibility.Collapsed;
        ConfirmPurchaseButton.IsEnabled = false;
        try
        {
            await RefreshSelectedInvoiceAsync(invoice);
            ConfirmPurchaseButton.IsEnabled = invoice.Status == 1 &&
                PurchaseItemsGrid.Items.Count > 0;
        }
        catch (Exception ex)
        {
            PurchaseMessageText.Text = "دریافت اقلام فاکتور ناموفق بود: " + ex.Message;
        }
    }

    private async void AddPurchaseItem_Click(object sender, RoutedEventArgs e)
    {
        if (PurchaseInvoicesGrid.SelectedItem is not PurchaseInvoiceSummary invoice ||
            ProductCombo.SelectedValue is not Guid productId)
        {
            PurchaseMessageText.Text = "ابتدا یک فاکتور پیش‌نویس و کالا را انتخاب کنید.";
            return;
        }

        if (!decimal.TryParse(ItemQuantityInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var quantity) ||
            !decimal.TryParse(ItemUnitPriceInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var unitPrice) ||
            !decimal.TryParse(ItemDiscountInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var discount))
        {
            PurchaseMessageText.Text = "تعداد، قیمت واحد و تخفیف باید عدد معتبر باشند.";
            return;
        }

        try
        {
            var payload = new { purchaseInvoiceId = invoice.Id, productId, quantity, unitPrice, discount };
            using var response = await ApiClient.PostAsJsonAsync("api/purchase-invoices/" + invoice.Id + "/items", payload);
            await EnsureSuccessAsync(response);
            PurchaseMessageText.Text = "قلم با موفقیت به فاکتور اضافه شد.";
            await RefreshSelectedInvoiceAsync(invoice);
        }
        catch (Exception ex) { PurchaseMessageText.Text = "افزودن قلم ناموفق بود: " + ex.Message; }
    }

    private async void ConfirmPurchase_Click(object sender, RoutedEventArgs e)
    {
        if (PurchaseInvoicesGrid.SelectedItem is not PurchaseInvoiceSummary invoice ||
            invoice.Status != 1 || PurchaseItemsGrid.Items.Count == 0)
        {
            PurchaseMessageText.Text = "برای تأیید، ابتدا یک فاکتور پیش‌نویس دارای حداقل یک قلم را انتخاب کنید.";
            return;
        }

        var answer = MessageBox.Show(
            "با تأیید فاکتور، موجودی انبار افزایش می‌یابد و بدهی تأمین‌کننده ثبت می‌شود. ادامه می‌دهید؟",
            "تأیید فاکتور خرید", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            using var response = await ApiClient.PostAsync("api/purchase-invoices/" + invoice.Id + "/confirm", null);
            await EnsureSuccessAsync(response);
            PurchaseMessageText.Text = "فاکتور تأیید شد؛ موجودی انبار و حساب پرداختنی بروزرسانی شدند.";
            await LoadPurchaseDataAsync();
        }
        catch (Exception ex) { PurchaseMessageText.Text = "تأیید فاکتور ناموفق بود: " + ex.Message; }
    }

    private async Task RefreshSelectedInvoiceAsync(PurchaseInvoiceSummary invoice)
    {
        PurchaseItemsGrid.ItemsSource = await ApiClient.GetFromJsonAsync<List<PurchaseInvoiceItemSummary>>(
            "api/purchase-invoices/" + invoice.Id + "/items", JsonOptions) ?? [];
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {body}", null, response.StatusCode);
    }

    private sealed class LookupItem
    {
        public Guid Id { get; set; }
        public string? DisplayName { get; set; }
        public bool IsActive { get; set; }
    }

    private sealed class PurchaseInvoiceSummary
    {
        public Guid Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public string StatusTitle => Status switch
        {
            1 => "پیش‌نویس", 2 => "تأیید شده", 3 => "لغو شده", _ => "نامشخص"
        };
    }

    private sealed class PurchaseInvoiceItemSummary
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }


    private sealed class InventoryStockReportSummary
    {
        public int StockItemCount { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal EstimatedInventoryValue { get; set; }
        public decimal FifoInventoryValue { get; set; }
        public List<InventoryStockAlertSummary> Alerts { get; set; } = [];
    }

    private sealed class InventoryStockAlertSummary
    {
        public Guid StockId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid ProductId { get; set; }
        public string WarehouseName { get; set; } = "—";
        public string ProductName { get; set; } = "—";
        public string ProductCode { get; set; } = "—";
        public decimal Quantity { get; set; }
        public decimal MinimumQuantity { get; set; }
        public decimal SuggestedReplenishmentQuantity { get; set; }
        public decimal CurrentPurchasePrice { get; set; }
        public decimal EstimatedStockValue { get; set; }
        public decimal FifoStockValue { get; set; }
        public bool IsOutOfStock { get; set; }
        public string StatusTitle => IsOutOfStock ? "ناموجود" : "زیر حداقل";
    }

    private sealed class InventoryStockSummary
    {
        public Guid Id { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal MinimumQuantity { get; set; }
        public string WarehouseName { get; set; } = "—";
        public string ProductName { get; set; } = "—";
        public string ProductCode { get; set; } = "—";
        public string StockStatus => Quantity <= MinimumQuantity ? "کمبود موجودی" : "موجود";
    }

    private sealed class InventoryTransactionSummary
    {
        public Guid WarehouseId { get; set; }
        public Guid ProductId { get; set; }
        public int Type { get; set; }
        public decimal Quantity { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string WarehouseName { get; set; } = "—";
        public string ProductName { get; set; } = "—";
        public string TypeTitle => Type switch
        {
            1 => "خرید", 2 => "فروش", 3 => "مصرف تعمیر", 4 => "افزایش اصلاحی", 5 => "کاهش اصلاحی", 6 => "مرجوعی",
            7 => "ورود انتقال", 8 => "خروج انتقال", 9 => "مرجوعی به تأمین‌کننده", 10 => "مرجوعی مشتری", _ => "نامشخص"
        };
    }


    private sealed class PaymentMethodLookup
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; } = "—";
        public bool IsActive { get; set; }
    }

    private sealed class FinanceBalanceLookup
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid SupplierId { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public string? Description { get; set; }
    }

    private sealed class FinanceBalanceOption
    {
        public Guid Id { get; set; }
        public string DisplayText { get; set; } = "—";
    }

    private sealed class FinancePaymentLookup
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? SupplierId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int Direction { get; set; }
        public Guid PaymentMethodId { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Description { get; set; }
    }

    private sealed class CashFlowReportLookup
    {
        public decimal TotalInflows { get; set; }
        public decimal TotalOutflows { get; set; }
        public decimal NetCashFlow { get; set; }
        public List<CashFlowBreakdownLookup> Breakdown { get; set; } = [];
        public List<CashFlowTransactionLookup> Transactions { get; set; } = [];
    }

    private sealed class CashFlowBreakdownLookup
    {
        public string Category { get; set; } = "—";
        public string Direction { get; set; } = "—";
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    private sealed class CashFlowTransactionLookup
    {
        public DateTime TransactionDate { get; set; }
        public string Category { get; set; } = "—";
        public string Direction { get; set; } = "—";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    private sealed class FinancialDashboardLookup
    {
        public CashFlowReportLookup CashFlow { get; set; } = new();
        public ProfitLossReportLookup ProfitLoss { get; set; } = new();
        public DueReportLookup Due { get; set; } = new();
        public List<FinanceAccountLookup> FinanceAccounts { get; set; } = [];
    }

    private sealed class FinanceDashboardAccountRow
    {
        public string Name { get; set; } = "—";
        public string TypeTitle { get; set; } = "—";
        public decimal CurrentBalance { get; set; }
    }

    private sealed class FinanceAccountLookup
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "—";
        public int Type { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? Iban { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; }
    }
    private sealed class FinanceAccountOption { public Guid Id { get; set; } public string DisplayName { get; set; } = "—"; }
    private sealed class FinanceAccountRow
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public string? AccountNumber { get; set; }
        public string? Iban { get; set; }
        public bool IsActive { get; set; }
        public string Name { get; set; } = "—"; public string TypeTitle { get; set; } = "—";
        public string? BankName { get; set; } public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; } public string StatusTitle { get; set; } = "—";
    }
    private sealed class FinanceAccountLedgerLookup
    {
        public string AccountName { get; set; } = "—"; public decimal CurrentBalance { get; set; }
        public List<FinanceAccountLedgerItemLookup> Transactions { get; set; } = [];
    }
    private sealed class FinanceAccountLedgerItemLookup
    {
        public DateTime TransactionDate { get; set; } public int Type { get; set; }
        public decimal Amount { get; set; } public decimal Balance { get; set; } public string? Description { get; set; }
    }
    private sealed class FinanceAccountLedgerRow
    {
        public DateTime TransactionDate { get; set; } public string TypeTitle { get; set; } = "—";
        public decimal Amount { get; set; } public decimal Balance { get; set; } public string? Description { get; set; }
    }

    private sealed class ProfitLossReportLookup
    {
        public decimal SalesRevenue { get; set; }
        public decimal OtherIncome { get; set; }
        public decimal CostOfGoodsSold { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal OperatingExpenses { get; set; }
        public decimal OperatingResult { get; set; }
        public int UncostedSalesItemCount { get; set; }
        public string Note { get; set; } = "";
    }

    private sealed class DueReportLookup
    {
        public decimal TotalReceivable { get; set; }
        public decimal TotalPayable { get; set; }
        public decimal OverdueReceivable { get; set; }
        public decimal OverduePayable { get; set; }
        public List<DueItemLookup> Items { get; set; } = [];
    }

    private sealed class DueItemLookup
    {
        public string PartyType { get; set; } = "—";
        public Guid PartyId { get; set; }
        public string PartyName { get; set; } = "—";
        public decimal RemainingAmount { get; set; }
        public DateTime DueDate { get; set; }
        public int DaysOverdue { get; set; }
        public string? Description { get; set; }
    }

    private sealed class OperationalFinanceLookup
    {
        public string Title { get; set; } = "—";
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public DateTime IncomeDate { get; set; }
        public string? Description { get; set; }
    }

    private sealed class OperationalFinanceRow
    {
        public string TypeTitle { get; set; } = "—";
        public string Title { get; set; } = "—";
        public decimal Amount { get; set; }
        public DateTime EntryDate { get; set; }
        public string? Description { get; set; }
    }

    private sealed class FinanceBalanceRow
    {
        public string PartyType { get; set; } = "—";
        public string PartyName { get; set; } = "—";
        public decimal OriginalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }

    private sealed class FinancePaymentRow
    {
        public int Direction { get; set; }       
        public string DirectionTitle { get; set; } = "—";
        public string PartyName { get; set; } = "—";
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethodName { get; set; } = "—";
        public string? ReferenceNumber { get; set; }
        public string? Description { get; set; }
    }

    private sealed class SalesCustomerLookup
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName => $"{FirstName} {LastName}".Trim();
    }

    private sealed class SalesPerformanceReportLookup
    {
        public decimal TotalSales { get; set; }
        public int InvoiceCount { get; set; }
        public decimal AverageInvoiceAmount { get; set; }
        public decimal TotalQuantitySold { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal CostOfGoodsSold { get; set; }
        public decimal GrossProfit { get; set; }
        public int UncostedSalesItemCount { get; set; }
        public List<SalesProductPerformanceLookup> TopProducts { get; set; } = [];
        public List<SalesCustomerPerformanceLookup> TopCustomers { get; set; } = [];
        public List<SalesDailyPerformanceLookup> DailySales { get; set; } = [];
        public string? Note { get; set; }
    }

    private sealed class SalesProductPerformanceLookup
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductCode { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal SalesAmount { get; set; }
        public decimal CostOfGoodsSold { get; set; }
        public decimal GrossProfit { get; set; }
        public int InvoiceCount { get; set; }
    }

    private sealed class SalesCustomerPerformanceLookup
    {
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int InvoiceCount { get; set; }
        public decimal SalesAmount { get; set; }
    }

    private sealed class SalesDailyPerformanceLookup
    {
        public DateTime Date { get; set; }
        public decimal SalesAmount { get; set; }
        public int InvoiceCount { get; set; }
    }

    private sealed class SalesInvoiceSummary
    {
        public Guid Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public string StatusTitle => Status switch
        {
            1 => "پیش‌نویس", 2 => "تأیید شده", 3 => "لغو شده", _ => "نامشخص"
        };
    }

    private sealed class SalesInvoiceItemSummary
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    private sealed class CustomerSummary
    {
        public Guid Id { get; set; }
    }

    private sealed class StockSummary
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal MinimumQuantity { get; set; }
    }

    private sealed class ProductSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public bool IsActive { get; set; }
    }

    private sealed class RepairSummary
    {
        public int Status { get; set; }
    }
}
