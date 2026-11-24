// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Infrastructure.Repositories
{
    public class DeviceModelRepository : GenericRepository<DeviceModel>, IDeviceModelRepository
    {
        public DeviceModelRepository(PortalDbContext context) : base(context)
        {
        }

        protected override IOrderedQueryable<DeviceModel> OrderQuery(IQueryable<DeviceModel> query, string? ordering)
        {
            return NameOrdering.Apply(query, ordering);
        }

        public async Task<DeviceModel?> GetByNameAsync(string modelName)
        {
            return await this.context.Set<DeviceModel>()
                             .FirstOrDefaultAsync(deviceModel => deviceModel.Name == modelName);
        }
    }
}
