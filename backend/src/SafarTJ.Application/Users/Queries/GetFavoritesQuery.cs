using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Application.Users.Queries;

public record GetFavoritesQuery(
    Guid UserId
) : IRequest<List<FavoriteDto>>;

public class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, List<FavoriteDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetFavoritesQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<FavoriteDto>> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
    {
        var favs = await _db.Favorites
            .AsNoTracking()
            .Where(f => f.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<FavoriteDto>>(favs);
    }
}
