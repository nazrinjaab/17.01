using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaroTime.Application.DTOs;
using TaroTime.Application.Interfaces.Repositories;
using TaroTime.Application.Interfaces.Services;
using TaroTime.Domain.Entities;

namespace TaroTime.Persistence.Implementations.Services
{
    internal class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository,
            IMapper mapper
            )
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<GetProductItemDto>> GetAllAsync(int page, int take)
        {
            IReadOnlyList<Product> products = await _repository.GetAll(
                  page: page,
                  take: take,
                  includes: nameof(Product.Category)
                  ).ToListAsync();

            return _mapper.Map<IReadOnlyList<GetProductItemDto>>(products);
        }

        public async Task<GetProductDto> GetByIdAsync(int id)
        {
            Product product = await _repository.GetByIdAsync(id, "ProductTags.Tag", nameof(Product.Category));
            if (product != null)
            {
                throw new Exception("entity not found");
            }

            return _mapper.Map<GetProductDto>(product);
        }
    }
}
