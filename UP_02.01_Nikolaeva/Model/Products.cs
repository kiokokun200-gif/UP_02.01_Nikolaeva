using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace UP_02._01_Nikolaeva
{
    public partial class Product
    {
        //public string ImagePath
        //{
        //    get
        //    {
        //        string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
        //        string fileName = string.IsNullOrEmpty(CoverPath) || !File.Exists(Path.Combine(folder, CoverPath)) ? "picture.png" : CoverPath;
        //        return Path.Combine(folder, fileName);
        //    }
        //    set
        //    {
        //        try
        //        {
        //            string oldFileName = string.IsNullOrWhiteSpace(CoverPath) ? null : Path.GetFileName(CoverPath);
        //            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
        //            string fileName = Path.GetFileName(value);
        //            string destinationPath = Path.Combine(imagesFolder, fileName);
        //            File.Copy(value, destinationPath, true);
        //            CoverPath = fileName;
        //            if (!string.IsNullOrEmpty(oldFileName) && oldFileName != "picture.png")
        //            {
        //                string oldFullPath = Path.Combine(imagesFolder, oldFileName);
        //                if (File.Exists(oldFullPath))
        //                {
        //                    File.Delete(oldFullPath);
        //                }
        //            }
        //        }
        //        catch (Exception ex) {
        //            MessageHelper.ShowError(ex.Message);
        //        }
        //    }
        //}
        public BitmapImage ImagePath
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                string fileName = string.IsNullOrEmpty(CoverPath) || !File.Exists(Path.Combine(folder, CoverPath))
                    ? "picture.png"
                    : CoverPath;
                string fullPath = Path.Combine(folder, fileName);

                var bitmap = new BitmapImage();
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();
                return bitmap;
            }
        }


        public bool DiscountOver15 => Discount >= 15;
        public bool IsOutOfStock => QuntityInStock <= 0;
        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => Price - (Price * (Discount / 100m));
    }
}
