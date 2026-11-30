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
        private string search, filtr, sort;
        private List<string> filrtList, sortList;
        
        public ProductsPage()
        {
            InitializeComponent();
            _products = Core.context.Product.ToList();
            ListBoxProducts.ItemsSource = _products;
            TxtBlockFIO.DataContext = UserData.currentUser;
        }

        private void LoadSort()
        {

        }

        private void TxtBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void SearchSort()
        {

        }
    }
}
