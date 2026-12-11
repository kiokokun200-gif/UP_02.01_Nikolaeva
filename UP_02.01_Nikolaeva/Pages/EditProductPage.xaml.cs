using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
        private List<ProductCategory> productCategories;
        private List<Manufacturer> manufacturers;
        private List<Supplier> suppliers;
        private bool isNew = false;
        private BitmapImage _coverBitmap; 
        private string _oldCoverPath;
        public EditProductPage(Product product = null)
        {
            InitializeComponent();
            LoadDate();
            if (product != null)
            { 
                _product = product;
                _oldCoverPath = _product.CoverPath;
                Title = "Редактирование товара";



            }
            else
            {
                isNew = true;
                _product = new Product();
                Title = "Добавление товара";
                TxtBlckID.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;

            }
            DataContext = _product;
        }

        private void LoadDate()
        {
            productCategories = Core.context.ProductCategory.ToList();
            ComboCategory.ItemsSource = productCategories;
            manufacturers = Core.context.Manufacturer.ToList();
            ComboManufacturer.ItemsSource = manufacturers;
            suppliers = Core.context.Supplier.ToList();
            ComboSupplier.ItemsSource = suppliers;

        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            var res = new OpenFileDialog();
            res.Filter = "(*.jpg;*.png)|*.jpg;*.png";

            if (res.ShowDialog() == true)
            {
                var filePath = res.FileName;
                var bitmap = new BitmapImage();

                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();

                _coverBitmap = bitmap;
                _product.CoverPath = System.IO.Path.GetFileName(filePath);

                Image.Source = _coverBitmap;
            }
        }
        private void SaveImg()
        {
            if (_coverBitmap == null) return;

            string targetDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(targetDir);

            string destPath = System.IO.Path.Combine(targetDir, _product.CoverPath);

            if (!string.IsNullOrEmpty(_oldCoverPath) && !string.Equals(_oldCoverPath, "picture.png"))
            {
                string oldImgPath = System.IO.Path.Combine(targetDir, System.IO.Path.GetFileName(_oldCoverPath));
                if (File.Exists(oldImgPath) && !string.Equals(destPath, oldImgPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(oldImgPath);
                }
            }

            var encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(_coverBitmap));

            using (var stream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                encoder.Save(stream);
            }
        }




        private void TextBoxDiscount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]);
        }
        /// <summary>
        /// Метод выполняет проверку корректного заполнения полей товара и сохранение в базу данных
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Объект, содержащий данные о событии</param>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtBoxName.Text;
            string description = TextBoxDescription.Text;
            string unitof = TextBoxUnitMeasurement.Text;
            string price = TextBoxPrice.Text;
            string quantity = TextBoxQuantityInStock.Text;
            string discount = TextBoxDiscount.Text;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(unitof) || 
                string.IsNullOrEmpty(quantity) || string.IsNullOrEmpty(discount) || ComboManufacturer.SelectedItem == null || ComboSupplier.SelectedItem == null || ComboCategory.SelectedItem == null  )
            {
                MessageHelper.ShowError("Заполните все поля");
                return;

            }
            int quan = int.Parse(quantity);
            if(quan < 0)
            {
                MessageHelper.ShowError("Количество должно быть положительным");
                return;
            }
            int disc = int.Parse(discount);
            if (disc < 0 || disc > 100)
            {
                MessageHelper.ShowError("Скидка от 0 до 100");
                return;
            }
            decimal dprice;
            string err;
            if (!PriceParser.TryParse(price, out dprice, out err)) {
                MessageHelper.ShowError(err);
                return;
            }

            _product.Name = name;
            _product.Description = description;
            _product.Manufacturer = (Manufacturer)ComboManufacturer.SelectedItem;
            _product.Supplier = (Supplier)ComboSupplier.SelectedItem;
            _product.Price = dprice;
            _product.Discount = disc;
            _product.UnitOfMeasurement = unitof;
            _product.ProductCategory = (ProductCategory)ComboCategory.SelectedItem;
            _product.QuntityInStock = quan;
            _product.Article = null;
            SaveImg();
            if(isNew )
            {
                Core.context.Product.Add(_product);
            }
            try
            {
                Core.context.SaveChanges();

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message); return;
            }

            MessageHelper.ShowInfo("Изменения сохранены");
            NavigationService.GoBack();



        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (Core.context.ProductOrder.Any(p => p.ProductId == _product.ID))
            {
                MessageHelper.ShowError("Товар нельзя удалить, он содержится в заказах");
                return;
            }
            try
            {
                Core.context.Product.Remove(_product);
                Core.context.SaveChanges();
                MessageHelper.ShowInfo("Товар удален");
                NavigationService.GoBack();
                
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex.Message);
            }
        }
    }
}
