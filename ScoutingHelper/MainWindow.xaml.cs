using System.Windows;
using ScoutingHelper.Views;

namespace ScoutingHelper
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Start at Login Page
            MainFrame.Navigate(new LoginPage());
        }
    }
}