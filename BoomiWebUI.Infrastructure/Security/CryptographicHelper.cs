/*-----------------------------------------------------------------
File Name       :  CryptographicHelper.cs
Created By      :  Navin Kumar
Created on      :  2017-June-01
Revision History:  
------------------------------------------------------------------*/
using System.Linq;
using System.Text;
using System;
using System.Security.Cryptography;

namespace BoomiWebUI.Infrastructure.Security
{
    public static class CryptographicHelper
    {
        #region Variable
        private static System.Random random = new Random();
        #endregion


        #region Method
        /// <summary>
        /// Randoms the string.
        /// </summary>
        /// <param name="length">The length.</param>
        /// <returns></returns>
        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        /// <summary>
        /// Encrypts the specified to encrypt.
        /// </summary>
        /// <param name="toEncrypt">To encrypt.</param>
        /// <param name="key">The key.</param>
              /// <returns></returns>
     public static string Encrypt(string toEncrypt, string key)
        {




            if (key.Trim() == "")
            {
                return toEncrypt;

            }

            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            //System.Configuration.AppSettingsReader settingsReader =  new AppSettingsReader();

            //if (useHashing)
            //{
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                hashmd5.Clear();
            //}
            //else
            //    keyArray = UTF8Encoding.UTF8.GetBytes(key);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider(); //use tripleDES algorithm
            tdes.Key = keyArray;                                    //set the secret key for the tripleDES algorithm
            tdes.Mode = CipherMode.ECB;                             //mode of operation.
            tdes.Padding = PaddingMode.PKCS7;                       //padding mode(if any extra byte added)
         
            ICryptoTransform cTransform = tdes.CreateEncryptor();  //transform the specified region of bytes array to resultArray
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();                                                       //Release resources held by TripleDes Encryptor
            return Convert.ToBase64String(resultArray, 0, resultArray.Length); //Return the encrypted data into unreadable string format
        }

        /// <summary>
        /// Decrypts the specified cipher string.
        /// </summary>
        /// <param name="cipherString">The cipher string.</param>
        /// <param name="key">The key.</param>
        /// <param name="useHashing">if set to <c>true</c> [use hashing].</param>
        /// <returns></returns>
        public static string Decrypt(string cipherString, string key)
        {
            if (key.Trim() == "")
            {
                return cipherString;

            }

            byte[] keyArray;    //get the byte code of the string

            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            //System.Configuration.AppSettingsReader settingsReader =  new AppSettingsReader();
            

            //if (useHashing)
            //{                
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();  //if hashing was used get the hash code with regards to your key
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));    //release any resource held by the MD5CryptoServiceProvider
                hashmd5.Clear();
            //}
            //else
            //{
              
            //    keyArray = UTF8Encoding.UTF8.GetBytes(key);      //if hashing was not implemented get the byte code of the key
            //}

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();  //the tripleDES algorithm
            tdes.Key = keyArray;                //set the secret key for the tripleDES algorithm
            tdes.Mode = CipherMode.ECB;         //mode of operation. ECB(Electronic code Book)
            tdes.Padding = PaddingMode.PKCS7;  //padding mode(if any extra byte added)
            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(
                                 toEncryptArray, 0, toEncryptArray.Length);
          
            tdes.Clear();     //Release resources held by TripleDes Encryptor                
           
            return UTF8Encoding.UTF8.GetString(resultArray);  //return the Clear decrypted TEXT
        }

        #endregion



    }
}
