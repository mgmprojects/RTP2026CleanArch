using Ecommerce.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Interfaces
{
    public interface IProductService
    {
        void AddProduct(ProductDTO product);
        List<ProductDTO> GetAllProducts();
    }
}
