using System;
using System.Security.Cryptography;

namespace Mozo.Comun.Helper.util
{
    public class Cripto
    {

        public static string Encripta(string sIn, string key)
        {
            return sIn;
            TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider hashMD5 = new MD5CryptoServiceProvider();
            // Compute the MD5 hash.
            DES.Key = hashMD5.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(key));
            // Set the cipher mode.
            DES.Mode = CipherMode.ECB;
            // Create the encryptor.
            ICryptoTransform DESEncrypt = DES.CreateEncryptor();
            // Get a byte array of the string.
            byte[] Buffer = System.Text.ASCIIEncoding.ASCII.GetBytes(sIn);
            // Transform and return the string.
            return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }

        public static string Decripta(string sOut, string key)
        {
            return sOut;
            TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider hashMD5 = new MD5CryptoServiceProvider();
            // Compute the MD5 hash.
            DES.Key = hashMD5.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(key));
            // Set the cipher mode.
            DES.Mode = CipherMode.ECB;
            // Create the decryptor.
            ICryptoTransform DESDecrypt = DES.CreateDecryptor();
            byte[] Buffer = Convert.FromBase64String(sOut);
            // Transform and return the string.
            return System.Text.ASCIIEncoding.ASCII.GetString(DESDecrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }

    }





}