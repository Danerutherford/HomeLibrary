using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Server.Models;
using Server.Services;

namespace Server.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/books")
                       .WithTags("Books");

        group.MapGet("/", GetAllBooks);
        group.MapGet("/{id}", GetBookById);
        group.MapPost("/", CreateBook);
        group.MapPut("/{id}", UpdateBook);
        group.MapDelete("/{id}", DeleteBook);

    }

    private static async Task<IResult>GetAllBooks(IBooksService service)
    {
        var books = await service.GetAllAsync();
        return Results.Ok(books);
    }

    private static async Task<IResult> GetBookById(int Id, IBooksService service)
    {
        var book = await service.GetByIdAsync(Id);
        return book is not null ? Results.Ok(book) : Results.NotFound();
    }

    private static async Task<IResult> CreateBook(BookDto dto, IBooksService service)
    {
        var created = service.CreateAsync(dto);
        return Results.Created($"/api/books/{created.Id}", created);
    }

    private static async Task<IResult> UpdateBook(int Id, BookDto dto, IBooksService service)
    {
        var updated = service.UpdateAsync(Id, dto);
        return Results.Ok(updated);
    }

    private static async Task<IResult> DeleteBook(int Id, CancellationToken ct, IBooksService service)
    {
        var updated = service.DeleteAsync(Id, ct);
        return Results.Ok(updated);
    }

}