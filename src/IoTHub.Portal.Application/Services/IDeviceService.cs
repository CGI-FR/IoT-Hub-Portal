// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Application.Services
{
    public interface IDeviceService<TDto>
        where TDto : IDeviceDetails
    {
        Task<PaginatedResult<DeviceListItem>> GetDevices(
            string? searchText = null,
            bool? searchStatus = null,
            bool? searchState = null,
            int pageSize = 10,
            int pageNumber = 0,
            string[]? orderBy = null,
            Dictionary<string, string>? tags = default,
            List<string>? modelIds = null,
            List<string>? labels = default,
            string? layerId = null);

        Task<TDto> GetDevice(string deviceId);

        Task<bool> CheckIfDeviceExists(string deviceId);

        Task<TDto> CreateDevice(TDto device);

        Task<TDto> UpdateDevice(TDto device);

        Task DeleteDevice(string deviceId);

        Task<DeviceCredentials> GetCredentials(TDto device);

        Task<IEnumerable<LoRaDeviceTelemetryDto>> GetDeviceTelemetry(string deviceId);

        Task ProcessTelemetryEvent(EventData eventMessage);

        Task<IEnumerable<LabelDto>> GetAvailableLabels();
    }
}
