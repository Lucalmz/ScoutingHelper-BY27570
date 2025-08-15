using System.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ScoutingHelper.Views;
using ScoutingHelper.Services;

namespace ScoutingHelper.Views
{
    public partial class LoginPage : Page
    {
        private readonly AuthService _auth;
        public LoginPage()
        {
            InitializeComponent();
            _auth = new AuthService();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = await _auth.AuthenticateAsync(UsernameBox.Text, PasswordBox.Password);
            if (user != null)
            {
                // Navigate to match selection page
                NavigationService?.Navigate(new MatchSelectionPage(user));
            }
            else
            {
                MessageBox.Show("Login failed. Check credentials.");
            }
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            var ok = await _auth.RegisterAsync(UsernameBox.Text, PasswordBox.Password);
            if (ok) MessageBox.Show("Registered. You can login now.");
            else MessageBox.Show("Registration failed (maybe username exists).");
        }
        
    }
}