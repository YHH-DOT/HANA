using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace GMINMES.Util.Encrypts
{
    public class Base64
    {
        //암호화키
        private const string mKey = "DWCTSERP2014";

        #region 암호화
        public static string Encrypt(string value)
        {
            string output = "";

            try
            {
                DESCryptoServiceProvider desKey = new DESCryptoServiceProvider()
                {
                    Key = Encoding.Default.GetBytes(mKey),
                    IV = Encoding.Default.GetBytes(mKey)
                };

                MemoryStream ms = new MemoryStream();
                CryptoStream encStream = new CryptoStream(ms, desKey.CreateEncryptor(), CryptoStreamMode.Write);
                StreamWriter sw = new StreamWriter(encStream);
                sw.Write(value);
                sw.Close();
                encStream.Close();

                output = Convert.ToBase64String(ms.ToArray());
                ms.Close();
                return output;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }
        #endregion

        #region 복호화
        public static string Decrypt(string value)
        {
            string output = "";

            try
            {
                DESCryptoServiceProvider desKey = new DESCryptoServiceProvider()
                {
                    Key = Encoding.Default.GetBytes(mKey),
                    IV = Encoding.Default.GetBytes(mKey)
                };

                byte[] buffer = Convert.FromBase64String(value);
                MemoryStream ms = new MemoryStream(buffer);
                ICryptoTransform ct = desKey.CreateDecryptor();
                CryptoStream encStream = new CryptoStream(ms, ct, CryptoStreamMode.Read);
                StreamReader sr = new StreamReader(encStream);

                output = sr.ReadToEnd();
                sr.Close();
                encStream.Close();
                ms.Close();
                return output;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }
        #endregion
    }
}
