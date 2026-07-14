using System.Collections.Generic;
using System.Linq;

namespace P2FixAnAppDotNetCode.Models.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts(); // Array replaced by List

        void UpdateProductStocks(int productId, int quantityToRemove);
    }
}
