using System.Linq;
using BookStore.Api.Broker.Storage;
using BookStore.Api.Model.Foundations.Books;

namespace BookStore.Api.Services.Foundations.Books
{
    public class BookService : IBookService 
    {
        private readonly IStorageBroker storageBroker;
        public BookService(IStorageBroker storageBroker) => this.storageBroker = storageBroker;
        public ValueTask<Book> AddBookAsync(Book book) => TryCatch(async () => 
        {
            ValidateBookOnAdd(book);
            return await this.storageBroker.InsertBookAsync(book);.
        });
        public IQueryable<Book> RetrieveAllBooks() => this.storgeBroker.SelectAllBooks();

    }
}