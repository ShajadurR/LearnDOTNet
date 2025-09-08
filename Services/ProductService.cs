using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LearnDOTNet.Controllers.Interfaces; // IProductService
using LearnDOTNet.Controllers; // PaginatedResult
using LearnDOTNet.Helpers; // QueryParameters
using LearnDOTNet.Data;
using LearnDOTNet.DTO;
using LearnDOTNet.Model;
using Microsoft.EntityFrameworkCore;

namespace LearnDOTNet.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public ProductService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<ProductReadDto>> GetAllProducts(QueryParameters queryParameters)
        {
            queryParameters.Validate();

            var pageNumber = queryParameters.PageNumber;
            var pageSize = queryParameters.PageSize;
            var search = queryParameters.Search;

            IQueryable<Product> query = _db.Products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var formattedSearch = $"%{search.Trim()}%";
                query = query.Where(p => EF.Functions.ILike(p.Name, formattedSearch) || EF.Functions.ILike(p.Description, formattedSearch));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResult<ProductReadDto>
            {
                Items = _mapper.Map<List<ProductReadDto>>(items),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<ProductReadDto?> GetProductById(Guid productId)
        {
            var prod = await _db.Products.FindAsync(productId);
            return prod == null ? null : _mapper.Map<ProductReadDto>(prod);
        }

        public async Task<ProductReadDto> CreateProduct(CreateProductDto productData)
        {
            var prod = _mapper.Map<Product>(productData);
            await _db.Products.AddAsync(prod);
            await _db.SaveChangesAsync();
            return _mapper.Map<ProductReadDto>(prod);
        }

        public async Task<ProductReadDto?> UpdateProductById(Guid productId, ProductUpdateDto productData)
        {
            var prod = await _db.Products.FindAsync(productId);
            if (prod == null) return null;

            _mapper.Map(productData, prod);
            _db.Products.Update(prod);
            await _db.SaveChangesAsync();
            return _mapper.Map<ProductReadDto>(prod);
        }

        public async Task<bool> DeleteProductById(Guid productId)
        {
            var prod = await _db.Products.FindAsync(productId);
            if (prod == null) return false;

            _db.Products.Remove(prod);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
