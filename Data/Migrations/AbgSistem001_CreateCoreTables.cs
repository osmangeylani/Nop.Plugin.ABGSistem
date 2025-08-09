using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.ABGSistem.Domain.Entities;

namespace Nop.Plugin.ABGSistem.Data.Migrations;

[NopMigration("2025/01/01 00:00:00", "ABGSistem.001 Core tables", MigrationProcessType.Installation)]
public class AbgSistem001_CreateCoreTables : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<VehicleTag>();
        Create.TableFor<Vehicle>();
        Create.Index()
  .OnTable(nameof(VehicleTag))
  .OnColumn(nameof(VehicleTag.PublicToken)).Ascending()
  .WithOptions().Unique();

        Create.Index()
          .OnTable(nameof(Vehicle))
          .OnColumn(nameof(Vehicle.CustomerId)).Ascending();

        Create.Index()
          .OnTable(nameof(Vehicle))
          .OnColumn(nameof(Vehicle.PlateNumber)).Ascending();
    }
}