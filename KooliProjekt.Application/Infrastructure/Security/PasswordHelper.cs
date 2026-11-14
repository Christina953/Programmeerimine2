using System;
using System.Security.Cryptography;
using System.Text;

namespace KooliProjekt.Application.Infrastructure.Security
{
    public static class PasswordHelper
    {
        // Näidisräsi (SHA-256).
        public static string HashPassword(string password, string salt) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password + salt)));
    }
}