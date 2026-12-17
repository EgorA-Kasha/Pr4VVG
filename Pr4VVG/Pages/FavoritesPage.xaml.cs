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

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue) return;
            if (sender is Button btn && btn.DataContext is Product product)
            {
                try
                {
                    await ApiClient.Instance.PutAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{product.Id}", new CartLineNew { Count = 1 });
                    MessageBox.Show("Товар добавлен в корзину");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void RemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue) return;
            if (sender is Button btn && btn.DataContext is Product product)
            {
                try
                {
                    await ApiClient.Instance.DeleteAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/favorite/{product.Id}");
                    LoadFavorites();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new CataloguePage());
        }
    }
}
