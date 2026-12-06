using KaSHop.BLL.Commmon;
using KaSHop.DAL.DTO.Requet;
using KaSHop.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaSHop.BLL
{
    public interface IAuthService
    {
        Task<Result<bool>> RegisterAsync(RegisterRequest request);

        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);

        Task<Result<bool>> ConfirmEmailAsync(string userId, string token);
    }
}
