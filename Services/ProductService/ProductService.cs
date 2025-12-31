using WebAppMvc.DAL.IRepository;
using WebAppMvc.Models;
using WebAppMvc.Services.IServices;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;

    public ProductService(IProductRepository productRepo)
    {
        _productRepo = productRepo;
    }
    public IEnumerable<Product> GetLastFiveProducts()
    {
        return _productRepo.GetAllProducts()
                           .OrderByDescending(p => p.Id)
                           .Take(5)
                           .ToList();
    }
}