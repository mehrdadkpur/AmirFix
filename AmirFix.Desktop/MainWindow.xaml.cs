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

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        InvoiceDateInput.SelectedDate = DateTime.Today;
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

        ShowPage(title, page == "dashboard", page == "purchases", page == "inventory");
        if (page == "inventory") _ = LoadInventoryDataAsync();
        if (page == "purchases")
            _ = LoadPurchaseDataAsync();
    }

    private void QuickAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string action)
        {
            if (action == "ثبت خرید جدید")
            {
                ShowPage("خرید و تأمین‌کنندگان", false, true);
                _ = LoadPurchaseDataAsync();
                return;
            }

            MessageBox.Show(
                $"«{action}» هنوز به عملیات واقعی متصل نشده است.",
                "امیر فیکس",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void ShowPage(string title, bool isDashboard, bool isPurchases = false, bool isInventory = false)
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
        PlaceholderPanel.Visibility = isDashboard || isPurchases || isInventory ? Visibility.Collapsed : Visibility.Visible;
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
    }

    private sealed class RepairSummary
    {
        public int Status { get; set; }
    }
}
