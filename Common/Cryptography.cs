using System.Security.Cryptography;
using System.Text;

namespace CardProject.Common
{
    public class Cryptography
    {
        public string Encryption(string encryptString, string encryptionKey)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(encryptString);
            using Aes aes = Aes.Create();
            Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(encryptionKey, new byte[13]
            {
                      73, 118, 97, 110, 32, 77, 101, 100, 118, 101, 100, 101, 118
            });
            aes.Key = rfc2898DeriveBytes.GetBytes(32);
            aes.IV = rfc2898DeriveBytes.GetBytes(16);
            using MemoryStream memoryStream = new MemoryStream();
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(bytes, 0, bytes.Length);
                cryptoStream.Dispose();
            }

            encryptString = Convert.ToBase64String(memoryStream.ToArray());
            return encryptString;
        }



    }
}
