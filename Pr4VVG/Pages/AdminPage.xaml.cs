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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadAllData();
        }

        private async void LoadAllData()
        {
            try
            {
                var products = await ApiClient.Instance.GetAsync<List<Product>>("api/Product/productsA");
                ProductsGrid.ItemsSource = products;

                var orders = await ApiClient.Instance.GetAsync<List<Order>>("api/Order/all");
                OrdersGrid.ItemsSource = orders;

                var points = await ApiClient.Instance.GetAsync<List<PickupPoint>>("api/Order/points");
                PvzGrid.ItemsSource = points;

                var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/Product/categories");
                CategoriesGrid.ItemsSource = categories;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void OpenProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Product product)
            {
                NavigationService.Navigate(new ProductPage(product.Id, true));
            }
        }

        private void OpenOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Order order)
            {
                NavigationService.Navigate(new OrderPage(order.Id, true));
            }
        }

        private async void PvzGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction == DataGridEditAction.Commit)
            {
                await System.Threading.Tasks.Task.Delay(100);
                if (e.Row.Item is PickupPoint point)
                {
                    if (point.Id == 0)
                        await ApiClient.Instance.PostAsync("api/Order/addpoint", point);
                    else
                        await ApiClient.Instance.PutAsync($"api/Order/editpoint?id={point.Id}", point);

                    LoadAllData();
                }
            }
        }

        private async void CategoriesGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction == DataGridEditAction.Commit)
            {
                await System.Threading.Tasks.Task.Delay(100);
                if (e.Row.Item is Category cat)
                {
                    if (cat.Id == 0)
                        await ApiClient.Instance.PostAsync("api/Product/addcategory", cat);
                    else
                        await ApiClient.Instance.PutAsync($"api/Product/editcategory?id={cat.Id}", cat);

                    LoadAllData();
                }
            }
        }
    }
}
