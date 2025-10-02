using LibraryMvc.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryDbContext>(opt => opt.UseInMemoryDatabase("LibraryDb"));
builder.Services.AddMediatR(typeof(Program).Assembly);

var app = builder.Build();

app.MapGet("/", () => "Library App is running!");

app.MapPost("/books/add", async (LibraryMvc.Commands.AddBookCommand cmd, MediatR.IMediator mediator) =>
{
    var book = await mediator.Send(cmd);
    return Results.Ok(book);
});

app.MapPost("/books/update", async (LibraryMvc.Commands.UpdateBookCommand cmd, MediatR.IMediator mediator) =>
{
    try
    {
        var book = await mediator.Send(cmd);
        return Results.Ok(book);
    }
    catch (Exception ex) { return Results.BadRequest(ex.Message); }
});

app.MapGet("/books", async (MediatR.IMediator mediator) =>
{
    var books = await mediator.Send(new LibraryMvc.Queries.GetBooksQuery());
    return Results.Ok(books);
});

app.Run();
