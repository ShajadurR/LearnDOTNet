using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Helpers;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface IProductService
    {
        Task<PaginatedResult<ProductReadDto>> GetAllProducts(QueryParameters queryParameters);
        Task<ProductReadDto?> GetProductById(Guid productId);
        Task<ProductReadDto> CreateProduct(CreateProductDto productData);
        Task<ProductReadDto?> UpdateProductById(Guid productId, ProductUpdateDto productData);
        Task<bool> DeleteProductById(Guid productId);
    }
}
