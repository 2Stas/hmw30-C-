namespace hmw30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using(var context = new AppContext())
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                Library library = new Library
                {
                    Name = "Main Library",
                    Location = "Ivano-Frankivsk"
                };
                context.Libraries.Add(library);
                context.SaveChanges();

                Book book = new Book
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    LibraryId = library.Id
                };

                Book book2 = new Book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    LibraryId = library.Id
                };

                context.Books.Add(book);
                context.Books.Add(book2);
                context.SaveChanges();

                book.isAvailable = false;
                context.SaveChanges();

                book.isAvailable = true;
                context.SaveChanges();

                context.Libraries.Remove(library);
                context.SaveChanges();
            }
        }
    }
}
