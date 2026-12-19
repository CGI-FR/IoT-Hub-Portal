// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Client.Components.Dashboard
{
    public partial class DashboardMetricCounter
    {
        [Parameter]
        public string Title { get; set; } = default!;

        [Parameter]
        public int Counter { get; set; }

        [Parameter]
        public string Icon { get; set; } = default!;

        [Parameter]
        public Color Color { get; set; } = Color.Inherit;
    }
}
