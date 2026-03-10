using LaptopPC.Categories;
using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace LaptopPC
{
    public class CategoryDataSeedContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Category, Guid> _categoryRepository;
        private readonly IGuidGenerator _guidGenerator;

        public CategoryDataSeedContributor(
            IRepository<Category, Guid> categoryRepository,
            IGuidGenerator guidGenerator)
        {
            _categoryRepository = categoryRepository;
            _guidGenerator = guidGenerator;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            // Kiểm tra nếu đã có dữ liệu thì không chèn thêm để tránh trùng lặp
            if (await _categoryRepository.GetCountAsync() > 0)
            {
                return;
            }

            // Tạo mẫu Laptop Gaming
            await _categoryRepository.InsertAsync(
                new Category(
                    _guidGenerator.Create(),
                    "Laptop Gaming",
                    "Các dòng laptop cấu hình cao chuyên chơi game và đồ họa.",
                    "https://laptop88.vn/media/product/pro_poster_10023.jpg"
                )
            );

            // Tạo mẫu Laptop Văn Phòng
            await _categoryRepository.InsertAsync(
                new Category(
                    _guidGenerator.Create(),
                    "Laptop Văn Phòng",
                    "Thiết kế mỏng nhẹ, pin bền cho công việc hành chính.",
                    "https://laptop88.vn/media/product/pro_poster_10082.jpg"
                )
            );

            // Tạo mẫu MacBook
            await _categoryRepository.InsertAsync(
                new Category(
                    _guidGenerator.Create(),
                    "MacBook",
                    "Các dòng sản phẩm laptop cao cấp từ Apple.",
                    "https://laptop88.vn/media/product/pro_poster_10385.jpg"
                )
            );

        }
    }
}
