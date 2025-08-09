using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class ServiceRecordBuilder : NopEntityBuilder<ServiceRecord>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(ServiceRecord.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(ServiceRecord.VehicleId)).AsInt32().NotNullable()
        .WithColumn(nameof(ServiceRecord.ServiceCenterId)).AsInt32().NotNullable()
        .WithColumn(nameof(ServiceRecord.ServicePersonnelId)).AsInt32().Nullable()
        .WithColumn(nameof(ServiceRecord.TagId)).AsInt32().Nullable()
        .WithColumn(nameof(ServiceRecord.OdometerKm)).AsInt32().Nullable()
        .WithColumn(nameof(ServiceRecord.Summary)).AsString(1024).Nullable()
        .WithColumn(nameof(ServiceRecord.TotalCost)).AsDecimal(18, 2).Nullable()
        .WithColumn(nameof(ServiceRecord.CurrencyCode)).AsString(16).Nullable()
        .WithColumn(nameof(ServiceRecord.PerformedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(ServiceRecord.IsLocked)).AsBoolean().NotNullable()
        .WithColumn(nameof(ServiceRecord.CreatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(ServiceRecord.UpdatedOnUtc)).AsDateTime().NotNullable();
    }
}