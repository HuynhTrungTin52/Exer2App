using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ProductsBLL
    {
        private readonly DAL.ProductDAL _productDAL;
        public ProductsBLL()
        {
            _productDAL = new DAL.ProductDAL();
        }
        public List<DAL.Product> GetAllProducts()
        {
            return _productDAL.GetAllProducts();
        }

        public Product GetProductById(int id)
        {
            return _productDAL.GetProductById(id);
        }

        public void AddProduct(Product product)
        {
            _productDAL.AddProduct(product);
        }
    }
}
