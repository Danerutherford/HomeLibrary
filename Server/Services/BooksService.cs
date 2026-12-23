using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Data;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Server.Services;

public interface IBooksService
{
    public Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default);
    public Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);
    public Task<Book> CreateAsync(BookDto dto, CancellationToken ct = default);
    public Task<Book> UpdateAsync(Guid id, BookDto dto, CancellationToken ct = default);
    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

public class BooksService(LibraryDbContext db) : IBooksService
{
    public async Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Books.ToListAsync(ct);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var book = await db.Books.FindAsync([id], ct);
        return (Book?)(book is not null ? Results.Ok(book) : Results.NotFound());
    }

    public async Task<Book> CreateAsync(BookDto dto, CancellationToken ct = default)
    {
    var book = new Book
        {
            Title = dto.Title,
            Summary = dto.Summary,
            Review = dto.Review,
            Rating = dto.Rating,
            Genre = dto.Genre,
            Cover = dto.Cover,
            IsRead = dto.IsRead
        };

        db.Books.Add(book);
        await db.SaveChangesAsync(ct);

        return (Book)Results.Created($"api/books/{book.BookId}", book); 
    }

    public async Task<Book> UpdateAsync(Guid id, BookDto dto, CancellationToken ct = default)
    {
        var book = await db.Books.FindAsync([id], ct);
            if (book is null)
            {
                return null;
            }

            book.Title = dto.Title;
            book.Summary = dto.Summary;
            book.Review = dto.Review;
            book.Rating = dto.Rating;
            book.Genre = dto.Genre;
            book.Cover = dto.Cover;
            book.IsRead = dto.IsRead;

            await db.SaveChangesAsync(ct);

        return book;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        int rowsDeleted = await db.Books
            .Where(b => b.BookId == id)
            .ExecuteDeleteAsync(ct);

            return rowsDeleted > 0; 
    }
}