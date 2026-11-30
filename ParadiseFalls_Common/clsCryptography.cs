using System.Text;
using System.Security.Cryptography;
namespace ParadiseFalls_Common
{
    public class clsCryptography
    {
        public static string HashPassword(string input)
        {
            // Create an instance of the SHA-256 algorithm
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }
    }
}
