using System;
namespace BookStore.Api.Models.Foundations.Books
{
    public class Book 
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Auther { get; set; }
        public DateTimeOffset PublishDate { get; set; }
        public decimal Price { get; set; }
    }
}