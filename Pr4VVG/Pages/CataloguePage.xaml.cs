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
using System.Globalization;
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
            UpdateAuthButtons();
            LoadData();
        }

        private void UpdateAuthButtons()
        {
            if (ApiClient.CurrentUser.HasValue)
            {
                AuthButton.Content = "Выйти";
                AdminButton.Visibility = ApiClient.CurrentUser.Value.Role == "Admin"
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            else
            {
                AuthButton.Content = "Войти";
                AdminButton.Visibility = Visibility.Collapsed;
            }
        }

        private async void LoadData()
        {
            try
            {
                _allProducts = await ApiClient.Instance.GetAsync<List<Product>>("api/product");
                var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/category") ?? new List<Category>();
                categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
                CategoryCombo.ItemsSource = categories;
                CategoryCombo.SelectedIndex = 0;
                ApplyFilters();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private static bool TryParsePrice(string text, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            var normalized = text.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void ApplyFilters()
        {
            if (_allProducts == null || ProductsControl == null) return;
            var filtered = _allProducts.AsEnumerable();

            var search = SearchBox?.Text?.Trim();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(p => p.Name != null && p.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            if (CategoryCombo?.SelectedItem is Category cat && cat.Id > 0)
                filtered = filtered.Where(p => p.Category != null && p.Category.Id == cat.Id);

            if (TryParsePrice(PriceFromBox?.Text, out decimal from))
                filtered = filtered.Where(p => p.Price >= from);

            if (TryParsePrice(PriceToBox?.Text, out decimal to))
                filtered = filtered.Where(p => p.Price <= to);

            if (SortCombo != null)
            {
                if (SortCombo.SelectedIndex == 1)
                    filtered = filtered.OrderBy(p => p.Price);
                else if (SortCombo.SelectedIndex == 2)
                    filtered = filtered.OrderByDescending(p => p.Price);
            }

            ProductsControl.ItemsSource = filtered.ToList();
        }

        private void ProductDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product product)
            {
                var isAdmin = ApiClient.CurrentUser.HasValue && ApiClient.CurrentUser.Value.Role == "Admin";
                NavigationService.Navigate(new ProductPage(product.Id, isAdmin));
            }
        }

        private void GoToCart_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new CartPage());
        private void GoToFavorites_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FavoritesPage());
        private void GoToOrders_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrdersHistoryPage());
        private void GoToAdmin_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AdminPage());
        private void GoToAuth_Click(object sender, RoutedEventArgs e)
        {
            if (ApiClient.CurrentUser.HasValue)
            {
                ApiClient.Instance.Logout();
                UpdateAuthButtons();
            }
            else
            {
                NavigationService.Navigate(new AuthPage());
            }
        }
    }
}
