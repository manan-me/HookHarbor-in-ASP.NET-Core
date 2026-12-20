using System.Security.Cryptography;
using System.Text;

namespace HookHarbor.Services
{
    public static class SignatureHelper
    {
        public static string Sign(string secret, string body)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
            return "sha256=" + Convert.ToHexString(hash).ToLower();
        }
    }
}
