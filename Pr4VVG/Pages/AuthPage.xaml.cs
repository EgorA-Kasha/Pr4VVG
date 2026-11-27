using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Pr4VVG;

namespace Pr4VVG.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var auth = await ApiClient.Instance.PostAsync<AuthResponse>("api/Auth/login", new UserLoginRegister { Login = LoginTextBox.Text, Password = PasswordBox.Password });
                ApiClient.Instance.SetToken(auth.Token);

                var user = await ApiClient.Instance.GetAsync<User>("api/Product/me");

                if (user.Role.Name == "Admin")
                    NavigationService.Navigate(new AdminPage());
                else
                    NavigationService.Navigate(new CataloguePage());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}");
            }
        }

        private void GoToReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
    }
}
