using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv3
{
    public class BookFunctions
    {
        public delegate string BookDelegate(Book b);

        // (b) BCL Delegate
        public Func<Book, string>? BCLDelegate;

        public Func<Book, string>? AnonymousDelegate;

        public Func<Book, string>? LambdaDelegate;

        public static string GetTitleAndAuthor(Book b)
        {
            return $"Title: {b.Title}, Author: {b.Author}";
        }

        public static string GetTitle(Book b)
        {
            return $"Title: {b.Title}";
        }
    
        public void CreateAnonymousMethod()
        {
            AnonymousDelegate = delegate (Book b)
            {
                return $"ISBN: {b.ISBN}";
            };
        }

        public void CreateLambda()
        {
            LambdaDelegate = (b) => $"Publication Date: {b.PublicationDate.ToShortDateString()}";
        }
    }
}
