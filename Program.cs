using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScaffoldingDemo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MyDbContext>(opts =>
{
    opts.UseNpgsql("YOUR CONNECTIONSTRING IN .NET FORMAT");
});

var app = builder.Build();

app.MapGet("/", ([FromServices] MyDbContext ctx) =>
{
    ctx.Sellers.Add(new Seller()
    {
        Id = Guid.NewGuid().ToString(),
        Name = "Bob"
    });
    ctx.SaveChanges();
    return ctx.Sellers.ToList();
});

app.Run();