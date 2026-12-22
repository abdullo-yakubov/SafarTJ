using MediatR;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Properties.Commands;

public record UpdatePropertyCommand(
    Guid UserId,
    Guid PropertyId,
    string? Type,
    MultilingualText? Title,
    MultilingualText? Description,
    short? RegionId,
    double? Lat,
    double? Lng,
    string? AddressText,
    decimal? PricePerNight,
    string? Currency,
    short? Capacity,
    short? MinNights,
    string? CancellationPolicy
) : IRequest;

public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand>
{
    private readonly IApplicationDbContext _db;

    public UpdatePropertyCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = await _db.Properties.FindAsync([request.PropertyId], cancellationToken)
            ?? throw new NotFoundException("Property", request.PropertyId);

        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("PartnerProfile", request.UserId);

        // Security check: Only owner of the property can update it
        if (property.PartnerId != partner.Id)
        {
            throw new ForbiddenException("You do not own this property.");
        }

        if (request.Type != null) property.Type = request.Type;
        if (request.Title != null) property.Title = request.Title.ToDictionary();
        if (request.Description != null) property.Description = request.Description.ToDictionary();
        if (request.RegionId.HasValue) property.RegionId = request.RegionId;
        if (request.Lat.HasValue && request.Lng.HasValue)
        {
            property.Geom = new Point(request.Lng.Value, request.Lat.Value) { SRID = 4326 };
        }
        if (request.AddressText != null) property.AddressText = request.AddressText;
        if (request.PricePerNight.HasValue) property.PricePerNight = request.PricePerNight.Value;
        if (request.Currency != null) property.Currency = request.Currency;
        if (request.Capacity.HasValue) property.Capacity = request.Capacity.Value;
        if (request.MinNights.HasValue) property.MinNights = request.MinNights.Value;
        if (request.CancellationPolicy != null) property.CancellationPolicy = request.CancellationPolicy;
        property.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
    }
}
