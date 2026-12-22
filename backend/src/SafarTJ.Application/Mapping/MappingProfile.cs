using AutoMapper;
using NetTopologySuite.Geometries;
using SafarTJ.Application.DTOs;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyListItemDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForMember(d => d.Location, o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.Region != null ? s.Region.NameEn : null))
            .ForMember(d => d.CoverPhotoUrl, o => o.MapFrom(s => s.Photos.FirstOrDefault(p => p.IsCover) != null
                ? s.Photos.First(p => p.IsCover).Url
                : s.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url).FirstOrDefault()));

        CreateMap<Property, PropertyDetailDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForMember(d => d.Description, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Description)))
            .ForMember(d => d.Location, o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.Region != null ? s.Region.NameEn : null))
            .ForMember(d => d.Photos, o => o.MapFrom(s => s.Photos.OrderBy(p => p.SortOrder).ToList()))
            .ForMember(d => d.Amenities, o => o.MapFrom(s => s.PropertyAmenities.Select(pa => pa.Amenity).ToList()));

        CreateMap<PropertyPhoto, PropertyPhotoDto>();

        CreateMap<Amenity, AmenityDto>()
            .ForMember(d => d.NameEn, o => o.MapFrom(s => s.NameEn))
            .ForMember(d => d.NameRu, o => o.MapFrom(s => s.NameRu))
            .ForMember(d => d.NameTj, o => o.MapFrom(s => s.NameTj));

        CreateMap<Tour, TourListItemDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)));

        CreateMap<Tour, TourDetailDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Title)))
            .ForMember(d => d.Description, o => o.MapFrom(s => MultilingualText.FromDictionary(s.Description)));

        CreateMap<TourDeparture, TourDepartureDto>()
            .ForMember(d => d.SeatsAvailable, o => o.MapFrom(s => s.SeatsTotal - s.SeatsBooked));

        CreateMap<TourItineraryDay, TourItineraryDayDto>();

        CreateMap<Booking, BookingDto>();

        CreateMap<Payment, PaymentDto>();

        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.AuthorName, o => o.MapFrom(s => s.Author != null ? s.Author.FirstName + " " + s.Author.LastName : null))
            .ForMember(d => d.PhotoUrls, o => o.MapFrom(s => s.Photos.Select(p => p.Url).ToList()));

        CreateMap<Domain.Entities.Route, RouteListItemDto>();

        CreateMap<Domain.Entities.Route, RouteDetailDto>()
            .ForMember(d => d.Points, o => o.MapFrom(s => s.RoutePoints.OrderBy(p => p.SequenceOrder).ToList()))
            .ForMember(d => d.StatusUpdates, o => o.MapFrom(s => s.StatusUpdates.OrderByDescending(u => u.CreatedAt).ToList()));

        CreateMap<RoutePoint, RoutePointDto>()
            .ForMember(d => d.Geom, o => o.MapFrom(s => s.Geom != null ? new GeoPoint(s.Geom.Y, s.Geom.X) : null));

        CreateMap<RouteStatusUpdate, RouteStatusUpdateDto>();

        CreateMap<Domain.Entities.Location, LocationDto>()
            .ForMember(d => d.Geom, o => o.MapFrom(s => new GeoPoint(s.Geom.Y, s.Geom.X)));

        CreateMap<GbaoPermitApplication, GbaoApplicationDto>();

        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.Roles, o => o.MapFrom(s => s.UserRoles.Select(ur => ur.Role.Code).ToList()));

        CreateMap<PartnerProfile, PartnerProfileDto>();

        CreateMap<Favorite, FavoriteDto>();

        CreateMap<AuditLog, AuditLogDto>()
            .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User != null ? s.User.Email : null));
    }
}
