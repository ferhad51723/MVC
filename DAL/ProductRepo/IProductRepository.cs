using System;
using System.Collections.Generic;
using WebAppMvc.Models;

namespace WebAppMvc.DAL.IRepository
{
    public interface IProductRepository : IDisposable
    {
        IEnumerable<Product> GetAllProducts();
        Product GetProductByID(int productId);
        void InsertProduct(Product product);
        void DeleteProduct(int productId);
        void UpdateProduct(Product prodduct);
    }
}