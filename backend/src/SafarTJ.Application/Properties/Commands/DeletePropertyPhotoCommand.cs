using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Properties.Commands;

public record DeletePropertyPhotoCommand(
    Guid UserId,
    Guid PropertyId,
    Guid PhotoId
) : IRequest;

public class DeletePropertyPhotoCommandHandler : IRequestHandler<DeletePropertyPhotoCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _storage;

    public DeletePropertyPhotoCommandHandler(IApplicationDbContext db, IFileStorageService storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task Handle(DeletePropertyPhotoCommand request, CancellationToken cancellationToken)
    {
        var property = await _db.Properties.FindAsync([request.PropertyId], cancellationToken)
            ?? throw new NotFoundException("Property", request.PropertyId);

        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("PartnerProfile", request.UserId);

        // Security check
        if (property.PartnerId != partner.Id)
        {
            throw new ForbiddenException("You do not own this property.");
        }

        var photo = await _db.PropertyPhotos.FirstOrDefaultAsync(p => p.Id == request.PhotoId && p.PropertyId == request.PropertyId, cancellationToken)
            ?? throw new NotFoundException("PropertyPhoto", request.PhotoId);

        _db.PropertyPhotos.Remove(photo);
        await _storage.DeleteAsync(photo.Url, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
