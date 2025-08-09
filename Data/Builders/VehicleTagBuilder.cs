using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class VehicleTagBuilder : NopEntityBuilder<VehicleTag>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(VehicleTag.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(VehicleTag.PublicToken)).AsString(64).NotNullable()
        .WithColumn(nameof(VehicleTag.SecretHash)).AsString(256).Nullable()
        .WithColumn(nameof(VehicleTag.CustomerId)).AsInt32().Nullable()
        .WithColumn(nameof(VehicleTag.VehicleId)).AsInt32().Nullable()
        .WithColumn(nameof(VehicleTag.Status)).AsInt32().NotNullable()
        .WithColumn(nameof(VehicleTag.CreatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(VehicleTag.ActivatedOnUtc)).AsDateTime().Nullable()
        .WithColumn(nameof(VehicleTag.LastScanOnUtc)).AsDateTime().Nullable()
        .WithColumn(nameof(VehicleTag.Notes)).AsString(int.MaxValue).Nullable();
    }
}