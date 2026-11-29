using System.Windows;
using System.Windows.Controls;

namespace AmirFix.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
                $"«{action}» در نسخه نمایشی هنوز به عملیات واقعی متصل نیست.",
                "نسخه نمایشی امیر فیکس",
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
}
