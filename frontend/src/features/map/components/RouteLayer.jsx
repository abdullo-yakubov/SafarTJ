import { useEffect } from 'react';

export default function RouteLayer({ map, route }) {
  useEffect(() => {
    if (!map || !route?.points?.length) return;

    const sourceId = `route-${route.id}`;
    const layerId = `route-line-${route.id}`;

    const geojson = {
      type: 'Feature',
      geometry: {
        type: 'LineString',
        coordinates: route.points.map((p) => [p.lng, p.lat]),
      },
    };

    const onLoad = () => {
      if (!map.getSource(sourceId)) {
        map.addSource(sourceId, { type: 'geojson', data: geojson });
        map.addLayer({
          id: layerId,
          type: 'line',
          source: sourceId,
          layout: { 'line-join': 'round', 'line-cap': 'round' },
          paint: { 'line-color': '#1a6b4a', 'line-width': 3 },
        });
      }
    };

    if (map.isStyleLoaded()) onLoad();
    else map.on('load', onLoad);

    return () => {
      if (map.getLayer(layerId)) map.removeLayer(layerId);
      if (map.getSource(sourceId)) map.removeSource(sourceId);
    };
  }, [map, route]);

  return null;
}
