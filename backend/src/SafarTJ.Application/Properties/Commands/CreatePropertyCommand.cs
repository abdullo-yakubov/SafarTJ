using MediatR;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Properties.Commands;

public record CreatePropertyCommand(
    Guid UserId,
    string Type,
    MultilingualText Title,
    MultilingualText Description,
    short? RegionId,
    double Lat,
    double Lng,
    string? AddressText,
    decimal PricePerNight,
    string Currency,
    short Capacity,
    short MinNights,
    string CancellationPolicy,
    IList<short>? AmenityIds
) : IRequest<Guid>;

public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, Guid>
{
    private readonly IApplicationDbContext _db;

    public CreatePropertyCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
    {
        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("PartnerProfile", request.UserId);

        var geom = new Point(request.Lng, request.Lat) { SRID = 4326 };
        var property = new Property
        {
            PartnerId = partner.Id,
            Type = request.Type,
            Title = request.Title.ToDictionary(),
            Description = request.Description.ToDictionary(),
            RegionId = request.RegionId,
            Geom = geom,
            AddressText = request.AddressText,
            PricePerNight = request.PricePerNight,
            Currency = request.Currency,
            Capacity = request.Capacity,
            MinNights = request.MinNights,
            CancellationPolicy = request.CancellationPolicy,
            Status = PropertyStatus.Draft
        };
        _db.Properties.Add(property);

        if (request.AmenityIds is { Count: > 0 })
        {
            foreach (var aid in request.AmenityIds)
            {
                _db.PropertyAmenities.Add(new PropertyAmenity { PropertyId = property.Id, AmenityId = aid });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return property.Id;
    }
}
