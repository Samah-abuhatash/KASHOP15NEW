using KaSHop.BLL;
using KaSHop.DAL.DTO.Requet;
using KaSHop.pl.Extensions;
using KaSHop.pl.Extensions1;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.pl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // GET ALL PRODUCTS
        [HttpGet("")]
        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET PRODUCT BY ID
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

        // CREATE PRODUCT
        [HttpPost("")]
        public async Task<IActionResult> Create(
            [FromForm] ProductRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.CreateAsync(
                request, cancellationToken);

            return result.IsSuccess
                ? Ok()
                : result.ToErrorResponse();
        }

        // UPDATE PRODUCT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] ProductRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(
                id, request, cancellationToken);

            return result.IsSuccess
                ? Ok()
                : result.ToErrorResponse();
        }

        // DELETE PRODUCT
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