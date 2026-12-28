using Oficina.Application.Vehicles.Commands.CreateVehicle;
using Oficina.Domain.Customers.Errors;

namespace Oficina.UnitTests.Application.Vehicles.Commands;

public sealed class CreateVehicleCommandValidatorTests
{

    private readonly CreateVehicleCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_ReturnsSuccess()
    {
        Assert.True(_validator.Validate(Command()).IsValid);
    }

    [Fact]
    public void Validate_InvalidPlate_ReturnsInvalidPlateError()
    {
        var failure = Assert.Single(_validator.Validate(Command() with { Plate = "111-BBBB" }).Errors);
        Assert.Equal(failure.ErrorCode, VehicleErrors.InvalidLicensePlate.Code);
    }

    [Fact]
    public void Validate_InvalidVehicleYear_ReturnsInvalidVehicleYearError()
    {
        var failure = Assert.Single(_validator.Validate(Command() with { Year = 1800 }).Errors);
        Assert.Equal(failure.ErrorCode, VehicleErrors.InvalidYear.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingBrand_ReturnsInvalidBrandError(string? brand)
    {
        var failure = Assert.Single(_validator.Validate(Command() with { Brand = brand! }).Errors);
        Assert.Equal(VehicleErrors.InvalidBrand.Code, failure.ErrorCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingModel_ReturnsInvalidModelError(string? model)
    {
        var failure = Assert.Single(_validator.Validate(Command() with { Model = model! }).Errors);
        Assert.Equal(VehicleErrors.InvalidModel.Code, failure.ErrorCode);
    }

    private static CreateVehicleCommand Command() =>
        new CreateVehicleCommand(Guid.NewGuid(),
            VehicleTestData.LicensePlate().Value,
            VehicleTestData.brand,
            VehicleTestData.model,
            VehicleTestData.VehicleYear().Value
    );

}
