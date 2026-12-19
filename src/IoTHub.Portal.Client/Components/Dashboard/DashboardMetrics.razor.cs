// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Client.Components.Dashboard
{
    using IoTHub.Portal.Client.Shared;

    public partial class DashboardMetrics : IDisposable
    {
        [Inject]
        private PortalSettings Portal { get; set; } = default!;

        [Inject]
        private IDashboardLayoutService DashboardLayoutService { get; set; } = default!;

        [Inject]
        private IDashboardMetricsClientService DashboardMetricsClientService { get; set; } = default!;

        [CascadingParameter]
        public Error Error { get; set; } = default!;

        private PortalMetric portalMetric = new();

        protected override async Task OnInitializedAsync()
        {
            DashboardLayoutService.RefreshDashboardOccurred += DashboardLayoutServiceOnRefreshDashboardOccurred!;
            await LoadMetrics();
        }

        public void Dispose()
        {
            DashboardLayoutService.RefreshDashboardOccurred -= DashboardLayoutServiceOnRefreshDashboardOccurred!;
        }

        private async Task LoadMetrics()
        {
            try
            {
                portalMetric = await DashboardMetricsClientService.GetPortalMetrics();
                StateHasChanged();
            }
            catch (ProblemDetailsException exception)
            {
                Error?.ProcessProblemDetails(exception);
            }
        }

        private void DashboardLayoutServiceOnRefreshDashboardOccurred(object sender, EventArgs e)
        {
            _ = Task.Run(LoadMetrics);
        }
    }
}
