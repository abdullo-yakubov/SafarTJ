using AutoMapper;
using NetTopologySuite.Geometries;
using SafarTJ.Application.DTOs;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // The DTOs are positional records, so AutoMapper builds them through their constructor.
        // A constructor parameter that has no same-named source member must be configured with
        // ForCtorParam: ForMember only sets properties after construction, and without it
        // AutoMapper finds no usable constructor and throws at runtime (HTTP 500).
        CreateMap<Property, PropertyListItemDto>()
            .ForCtorParam(nameof(PropertyListItemDto.Title), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForCtorParam(nameof(PropertyListItemDto.Location), o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null))
            .ForCtorParam(nameof(PropertyListItemDto.RegionName), o => o.MapFrom(s => s.Region != null ? s.Region.NameEn : null))
            .ForCtorParam(nameof(PropertyListItemDto.CoverPhotoUrl), o => o.MapFrom(s => s.Photos.FirstOrDefault(p => p.IsCover) != null
                ? s.Photos.First(p => p.IsCover).Url
                : s.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).FirstOrDefault()));

        CreateMap<Property, PropertyDetailDto>()
            .ForCtorParam(nameof(PropertyDetailDto.Title), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForCtorParam(nameof(PropertyDetailDto.Description), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Description)))
            .ForCtorParam(nameof(PropertyDetailDto.Location), o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null))
            .ForCtorParam(nameof(PropertyDetailDto.RegionName), o => o.MapFrom(s => s.Region != null ? s.Region.NameEn : null))
            .ForCtorParam(nameof(PropertyDetailDto.Photos), o => o.MapFrom(s => s.Photos.OrderBy(p => p.SortOrder).ToList()))
            .ForCtorParam(nameof(PropertyDetailDto.Amenities), o => o.MapFrom(s => s.PropertyAmenities.Select(pa => pa.Amenity).ToList()));

        CreateMap<PropertyPhoto, PropertyPhotoDto>();

        CreateMap<Amenity, AmenityDto>()
            .ForMember(d => d.NameEn, o => o.MapFrom(s => s.NameEn))
            .ForMember(d => d.NameRu, o => o.MapFrom(s => s.NameRu))
            .ForMember(d => d.NameTj, o => o.MapFrom(s => s.NameTj));

        CreateMap<Tour, TourListItemDto>()
            .ForCtorParam(nameof(TourListItemDto.Title), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)));

        CreateMap<Tour, TourDetailDto>()
            .ForCtorParam(nameof(TourDetailDto.Title), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForCtorParam(nameof(TourDetailDto.Description), o => o.MapFrom(s => MultilingualText.FromDictionary(s.Description)));

        CreateMap<TourDeparture, TourDepartureDto>()
            .ForCtorParam(nameof(TourDepartureDto.SeatsAvailable), o => o.MapFrom(s => s.SeatsTotal - s.SeatsBooked));

        CreateMap<TourItineraryDay, TourItineraryDayDto>();

        CreateMap<Booking, BookingDto>();

        CreateMap<Payment, PaymentDto>();

        CreateMap<Review, ReviewDto>()
            .ForCtorParam(nameof(ReviewDto.AuthorName), o => o.MapFrom(s => s.Author != null ? s.Author.FirstName + " " + s.Author.LastName : null))
            .ForCtorParam(nameof(ReviewDto.PhotoUrls), o => o.MapFrom(s => s.Photos.Select(p => p.Url).ToList()));

        CreateMap<Domain.Entities.Route, RouteListItemDto>();

        CreateMap<Domain.Entities.Route, RouteDetailDto>()
            .ForCtorParam(nameof(RouteDetailDto.Points), o => o.MapFrom(s => s.RoutePoints.OrderBy(p => p.SequenceOrder).ToList()))
            .ForCtorParam(nameof(RouteDetailDto.StatusUpdates), o => o.MapFrom(s => s.StatusUpdates.OrderByDescending(u => u.CreatedAt).ToList()));

        CreateMap<RoutePoint, RoutePointDto>()
            .ForCtorParam(nameof(RoutePointDto.Geom), o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null));

        CreateMap<RouteStatusUpdate, RouteStatusUpdateDto>();

        CreateMap<Domain.Entities.Location, LocationDto>()
            .ForCtorParam(nameof(LocationDto.Geom), o => o.MapFrom(s => new GeoPoint(s.Geom.Y, s.Geom.X)));

        CreateMap<GbaoPermitApplication, GbaoApplicationDto>();

        CreateMap<User, UserProfileDto>()
            .ForCtorParam(nameof(UserProfileDto.Roles), o => o.MapFrom(s => s.UserRoles.Select(ur => ur.Role.Code).ToList()));

        CreateMap<PartnerProfile, PartnerProfileDto>();

        CreateMap<Favorite, FavoriteDto>();

        CreateMap<AuditLog, AuditLogDto>()
            .ForCtorParam(nameof(AuditLogDto.UserEmail), o => o.MapFrom(s => s.User != null ? s.User.Email : null));
    }
}
