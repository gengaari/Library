using LibraryMvc.Models;
using MediatR;

namespace LibraryMvc.Commands
{
    public record UpdateBookCommand(int Id, string Title, string Author, int Year) : IRequest<Book>;
}
