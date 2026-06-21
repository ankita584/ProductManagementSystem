using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Moq;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;
using ProductAPI.Application.Services;
using ProductAPI.Domain.Entites;
using ProductAPI.Domain.Exceptions;

namespace ProductAPI.Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IItemRepository> _itemRepositoryMock;
        private readonly ProductService _service;
        private readonly Mock<IProductRepository> _productRepositoryMock;

        public ProductServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _itemRepositoryMock = new Mock<IItemRepository>();
            _productRepositoryMock = new Mock<IProductRepository>();

            _unitOfWorkMock
                .Setup(x => x.Products)
                .Returns(_productRepositoryMock.Object);

            _service = new ProductService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _itemRepositoryMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            var productDto = new ProductResponseDto
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(1))
                .ReturnsAsync(product);

            _mapperMock.Setup(x => x.Map<ProductResponseDto>(product))
                .Returns(productDto);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.ProductName.Should().Be("Laptop");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenProductNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(1))
                .ReturnsAsync((Product?)null);

            // Act
            Func<Task> action = async () =>
                await _service.GetByIdAsync(1);

            // Assert
            await action.Should()
                .ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task CreateAsync_ShouldAddProduct()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                ProductName = "Laptop"
            };

            var product = new Product();

            _mapperMock.Setup(x => x.Map<Product>(dto))
                .Returns(product);

            // Act
            await _service.CreateAsync(dto);

            // Assert
            _productRepositoryMock.Verify(
    x => x.AddAsync(It.IsAny<Product>()),
    Times.Once);

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _unitOfWorkMock.Verify(
                x => x.Products.Delete(product),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnPagedProducts()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                ProductName = "Laptop"
            }
        };

            _unitOfWorkMock.Setup(x => x.Products.GetAllAsync())
                .ReturnsAsync(products);

            _mapperMock.Setup(x =>
                x.Map<IEnumerable<ProductResponseDto>>(It.IsAny<IEnumerable<Product>>()))
                .Returns(new List<ProductResponseDto>
                {
                new ProductResponseDto
                {
                    Id = 1,
                    ProductName = "Laptop"
                }
                });

            // Act
            var result = await _service.GetAllAsync(1, 10);

            // Assert
            result.Should().NotBeNull();
            result.TotalRecords.Should().Be(1);
        }
    }
}
