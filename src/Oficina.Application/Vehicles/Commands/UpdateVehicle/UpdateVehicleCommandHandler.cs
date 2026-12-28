using MediatR;
using Oficina.Application.Abstractions.Persistence;
using Oficina.Application.Vehicles.Dtos;
using Oficina.Application.Vehicles.Mappers;
using Oficina.Domain.Common.Results;
using Oficina.Domain.Customers.Errors;
using Oficina.Domain.Customers.Repositories;
using Oficina.Domain.Customers.ValueObjects;

namespace Oficina.Application.Vehicles.Commands.UpdateVehicle;

public sealed class UpdateVehicleCommandHandler(IVehicleRepository repository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IRequestHandler<UpdateVehicleCommand, Result<VehicleDto>>
{
    public async Task<Result<VehicleDto>> Handle(UpdateVehicleCommand command, CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (vehicle is null)
        {
            return VehicleErrors.NotFound;
        }

        var year = VehicleYear.Create(command.Year);
        if (year.Error is { } invalidYear)
        {
            return invalidYear;
        }

        if (vehicle.ChangeDetails(command.Brand, command.Model, year.Value, timeProvider.GetUtcNow()).Error is { } invalidDetails)
        {
            return invalidDetails;
        }

        if ((await unitOfWork.CommitAsync(cancellationToken)).Error is { } commitError)
        {
            return commitError;
        }

        return vehicle.ToDto();
    }
}
