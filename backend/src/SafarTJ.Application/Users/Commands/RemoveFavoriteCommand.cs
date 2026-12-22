using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Users.Commands;

public record RemoveFavoriteCommand(
    Guid UserId,
    Guid FavoriteId
) : IRequest;

public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand>
{
    private readonly IApplicationDbContext _db;

    public RemoveFavoriteCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var fav = await _db.Favorites.FirstOrDefaultAsync(
            f => f.Id == request.FavoriteId && f.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("Favorite", request.FavoriteId);

        _db.Favorites.Remove(fav);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
