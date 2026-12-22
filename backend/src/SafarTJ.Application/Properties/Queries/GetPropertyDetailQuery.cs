using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Properties.Queries;

public record GetPropertyDetailQuery(
    Guid Id
) : IRequest<PropertyDetailDto>;

public class GetPropertyDetailQueryHandler : IRequestHandler<GetPropertyDetailQuery, PropertyDetailDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetPropertyDetailQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PropertyDetailDto> Handle(GetPropertyDetailQuery request, CancellationToken cancellationToken)
    {
        var prop = await _db.Properties
            .Include(p => p.Photos)
            .Include(p => p.Region)
            .Include(p => p.PropertyAmenities).ThenInclude(pa => pa.Amenity)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Property", request.Id);

        return _mapper.Map<PropertyDetailDto>(prop);
    }
}
