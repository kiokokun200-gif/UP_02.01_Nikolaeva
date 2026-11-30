using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02._01_Nikolaeva
{
    public partial class Product
    {
        public string ImagePath => string.IsNullOrEmpty(CoverPath) ? "bin\\Debug\\images\\picture.png" : $"bin\\Debug\\images\\{CoverPath}";

        public bool DiscountOver15 => Discount > 15;
        public bool IsOutOfStock => QuntityInStock <= 0;
        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => Price - (Price * (Discount / 100));
    }
}
