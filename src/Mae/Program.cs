using Mae.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

const string DefaultConnectionString = @"Data Source=D:\temp\mae.db";

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddDbContext<MaeDbContext>(ef =>
    {
        ef.UseSqlite(DefaultConnectionString);
    });

var host = builder.Build();
