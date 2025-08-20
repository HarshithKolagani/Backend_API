using Backend.Service.Interfaces;
using Backend.Repository;
using Backend.Repository.Interfaces;
using Backend.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.Service.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo; 
        }
        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();
            return products.Select(p => new ProductDto
            {
                //Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();

        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p =await _repo.GetByIdAsync(id);
            if (p == null)
                return null;
            return new ProductDto
            {
                Name = p.Name,
                Price = p.Price
            };
        }
        public async Task<ProductDto> AddAsync(ProductDto dto)
        {
            
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };
            var created = await _repo.AddAsync(product);
            return new ProductDto
            {
                Name = created.Name,
                Price = created.Price
            };
        }
        public async Task<ProductDto> UpdateAsync(int id,ProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Product with id {id} not found.");
            }

            existing.Name = dto.Name;
            existing.Price = dto.Price;

            var updated = await _repo.UpdateAsync(existing);
            return new ProductDto
            {
                Name = updated.Name,
                Price = updated.Price
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}
