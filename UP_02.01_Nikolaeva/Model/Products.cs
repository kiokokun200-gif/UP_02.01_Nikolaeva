using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace UP_02._01_Nikolaeva
{
    public partial class Product
    {
        public string ImagePath
        {
            get
            {
                string fileName = string.IsNullOrEmpty(CoverPath) ? "picture.png" : CoverPath;
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
            }
        }

        public bool DiscountOver15 => Discount >= 15;
        public bool IsOutOfStock => QuntityInStock <= 0;
        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => Price - (Price * (Discount / 100m));
    }
}
