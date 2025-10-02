using LibraryMvc.Commands;
using LibraryMvc.Data;
using LibraryMvc.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LibraryMvc.Handlers
{
    public class BookCommandHandlers :
    IRequestHandler<AddBookCommand, Book>,
    IRequestHandler<UpdateBookCommand, Book>,
    IRequestHandler<DeleteBookCommand, bool>
    {
        private readonly LibraryDbContext _db;

        public BookCommandHandlers(LibraryDbContext db) => _db = db;

        public async Task<Book> Handle(AddBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                Year = request.Year
            };
            _db.Books.Add(book);
            await _db.SaveChangesAsync(cancellationToken);

            // Добавляем запись в историю
            _db.BookHistories.Add(new BookHistory
            {
                BookId = book.Id,
                Action = "Create",
                Changes = JsonSerializer.Serialize(book),
                ChangedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);

            return book;
        }

        public async Task<Book> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (book == null) throw new Exception("Book not found");
            if (book.IsLocked) throw new Exception("Book is locked for editing");

            book.IsLocked = true;
            await _db.SaveChangesAsync(cancellationToken);

            var original = JsonSerializer.Serialize(book);

            book.Title = request.Title;
            book.Author = request.Author;
            book.Year = request.Year;
            book.IsLocked = false;

            await _db.SaveChangesAsync(cancellationToken);

            // Добавляем запись в историю
            _db.BookHistories.Add(new BookHistory
            {
                BookId = book.Id,
                Action = "Update",
                Changes = $"Before: {original}, After: {JsonSerializer.Serialize(book)}",
                ChangedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);

            return book;
        }

        public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (book == null) return false;
            if (book.IsLocked) throw new Exception("Book is locked for editing");

            _db.Books.Remove(book);

            _db.BookHistories.Add(new BookHistory
            {
                BookId = book.Id,
                Action = "Delete",
                Changes = JsonSerializer.Serialize(book),
                ChangedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
