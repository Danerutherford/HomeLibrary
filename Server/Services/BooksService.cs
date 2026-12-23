using Microsoft.EntityFrameworkCore;
using Server.Models;
using Server.Data;
using System.Reflection.Metadata.Ecma335;

namespace Server.Services;

public interface IBooksService
{
    public Task<IEnumerable<Book>> GetAllAsync();
    public Task<Book?> GetByIdAsync(int id);
    public Task<Book> CreateAsync(BookDto dto);
    public Task<Book> UpdateAsync(int id, BookDto dto);
}

public class BooksSerivce(LibraryDbContext db) : IBooksService
{
    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await db.Books.ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        var book = await db.Books.FindAsync(id);
        return (Book?)(book is not null ? Results.Ok(book) : Results.NotFound());
    }

    public async Task<Book> CreateAsync(BookDto dto)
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
        await db.SaveChangesAsync();

        return (Book)Results.Created($"api/books/{book.BookId}", book); 
    }

    public async Task<Book> UpdateAsync(int id, BookDto dto)
    {
        var book = await db.Books.FindAsync(id);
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

            await db.SaveChangesAsync();

        return book;
    }
}