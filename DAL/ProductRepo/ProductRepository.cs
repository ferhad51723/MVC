using System.Collections.Generic;
using System.Linq;
using WebAppMvc.DAL.IRepository;
using WebAppMvc.DAL.Context;
using WebAppMvc.Models;

namespace WebAppMvc.DAL.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProniaContext _context;
        public ProductRepository(ProniaContext context)
        {
            _context = context;
        }
        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }
        public Product GetProductByID(int productId)
        {
            return _context.Products.Find(productId);
        }

        public void InsertProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges(); 
        }

        public void UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }
        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
