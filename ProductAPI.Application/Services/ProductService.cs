using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entites;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IItemRepository _itemRepository;
        public ProductService(
     IUnitOfWork unitOfWork,
     IMapper mapper,
     IItemRepository itemRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _itemRepository = itemRepository;
        }

        public async Task<PagedResponse<ProductResponseDto>> GetAllAsync(
            int pageNumber,
            int pageSize)
        {
            var products = await _unitOfWork.Products.GetAllAsync();

            var pagedData = products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return new PagedResponse<ProductResponseDto>
            {
                TotalRecords = products.Count(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = _mapper.Map<IEnumerable<ProductResponseDto>>(pagedData)
            };
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                throw new NotFoundException("Product not found");

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            product.CreatedOn = DateTime.UtcNow;
            product.CreatedBy = "Admin";

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(
            int id,
            UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                throw new NotFoundException("Product not found");

            product.ProductName = dto.ProductName;
            product.ModifiedOn = DateTime.UtcNow;
            product.ModifiedBy = "Admin";

            _unitOfWork.Products.Update(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                throw new NotFoundException("Product not found");

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<ItemDto>>
    GetItemsByProductIdAsync(int productId)
        {
            var items =
                await _itemRepository
                    .GetByProductIdAsync(productId);

            return _mapper.Map<IEnumerable<ItemDto>>(items);
        }
    }
}
