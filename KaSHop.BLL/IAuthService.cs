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
        Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterRequest request);
        Task<(bool Success, List<string> Errors, LoginResponse response)> LoginAsync(LoginRequest request);
        Task<(bool Success, string? Error)> ConfirmEmailAsync(string userId, string token);
    }
}
