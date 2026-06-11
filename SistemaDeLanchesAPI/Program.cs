using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SistemaDeLanchesAPI.Data;
using SistemaDeLanchesAPI.Models;

var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite("Data Source=lanches.db"));
    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.ReferenceHandler = 
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

    var app = builder.Build();

    app.MapGet("/categorias", async (AppDbContext db) =>
    {  
        return await db.Categorias.ToListAsync();
    });

    app.MapPost("/categorias", async (Categoria categoria, AppDbContext db) =>
    {   
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();
        return Results.Created($"/categorias/{categoria.Id}", categoria);
    });


    app.MapPut("/categorias/{id}", async (
        int id,
        Categoria dados,
        AppDbContext db) =>
    {
        var categoria = await db.Categorias.FindAsync(id);
        if (categoria == null)
            return Results.NotFound();
        categoria.Nome = dados.Nome;
        await db.SaveChangesAsync();
        return Results.Ok(categoria);
    });


    app.MapDelete("/categorias/{id}", async (
        int id,
        AppDbContext db) =>
    {
        var categoria = await db.Categorias.FindAsync(id);
        if (categoria == null)
            return Results.NotFound();
        db.Categorias.Remove(categoria);
        await db.SaveChangesAsync();
        return Results.Ok();
    });


    app.MapGet("/categorias/{id}", async (int id, AppDbContext db) =>
    {
        var categoria = await db.Categorias.FindAsync(id);
        return categoria is null
            ? Results.NotFound()
            : Results.Ok(categoria);
    });


    app.MapGet("/lanches", async (AppDbContext db) =>
    {
        return await db.Lanches
            .Include(l => l.Categoria)
            .ToListAsync();
    });


    app.MapGet("/lanches/{id}", async (int id, AppDbContext db) =>
    {
        var lanche = await db.Lanches
            .Include(l => l.Categoria)
            .FirstOrDefaultAsync(l => l.Id == id);
        return lanche is null
            ? Results.NotFound()
            : Results.Ok(lanche);
    });


    app.MapPost("/lanches", async (Lanche lanche, AppDbContext db) =>
    {
        if (lanche.Preco <= 0)
            return Results.BadRequest("Preço deve ser maior que zero.");
        db.Lanches.Add(lanche);
        await db.SaveChangesAsync();
        return Results.Created($"/lanches/{lanche.Id}", lanche);
    });


    app.MapPut("/lanches/{id}", async (
        int id,
        Lanche dados,
        AppDbContext db) =>
    {
        var lanche = await db.Lanches.FindAsync(id);
        if (lanche == null)
            return Results.NotFound();
        lanche.Nome = dados.Nome;
        lanche.Preco = dados.Preco;
        lanche.CategoriaId = dados.CategoriaId;
        await db.SaveChangesAsync();
        return Results.Ok(lanche);
    });


    app.MapDelete("/lanches/{id}", async (
        int id,
        AppDbContext db) =>
    {
        var lanche = await db.Lanches.FindAsync(id);
        if (lanche == null)
            return Results.NotFound();
        db.Lanches.Remove(lanche);
        await db.SaveChangesAsync();
        return Results.Ok();
    });
app.Run();