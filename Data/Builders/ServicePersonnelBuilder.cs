using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class ServicePersonnelBuilder : NopEntityBuilder<ServicePersonnel>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(ServicePersonnel.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(ServicePersonnel.CustomerId)).AsInt32().NotNullable()
        .WithColumn(nameof(ServicePersonnel.ServiceCenterId)).AsInt32().NotNullable()
        .WithColumn(nameof(ServicePersonnel.IsActive)).AsBoolean().NotNullable()
        .WithColumn(nameof(ServicePersonnel.DisplayName)).AsString(128).Nullable()
        .WithColumn(nameof(ServicePersonnel.Phone)).AsString(64).Nullable()
        .WithColumn(nameof(ServicePersonnel.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}