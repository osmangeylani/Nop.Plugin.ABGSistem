using FluentMigrator;
using Nop.Data.Migrations;

namespace Nop.Plugin.ABGSistem.Data.Migrations;

[NopMigration("2025/01/10 00:00:00", "ABGSistem.003 Foreign Keys", MigrationProcessType.Update)]
public class AbgSistem003_AddForeignKeys : Migration
{
    public override void Up()
    {
        // Varsa önce duplicate kontrolü yapman gerekebilir; basit senaryoda yok varsayıyoruz.
        Create.ForeignKey("FK_VehicleTag_Customer")
          .FromTable("VehicleTag").ForeignColumn("CustomerId")
          .ToTable("Customer").PrimaryColumn("Id");

        Create.ForeignKey("FK_VehicleTag_Vehicle")
          .FromTable("VehicleTag").ForeignColumn("VehicleId")
          .ToTable("Vehicle").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServiceRecord_Vehicle")
          .FromTable("ServiceRecord").ForeignColumn("VehicleId")
          .ToTable("Vehicle").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServiceRecord_Tag")
          .FromTable("ServiceRecord").ForeignColumn("TagId")
          .ToTable("VehicleTag").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServiceRecord_ServiceCenter")
          .FromTable("ServiceRecord").ForeignColumn("ServiceCenterId")
          .ToTable("ServiceCenter").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServiceRecord_Personnel")
          .FromTable("ServiceRecord").ForeignColumn("ServicePersonnelId")
          .ToTable("ServicePersonnel").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServiceRecordDetail_Record")
          .FromTable("ServiceRecordDetail").ForeignColumn("ServiceRecordId")
          .ToTable("ServiceRecord").PrimaryColumn("Id");

        Create.ForeignKey("FK_VehicleReminder_Vehicle")
          .FromTable("VehicleReminder").ForeignColumn("VehicleId")
          .ToTable("Vehicle").PrimaryColumn("Id");

        Create.ForeignKey("FK_VehicleReminder_Customer")
          .FromTable("VehicleReminder").ForeignColumn("CustomerId")
          .ToTable("Customer").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServicePersonnel_Customer")
          .FromTable("ServicePersonnel").ForeignColumn("CustomerId")
          .ToTable("Customer").PrimaryColumn("Id");

        Create.ForeignKey("FK_ServicePersonnel_ServiceCenter")
          .FromTable("ServicePersonnel").ForeignColumn("ServiceCenterId")
          .ToTable("ServiceCenter").PrimaryColumn("Id");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_VehicleTag_Customer").OnTable("VehicleTag");
        Delete.ForeignKey("FK_VehicleTag_Vehicle").OnTable("VehicleTag");
        Delete.ForeignKey("FK_ServiceRecord_Vehicle").OnTable("ServiceRecord");
        Delete.ForeignKey("FK_ServiceRecord_Tag").OnTable("ServiceRecord");
        Delete.ForeignKey("FK_ServiceRecord_ServiceCenter").OnTable("ServiceRecord");
        Delete.ForeignKey("FK_ServiceRecord_Personnel").OnTable("ServiceRecord");
        Delete.ForeignKey("FK_ServiceRecordDetail_Record").OnTable("ServiceRecordDetail");
        Delete.ForeignKey("FK_VehicleReminder_Vehicle").OnTable("VehicleReminder");
        Delete.ForeignKey("FK_VehicleReminder_Customer").OnTable("VehicleReminder");
        Delete.ForeignKey("FK_ServicePersonnel_Customer").OnTable("ServicePersonnel");
        Delete.ForeignKey("FK_ServicePersonnel_ServiceCenter").OnTable("ServicePersonnel");
    }
}