// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Client.Helpers
{
    public static class LayerHelper
    {
        public static HashSet<LayerHash> GetHashsetLayer(List<LayerDto> listLayers)
        {
            var layers = new HashSet<LayerHash>();
            if (listLayers is null) throw new ArgumentNullException(nameof(listLayers));

            foreach (var layer in listLayers)
            {
                if (layer.Father == null)
                {
                    _ = layers.Add(new LayerHash(layer));
                    _ = listLayers.Remove(layer);
                    _ = AddLayers(listLayers, layers.First());
                    break;
                }
            }
            return layers;
        }

        private static List<LayerDto> AddLayers(List<LayerDto> layers, LayerHash currentLayer)
        {
            var listLayers = layers.ToList();
            foreach (var layer in listLayers
                         .Where(x => x.Father == currentLayer.LayerData.Id)
                         .OrderBy(x => x.Name))
            {
                _ = currentLayer.Children.Add(new LayerHash(layer, currentLayer.Level + 1, false));
                _ = layers.Remove(layer);
                listLayers = AddLayers(layers, currentLayer.Children.Last()).ToList();
            }

            return listLayers;
        }
    }
}
