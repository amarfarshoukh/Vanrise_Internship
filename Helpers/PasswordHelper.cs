using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace vanrise_internship.Helpers
{
    public static class PasswordHelper
    {
        // Simple SHA256 hash (hex). Consider using salted/iterated hash (PBKDF2) in production.
        public static string HashPassword(string password)
        {
            if (password == null) return null;
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashed = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hashed) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}