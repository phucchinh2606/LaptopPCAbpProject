using LaptopPC.Addresses;
using LaptopPC.Carts;
using LaptopPC.Categories;
using LaptopPC.Orders;
using LaptopPC.Products;
using LaptopPC.Reviews;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace LaptopPC.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class LaptopPCDbContext :
    AbpDbContext<LaptopPCDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Address> Addresses { get; set; }



    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public LaptopPCDbContext(DbContextOptions<LaptopPCDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(LaptopPCConsts.DbTablePrefix + "YourEntities", LaptopPCConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        builder.Entity<Category>(b =>
        {
            b.ToTable("Categories"); // Tên bảng
            b.ConfigureByConvention(); // Cấu hình chuẩn của ABP (Id, Audited props)

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(128); // Giới hạn độ dài tên

            b.Property(x => x.Description)
                .HasMaxLength(512); // Mô tả có thể dài hơn

            b.Property(x => x.ImageUrl)
                .HasMaxLength(int.MaxValue); // Độ dài URL ảnh

            // Index cho trường Name để tìm kiếm nhanh hơn
            b.HasIndex(x => x.Name);
        });

        builder.Entity<Product>(b =>
        {
            b.ToTable("Products");
            b.ConfigureByConvention(); // Id, Audited props

            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
            b.Property(x => x.ImageUrl).HasMaxLength(int.MaxValue);

            b.Property(x => x.AverageRating).HasDefaultValue(0);
            b.Property(x => x.ReviewCount).HasDefaultValue(0);

            // FK vật lý nhưng không dùng Navigation Property (chuẩn DDD giữa 2 Aggregate)
            b.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Cart>(b =>
        {
            b.ToTable("Carts");
            b.ConfigureByConvention();
            // Một Cart có nhiều Items, xóa Cart thì xóa luôn Items
            b.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.CartId).IsRequired();
        });

        builder.Entity<CartItem>(b =>
        {
            b.ToTable("CartItems");
            b.ConfigureByConvention();
        });

        // Cấu hình bảng Order
        builder.Entity<Order>(b =>
        {
            b.ToTable("Orders");
            b.ConfigureByConvention(); // Cấu hình các cột mặc định của ABP (Audit fields)

            b.Property(x => x.ShippingAddress).IsRequired().HasMaxLength(500);
            b.Property(x => x.Status).IsRequired();

            // Quan hệ 1 Order - n OrderItems
            b.HasMany(x => x.Items)
             .WithOne()
             .HasForeignKey(x => x.OrderId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade); // Xóa Order thì xóa luôn Items
        });

        // Cấu hình bảng OrderItem
        builder.Entity<OrderItem>(b =>
        {
            b.ToTable("OrderItems");
            b.ConfigureByConvention();

            b.Property(x => x.ProductName).IsRequired().HasMaxLength(256);
            b.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            b.Property(x => x.Quantity).IsRequired();
        });

        builder.Entity<Review>(b =>
        {
            b.ToTable("Reviews");
            b.ConfigureByConvention(); // Cấu hình mặc định của ABP cho Audit properties

            // Cấu hình Rating từ 1-5 (Ràng buộc ở mức DB)
            b.Property(x => x.Rating).IsRequired();

            b.Property(x => x.EditCount).HasDefaultValue(0);

            // Comment tối đa 2000 ký tự
            b.Property(x => x.Comment).HasMaxLength(2000).IsRequired(false);

            // Mối quan hệ: Một sản phẩm có nhiều Review
            b.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId).IsRequired();

            // Mối quan hệ: Một User có nhiều Review (IdentityUser là mặc định của ABP)
            b.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.UserId).IsRequired();

            // (Tùy chọn) Index để tìm kiếm đánh giá theo sản phẩm nhanh hơn
            b.HasIndex(x => x.ProductId);
        });

        builder.Entity<Address>(b =>
        {
            b.ToTable("Addresses"); // Tên bảng trong DB
            b.ConfigureByConvention(); // Cấu hình mặc định của ABP (Id, Auditing...)

            // 3. Ràng buộc dữ liệu cho các trường thông tin
            b.Property(x => x.Province)
                .IsRequired()
                .HasMaxLength(128); // Tỉnh/Thành phố

            b.Property(x => x.Ward)
                .IsRequired()
                .HasMaxLength(128); // Phường/Xã

            b.Property(x => x.Village)
                .IsRequired()
                .HasMaxLength(128); // Tổ dân phố/Thôn

            b.Property(x => x.StreetDetail)
                .IsRequired()
                .HasMaxLength(512); // Địa chỉ chi tiết số nhà, tên đường

            // 4. Indexing: Tăng tốc độ khi tìm danh sách địa chỉ của 1 User
            b.HasIndex(x => x.UserId);

            /* 5. Nếu bạn muốn cấu hình quan hệ với bảng User (AppUser/User), 
               hãy sử dụng đoạn code sau:
            */
            b.HasOne<IdentityUser>().WithMany().HasForeignKey(x => x.UserId).IsRequired();
        });
    }
}
