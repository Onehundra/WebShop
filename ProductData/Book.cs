using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.ProductData
{
    public class Book : Product
    {
        public string Author;



        public override string ProductInformation()
        {
            return $"The book {Name} was written by {Author} Price is {Price}";
        }
    }
    
}
