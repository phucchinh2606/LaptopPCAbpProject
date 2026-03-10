using LaptopPC.Categories;
using LaptopPC.Products;
using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;

namespace LaptopPC
{
    public class ProductDataSeedContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<Product, Guid> _productRepository;
        private readonly IRepository<Category, Guid> _categoryRepository;
        private readonly IGuidGenerator _guidGenerator;

        public ProductDataSeedContributor(
            IRepository<Product, Guid> productRepository,
            IGuidGenerator guidGenerator,
            IRepository<Category, Guid> categoryRepository)
        {
            _productRepository = productRepository;
            _guidGenerator = guidGenerator;
            _categoryRepository = categoryRepository;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _productRepository.GetCountAsync() > 0) return;

            var gamingCategory = await _categoryRepository.FirstOrDefaultAsync(x => x.Name == "Laptop Gaming");

            if (gamingCategory != null)
            {
                await _productRepository.InsertAsync(new Product(
                    _guidGenerator.Create(),
                    gamingCategory.Id,
                    "Acer Nitro 5",
                    25000000,
                    10
                )
                { Description = "Laptop gaming quốc dân", ImageUrl = "nitro5.jpg" });
            }
        }
    }
}
