using System.Collections.Generic;
using System.Linq;

namespace P2FixAnAppDotNetCode.Models.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();   // Array replaced by List
        Product GetProductById(int id);
        void UpdateProductQuantities(Cart cart);
    }
}
