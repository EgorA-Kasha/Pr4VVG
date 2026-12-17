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
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private int _orderId;
        private bool _isAdmin;

        public OrderPage(int orderId, bool isAdmin)
        {
            InitializeComponent();
            _orderId = orderId;
            _isAdmin = isAdmin;
            if (_isAdmin)
                AdminStatusPanel.Visibility = Visibility.Visible;
            LoadOrder();
        }

        private async void LoadOrder()
        {
            try
            {
                var order = await ApiClient.Instance.GetAsync<Order>($"api/order/{_orderId}");
                DataContext = order;
                if (_isAdmin)
                {
                    var statuses = await ApiClient.Instance.GetAsync<List<string>>("api/order_status");
                    StatusCombo.ItemsSource = statuses;
                    StatusCombo.SelectedItem = order.Status;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void SaveStatus_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            var newStatus = StatusCombo.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                MessageBox.Show("Выберите статус");
                return;
            }
            try
            {
                var updated = await ApiClient.Instance.PatchAsync<Order>($"api/order/{_orderId}", new OrderPatch
                {
                    Status = newStatus
                });
                DataContext = updated;
                MessageBox.Show("Статус заказа обновлён");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статуса: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(_isAdmin ? (Page)new AdminPage() : new OrdersHistoryPage());
        }
    }
}
