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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private int _productId;
        private bool _isAdmin;

        public ProductPage(int productId, bool isAdmin)
        {
            InitializeComponent();
            _productId = productId;
            _isAdmin = isAdmin;
            LoadProduct();
        }

        private async void LoadProduct()
        {
            try
            {
                var product = await ApiClient.Instance.GetAsync<Product>($"api/Product/products/{_productId}");
                DataContext = product;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var user = await ApiClient.Instance.GetAsync<User>("api/Product/me");
            try
            {
                await ApiClient.Instance.PutAsync($"api/user/{user.Id}/cart/{_productId}", new DTOs.CartLineNew { Count = 1 });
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
            var product = DataContext as Product;
            try
            {
                var req = new DTOs.CreateProductRequest
                {
                    Name = product.Name,
                    Price = product.Price,
                    Description = product.Description,
                    CategoryId = product.Category.Id,
                    ImagePath = product.ImagePath,
                    StockQuantity = product.StockQuantity,
                    ItemsPerPackage = product.ItemsPerPackage,
                    isAvailable = product.IsAvailable
                };
                await ApiClient.Instance.PutAsync($"api/Product/editproduct?id={_productId}", req);
                MessageBox.Show("Товар обновлен");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
