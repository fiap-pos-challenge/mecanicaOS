using Microsoft.EntityFrameworkCore;
using Oficina.Domain.Customers.Entities;
using Oficina.Domain.Customers.Repositories;
using Oficina.Domain.Customers.ValueObjects;
using Oficina.Infrastructure.Persistence;

namespace Oficina.Infrastructure.Repositories.Customers;

public sealed class VehicleRepository(OficinaDbContext context) : IVehicleRepository
{
    public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Vehicles.SingleOrDefaultAsync(vehicle => vehicle.Id == id, cancellationToken);

    public Task<bool> AnyForCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        context.Vehicles.AnyAsync(vehicle => vehicle.CustomerId == customerId, cancellationToken);

    public Task<Vehicle?> GetByLicensePlateAsync(LicensePlate licensePlate, CancellationToken cancellationToken) =>
        context.Vehicles.SingleOrDefaultAsync(vehicle => vehicle.LicensePlate == licensePlate, cancellationToken);

    public Task<bool> LicensePlateExistsIncludingDeletedAsync(LicensePlate licensePlate, CancellationToken cancellationToken) =>
        context.Vehicles.IgnoreQueryFilters().AnyAsync(vehicle => vehicle.LicensePlate == licensePlate, cancellationToken);

    public void Add(Vehicle vehicle) => context.Vehicles.Add(vehicle);

    public void Remove(Vehicle vehicle) => context.Vehicles.Remove(vehicle);
}
