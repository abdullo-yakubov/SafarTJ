using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Tours.Queries;

public record GetTourDetailQuery(
    Guid Id
) : IRequest<TourDetailDto>;

public class GetTourDetailQueryHandler : IRequestHandler<GetTourDetailQuery, TourDetailDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetTourDetailQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<TourDetailDto> Handle(GetTourDetailQuery request, CancellationToken cancellationToken)
    {
        var tour = await _db.Tours
            .Include(t => t.Departures)
            .Include(t => t.ItineraryDays)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Tour", request.Id);

        return _mapper.Map<TourDetailDto>(tour);
    }
}
