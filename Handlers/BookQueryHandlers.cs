using LibraryMvc.Data;
using LibraryMvc.Models;
using LibraryMvc.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LibraryMvc.Handlers
{
    public class BookQueryHandlers :
    IRequestHandler<GetBooksQuery, List<Book>>,
    IRequestHandler<SearchBooksQuery, List<Book>>
    {
        private readonly LibraryDbContext _db;

        public BookQueryHandlers(LibraryDbContext db) => _db = db;

        public async Task<List<Book>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
            => await _db.Books.ToListAsync(cancellationToken);

        public async Task<List<Book>> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
        {
            var query = _db.Books.AsQueryable();

            if (!string.IsNullOrEmpty(request.Title))
                query = query.Where(b => b.Title.Contains(request.Title));

            if (!string.IsNullOrEmpty(request.Author))
                query = query.Where(b => b.Author.Contains(request.Author));

            if (request.Year.HasValue)
                query = query.Where(b => b.Year == request.Year.Value);

            return await query.ToListAsync(cancellationToken);
        }
    }
}
