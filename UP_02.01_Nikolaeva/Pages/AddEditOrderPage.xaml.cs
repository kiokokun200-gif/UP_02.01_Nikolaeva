using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для AddEditOrderPage.xaml
    /// </summary>
    public partial class AddEditOrderPage : Page
    {
        private bool isNew = false;
        private Order _order;
        private List<OrderStatus> orderStatuses;
        private List<PickupPoint> pickupPoints ;
        public AddEditOrderPage(Order order = null)
        {
            InitializeComponent();
            if (order != null)
            {
                _order = order;
                Title = "Редактирование товара";
            }
            else
            {
                _order = new Order() { DateOrder = DateTime.Now, DateDelivery = DateTime.Now.AddDays(2) } ;
                isNew = true;
                Title = "Добавление товара";
                BtnDelete.Visibility = Visibility.Collapsed;

            }
            DataContext = _order;
            orderStatuses = Core.context.OrderStatus.ToList();
            ComboStatuses.ItemsSource = orderStatuses;
            pickupPoints = Core.context.PickupPoint.ToList();
            ComboAddress.ItemsSource = pickupPoints;

        }
        /// <summary>
        /// Метод выполняет проверку корректного заполнения полей заказа и сохранение в базу данных
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Объект, содержащий данные о событии</param>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string article = TxtBoxArticle.Text;
            if (string.IsNullOrEmpty(article) || ComboAddress.SelectedItem == null || ComboStatuses.SelectedItem == null || DatePickDelivery.SelectedDate == null || DatePickOrder.SelectedDate == null)
            {
                MessageHelper.ShowError("Заполните все поля");
                return;
            }

            DateTime orderDate = (DateTime)DatePickOrder.SelectedDate ;
            DateTime deliveryDate = (DateTime)DatePickDelivery.SelectedDate; 
            OrderStatus status = ComboStatuses.SelectedItem as OrderStatus;
            PickupPoint pickupPoint = ComboAddress.SelectedItem as PickupPoint;

            _order.PickupPoint = pickupPoint;
            _order.Article = article;
            _order.DateOrder = orderDate;
            _order.DateDelivery = deliveryDate;
            _order.OrderStatus = status;

            if(isNew)
            {
                int code = Core.context.Order.Select(c => c.CodeObtaining).Max();

                _order.ClientId = UserData.currentUser.ID;
                _order.CodeObtaining = code + 1;
                try
                {
                    Core.context.Order.Add(_order);
                }
                catch (Exception ex)
                {
                    MessageHelper.ShowError(ex.Message);
                }
            }
            try
            {
                Core.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }
            MessageHelper.ShowInfo("Сохранено");
            NavigationService.GoBack();



        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Core.context.ProductOrder.Any(s => s.OrderId == _order.ID)) {

                    foreach (var item in Core.context.ProductOrder) {
                        if (item.OrderId == _order.ID)
                        {
                            Core.context.ProductOrder.Remove(item);

                        }
                        
                    }
                }
                Core.context.Order.Remove(_order);
                Core.context.SaveChanges();

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
                return;
            }
            MessageHelper.ShowInfo("Заказ удален");
            NavigationService.GoBack();
        }
    }
}
