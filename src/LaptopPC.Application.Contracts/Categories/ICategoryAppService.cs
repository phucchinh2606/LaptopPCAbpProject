using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace LaptopPC.Categories
{
    public interface ICategoryAppService :
    ICrudAppService< // Tự động định nghĩa Get, GetList, Create, Update, Delete
        CategoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCategoryDto>
    {
    }
}
