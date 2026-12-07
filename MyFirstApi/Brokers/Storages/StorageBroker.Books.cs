using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BookStore.Api.Models.Foundations.Books;

namespace BookStore.Api.Brokers.Storage
{
    internal partial class StorageBroker
    {
        public DbSet<Book> Books { get; set; }
        public IQueryable<Book> SelectAllBooks() => SelectAll<Book>();
        public async ValueTask<Book> InsertBookAsync(Book book) => await InsertAsync(book);
    }
}