// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Tests.Unit.Infrastructure.Repositories
{
    public class ConcentratorRepositoryTests : BackendUnitTest
    {
        private ConcentratorRepository concentratorRepository;

        public override void Setup()
        {
            base.Setup();

            this.concentratorRepository = new ConcentratorRepository(DbContext);
        }

        [TestCase(null, "2,3,1,4,0")]
        [TestCase("", "2,3,1,4,0")]
        [TestCase("Name asc", "2,3,1,4,0")]
        [TestCase("name desc", "0,4,1,2,3")]
        [TestCase("Name asc, Id desc", "3,2,1,4,0")]
        [TestCase("IsEnabled desc, Name asc", "2,3,1,4,0")]
        public async Task GetPaginatedListAsync_SortConcentrators_ReturnsExpectedOrderAcrossPages(string orderBy, string expectedIds)
        {
            await DbContext.AddRangeAsync(new[]
            {
                new Concentrator { Id = "0", Name = "Zebra", LoraRegion = "EU", DeviceType = "Concentrator", IsEnabled = false },
                new Concentrator { Id = "1", Name = "beta", LoraRegion = "EU", DeviceType = "Concentrator", IsEnabled = true },
                new Concentrator { Id = "2", Name = "alpha", LoraRegion = "EU", DeviceType = "Concentrator", IsEnabled = true },
                new Concentrator { Id = "3", Name = "ALPHA", LoraRegion = "EU", DeviceType = "Concentrator", IsEnabled = true },
                new Concentrator { Id = "4", Name = "Camel", LoraRegion = "EU", DeviceType = "Concentrator", IsEnabled = true }
            });
            _ = await DbContext.SaveChangesAsync();

            var ids = new List<string>();
            for (var page = 0; page < 3; page++)
            {
                var result = await this.concentratorRepository.GetPaginatedListAsync(page, 2, orderBy == null ? null : new[] { orderBy });
                _ = result.TotalCount.Should().Be(5);
                ids.AddRange(result.Data.Select(concentrator => concentrator.Id));
            }

            _ = ids.Should().Equal(expectedIds.Split(','));
        }
    }
}
