using LibraryMvc.Models;
using MediatR;

namespace LibraryMvc.Queries
{
    public record GetBooksQuery() : IRequest<List<Book>>;
}
