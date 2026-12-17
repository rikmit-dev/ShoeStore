using ShoeStore.Models;

namespace ShoeStore.Services
{
    public static class Session
    {
        // null означает, что вошли как гость
        public static User? CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.Role?.Name == "Администратор";
        public static bool IsStaff => IsAdmin || CurrentUser?.Role?.Name == "Менеджер";
        public static List<CartItem> Cart { get; } = new List<CartItem>();
    }
}
