public partial class BookService 
{
    private void ValidateBookOnAdd(Book book)
    {
        ValidateBookIsNotNull(book);
        Validate(
            (Rule: IsValid(book.Id), Parameter: nameof(Book.Id)),
            (Rule: IsValid(book.Title), Parameter: nameof(Book.Title)),
            (Rule: IsValid(book.Auther), Parameter: nameof(Book.Auther)),
            (Rule: IsValid(book.Price), Parameter: nameof(Book.Price))
        );
    }
    private static void ValidateBookIsNotNull(Book book)
    {
        if(book is null)
        {
            throw new NullBookException();
        }
    }
}
