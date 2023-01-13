using System;
using System.Text;
using System.IO;
using System.Security.Cryptography;

namespace SILMAX.Common
{
    public class Encript
    {
        private const string gs_CLAVE_ENCRYPT = "$SilmaxWebTelefonicaXY2009%";

        #region "Enumeraciones"
        public enum eSymmProv
        {
            DES = 1,
            RC2 = 2,
            Rijndael = 3,
            TripleDES = 4,
        }
        #endregion

        #region "Variables"
        SymmetricAlgorithm oCryptoService;
        #endregion

        #region "Constructores"
        // Constructor for using an instrinsic .Net SymmetricAlgorithm class
        public Encript()
        {
            oCryptoService = new TripleDESCryptoServiceProvider();
        }

        // Construct for using a customized SymmetricAlgorithm class
        public Encript(SymmetricAlgorithm ServiceProvider)
        {
            oCryptoService = ServiceProvider;
        }
        #endregion

        #region "Metodos"

        public static string EncriptarCadena(string pisCadena)
        {
            Encript oCrypto = new Encript();
            return oCrypto.Encrypting(pisCadena, gs_CLAVE_ENCRYPT);
        }

        public static string DesencriptarCadena(string pisCadena)
        {
            Encript oCrypto = new Encript();
            return oCrypto.Desencrypting(pisCadena, gs_CLAVE_ENCRYPT);
        }

        private string Encrypting(string source, string strKey)
        {
            byte[] bytIn = UTF8Encoding.UTF8.GetBytes(source);
            // create a MemoryStream so that the process can be without I/O files
            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            // set the private key
            oCryptoService.Key = GetLegalKey(strKey);
            oCryptoService.IV = GetLegalIV(strKey);
            // create an Encryptor from the Provider Service instance
            ICryptoTransform encrypto = oCryptoService.CreateEncryptor();
            // create a Crypto Stream that transforms a stream using the encryption
            CryptoStream cs = new CryptoStream(ms, encrypto, CryptoStreamMode.Write);
            // write out encrypted content into MemoryStream
            cs.Write(bytIn, 0, bytIn.Length);
            cs.FlushFinalBlock();
            ms.Close();
            // get the ouput and trim the '\0' bytes
            byte[] bytOut = ms.ToArray();
            // convert into Base64 so that result can be used in xml
            return System.Convert.ToBase64String(bytOut);
        }

        private string Desencrypting(string source, string strKey)
        {
            // convert from Base64 to binary
            byte[] bytIn = System.Convert.FromBase64String(source);
            // create a MemoryStream with the input
            MemoryStream ms = new MemoryStream(bytIn, 0, bytIn.Length);
            // set the private key
            oCryptoService.Key = GetLegalKey(strKey);
            oCryptoService.IV = GetLegalIV(strKey);
            // create a Decryptor from the Provider Service instance
            ICryptoTransform encrypto = oCryptoService.CreateDecryptor();
            // create a Crypto Stream that transforms a stream using the decryption
            CryptoStream cs = new CryptoStream(ms, encrypto, CryptoStreamMode.Read);
            // read out the result from the Crypto Stream
            StreamReader sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }

        private Byte[] GetLegalKey(string strKey)
        {
            oCryptoService.GenerateKey();
            string sTemp = strKey;
            byte[] bytTemp = oCryptoService.Key;
            int keyLength = bytTemp.Length;
            if (sTemp.Length > keyLength)
            {
                sTemp = sTemp.Substring(0, keyLength);
            }
            else
            {
                if (sTemp.Length < keyLength)
                {
                    sTemp = sTemp.PadRight(keyLength, Convert.ToChar(32));
                }
            }
            return ASCIIEncoding.ASCII.GetBytes(sTemp);
        }

        private Byte[] GetLegalIV(string strKey)
        {
            oCryptoService.GenerateIV();
            string sTemp = strKey;
            byte[] bytTemp = oCryptoService.IV;
            int IVLength = bytTemp.Length;
            if (sTemp.Length > IVLength)
            {
                sTemp = sTemp.Substring(0, IVLength);
            }
            else
            {
                if (sTemp.Length < IVLength)
                {
                    sTemp = sTemp.PadRight(IVLength, Convert.ToChar(32));
                }
            }
            return ASCIIEncoding.ASCII.GetBytes(sTemp);
        }

        #endregion

    }
}
