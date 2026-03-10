using LaptopPC.Addresses;
using LaptopPC.Categories;
using LaptopPC.Orders;
using LaptopPC.Products;
using LaptopPC.Reviews;
using Riok.Mapperly.Abstractions;
using System.Collections.Generic;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Mapperly;

namespace LaptopPC;

/*
 * You can add your own mappings here.
 * [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
 * public partial class LaptopPCApplicationMappers : MapperBase<BookDto, CreateUpdateBookDto>
 * {
 *    public override partial CreateUpdateBookDto Map(BookDto source);
 * 
 *    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
 * }
 */
[Mapper]
public partial class CategoryToCategoryDtoMapper : MapperBase<Category, CategoryDto>
{
    // Ánh xạ từ Entity sang DTO để trả về giao diện
    public override partial CategoryDto Map(Category source);

    public override partial void Map(Category source, CategoryDto destination);
}

[Mapper]
public partial class CreateUpdateCategoryDtoToCategoryMapper : MapperBase<CreateUpdateCategoryDto, Category>
{
    // Ánh xạ từ DTO đầu vào sang Entity để lưu xuống DB
    public override partial Category Map(CreateUpdateCategoryDto source);

    public override partial void Map(CreateUpdateCategoryDto source, Category destination);
}

// 1. Mapper từ Entity sang DTO (Dùng khi Read)
[Mapper]
public partial class ProductToProductDtoMapper : MapperBase<Product, ProductDto>
{
    // Ánh xạ từ Entity sang DTO để trả về cho Client
    public override partial ProductDto Map(Product source);

    public override partial void Map(Product source, ProductDto destination);
}

// 2. Mapper từ DTO sang Entity (Dùng khi Create/Update)
[Mapper]
public partial class CreateUpdateProductDtoToProductMapper : MapperBase<CreateUpdateProductDto, Product>
{
    // Ánh xạ dữ liệu từ DTO vào Entity để lưu xuống Database
    public override partial Product Map(CreateUpdateProductDto source);

    public override partial void Map(CreateUpdateProductDto source, Product destination);
}

// 1. Mapper cho OrderItem
[Mapper]
public partial class OrderItemMapper : MapperBase<OrderItem, OrderItemDto>, ITransientDependency
{
    public override partial OrderItemDto Map(OrderItem source);
    public override partial void Map(OrderItem source, OrderItemDto destination);
}

[Mapper]
public partial class OrderMapper : ITransientDependency
{
    // Ánh xạ cho danh sách Order (Dùng cho hàm GetListAsync)
    public partial List<OrderDto> Map(List<Order> orders);

    // Ánh xạ cho một Order đơn lẻ
    public partial OrderDto Map(Order source);

    // Mapperly sẽ tự động tìm thấy hàm này khi nó thấy thuộc tính "List<OrderItem> Items" trong Order
    public partial OrderItemDto MapItem(OrderItem source);
}

[Mapper]
public partial class ReviewToReviewDtoMapper : MapperBase<Review, ReviewDto>, ITransientDependency
{
    // Ánh xạ từ Entity sang DTO để trả về cho Client
    public override partial ReviewDto Map(Review source);

    public override partial void Map(Review source, ReviewDto destination);

    // Hàm mở rộng để gán UserName sau khi Map cơ bản
    public ReviewDto Map(Review source, string userName)
    {
        var dto = Map(source);
        dto.UserName = userName;
        return dto;
    }
}

[Mapper]
public partial class CreateReviewDtoToReviewMapper : MapperBase<CreateReviewDto, Review>, ITransientDependency
{
    // Ánh xạ dữ liệu từ DTO vào Entity để lưu xuống Database
    public override partial Review Map(CreateReviewDto source);

    public override partial void Map(CreateReviewDto source, Review destination);

    // Lưu ý: Các trường như UserId và ProductId thường được kiểm soát chặt chẽ 
    // bởi Domain Service để đảm bảo tính toàn vẹn nghiệp vụ.
}

[Mapper]
public partial class AddressToAddressDtoMapper : MapperBase<Address, AddressDto>
{
    public override partial AddressDto Map(Address source);

    public override partial void Map(Address source, AddressDto destination);
}

[Mapper]
public partial class CreateUpdateAddressDtoToAddressMapper : MapperBase<CreateUpdateAddressDto, Address>
{
    public override partial Address Map(CreateUpdateAddressDto source);

    public override partial void Map(CreateUpdateAddressDto source, Address destination);
}