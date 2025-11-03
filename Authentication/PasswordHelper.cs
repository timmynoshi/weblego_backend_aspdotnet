using BCryptNet = BCrypt.Net.BCrypt;

namespace weblego_backend_aspdotnet.Authentication
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            return BCryptNet.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCryptNet.Verify(password, hashedPassword);
        }
    }
}
