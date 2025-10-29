using System.Security.Cryptography;
using Webapipractice2.interfaces;


namespace Webapipractice2.services
{
    public class IdentityKeyGen
    {
        private const string AllowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string GenerateIdentityKey(int length = 8)
        {
            char[] result = new char[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] buffer = new byte[length];
                rng.GetBytes(buffer);

                for (int i = 0; i < length; i++)
                {
                    result[i] = AllowedChars[buffer[i] % AllowedChars.Length];
                }
            }
            return new string(result);
        }
    }
}
