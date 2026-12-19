// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Client.Components.Commons
{
    public partial class LabelsEditor
    {
        [Parameter]
        public List<LabelDto> ReadOnlyLabels { get; set; } = new();

        [Parameter]
        public List<LabelDto> Labels { get; set; } = new();

        [Parameter]
        public bool CanWrite { get; set; }

        private string labelNameValue = default!;
        private string labelColorValue = default!;

        public void AddLabel()
        {
            if (string.IsNullOrWhiteSpace(labelNameValue) ||
                string.IsNullOrEmpty(labelColorValue) ||
                Labels.Any(dto => dto.Name.Equals(labelNameValue)) ||
                (ReadOnlyLabels?.Any(label => label.Name.Equals(labelNameValue)) ?? false))
            {
                return;
            }

            var labelToAdd = new LabelDto
            {
                Name = labelNameValue,
                Color = labelColorValue
            };

            Labels.Add(labelToAdd);

            labelNameValue = string.Empty;
        }

        public void RemoveLabel(MudChip chip)
        {
            var labelToDelete = Labels.FirstOrDefault(dto => dto.Name.Equals(chip.Text));

            if (labelToDelete == null)
            {
                return;
            }

            _ = Labels.Remove(labelToDelete);
        }
    }
}
