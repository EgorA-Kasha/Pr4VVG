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
using Pr4.Common.DTOs;

namespace Pr4VVG.Pages
{
    /// <summary>
    /// Логика взаимодействия для FavoritesPage.xaml
    /// </summary>
    public partial class FavoritesPage : Page
    {
        private User _currentUser;
        public FavoritesPage()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private async void LoadFavorites()
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт для просмотра избранного");
                return;
            }
            try
            {
                var favorites = await ApiClient.Instance.GetAsync<List<Product>>($"api/user/{ApiClient.CurrentUser.Value.Id}/favorite");
                FavoritesList.ItemsSource = favorites;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
