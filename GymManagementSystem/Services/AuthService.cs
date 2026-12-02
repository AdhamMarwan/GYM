using System;

namespace GymManagementSystem.Services
{
    /// <summary>Very small in-memory authentication (default account: admin / 1234).</summary>
    public static class AuthService
    {
        private const string AdminUser = "admin";
        private const string AdminPassword = "1234";

        public static string CurrentUser { get; private set; } = "Admin";

        public static bool Login(string username, string password)
        {
            bool ok = string.Equals((username ?? "").Trim(), AdminUser, StringComparison.OrdinalIgnoreCase)
                      && password == AdminPassword;
            if (ok) CurrentUser = "Admin";
            return ok;
        }
    }
}
