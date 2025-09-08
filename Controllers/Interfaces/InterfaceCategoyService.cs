using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearnDOTNet.DTO;
using LearnDOTNet.Helpers;

namespace LearnDOTNet.Controllers.Interfaces
{
    public interface InterfaceCategoyService
    {
        Task<PaginatedResult<CategoryReadDto>> GetAllCategories(QueryParameters queryParameters);
        Task<CategoryReadDto?> GetCategoryById(Guid categoryId);

        Task<CategoryReadDto> CreateCategory(CreateCategoryDto categoryData);
        Task<CategoryReadDto?> UpdateCategoryById(Guid categoryId, CategoryUpdateDto categoryData);
        Task<bool> DeleteCategoryById(Guid categoryId);
    }
}