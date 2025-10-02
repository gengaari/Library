using MediatR;

namespace LibraryMvc.Commands
{
    public record DeleteBookCommand(int Id) : IRequest<bool>;
}
