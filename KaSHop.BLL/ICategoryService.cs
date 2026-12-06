using KaSHop.BLL.Commmon;
using KaSHop.DAL.DTO.Requet;
using KaSHop.DAL.DTO.Responses;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.BLL
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<Result<CategoryResponse?>> GetByIdAsync(
            int id, CancellationToken cancellationToken = default);

        Task<Result<bool>> CreateAsync(
            CategoryRequest request, CancellationToken cancellationToken = default);

        Task<Result<bool>> UpdateAsync(
            int Id, CategoryRequest request, CancellationToken cancellationToken = default);

        Task<Result<bool>> DeleteAsync(
            int id, CancellationToken cancellationToken = default);
    }
}
