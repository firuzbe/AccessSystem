using AccessSystem.Models;

namespace AccessSystem.Services
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }
        public static string CurrentUserRole => CurrentUser?.Role?.Name ?? "Guest";
        public static bool IsAuthenticated => CurrentUser != null;
    }
}