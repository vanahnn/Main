using ForHer.Web.Models.ViewModels;

namespace ForHer.Web.Services;

public interface ICartService
{
    CartVM GetCart();
    Task AddItemAsync(int productId, string size, string colorName, int quantity = 1);
    void UpdateQuantity(int productId, string size, string colorName, int quantity);
    void RemoveItem(int productId, string size, string colorName);
    void ClearCart();
    int GetCartCount();
}
