// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microting.EntityFrameworkCore.MySql.Infrastructure;

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Factories;

public class ItemsPlanningPnContextFactory : IDesignTimeDbContextFactory<ItemsPlanningPnDbContext>
{
    public ItemsPlanningPnDbContext CreateDbContext(string[] args)
    {
        var defaultCs = "Server = localhost; port = 3306; Database = items-planning-pn; user = root; password = secretpassword;Convert Zero Datetime = true;";
        var optionsBuilder = new DbContextOptionsBuilder<ItemsPlanningPnDbContext>();

        optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
            ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)), mySqlOptionsAction: builder =>
        {
            builder.EnableRetryOnFailure();
        });
        //optionsBuilder.UseLazyLoadingProxies(true);

        return new ItemsPlanningPnDbContext(optionsBuilder.Options);
        // dotnet ef migrations add InitialCreate --project Microting.ItemsPlanningBase --startup-project DBMigrator
    }
}