using MediatR;
using Oficina.Application.Common.Pagination;
using Oficina.Application.Vehicles.Dtos;
using Oficina.Application.Vehicles.Mappers;
using Oficina.Domain.Common.Results;

namespace Oficina.Application.Vehicles.Queries.ListVehicles;

public sealed class ListVehiclesQueryHandler(IVehicleQueries queries) : IRequestHandler<ListVehiclesQuery, Result<PagedResult<VehicleDto>>>
{
    public async Task<Result<PagedResult<VehicleDto>>> Handle(ListVehiclesQuery query, CancellationToken cancellationToken)
    {
        var plate = VehicleMapper.ToOptionalLicensePlate(query.Plate);
        if (plate.Error is { } error)
        {
            return error;
        }

        return await queries.ListAsync(new PageRequest(query.Page, query.PageSize), plate.Value, cancellationToken);
    }
}
