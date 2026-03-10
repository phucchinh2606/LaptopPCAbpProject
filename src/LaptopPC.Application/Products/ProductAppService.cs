using LaptopPC.Categories;
using LaptopPC.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace LaptopPC.Products
{
    [AllowAnonymous]
    public class ProductAppService :
    CrudAppService<Product, ProductDto, Guid, GetProductListDto, CreateUpdateProductDto>,
    IProductAppService
    {
        private readonly IRepository<Category, Guid> _categoryRepository;

        public ProductAppService(
            IRepository<Product, Guid> repository,
            IRepository<Category, Guid> categoryRepository) : base(repository)
        {
            _categoryRepository = categoryRepository;

            CreatePolicyName = LaptopPCPermissions.Products.Create;
            UpdatePolicyName = LaptopPCPermissions.Products.Edit;
            DeletePolicyName = LaptopPCPermissions.Products.Delete;
        }

        //Ghi đè hàm này để thực hiện lọc dữ liệu thực tế trong Database
        [AllowAnonymous]
        protected override async Task<IQueryable<Product>> CreateFilteredQueryAsync(GetProductListDto input)
        {
            var query = await base.CreateFilteredQueryAsync(input);

            // Lọc theo từ khóa và danh mục (giữ lại code cũ)
            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(p => p.Name.Contains(input.Filter));
            }
            if (input.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == input.CategoryId.Value);
            }

            // LỌC THEO KHOẢNG GIÁ
            if (input.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= input.MinPrice.Value);
            }
            if (input.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= input.MaxPrice.Value);
            }

            return query;
        }

        // Override MapToEntity nếu bạn muốn dùng Constructor logic thay vì Mapper mặc định
        protected override async Task<Product> MapToEntityAsync(CreateUpdateProductDto createInput)
        {
            var product = new Product(
                GuidGenerator.Create(),
                createInput.CategoryId,
                createInput.Name,
                createInput.Price,
                createInput.Stock
            );
            product.Description = createInput.Description;
            product.ImageUrl = createInput.ImageUrl;

            // ensure non-null values for non-nullable columns
            product.Cpu = createInput.Cpu ?? string.Empty;
            product.Ram = createInput.Ram ?? string.Empty;
            product.Ssd = createInput.Ssd ?? string.Empty;
            product.Vga = createInput.Vga ?? string.Empty;
            product.Display = createInput.Display ?? string.Empty;
            product.Weight = createInput.Weight;

            return await Task.FromResult(product);
        }


        // Override CreateAsync to validate the incoming DTO and avoid
        // database errors (foreign key violations or empty GUIDs).
        public override async Task<ProductDto> CreateAsync(CreateUpdateProductDto input)
        {
            // CategoryId is required and cannot be Guid.Empty
            if (input.CategoryId == Guid.Empty)
            {
                throw new BusinessException("Products", "A valid category must be selected.");
            }

            var exists = await _categoryRepository.AnyAsync(c => c.Id == input.CategoryId);
            if (!exists)
            {
                throw new BusinessException("Products", "Selected category does not exist.");
            }

            return await base.CreateAsync(input);
        }

        // --- BỔ SUNG HÀM NÀY CHO PHƯƠNG THỨC PUT (CẬP NHẬT) ---
        protected override async Task MapToEntityAsync(CreateUpdateProductDto updateInput, Product entity)
        {
            // Vì Name và Price có Private Setter, ta phải gọi hàm Set công khai
            entity.SetName(updateInput.Name);
            entity.SetPrice(updateInput.Price);

            // Các trường có Public Setter thì có gán trực tiếp hoặc dùng Mapper
            entity.CategoryId = updateInput.CategoryId;
            entity.Description = updateInput.Description;
            entity.ImageUrl = updateInput.ImageUrl;

            // new attributes
            entity.Cpu = updateInput.Cpu ?? string.Empty;
            entity.Ram = updateInput.Ram ?? string.Empty;
            entity.Ssd = updateInput.Ssd ?? string.Empty;
            entity.Vga = updateInput.Vga ?? string.Empty;
            entity.Display = updateInput.Display ?? string.Empty;
            entity.Weight = updateInput.Weight;

            // Lưu ý: Thường không cập nhật Stock qua PUT Product mà qua một hàm nhập kho riêng
            // entity.AdjustStock(...) 

            await Task.CompletedTask;
        }
    }
}
