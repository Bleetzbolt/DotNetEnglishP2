using System.Collections.Generic;
using System.Linq;


namespace P2FixAnAppDotNetCode.Models
{
    /// <summary>
    /// The Cart class
    /// </summary>
    public class Cart : ICart
    {
        /// <summary>
        /// Read-only property for display only
        /// </summary>
        public IEnumerable<CartLine> Lines => GetCartLineList();


        /// <summary>
        /// Cartline List in progress
        /// </summary>
        private List<CartLine> _CartLines = new List<CartLine>();

        /// <summary>
        /// Return the actual cartline list
        /// </summary>
        /// <returns></returns>
        public List<CartLine> GetCartLineList()
        {
            return _CartLines;
        }

        /// <summary>
        /// Adds a product in the cart or increment its quantity in the cart if already added
        /// </summary>//
        public void AddItem(Product product, int quantity)
        {
            // TODO implement the method <-- Done

            if (FindProductInCartLines(product.Id) == null)
            {
               _CartLines.Add(new CartLine { Product = product, Quantity = quantity, OrderLineId = _CartLines.Count });
            }
            else
            {
                _CartLines.Find(l => l.Product.Id == product.Id).Quantity += quantity;
            }

        }

        /// <summary>
        /// Removes a product form the cart
        /// </summary>
        public void RemoveLine(Product product) =>
           _CartLines.RemoveAll(l => l.Product.Id == product.Id);

        /// <summary>
        /// Get total value of a cart
        /// </summary>
        public double GetTotalValue()
        {
            // TODO implement the method <-- Done
            return _CartLines.Sum(l => l.Quantity * l.Product.Price);

            
        }

        /// <summary>
        /// Get average value of a cart
        /// </summary>
        public double GetAverageValue()
        {
            // TODO implement the method  <-- Done
            if (GetCartLineList().Count > 0)
            {
                return GetTotalValue() / (double)_CartLines.Sum(p=>p.Quantity);
            }
            else
            {
                return 0.0;
            }
        }
        
        /// <summary>
        /// Get the quantity (+1 for the add in progress) of a product in the cart 
        /// return 1 if the product isn't appear in the cart line yet
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        public int GetLineQuantity(Product product)
        {
            int qt = 0;
            if (_CartLines.Find(l => l.Product.Id == product.Id) != null)
            {
                qt = _CartLines.Find(l => l.Product.Id == product.Id).Quantity;
            }
            return qt + 1;
        }

        /// <summary>
        /// Looks after a given product in the cart and returns if it finds it
        /// </summary>
        public Product FindProductInCartLines(int productId)
        {
            // TODO implement the method <-- Done


            if (_CartLines.Find(l => l.Product.Id == productId) == null)
            {
                return null;
            }
            else
            {
                return _CartLines.Find(l => l.Product.Id == productId).Product;
            }


        }

        /// <summary>
        /// Get a specifid cartline by its index
        /// </summary>
        public CartLine GetCartLineByIndex(int index)
        {
            return Lines.ToArray()[index];
        }

        /// <summary>
        /// Clears a the cart of all added products
        /// </summary>
        public void Clear()
        {
            List<CartLine> cartLines = _CartLines;
            cartLines.Clear();
        }
    }

    public class CartLine
    {
        public int OrderLineId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }
}
