using LibraryMvc.Commands;
using LibraryMvc.Models;
using LibraryMvc.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMvc.Controllers
{
    public class BooksController : Controller
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index(string? title, string? author, int? year)
        {
            List<Book> books;
            if (!string.IsNullOrEmpty(title) || !string.IsNullOrEmpty(author) || year.HasValue)
            {
                books = await _mediator.Send(new SearchBooksQuery(title, author, year));
            }
            else
            {
                books = await _mediator.Send(new GetBooksQuery());
            }

            return View(books);
        }

        [HttpGet]
        public IActionResult Add() => View();

        [HttpPost]
        public async Task<IActionResult> Add(string title, string author, int year)
        {
            await _mediator.Send(new AddBookCommand(title, author, year));
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var books = await _mediator.Send(new GetBooksQuery());
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string title, string author, int year)
        {
            try
            {
                await _mediator.Send(new UpdateBookCommand(id, title, author, year));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Edit", new { id });
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _mediator.Send(new DeleteBookCommand(id));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> History(int id)
        {
            var db = HttpContext.RequestServices.GetService(typeof(LibraryMvc.Data.LibraryDbContext)) as LibraryMvc.Data.LibraryDbContext;
            var history = db!.BookHistories.Where(h => h.BookId == id).OrderByDescending(h => h.ChangedAt).ToList();
            ViewBag.BookId = id;
            return View(history);
        }
    }
}
