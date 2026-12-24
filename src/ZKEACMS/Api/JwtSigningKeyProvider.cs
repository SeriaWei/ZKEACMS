/* http://www.zkea.net/
 * Copyright (c) ZKEASOFT. All rights reserved.
 * http://www.zkea.net/licenses */

using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace ZKEACMS.Api
{
    /// <summary>
    /// Resolves the JWT signing key once at startup: read App_Data/JwtSigning.key if it exists,
    /// otherwise generate a 256-bit random key and persist it there so it stays stable across restarts.
    /// </summary>
    public static class JwtSigningKeyProvider
    {
        private const string FolderName = "App_Data";
        private const string FileName = "JwtSigning.key";
        private const int KeySize = 32;

        private static readonly Lazy<byte[]> _key = new Lazy<byte[]>(LoadKey, LazyThreadSafetyMode.ExecutionAndPublication);

        public static byte[] Key => _key.Value;

        /// <summary>
        /// Sets the content root path used to locate the App_Data folder. Must be called before Key is first accessed.
        /// </summary>
        public static void Initialize(string contentRootPath)
        {
            _contentRootPath = contentRootPath;
        }

        private static string _contentRootPath;

        private static byte[] LoadKey()
        {
            string folder = Path.Combine(_contentRootPath, FolderName);
            string file = Path.Combine(folder, FileName);

            if (File.Exists(file))
            {
                string base64 = File.ReadAllText(file).Trim();
                if (TryDecode(base64, out byte[] existing))
                {
                    return existing;
                }
            }

            byte[] key = RandomNumberGenerator.GetBytes(KeySize);
            Directory.CreateDirectory(folder);
            File.WriteAllText(file, Convert.ToBase64String(key));
            return key;
        }

        private static bool TryDecode(string base64, out byte[] key)
        {
            try
            {
                key = Convert.FromBase64String(base64);
                return key.Length == KeySize;
            }
            catch (FormatException)
            {
                key = null;
                return false;
            }
        }
    }
}
