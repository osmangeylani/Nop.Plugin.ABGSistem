using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Migrations;

[NopMigration("2025/01/05 00:00:00", "ABGSistem.002 Service & record tables", MigrationProcessType.Update)]
public class AbgSistem002_AddServiceAndRecordTables : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<ServiceCenter>();
        Create.TableFor<ServicePersonnel>();
        Create.TableFor<ServiceRecord>();
        Create.TableFor<ServiceRecordDetail>();
        Create.TableFor<VehicleReminder>();
        Create.Index().OnTable(nameof(ServiceCenter)).OnColumn(nameof(ServiceCenter.IsActive)).Ascending();
        Create.Index().OnTable(nameof(ServicePersonnel)).OnColumn(nameof(ServicePersonnel.ServiceCenterId)).Ascending();
        Create.Index().OnTable(nameof(ServiceRecord)).OnColumn(nameof(ServiceRecord.VehicleId)).Ascending();
        Create.Index().OnTable(nameof(ServiceRecord)).OnColumn(nameof(ServiceRecord.ServiceCenterId)).Ascending();
        Create.Index().OnTable(nameof(ServiceRecordDetail)).OnColumn(nameof(ServiceRecordDetail.ServiceRecordId)).Ascending();
        Create.Index().OnTable(nameof(VehicleReminder)).OnColumn(nameof(VehicleReminder.VehicleId)).Ascending();
        Create.Index().OnTable(nameof(VehicleReminder)).OnColumn(nameof(VehicleReminder.CustomerId)).Ascending();

    }
}