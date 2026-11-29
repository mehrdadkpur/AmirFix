using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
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

        ShowPage(title, page == "dashboard");
    }

    private void QuickAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string action)
            MessageBox.Show(
                $"«{action}» هنوز به عملیات واقعی متصل نشده است.",
                "امیر فیکس",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
    }

    private void ShowPage(string title, bool isDashboard)
    {
        PageTitle.Text = title;
        PageSubtitle.Text = isDashboard
            ? "نمای کلی عملکرد مجموعه در یک نگاه"
            : $"مدیریت و پیگیری بخش {title}";

        DashboardPanel.Visibility = isDashboard ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPanel.Visibility = isDashboard ? Visibility.Collapsed : Visibility.Visible;
        PlaceholderTitle.Text = $"صفحه «{title}» در حال طراحی است";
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
