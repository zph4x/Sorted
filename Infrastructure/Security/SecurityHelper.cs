using System;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Security
{
    /// <summary>
    /// Provides encryption and decryption services using the Windows Data Protection API (DPAPI).
    /// </summary>
    public static class SecurityHelper
    {
        // Optional entropy to increase complexity. 
        // In a real scenario, this could be machine-specific or application-specific salt.
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("GCM_Shop_Editor_Secure_Entropy");

        /// <summary>
        /// Encrypts the plain text using DPAPI (CurrentUser scope).
        /// </summary>
        /// <param name="plainText">The text to encrypt.</param>
        /// <returns>Base64 encoded string of the encrypted data.</returns>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            try
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encryptedBytes);
            }
            catch (Exception)
            {
                // In case of encryption failure, return empty or handle accordingly.
                // For now, let's propagate or return empty to indicate failure.
                return string.Empty;
            }
        }

        /// <summary>
        /// Decrypts the encrypted text using DPAPI (CurrentUser scope).
        /// </summary>
        /// <param name="encryptedText">Base64 encoded string of the encrypted data.</param>
        /// <returns>The decrypted plain text.</returns>
        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText))
                return string.Empty;

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception)
            {
                // If decryption fails (e.g. invalid data, different user/machine), return empty or null.
                return string.Empty;
            }
        }
    }
}
