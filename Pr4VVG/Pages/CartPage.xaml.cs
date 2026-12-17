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
            Loaded += (s, e) => LoadCart();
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
                var activePoints = points?.Where(p => p.IsActive).ToList() ?? new List<PickupPoint>();
                PickupPointCombo.ItemsSource = activePoints;
                if (activePoints.Count > 0 && PickupPointCombo.SelectedIndex < 0)
                    PickupPointCombo.SelectedIndex = 0;

                if (DeliveryMethodCombo.ItemsSource == null)
                {
                    List<string> methods;
                    try
                    {
                        methods = await ApiClient.Instance.GetAsync<List<string>>("api/delivery_method");
                    }
                    catch
                    {
                        methods = null;
                    }
                    if (methods == null || methods.Count == 0)
                        methods = new List<string> { "Самовывоз (ПВЗ)", "Доставка по адресу" };
                    DeliveryMethodCombo.ItemsSource = methods;
                    DeliveryMethodCombo.SelectedIndex = 0;
                    UpdateDeliveryFields();
                }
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

        private bool IsPickupMethod(string method)
        {
            if (string.IsNullOrWhiteSpace(method)) return false;
            var lower = method.ToLowerInvariant();
            return lower.Contains("самовывоз") || lower.Contains("pickup") || lower.Contains("пвз");
        }

        private void UpdateDeliveryFields()
        {
            var method = DeliveryMethodCombo?.SelectedItem as string;
            var isPickup = IsPickupMethod(method);
            if (PickupPointCombo != null) PickupPointCombo.IsEnabled = isPickup;
            if (DeliveryAddressBox != null) DeliveryAddressBox.IsEnabled = !isPickup;
        }

        private void DeliveryMethodCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDeliveryFields();
        }

        private async void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт для оформления заказа");
                return;
            }
            if (_cart == null || _cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }
            var method = DeliveryMethodCombo.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(method))
            {
                MessageBox.Show("Выберите способ получения");
                return;
            }

            int? pickupPointId = null;
            string deliveryAddress = null;
            if (IsPickupMethod(method))
            {
                if (!(PickupPointCombo.SelectedValue is int pid))
                {
                    MessageBox.Show("Выберите пункт выдачи (ПВЗ)");
                    return;
                }
                pickupPointId = pid;
            }
            else
            {
                deliveryAddress = DeliveryAddressBox.Text?.Trim();
                if (string.IsNullOrEmpty(deliveryAddress))
                {
                    MessageBox.Show("Введите адрес доставки");
                    return;
                }
                if (TotalPrice < 600 & method == "Доставка по адресу")
                {
                    MessageBox.Show("Доставка только от 600 руб.");
                    return;
                }
            }

            try
            {
                var order = await ApiClient.Instance.PostAsync<Order>("api/order", new OrderNew
                {
                    FromCart = true,
                    Products = new List<CartLine>(),
                    DeliveryMethod = method,
                    DeliveryAddress = deliveryAddress,
                    PickupPoint = pickupPointId
                });
                _cart = new List<CartLine>();
                CartList.ItemsSource = _cart;
                TotalPriceText.Text = "0 руб.";
                MessageBox.Show($"Заказ №{order.Id} успешно оформлен!");
                NavigationService?.Navigate(new OrderPage(order.Id, false));
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка оформления заказа: {ex.Message}");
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