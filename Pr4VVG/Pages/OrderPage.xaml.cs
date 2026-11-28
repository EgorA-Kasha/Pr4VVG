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
            LoadOrder();
        }

        private async void LoadOrder()
        {
            try
            {
                var order = await ApiClient.Instance.GetAsync<Order>($"api/Order/{_orderId}");
                DataContext = order;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
