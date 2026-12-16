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
                var products = await ApiClient.Instance.GetAsync<List<Product>>("api/product?all=true");
                ProductsGrid.ItemsSource = products;

                var orders = await ApiClient.Instance.GetAsync<List<Order>>("api/order");
                OrdersGrid.ItemsSource = orders;

                var points = await ApiClient.Instance.GetAsync<List<PickupPoint>>("api/pickup_point");
                PvzGrid.ItemsSource = points;

                var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/category");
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
                    try
                    {
                        if (point.Id == 0)
                            await ApiClient.Instance.PostAsync("api/pickup_point", new PickupPointNew { Name = point.Name, Address = point.Address });
                        else
                            await ApiClient.Instance.PatchAsync($"api/pickup_point/{point.Id}", new PickupPointPatch { Name = point.Name, Address = point.Address, IsActive = point.IsActive });

                        LoadAllData();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения ПВЗ: {ex.Message}");
                    }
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
                    try
                    {
                        if (cat.Id == 0)
                            await ApiClient.Instance.PostAsync("api/category", new CategoryNew { Name = cat.Name });
                        else
                            await ApiClient.Instance.PatchAsync($"api/category/{cat.Id}", new CategoryPatch { Name = cat.Name });

                        LoadAllData();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения категории: {ex.Message}");
                    }
                }
            }
        }
    }
}
