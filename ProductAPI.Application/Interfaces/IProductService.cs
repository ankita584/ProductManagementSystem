using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductAPI.Application.DTOs;

namespace ProductAPI.Application.Interfaces
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponseDto>> GetAllAsync(
            int pageNumber,
            int pageSize);

        Task<IEnumerable<ItemDto>> GetItemsByProductIdAsync(int productId);
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task CreateAsync(CreateProductDto dto);

        Task UpdateAsync(int id, UpdateProductDto dto);

        Task DeleteAsync(int id);
    }
}
