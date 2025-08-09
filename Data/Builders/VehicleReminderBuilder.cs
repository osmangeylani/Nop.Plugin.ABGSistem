using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Builders;
public class VehicleReminderBuilder : NopEntityBuilder<VehicleReminder>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
        .WithColumn(nameof(VehicleReminder.Id)).AsInt32().PrimaryKey().Identity()
        .WithColumn(nameof(VehicleReminder.VehicleId)).AsInt32().NotNullable()
        .WithColumn(nameof(VehicleReminder.CustomerId)).AsInt32().NotNullable()
        .WithColumn(nameof(VehicleReminder.Title)).AsString(256).NotNullable()
        .WithColumn(nameof(VehicleReminder.Description)).AsString(int.MaxValue).Nullable()
        .WithColumn(nameof(VehicleReminder.ReminderType)).AsInt32().NotNullable()
        .WithColumn(nameof(VehicleReminder.DueDateUtc)).AsDateTime().Nullable()
        .WithColumn(nameof(VehicleReminder.DueOdometerKm)).AsInt32().Nullable()
        .WithColumn(nameof(VehicleReminder.LeadTimeDays)).AsInt32().Nullable()
        .WithColumn(nameof(VehicleReminder.IsActive)).AsBoolean().NotNullable()
        .WithColumn(nameof(VehicleReminder.CreatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(VehicleReminder.UpdatedOnUtc)).AsDateTime().NotNullable()
        .WithColumn(nameof(VehicleReminder.LastNotificationOnUtc)).AsDateTime().Nullable();
    }
}