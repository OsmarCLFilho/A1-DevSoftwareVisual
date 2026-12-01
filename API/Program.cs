using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsAny", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MapGet("/", () => "Osmar Cardoso Lopes Filho");

//ENDPOINTS DE CHAMADO
//GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

//POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

//PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{
    var chamado = ctx.Chamados.Find(id);
    if (chamado == null)
    {
        return Results.NotFound("Id fornecido não encontrado");
    }

    switch (chamado.Status)
    {
        case ("Aberto"):
        {
            chamado.Status = "Em atendimento";
            break;
        }
        case ("Em atendimento"):
        {
            chamado.Status = "Resolvido";
            break;
        }
    }

    ctx.SaveChanges();

    return Results.Ok("Chamado atualizado");
});

//GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    var chamadosAbertos = ctx.Chamados.Where((Chamado c) =>
            c.Status == "Aberto" || c.Status == "Em atendimento"
            );

    if (chamadosAbertos.Any())
    {
        return Results.Ok(chamadosAbertos.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");

});

//GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
  var chamadosFechados = ctx.Chamados.Where((Chamado c) =>
            c.Status == "Resolvido"
            );

    if (chamadosFechados.Any())
    {
        return Results.Ok(chamadosFechados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

app.UseCors("CorsAny");
app.Run();
