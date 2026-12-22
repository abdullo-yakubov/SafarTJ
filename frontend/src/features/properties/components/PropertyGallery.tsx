import React, { useState } from 'react';
import { Modal } from '../../../shared/ui/Modal';
import { ChevronLeft, ChevronRight, Image } from 'lucide-react';
import { Photo } from '../../../shared/api/types';

interface PropertyGalleryProps {
  photos?: Photo[];
}

export const PropertyGallery: React.FC<PropertyGalleryProps> = ({ photos = [] }) => {
  const [lightboxOpen, setLightboxOpen] = useState(false);
  const [current, setCurrent] = useState(0);

  const cover = photos.find((p) => p.isCover) || photos[0];
  const all = photos;

  if (!all.length) return (
    <div className="h-64 rounded-[24px] bg-gray-50 border border-dashed border-gray-200 flex flex-col items-center justify-center gap-2 text-gray-400">
      <Image size={32} strokeWidth={1.5} />
      <span className="text-sm font-semibold">Нет доступных фотографий</span>
    </div>
  );

  const prev = () => setCurrent((c) => (c - 1 + all.length) % all.length);
  const next = () => setCurrent((c) => (c + 1) % all.length);

  return (
    <>
      <div className="grid grid-cols-1 gap-3 md:grid-cols-4 md:grid-rows-2 rounded-[24px] overflow-hidden shadow-premium">
        <div className="md:col-span-3 md:row-span-2 overflow-hidden aspect-[16/10] md:aspect-auto">
          <img
            src={cover?.url}
            alt="Главное фото"
            className="h-full w-full cursor-pointer object-cover hover:scale-[1.01] transition-transform duration-500 md:h-96"
            onClick={() => { setCurrent(0); setLightboxOpen(true); }}
          />
        </div>
        {all.slice(1, 5).map((photo, i) => (
          <div key={photo.url + i} className="hidden md:block overflow-hidden h-44">
            <img
              src={photo.url}
              alt={`Фото ${i + 2}`}
              className="h-full w-full cursor-pointer object-cover hover:scale-105 hover:opacity-95 transition-all duration-300"
              onClick={() => { setCurrent(i + 1); setLightboxOpen(true); }}
            />
          </div>
        ))}
      </div>

      <Modal isOpen={lightboxOpen} onClose={() => setLightboxOpen(false)} size="xl" title={`Просмотр галереи (${current + 1} из ${all.length})`}>
        <div className="relative flex items-center justify-center bg-gray-950 rounded-2xl overflow-hidden py-10 px-4 min-h-[400px]">
          <img src={all[current]?.url} alt={`Фото ${current + 1}`} className="max-h-[60vh] max-w-full object-contain rounded-lg shadow-2xl" />
          {all.length > 1 && (
            <>
              <button onClick={prev} className="absolute left-4 rounded-full bg-black/40 backdrop-blur-md border border-white/10 p-2.5 text-white hover:bg-black/60 transition-colors cursor-pointer">
                <ChevronLeft size={20} strokeWidth={2.5} />
              </button>
              <button onClick={next} className="absolute right-4 rounded-full bg-black/40 backdrop-blur-md border border-white/10 p-2.5 text-white hover:bg-black/60 transition-colors cursor-pointer">
                <ChevronRight size={20} strokeWidth={2.5} />
              </button>
            </>
          )}
        </div>
      </Modal>
    </>
  );
};

export default PropertyGallery;
