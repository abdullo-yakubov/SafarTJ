import React, { useEffect, useRef } from 'react';
import maplibregl from 'maplibre-gl';
import 'maplibre-gl/dist/maplibre-gl.css';

const OSM_STYLE: any = {
  version: 8,
  sources: {
    'osm-tiles': {
      type: 'raster',
      tiles: [
        'https://tile.openstreetmap.org/{z}/{x}/{y}.png'
      ],
      tileSize: 256,
      attribution: '© OpenStreetMap contributors'
    }
  },
  layers: [
    {
      id: 'osm-tiles-layer',
      type: 'raster',
      source: 'osm-tiles',
      minzoom: 0,
      maxzoom: 19
    }
  ]
};

export interface MapMarker {
  lat: number;
  lng: number;
  label?: string;
  description?: string;
}

interface MapViewProps {
  markers?: MapMarker[];
  center?: [number, number];
  zoom?: number;
  style?: any;
  className?: string;
}

export const MapView: React.FC<MapViewProps> = ({
  markers = [],
  center = [68.78, 38.56],
  zoom = 5,
  style,
  className = '',
}) => {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<maplibregl.Map | null>(null);
  const markersRef = useRef<maplibregl.Marker[]>([]);

  useEffect(() => {
    if (!containerRef.current) return;

    mapRef.current = new maplibregl.Map({
      container: containerRef.current,
      style: style || OSM_STYLE,
      center,
      zoom,
    });

    mapRef.current.addControl(new maplibregl.NavigationControl(), 'top-right');

    return () => {
      markersRef.current.forEach((m) => m.remove());
      markersRef.current = [];
      mapRef.current?.remove();
    };
  }, []);

  useEffect(() => {
    if (!mapRef.current) return;

    markersRef.current.forEach((m) => m.remove());
    markersRef.current = [];

    markers.forEach((marker) => {
      const el = document.createElement('div');
      el.className = 'flex h-8 w-8 items-center justify-center rounded-full bg-primary-600 border-2 border-white text-white text-xs font-extrabold shadow-md cursor-pointer hover:scale-110 transition-transform';
      el.innerHTML = '🏔️';
      el.title = marker.label || '';

      const popup = new maplibregl.Popup({ offset: 25 }).setHTML(
        `<div class="p-2"><p class="font-bold text-sm text-gray-800">${marker.label || ''}</p>${marker.description ? `<p class="text-xs text-gray-400 mt-1">${marker.description}</p>` : ''}</div>`
      );

      const m = new maplibregl.Marker({ element: el })
        .setLngLat([marker.lng, marker.lat])
        .setPopup(popup)
        .addTo(mapRef.current!);

      markersRef.current.push(m);
    });
  }, [markers]);

  return (
    <div ref={containerRef} className={`w-full h-full min-h-[256px] rounded-[24px] overflow-hidden ${className}`} />
  );
};

export default MapView;
