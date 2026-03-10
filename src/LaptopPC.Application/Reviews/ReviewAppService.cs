using LaptopPC.Permissions;
using LaptopPC.Products;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace LaptopPC.Reviews
{
    public class ReviewAppService : ApplicationService, IReviewAppService
    {
        private readonly IRepository<Review, Guid> _reviewRepository;
        private readonly ReviewManager _reviewManager;
        private readonly IIdentityUserRepository _userRepository; // Để lấy UserName
        private readonly ReviewToReviewDtoMapper _reviewToDtoMapper;
        private readonly CreateReviewDtoToReviewMapper _dtoToReviewMapper;
        private readonly IRepository<Product, Guid> _productRepository;

        public ReviewAppService(
            IRepository<Review, Guid> reviewRepository,
            ReviewManager reviewManager,
            IIdentityUserRepository userRepository,
            IRepository<Product, Guid> productRepository,
            ReviewToReviewDtoMapper reviewToDtoMapper,
            CreateReviewDtoToReviewMapper dtoToReviewMapper)
        {
            _reviewRepository = reviewRepository;
            _reviewManager = reviewManager;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _reviewToDtoMapper = reviewToDtoMapper;
            _dtoToReviewMapper = dtoToReviewMapper;
        }


        [Authorize]
        public async Task<ReviewDto> CreateAsync(CreateReviewDto input)
        {
            var userId = CurrentUser.GetId();

            // 1. Tạo Review qua Manager
            var review = await _reviewManager.CreateReviewAsync(
                userId,
                input.ProductId,
                input.Rating,
                input.Comment
            );

            // 2. Lưu Review
            await _reviewRepository.InsertAsync(review);

            // 3. CẬP NHẬT PRODUCT (Quan trọng)
            var product = await _productRepository.GetAsync(input.ProductId);

            // Gọi hàm nghiệp vụ trong Entity Product để tính lại điểm
            product.UpdateRating(input.Rating);

            await _productRepository.UpdateAsync(product);

            return _reviewToDtoMapper.Map(review, CurrentUser.UserName);
        }

        [Authorize]
        public async Task<ReviewDto> UpdateAsync(UpdateReviewDto input)
        {
            var userId = CurrentUser.GetId();

            var (review, oldRating) = await _reviewManager.UpdateReviewAsync(
                input.Id, userId, input.Rating, input.Comment);

            await _reviewRepository.UpdateAsync(review);

            var product = await _productRepository.GetAsync(review.ProductId);
            product.UpdateRatingForEdit(oldRating, input.Rating);
            await _productRepository.UpdateAsync(product);

            return _reviewToDtoMapper.Map(review, CurrentUser.UserName);
        }

        [Authorize]
        public async Task<bool> GetCanReviewAsync(Guid productId)
        {
            var userId = CurrentUser.GetId();
            return await _reviewManager.CanUserReviewAsync(userId, productId);
        }

        [AllowAnonymous]
        public async Task<List<ReviewDto>> GetListByProductAsync(Guid productId)
        {
            // 1. Lấy danh sách review từ Repo
            var reviews = await _reviewRepository.GetListAsync(r => r.ProductId == productId);

            // 2. Lấy thông tin Users để map tên
            var userIds = reviews.Select(r => r.UserId).Distinct().ToList();

            // Sửa đoạn này: Dùng biểu thức lambda x => userIds.Contains(x.Id)
            var users = await _userRepository.GetListAsync(); // Lấy list hoặc dùng Queryable bên dưới
            var userDict = users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.UserName);

            // 3. Mapping sang DTO kèm theo UserName
            return reviews.Select(r =>
            {
                var userName = userDict.ContainsKey(r.UserId) ? userDict[r.UserId] : "Người dùng hệ thống";
                return _reviewToDtoMapper.Map(r, userName);
            }).ToList();
        }


        [Authorize(LaptopPCPermissions.Products.Delete)] // Tái sử dụng quyền xóa của Product hoặc tạo mới
        public async Task DeleteAsync(Guid id)
        {
            await _reviewRepository.DeleteAsync(id);
        }
    }
}
