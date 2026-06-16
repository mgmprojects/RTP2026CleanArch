using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private static List<ProductDTO> _products = new List<ProductDTO>();
        public void AddProduct(ProductDTO product)
        {
         _products.Add(product);
        }

        public List<ProductDTO> GetAllProducts()
        {
            return _products;
        }
    }
}
