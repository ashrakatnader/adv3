namespace adv3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
        {
            new Book("C# in Depth", "Jon Skeet", "12345", new DateTime(2020, 5, 1)),
            new Book("Clean Code", "Robert Martin", "67890", new DateTime(2015, 3, 10))
        };

            
            BookFunctions bf = new BookFunctions();

            Console.WriteLine(" User Defined  ");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetTitleAndAuthor));

            Console.WriteLine("\n BCL ");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetTitle));

            Console.WriteLine("\n Anonymous");
            bf.CreateAnonymousMethod();
            LibraryEngine.ProcessBooks(books, bf.AnonymousDelegate!);
            Console.WriteLine("\n Lambda ");
            bf.CreateLambda();
            LibraryEngine.ProcessBooks(books, bf.LambdaDelegate!);

            Console.WriteLine("\n Done ");
        }
    }
}
