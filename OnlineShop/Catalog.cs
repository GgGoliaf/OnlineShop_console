using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop
{
    public class Catalog : IEnumerable<Product>
    {
        List<Product> listProducts = new List<Product>();

        bool sortNameAsc = true;
        bool sortPriceAsc = true;

        public Product this[int index]
        {
            //get 
            //{
            //    index--;
            //    if (index >= 0 && index < listProducts.Count)
            //        return listProducts[index]; 
            //    return null;
            //}

            get
            {
                index--;
                if (index >= 0 && index < listProducts.Count)
                    return listProducts[index]; 
                throw new IndexOutOfRangeException();    
            }

            //set { ... }
        }

        public void Add(Product product)
        { 
            listProducts.Add(product);
        }

        public Product[] getAll()
        {
            return listProducts.ToArray();
        }

        public void SortName()
        {
            listProducts.Sort();
            if (!sortNameAsc)
                listProducts.Reverse();

            sortNameAsc = !sortNameAsc;
            sortPriceAsc = true;
        }

        public void SortPrice()
        {
            listProducts.Sort((a, b) => a.Price.CompareTo(b.Price));
            if (!sortPriceAsc)
                listProducts.Reverse();

            sortPriceAsc = !sortPriceAsc;
            sortNameAsc = true;
        }

        public IEnumerator<Product> GetEnumerator()
        {
            return listProducts.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
