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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private int _productId;
        private bool _isAdmin;
        private Product? product1;

        public ProductPage(int productId, bool isAdmin)
        {
            InitializeComponent();
            _productId = productId;
            _isAdmin = isAdmin;
            if (_isAdmin)
                AdminEditPanel.Visibility = Visibility.Visible;
            LoadProduct();
        }

        private async void LoadProduct()
        {
            try
            {
                var product = await ApiClient.Instance.GetAsync<Product?>($"api/product/{_productId}");
                DataContext = product;
                product1 = product;
                if (_isAdmin)
                {
                    var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/category");
                    CategoryEditCombo.ItemsSource = categories;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину");
                return;
            }
            try
            {
                await ApiClient.Instance.PutAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{_productId}", new CartLineNew { Count = 1 });
                MessageBox.Show("Товар добавлен в корзину");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Логика добавления в избранное");
        }
        private async void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is Product product))
            {
                MessageBox.Show("Данные товара не загружены");
                return;
            }
            try
            {
                var req = new ProductPatch
                {
                    Name = product.Name,
                    Price = product.Price,
                    Description = product.Description,
                    Category = product.Category.Id,
                    ImagePath = product.ImagePath,
                    StockQuantity = product.StockQuantity,
                    ItemsPerPackage = product.ItemsPerPackage,
                    IsAvailable = product.IsAvailable
                };
                await ApiClient.Instance.PatchAsync($"api/product/{_productId}", req);
                MessageBox.Show("Товар обновлен");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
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
    }
}
