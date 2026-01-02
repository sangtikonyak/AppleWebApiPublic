using System.Security.Cryptography;
using System.Text;

namespace SymBiosBroadbandAPI2.Config
{
    public class PaytmHelper
    {

        public static string GenerateCheckSum(string merchantKey, string data)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(merchantKey)))
            {
                byte[] hashed = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hashed);
            }
        }

        public static bool VerifyChecksum(string merchantKey, string data, string checksum)
        {
            string generatedChecksum = GenerateCheckSum(merchantKey, data);
            return generatedChecksum.Equals(checksum);
        }
    }
}
