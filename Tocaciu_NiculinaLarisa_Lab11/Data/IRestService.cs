using Tocaciu_NiculinaLarisa_Lab11.Models;

namespace Tocaciu_NiculinaLarisa_Lab11.Data
{
    public interface IRestService
    {
        Task<List<ShopList>> RefreshDataAsync();
        Task SaveShopListAsync(ShopList item, bool isNewItem);
        Task DeleteShopListAsync(int id);

        Task<List<Product>> RefreshProductDataAsync();
        Task SaveProductAsync(Product item, bool isNewItem);
        Task DeleteProductAsync(int id);
    }
}