using Microsoft.AspNetCore.Mvc;
using MVCDZ4.Models;
using MVCDZ4.Services;

namespace MVCDZ4.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var books = _bookService.GetBooks()
                .Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    Autor = b.Autor,
                    Genre = b.Genre,
                    Year = b.Year
                }).ToList();

            return View(books);
        }

        [HttpGet]
        public IActionResult AddForm()
        {
            return View("AddForm");
        }

        [HttpPost]
        public IActionResult AddBook(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("AddForm", model);
            }

            var book = new Book
            {
                Id = model.Id <= 0 ? _bookService.GetBooks().Count() + 1 : model.Id,
                Title = model.Title,
                Autor = model.Autor,
                Genre = model.Genre,
                Year = model.Year
            };

            _bookService.AddBook(book);

            return RedirectToAction("Index");
        }

    }
}
