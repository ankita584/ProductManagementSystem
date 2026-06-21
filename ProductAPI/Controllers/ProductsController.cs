using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;

namespace ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(
            IProductService service)
        {
            _service = service;
        }

        [HttpGet]

        public async Task<IActionResult> GetAll(
            int pageNumber = 1,
            int pageSize = 10)
        {
            return Ok(
                await _service.GetAllAsync(
                    pageNumber,
                    pageSize));
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(
            int id)
        {
            return Ok(
                await _service.GetByIdAsync(id));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            await _service.CreateAsync(dto);

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse<object>
                {
                    Success = true,
                    Message = "Product Created Successfully"
                });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
        int id,
            UpdateProductDto dto)
        {
            await _service.UpdateAsync(id, dto);

            return Ok(new
            {
                StatusCode = 200,
                Message = "Product updated successfully."
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }

        [HttpGet("{id}/items")]
        public async Task<IActionResult>
           GetItemsByProductId(int id)
           {
            var items =
                await _service.GetItemsByProductIdAsync(id);

            return Ok(new ApiResponse<IEnumerable<ItemDto>>
            {
                Success = true,
                Message = "Items Retrieved Successfully",
                Data = items
            });
        }
    }
}
