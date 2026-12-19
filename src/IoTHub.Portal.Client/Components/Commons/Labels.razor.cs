// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Client.Components.Commons
{
    public partial class Labels
    {
        private IEnumerable<LabelDto> displayedLabels = Array.Empty<LabelDto>();

        [Parameter]
        public int MaxDisplayedLabels { get; set; } = 3;

        [Parameter]
        public IEnumerable<LabelDto> SearchedLabels { get; set; } = Array.Empty<LabelDto>();

        [Parameter]
        public IEnumerable<LabelDto> Items { get; set; } = Array.Empty<LabelDto>();

        protected override void OnInitialized()
        {
            if (Items == null)
            {
                displayedLabels = Array.Empty<LabelDto>();
                return;
            }

            if (SearchedLabels != null)
            {
                displayedLabels = SearchedLabels.Where(x => Items.Any(c => c.Name == x.Name))
                                                        .UnionBy(Items, x => x.Name);
            }
            else
            {
                displayedLabels = Items;
            }

            displayedLabels = displayedLabels
                                    .Take(MaxDisplayedLabels);
        }
    }
}
