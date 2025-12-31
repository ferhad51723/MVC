using WebAppMvc.Models;

namespace WebAppMvc.Services.IServices
{
    public interface IProductService
    {
        IEnumerable<Product> GetLastFiveProducts(); 
    }
}