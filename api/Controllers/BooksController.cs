using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class BooksController
{
    [HttpGet]
    public IList<Book> GetBooks(CancellationToken cancellationToken)
    {
        return new List<Book>()
        {
            new Book()
            {
                Title = "Taras Shevchenko",
                Author = "Kobzar"
            },

            new Book()
            {
                Title = "George Orwell",
                Author = "1984"
            },

            new Book()
            {
                Title = "F. Scott Fitzgerald",
                Author = "The Great Gatsby"
            }

        };
    }
}

public class Book
{
    public required string Title { get; set; }
    public required string Author { get; set; }
}