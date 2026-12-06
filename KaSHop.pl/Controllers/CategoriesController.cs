using KaSHop.BLL;
using KaSHop.DAL.DTO.Requet;
using KaSHop.pl.Extensions;
using KaSHop.pl.Extensions1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.pl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        // GET ALL CATEGORIES
        [HttpGet("")]
        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var categories = await _service.GetAllAsync(
                cancellationToken);

            return Ok(categories);
        }

        // GET CATEGORY BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                id, cancellationToken);

            return result.IsSuccess
                ? Ok(result.Data)
                : result.ToErrorResponse();
        }

        // CREATE CATEGORY
        [HttpPost("")]
        public async Task<IActionResult> Create(
            CategoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(
                request, cancellationToken);

            return result.IsSuccess
                ? Ok()
                : result.ToErrorResponse();
        }

        // UPDATE CATEGORY
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CategoryRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(
                id, request, cancellationToken);

            return result.IsSuccess
                ? Ok()
                : result.ToErrorResponse();
        }

        // DELETE CATEGORY
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _service.DeleteAsync(
                id, cancellationToken);

            return result.IsSuccess
                ? NoContent()
                : result.ToErrorResponse();
        }
    }
}