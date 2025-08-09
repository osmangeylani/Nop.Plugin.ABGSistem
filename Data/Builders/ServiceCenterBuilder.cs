using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class ServiceCenterBuilder : NopEntityBuilder<ServiceCenter>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(ServiceCenter.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(ServiceCenter.Name)).AsString(128).NotNullable()
        .WithColumn(nameof(ServiceCenter.Description)).AsString(int.MaxValue).Nullable()
        .WithColumn(nameof(ServiceCenter.TaxNumber)).AsString(64).Nullable()
        .WithColumn(nameof(ServiceCenter.Phone)).AsString(64).Nullable()
        .WithColumn(nameof(ServiceCenter.Email)).AsString(256).Nullable()
        .WithColumn(nameof(ServiceCenter.Website)).AsString(256).Nullable()
        .WithColumn(nameof(ServiceCenter.AddressLine)).AsString(512).Nullable()
        .WithColumn(nameof(ServiceCenter.City)).AsString(128).Nullable()
        .WithColumn(nameof(ServiceCenter.State)).AsString(128).Nullable()
        .WithColumn(nameof(ServiceCenter.CountryId)).AsInt32().Nullable()
        .WithColumn(nameof(ServiceCenter.PostalCode)).AsString(32).Nullable()
        .WithColumn(nameof(ServiceCenter.Latitude)).AsDecimal(18, 8).Nullable()
        .WithColumn(nameof(ServiceCenter.Longitude)).AsDecimal(18, 8).Nullable()
        .WithColumn(nameof(ServiceCenter.IsActive)).AsBoolean().NotNullable()
        .WithColumn(nameof(ServiceCenter.CreatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(ServiceCenter.UpdatedOnUtc)).AsDateTime().NotNullable();
    }
}