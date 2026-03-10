using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace LaptopPC.Addresses
{
    public class AddressAppService :
        CrudAppService<
            Address,
            AddressDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateAddressDto>,
        IAddressAppService
    {
        public AddressAppService(IRepository<Address, Guid> repository)
            : base(repository)
        {
        }

        public override async Task<PagedResultDto<AddressDto>> GetListAsync(PagedAndSortedResultRequestDto input)
        {
            var userId = CurrentUser.GetId();

            // 1. Lấy Queryable từ Repository
            var queryable = await Repository.GetQueryableAsync();

            // 2. Tạo query lọc theo UserId (Dùng chung cho cả Count và List)
            var query = queryable.Where(x => x.UserId == userId);

            // 3. Đếm tổng số lượng bản ghi thỏa mãn điều kiện
            var totalCount = await AsyncExecuter.CountAsync(query);

            // 4. Thực hiện phân trang và lấy dữ liệu
            var sortedQuery = ApplySorting(query, input.Sorting);

            var entities = await AsyncExecuter.ToListAsync(
                sortedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
            );

            return new PagedResultDto<AddressDto>(
                totalCount,
                ObjectMapper.Map<List<Address>, List<AddressDto>>(entities)
            );
        }

        private IQueryable<Address> ApplySorting(IQueryable<Address> query, string sorting)
        {
            if (string.IsNullOrEmpty(sorting))
            {
                return query.OrderByDescending(x => x.CreationTime);
            }

            var sortParts = sorting.Trim().Split(' ');
            var propertyName = sortParts[0];
            var isDescending = sortParts.Length > 1 && sortParts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

            return propertyName.ToLower() switch
            {
                "creationtime" => isDescending ? query.OrderByDescending(x => x.CreationTime) : query.OrderBy(x => x.CreationTime),
                "isdefault" => isDescending ? query.OrderByDescending(x => x.IsDefault) : query.OrderBy(x => x.IsDefault),
                "province" => isDescending ? query.OrderByDescending(x => x.Province) : query.OrderBy(x => x.Province),
                _ => query.OrderByDescending(x => x.CreationTime)
            };
        }

        public async Task SetDefaultAddressAsync(Guid id)
        {
            var userId = CurrentUser.GetId();
            var address = await Repository.GetAsync(id);

            if (address.UserId != userId)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền sửa địa chỉ này.");
            }

            // Lấy tất cả địa chỉ của user
            var queryable = await Repository.GetQueryableAsync();
            var userAddresses = await AsyncExecuter.ToListAsync(
                queryable.Where(x => x.UserId == userId)
            );

            // Gỡ IsDefault khỏi địa chỉ cũ
            foreach (var addr in userAddresses)
            {
                addr.IsDefault = false;
            }

            // Đặt địa chỉ mới là mặc định
            address.IsDefault = true;

            // Cập nhật tất cả vào database
            await Repository.UpdateAsync(address);
            foreach (var addr in userAddresses.Where(x => x.Id != id))
            {
                await Repository.UpdateAsync(addr);
            }
        }

        // 2. Gán UserId khi tạo mới địa chỉ
        public override async Task<AddressDto> CreateAsync(CreateUpdateAddressDto input)
        {
            var address = ObjectMapper.Map<CreateUpdateAddressDto, Address>(input);
            address.UserId = CurrentUser.GetId();

            // Nếu đây là địa chỉ đầu tiên hoặc được đánh dấu mặc định, 
            // bạn có thể thêm logic xử lý IsDefault ở đây.

            await Repository.InsertAsync(address);
            return ObjectMapper.Map<Address, AddressDto>(address);
        }


    }
}
