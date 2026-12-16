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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        private List<CartLine> _cart;
        public double TotalPrice => _cart?.Sum(c => (double)c.Product.Price * c.Count) ?? 0;

        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private async void LoadCart()
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт для просмотра корзины");
                return;
            }
            try
            {
                _cart = await ApiClient.Instance.GetAsync<List<CartLine>>($"api/user/{ApiClient.CurrentUser.Value.Id}/cart");
                CartList.ItemsSource = _cart;
                TotalPriceText.Text = $"{TotalPrice} руб.";

                var points = await ApiClient.Instance.GetAsync<List<PickupPoint>>("api/pickup_point");
                PickupPointCombo.ItemsSource = points;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void IncreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue) return;
            if (sender is Button btn && btn.DataContext is CartLine line)
            {
                try
                {
                    await ApiClient.Instance.PutAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{line.Product.Id}", new CartLineNew { Count = line.Count + 1 });
                    LoadCart();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void DecreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue) return;
            if (sender is Button btn && btn.DataContext is CartLine line)
            {
                if (line.Count <= 1) return;
                try
                {
                    await ApiClient.Instance.PutAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{line.Product.Id}", new CartLineNew { Count = line.Count - 1 });
                    LoadCart();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue) return;
            if (sender is Button btn && btn.DataContext is CartLine line)
            {
                try
                {
                    await ApiClient.Instance.DeleteAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{line.Product.Id}");
                    LoadCart();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void Checkout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Логика оформления заказа (POST api/Order)");
        }
    }
}