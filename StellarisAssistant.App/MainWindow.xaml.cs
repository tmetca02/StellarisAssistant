using System.Windows;

namespace StellarisAssistant.App;

public partial class MainWindow : Window
{
    public MainWindow(IServiceProvider services)
    {
        // BlazorWebView reads its service provider from this resource.
        Resources.Add("services", services);
        InitializeComponent();
    }
}
