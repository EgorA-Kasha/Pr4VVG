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

namespace Pr4VVG.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService?.Navigate(new CataloguePage());
            }
        }
        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;
            var pass = PasswordBox.Password;
            var confirmPass = ConfirmPasswordBox.Password;

            if (pass != confirmPass)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            try
            {
                await ApiClient.Instance.PostAsync("api/user/register", new UserLoginRegister { Login = login, Password = pass });
                MessageBox.Show("Регистрация успешна");
                NavigationService.Navigate(new AuthPage());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void GoToAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AuthPage());
        }
    }
}
