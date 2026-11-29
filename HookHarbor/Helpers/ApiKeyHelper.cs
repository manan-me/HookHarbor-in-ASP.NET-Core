using System.Security.Cryptography;
using System.Text;

namespace HookHarbor.Helpers
{
    public static class ApiKeyHelper
    {
        public static string Generate()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            return "hh_" + Convert.ToHexString(bytes);
        }

        public static string Hash(string key)
        {
            byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(key));
            return Convert.ToHexString(hashBytes);
        }
    }
}