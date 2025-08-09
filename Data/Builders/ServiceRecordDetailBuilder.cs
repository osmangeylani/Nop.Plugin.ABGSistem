using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class ServiceRecordDetailBuilder : NopEntityBuilder<ServiceRecordDetail>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(ServiceRecordDetail.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(ServiceRecordDetail.ServiceRecordId)).AsInt32().NotNullable()
        .WithColumn(nameof(ServiceRecordDetail.Key)).AsString(128).NotNullable()
        .WithColumn(nameof(ServiceRecordDetail.Value)).AsString(int.MaxValue).Nullable()
        .WithColumn(nameof(ServiceRecordDetail.DataType)).AsString(32).Nullable()
        .WithColumn(nameof(ServiceRecordDetail.Unit)).AsString(32).Nullable()
        .WithColumn(nameof(ServiceRecordDetail.SortOrder)).AsInt32().NotNullable();
    }
}