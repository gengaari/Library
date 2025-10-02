using LibraryMvc.Models;
using MediatR;

namespace LibraryMvc.Queries
{
    public record SearchBooksQuery(string? Title, string? Author, int? Year) : IRequest<List<Book>>;
}
