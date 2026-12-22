using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Users.Commands;

public record AddFavoriteCommand(
    Guid UserId,
    Guid? PropertyId,
    Guid? TourId
) : IRequest<FavoriteDto>;

public class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, FavoriteDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public AddFavoriteCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<FavoriteDto> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        if (request.PropertyId is null && request.TourId is null)
        {
            throw new Domain.Exceptions.ValidationException("propertyId", "Either propertyId or tourId is required.");
        }

        var existing = await _db.Favorites.FirstOrDefaultAsync(
            f => f.UserId == request.UserId && f.PropertyId == request.PropertyId && f.TourId == request.TourId, cancellationToken);

        if (existing is not null)
        {
            throw new ConflictException("Already in favorites.");
        }

        var fav = new Favorite { UserId = request.UserId, PropertyId = request.PropertyId, TourId = request.TourId };
        _db.Favorites.Add(fav);
        await _db.SaveChangesAsync(cancellationToken);

        return _mapper.Map<FavoriteDto>(fav);
    }
}
