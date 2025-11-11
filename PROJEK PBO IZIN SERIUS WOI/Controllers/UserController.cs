using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using SuwarSuwirProduksi.Models;
using Microsoft.EntityFrameworkCore;

namespace SuwarSuwirProduksi.Controllers
{
    public class UserController : IUserController
    {
        private readonly string _conn;

        public UserController(string connectionString)
        {
            _conn = connectionString;
        }

        public User GetByUsername(string username)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Users.FirstOrDefault(u => u.Username == username);
        }

        public bool Register(string username, string password, out string message)
        {
            using var ctx = DbContextFactory.Create(_conn);

            if (ctx.Users.Any(u => u.Username == username))
            {
                message = "Username sudah terdaftar.";
                return false;
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                Role = "Admin"
            };

            ctx.Users.Add(user);
            ctx.SaveChanges();

            message = "Registrasi berhasil.";
            return true;
        }

        public bool Login(string username, string password, out string message)
        {
            using var ctx = DbContextFactory.Create(_conn);

            var user = ctx.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                message = "User tidak ditemukan.";
                return false;
            }

            var hash = HashPassword(password);
            if (user.PasswordHash != hash)
            {
                message = "Password salah.";
                return false;
            }

            message = "Login berhasil.";
            return true;
        }

        // Hash password dengan SHA256 (cukup aman untuk tugas kuliah)
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
