using LibraryMvc.Models;
using MediatR;

namespace LibraryMvc.Commands
{
    public record AddBookCommand(string Title, string Author, int Year) : IRequest<Book>;
}
