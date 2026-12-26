using System;
using System.IO;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Client.Factories;

public class DatabaseDesignTimeFactory : IDesignTimeDbContextFactory<DagnysDbContext>
{
    public DagnysDbContext CreateDbContext(string[] args)
    {
        var host = Host.CreateApplicationBuilder();
        host.Configuration.AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

        var connectionString = host.Configuration.GetConnectionString("pgsql");

        var builder = new DbContextOptionsBuilder<DagnysDbContext>();
        builder.UseNpgsql(connectionString);

        return new DagnysDbContext(builder.Options);
    }
}
