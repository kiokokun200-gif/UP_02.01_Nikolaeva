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

namespace UP_02._01_Nikolaeva.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        List<Order> orders;

        public OrderPage()
        {
            InitializeComponent();
            orders = Core.context.Order.ToList();
            ListBoxOrders.ItemsSource = orders;

        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage());

        }

        private void ListBoxOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Order order = ListBoxOrders.SelectedItem as Order;
            NavigationService.Navigate(new AddEditOrderPage(order));
        }
    }
}
