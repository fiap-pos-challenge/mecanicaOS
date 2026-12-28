using MediatR;
using Oficina.Application.Abstractions.Persistence;
using Oficina.Application.Vehicles.Dtos;
using Oficina.Application.Vehicles.Mappers;
using Oficina.Domain.Common.Results;
using Oficina.Domain.Customers.Entities;
using Oficina.Domain.Customers.Errors;
using Oficina.Domain.Customers.Repositories;
using Oficina.Domain.Customers.ValueObjects;

namespace Oficina.Application.Vehicles.Commands.CreateVehicle;

public sealed class CreateVehicleCommandHandler(
    IVehicleRepository vehicles,
    ICustomerRepository customers,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CreateVehicleCommand, Result<VehicleDto>>
{
    public async Task<Result<VehicleDto>> Handle(CreateVehicleCommand command, CancellationToken cancellationToken)
    {
        if (await customers.GetByIdAsync(command.CustomerId, cancellationToken) is null)
        {
            return CustomerErrors.NotFound;
        }

        var licensePlate = LicensePlate.Create(command.Plate);
        var year = VehicleYear.Create(command.Year);
        if ((licensePlate.Error ?? year.Error) is { } invalidData)
        {
            return invalidData;
        }

        if (await vehicles.LicensePlateExistsIncludingDeletedAsync(licensePlate.Value, cancellationToken))
        {
            return VehicleErrors.DuplicateLicensePlate;
        }

        var vehicle = Vehicle.Create(command.CustomerId, licensePlate.Value, command.Brand, command.Model, year.Value, timeProvider.GetUtcNow());
        if (vehicle.Error is { } invalidVehicle)
        {
            return invalidVehicle;
        }

        vehicles.Add(vehicle.Value);
        if ((await unitOfWork.CommitAsync(cancellationToken)).Error is { } commitError)
        {
            return commitError;
        }

        return vehicle.Value.ToDto();
    }
}
