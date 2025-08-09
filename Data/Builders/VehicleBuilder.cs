using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class VehicleBuilder : NopEntityBuilder<Vehicle>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(Vehicle.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(Vehicle.CustomerId)).AsInt32().NotNullable()
        .WithColumn(nameof(Vehicle.PlateNumber)).AsString(32).NotNullable()
        .WithColumn(nameof(Vehicle.VIN)).AsString(64).Nullable()
        .WithColumn(nameof(Vehicle.Brand)).AsString(64).NotNullable()
        .WithColumn(nameof(Vehicle.Model)).AsString(64).NotNullable()
        .WithColumn(nameof(Vehicle.ModelYear)).AsInt32().Nullable()
        .WithColumn(nameof(Vehicle.EngineType)).AsString(64).Nullable()
        .WithColumn(nameof(Vehicle.FuelType)).AsString(32).Nullable()
        .WithColumn(nameof(Vehicle.Transmission)).AsString(32).Nullable()
        .WithColumn(nameof(Vehicle.Color)).AsString(32).Nullable()
        .WithColumn(nameof(Vehicle.FirstRegistrationDate)).AsDateTime().Nullable()
        .WithColumn(nameof(Vehicle.OdometerKm)).AsInt32().Nullable()
        .WithColumn(nameof(Vehicle.OdometerUpdatedOnUtc)).AsDateTime().Nullable()
        .WithColumn(nameof(Vehicle.InsuranceExpiryDate)).AsDateTime().Nullable()
        .WithColumn(nameof(Vehicle.InspectionExpiryDate)).AsDateTime().Nullable()
        .WithColumn(nameof(Vehicle.CreatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(Vehicle.UpdatedOnUtc)).AsDateTime().NotNullable();
    }
}