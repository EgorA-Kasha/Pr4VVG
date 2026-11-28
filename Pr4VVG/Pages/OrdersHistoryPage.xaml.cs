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
    /// Логика взаимодействия для OrdersHistoryPage.xaml
    /// </summary>
    public partial class OrdersHistoryPage : Page
    {
        private List<Order> _allOrders;

        public OrdersHistoryPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private async void LoadOrders()
        {
            try
            {
                _allOrders = await ApiClient.Instance.GetAsync<List<Order>>("api/order/myorders");
                ApplySorting();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySorting();
        }

        private void ApplySorting()
        {
            if (_allOrders == null || SortCombo == null) return;

            if (SortCombo.SelectedIndex == 0)
            {
                OrdersList.ItemsSource = _allOrders.OrderByDescending(o => o.CreatedAt).ToList();
            }
            else if (SortCombo.SelectedIndex == 1)
            {
                OrdersList.ItemsSource = _allOrders.OrderBy(o => o.CreatedAt).ToList();
            }
        }

        private void OrderDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Order order)
            {
                NavigationService.Navigate(new OrderPage(order.Id, false));
            }
        }
    }
}
