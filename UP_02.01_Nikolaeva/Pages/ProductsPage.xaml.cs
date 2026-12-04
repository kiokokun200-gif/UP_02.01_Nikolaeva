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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Product> _products;
        //private string search, filtr, sort;
        private List<string> filrtList, sortList;
        
        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
            LoadSort();
            LoadVisibility();
        }
        /// <summary>
        /// Метод выполняет загрузку отображения элементов в зависимости от роли
        /// </summary>
        private void LoadVisibility()
        {
            if (UserData.isAdmin)
            {
                BtnOrders.Visibility = Visibility.Visible;
                BtnAddProduct.Visibility = Visibility.Visible;
                StackSearch.Visibility = Visibility.Visible;
            }
            else if(UserData.isMen)
            {
                BtnOrders.Visibility = Visibility.Visible;
                BtnAddProduct.Visibility = Visibility.Collapsed;
                StackSearch.Visibility = Visibility.Visible;
            }
            else
            {
                BtnOrders.Visibility = Visibility.Collapsed;
                BtnAddProduct.Visibility = Visibility.Collapsed;
                StackSearch.Visibility = Visibility.Collapsed;
            }
            

           
        }
        private void LoadProducts()
        {
            _products = Core.context.Product.ToList();
            ListBoxProducts.ItemsSource = null;
            ListBoxProducts.ItemsSource = _products;
        }

        private void LoadSort()
        {
            sortList = new List<string>()
            {
                "По возрастанию количества на складе",
                "По убыванию количества на складе",
                "По возрастанию цены",
                "По убыванию цены",
                "По возрастанию действующей скидки",
                "По убыванию действующей скидки"
            };
            filrtList = new List<string>()
            {
                "Все диапазоны",
                "0 - 11.99%",
                "12 - 18.99%",
                "19% и более"

            };
            ComboFiltr.ItemsSource = filrtList;
            ComboFiltr.SelectedIndex = 0;
            ComboSort.ItemsSource = sortList;
            ComboSort.SelectedIndex = 0;


        }

        private void TxtBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchSort();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboSort.SelectedItem == null || ComboFiltr.SelectedItem == null) return; 
            SearchSort();

        }

        private void ListBoxProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(!UserData.isAdmin) return;
            var prod = ListBoxProducts.SelectedItem as Product;
            NavigationService.Navigate(new EditProductPage(prod));
            _products = Core.context.Product.ToList();
            ListBoxProducts.SelectedItem = _products;

        }

        private void BtnBackAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditProductPage());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _products = Core.context.Product.ToList();
            ListBoxProducts.ItemsSource = _products;
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(Visibility == Visibility.Visible)
            {
                LoadProducts();
            }
        }

        private void SearchSort()
        {
            List<Product> selectedProducts = _products?.ToList();
            string search = TxtBoxSearch.Text.ToLower();
            selectedProducts = selectedProducts.Where(p => p.Name.ToLower().Contains(search)
            || p.UnitOfMeasurement.ToLower().Contains(search)
            || p.Supplier.Name.ToLower().Contains(search)
            || p.Manufacturer.Name.ToLower().Contains(search)
            || p.ProductCategory.Name.ToLower().Contains(search)
            || p.Description.ToLower().Contains(search)
            ).ToList();
            string sort = ComboSort.SelectedItem.ToString();
            string filtr = ComboFiltr.SelectedItem.ToString();


            switch(sort)
            {
                case "По возрастанию количества на складе":
                    selectedProducts = selectedProducts.OrderBy(p => p.QuntityInStock).ToList();
                    break;
                case "По убыванию количества на складе":
                    selectedProducts = selectedProducts.OrderByDescending(p => p.QuntityInStock).ToList();
                    break;
                case "По возрастанию цены":
                    selectedProducts = selectedProducts.OrderBy(p => p.FinalPrice).ToList();
                    break;
                case "По убыванию цены":
                    selectedProducts = selectedProducts.OrderByDescending(p => p.FinalPrice).ToList();
                    break;
                case "По возрастанию действующей скидки":
                    selectedProducts = selectedProducts.OrderBy(p => p.Discount).ToList();
                    break;
                case "По убыванию действующей скидки":
                    selectedProducts = selectedProducts.OrderByDescending(p => p.Discount).ToList();
                    break;



            }
            switch (filtr)
            {
                case "Все диапазоны":
                    selectedProducts = selectedProducts;
                    break;
                case "0 - 11.99%":
                    selectedProducts = selectedProducts.Where(p=>p.Discount >= 0 && p.Discount < 12).ToList();
                    break;
                case "12 - 18.99%":
                    selectedProducts = selectedProducts.Where(p => p.Discount >= 12 && p.Discount < 19).ToList();
                    break;
                case "19% и более":
                    selectedProducts = selectedProducts.Where(p => p.Discount >= 19).ToList();
                    break;

            }
            ListBoxProducts.ItemsSource = selectedProducts;
        }
    }
}
