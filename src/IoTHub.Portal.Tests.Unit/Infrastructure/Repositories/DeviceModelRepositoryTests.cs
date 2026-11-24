// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Tests.Unit.Infrastructure.Repositories
{
    public class DeviceModelRepositoryTests : BackendUnitTest
    {
        private DeviceModelRepository deviceModelRepository;

        public override void Setup()
        {
            base.Setup();

            this.deviceModelRepository = new DeviceModelRepository(DbContext);
        }

        [Test]
        public async Task GetAllShouldReturnExpectedDeviceModelCommands()
        {
            // Arrange
            var expectedDeviceModels = Fixture.CreateMany<DeviceModel>(5).ToList();

            await DbContext.AddRangeAsync(expectedDeviceModels);

            _ = await DbContext.SaveChangesAsync();

            // Act
            var result = this.deviceModelRepository.GetAll().ToList();

            // Assert
            _ = result.Should().BeEquivalentTo(expectedDeviceModels);
        }

        [TestCase(null, "2,3,1,4,0")]
        [TestCase("", "2,3,1,4,0")]
        [TestCase("Name asc", "2,3,1,4,0")]
        [TestCase("name desc", "0,4,1,2,3")]
        [TestCase("Name asc, Id desc", "3,2,1,4,0")]
        [TestCase("Description desc", "0,1,2,3,4")]
        public async Task GetPaginatedListAsync_SortModels_ReturnsExpectedOrderAcrossPages(string orderBy, string expectedIds)
        {
            await DbContext.AddRangeAsync(new[]
            {
                new DeviceModel { Id = "0", Name = "Zebra", Description = "e" },
                new DeviceModel { Id = "1", Name = "beta", Description = "d" },
                new DeviceModel { Id = "2", Name = "alpha", Description = "c" },
                new DeviceModel { Id = "3", Name = "ALPHA", Description = "b" },
                new DeviceModel { Id = "4", Name = "Camel", Description = "a" }
            });
            _ = await DbContext.SaveChangesAsync();

            var ids = new List<string>();
            for (var page = 0; page < 3; page++)
            {
                var result = await this.deviceModelRepository.GetPaginatedListAsync(page, 2, orderBy == null ? null : new[] { orderBy });
                _ = result.TotalCount.Should().Be(5);
                ids.AddRange(result.Data.Select(model => model.Id));
            }

            _ = ids.Should().Equal(expectedIds.Split(','));
        }

        [Test]
        public async Task GetByNameShouldReturnExpectedDeviceModel()
        {
            // Arrange
            var deviceModels = Fixture.CreateMany<DeviceModel>(5).ToList();
            var searchDeviceModel = Fixture.Create<DeviceModel>();
            deviceModels.Add(searchDeviceModel);

            await DbContext.AddRangeAsync(deviceModels);

            _ = await DbContext.SaveChangesAsync();

            // Act
            var result = await this.deviceModelRepository.GetByNameAsync(searchDeviceModel.Name);

            // Assert
            _ = result.Should().BeEquivalentTo(searchDeviceModel);
        }
    }
}
