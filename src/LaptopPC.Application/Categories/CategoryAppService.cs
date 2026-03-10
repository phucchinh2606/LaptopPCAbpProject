using LaptopPC.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace LaptopPC.Categories
{
    [AllowAnonymous]
    public class CategoryAppService :
    CrudAppService<
        Category,
        CategoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCategoryDto>,
    ICategoryAppService
    {
        public CategoryAppService(IRepository<Category, Guid> repository)
            : base(repository)
        {
            CreatePolicyName = LaptopPCPermissions.Categories.Create;
            UpdatePolicyName = LaptopPCPermissions.Categories.Edit;
            DeletePolicyName = LaptopPCPermissions.Categories.Delete;
        }

        // Ghi đè phương thức Create nếu bạn muốn dùng Constructor có logic của mình
        protected override async Task<Category> MapToEntityAsync(CreateUpdateCategoryDto createInput)
        {
            // Sử dụng Constructor bạn đã định nghĩa để đảm bảo logic SetName hoạt động
            var category = new Category(
                GuidGenerator.Create(),
                createInput.Name,
                createInput.Description,
                createInput.ImageUrl
            );
            return await Task.FromResult(category);
        }
    }
}
