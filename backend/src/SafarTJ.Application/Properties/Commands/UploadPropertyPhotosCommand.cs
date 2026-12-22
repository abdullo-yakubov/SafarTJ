using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Common.Helpers;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Properties.Commands;

public record UploadPropertyPhotosCommand(
    Guid UserId,
    Guid PropertyId,
    IFormFileCollection Files
) : IRequest<List<PropertyPhotoDto>>;

public class UploadPropertyPhotosCommandHandler : IRequestHandler<UploadPropertyPhotosCommand, List<PropertyPhotoDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _storage;

    public UploadPropertyPhotosCommandHandler(IApplicationDbContext db, IFileStorageService storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<List<PropertyPhotoDto>> Handle(UploadPropertyPhotosCommand request, CancellationToken cancellationToken)
    {
        var property = await _db.Properties.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == request.PropertyId, cancellationToken)
            ?? throw new NotFoundException("Property", request.PropertyId);

        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("PartnerProfile", request.UserId);

        // Security check: Only owner of the property can upload photos
        if (property.PartnerId != partner.Id)
        {
            throw new ForbiddenException("You do not own this property.");
        }

        if (property.Photos.Count + request.Files.Count > 20)
        {
            throw new BusinessRuleException("Maximum 20 photos per property.");
        }

        foreach (var file in request.Files)
        {
            // SECURE AUDIT: Validate mime type, size, extension and generate a randomized safe filename.
            var safeName = FileUploadValidator.ValidateAndGenerateName(file.FileName, file.ContentType, file.Length);

            await using var stream = file.OpenReadStream();
            var url = await _storage.UploadAsync(stream, safeName, file.ContentType, $"properties/{request.PropertyId}", cancellationToken);

            property.Photos.Add(new PropertyPhoto
            {
                PropertyId = property.Id,
                Url = url,
                SortOrder = (short)property.Photos.Count,
                IsCover = property.Photos.Count == 0
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return property.Photos.Select(p => new PropertyPhotoDto(p.Id, p.Url, p.SortOrder, p.IsCover)).ToList();
    }
}
