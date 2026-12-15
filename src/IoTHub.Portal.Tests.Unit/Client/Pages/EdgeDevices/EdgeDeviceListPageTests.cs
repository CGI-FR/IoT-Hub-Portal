// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Tests.Unit.Client.Pages.EdgeDevices
{
    using Portal.Shared.Security;

    [TestFixture]
    public class EdgeDeviceListPageTests : BlazorUnitTest
    {
        private const string ExpectedUrl = "api/edge/devices?pageNumber=0&pageSize=10&searchText=&orderBy=";

        private Mock<IEdgeDeviceClientService> mockEdgeDeviceClientService;
        private Mock<IDialogService> mockDialogService;

        public override void Setup()
        {
            base.Setup();

            this.mockDialogService = MockRepository.Create<IDialogService>();
            this.mockEdgeDeviceClientService = MockRepository.Create<IEdgeDeviceClientService>();

            _ = Services.AddSingleton(this.mockEdgeDeviceClientService.Object);
            _ = Services.AddSingleton(this.mockDialogService.Object);
            _ = Services.AddSingleton(new PortalSettings { IsLoRaSupported = false });
            _ = Services.AddSingleton<ClipboardService>();

            _ = this.mockPermissionsService.Setup(service => service.GetUserPermissions())
                .ReturnsAsync(new[] { PortalPermissions.EdgeDeviceRead, PortalPermissions.EdgeDeviceWrite, PortalPermissions.EdgeDeviceExecute });
        }

        [Test]
        public void EdgeDeviceListPageShouldShowEdgeDevices()
        {
            // Arrange
            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = new List<IoTEdgeListItem>
                    {
                        new(),
                        new(),
                        new()
                    }
                });

            // Act
            var cut = RenderComponent<EdgeDeviceListPage>();

            // Assert
            cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Loading..."));
            _ = cut.FindAll("table tbody tr").Count.Should().Be(3);
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void EdgeDeviceListPageShouldShowNoContentWhenNoEdgeDevices()
        {
            // Arrange
            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>());

            // Act
            var cut = RenderComponent<EdgeDeviceListPage>();

            // Assert
            cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Loading..."));
            _ = cut.FindAll("table tbody tr").Count.Should().Be(1);
            _ = cut.Markup.Should().Contain("No matching records found");
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void EdgeDeviceListPageShouldShowNoContentWhenProblemDetailsExceptionOccurs()
        {
            // Arrange
            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ThrowsAsync(new ProblemDetailsException(new ProblemDetailsWithExceptionDetails()));

            // Act
            var cut = RenderComponent<EdgeDeviceListPage>();

            // Assert
            cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Loading..."));
            _ = cut.FindAll("table tbody tr").Count.Should().Be(1);
            _ = cut.Markup.Should().Contain("No matching records found");
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void ClickToItemShouldRedirectToEdgeDetailsPage()
        {
            // Arrange
            var deviceId = Guid.NewGuid().ToString();

            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = new List<IoTEdgeListItem>
                    {
                        new()
                        {
                            DeviceId = deviceId,
                        },
                        new()
                    }
                });

            var cut = RenderComponent<EdgeDeviceListPage>();
            cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Loading..."));

            // Act
            cut.WaitForAssertion(() => cut.Find("table tbody tr").Click());

            // Assert
            cut.WaitForAssertion(() => Services.GetService<FakeNavigationManager>()?.Uri.Should().EndWith($"/edge/devices/{deviceId}"));
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void ClickOnRefreshShouldReloadEdgeDevices()
        {
            // Arrange
            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(It.IsAny<string>()))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = Array.Empty<IoTEdgeListItem>()
                });

            var cut = RenderComponent<EdgeDeviceListPage>();

            // Act
            cut.WaitForElement("#sortDeviceId").Click();
            cut.WaitForElement("#sortDeviceId").Click();
            cut.WaitForElement("#tableRefreshButton").Click();

            // Assert
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void TypingInNameFilterShouldReloadEdgeDevicesWithSearchText()
        {
            // Arrange
            var searchText = Guid.NewGuid().ToString();
            var expectedUrlFilter = $"api/edge/devices?pageNumber=0&pageSize=10&searchText={searchText}&orderBy=";

            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = new List<IoTEdgeListItem>
                    {
                        new() { DeviceId = Guid.NewGuid().ToString() },
                        new() { DeviceId = Guid.NewGuid().ToString() }
                    }
                });

            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(expectedUrlFilter))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = new List<IoTEdgeListItem>
                    {
                        new() { DeviceId = Guid.NewGuid().ToString() }
                    }
                });

            var popoverProvider = RenderComponent<MudPopoverProvider>();
            var cut = RenderComponent<EdgeDeviceListPage>();
            cut.WaitForAssertion(() => cut.Markup.Should().NotContain("Loading..."));
            cut.WaitForAssertion(() => cut.FindAll("table tbody tr").Count.Should().Be(2));

            // Act
            cut.WaitForElement("#searchFilterButton").Click();
            popoverProvider.WaitForElement("#searchText").Input(searchText);

            // Assert
            cut.WaitForAssertion(() => cut.FindAll("table tbody tr").Count.Should().Be(1));
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }

        [Test]
        public void ClickOnDeleteShouldShowDeleteDialog()
        {
            // Arrange
            var deviceList = new List<IoTEdgeListItem>
            {
                Fixture.Create<IoTEdgeListItem>()
            };

            _ = this.mockEdgeDeviceClientService.Setup(service => service.GetDevices(ExpectedUrl))
                .ReturnsAsync(new PaginationResult<IoTEdgeListItem>
                {
                    Items = deviceList
                });

            var mockDialogReference = new DialogReference(Guid.NewGuid(), this.mockDialogService.Object);

            _ = this.mockDialogService.Setup(c => c.Show<EdgeDeviceDeleteConfirmationDialog>(It.IsAny<string>(), It.IsAny<DialogParameters>()))
                .Returns(mockDialogReference);

            // Act
            var cut = RenderComponent<EdgeDeviceListPage>();

            var deleteIcon = cut.WaitForElement($"#delete_{deviceList[0].DeviceId}");
            deleteIcon.Click();

            // Assert
            cut.WaitForAssertion(() => MockRepository.VerifyAll());
        }
    }
}
