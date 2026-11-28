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
    /// Логика взаимодействия для CataloguePage.xaml
    /// </summary>
    public partial class CataloguePage : Page
    {
        private List<Product> _allProducts;

        public CataloguePage()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _allProducts = await ApiClient.Instance.GetAsync<List<Product>>("api/product");
                ProductsControl.ItemsSource = _allProducts;
                var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/category");
                CategoryCombo.ItemsSource = categories;
                CategoryCombo.DisplayMemberPath = "Name";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allProducts == null) return;
            var search = SearchBox.Text.ToLower();
            ProductsControl.ItemsSource = _allProducts.Where(p => p.Name.ToLower().Contains(search)).ToList();
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            if (_allProducts == null) return;
            var filtered = _allProducts.AsEnumerable();

            if (CategoryCombo.SelectedItem is Category cat)
                filtered = filtered.Where(p => p.Category.Id == cat.Id);

            if (decimal.TryParse(PriceFromBox.Text, out decimal from))
                filtered = filtered.Where(p => p.Price >= from);

            if (decimal.TryParse(PriceToBox.Text, out decimal to))
                filtered = filtered.Where(p => p.Price <= to);

            ProductsControl.ItemsSource = filtered.ToList();
        }

        private void ProductDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product product)
            {
                NavigationService.Navigate(new ProductPage(product.Id, false));
            }
        }

        private void GoToCart_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new CartPage());
        private void GoToFavorites_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FavoritesPage());
        private void GoToAuth_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AuthPage());
    }
}
