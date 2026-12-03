using Microsoft.Win32;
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
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Product _product;
        public EditProductPage(Product product)
        {
            InitializeComponent();
            _product = product;
            DataContext = _product;
        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            var res = new OpenFileDialog();
            res.Filter = "(*.png)|*.png|(*.jpg)|*.jpg";
            if (res.ShowDialog() == true)
            {
                _product.ImagePath = res.FileName;

                DataContext = null;
                DataContext = _product;
            }
        }

        

        private void TextBoxDiscount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtBoxName.Text;
            string description = TextBoxDescription.Text;
            string unitof = TextBoxUnitMeasurement.Text;

        }
    }
}
