using KaSHop.DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaSHop.BLL
{
    public interface ITokenService
    {
        Task<string> GenerateJwt(ApplicationUser user);
    }
}
