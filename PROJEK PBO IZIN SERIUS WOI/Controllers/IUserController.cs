using System.Collections.Generic;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public interface IUserController
    {
        User GetByUsername(string username);
        bool Register(string username, string password, out string message);
        bool Login(string username, string password, out string message);
    }
}
