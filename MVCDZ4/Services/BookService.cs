using MVCDZ4.Models;

namespace MVCDZ4.Services
{
    public class BookService
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book) => books.Add(book);
        public void RemoveBook(int id) => books.Remove(books.Find(b => b.Id == id));
        public List<Book> GetBooks() => books;
    }
}
