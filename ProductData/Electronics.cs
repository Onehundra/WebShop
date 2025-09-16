using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.ProductData
{
    public class Electronics : Product
    {
        public int WarrantyYears;

        public override string ProductInformation()
        {
            return $"Product name: {Name} by brand: {Brand} Price is {Price} warranty is {WarrantyYears}";
        }
    }
}
