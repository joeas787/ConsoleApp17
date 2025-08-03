using System.Reflection.Metadata.Ecma335;

namespace ConsoleApp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<Book,string> Title=BookFunctions.GetTitle;
            Func<Book, string> Authors = BookFunctions.GetAuthors;
            Func<Book, decimal> Price = BookFunctions.GetPrice;
            Func<Book, string> Isbn = delegate (Book book)
            {
                return book.ISBN;
            };
            Func<Book,DateTime> date = (book) => book.PublicationDate;
            //

            // Book b=new Book("aaa","aa",DateTime.Now,"aa",11);


        }
    }
}
public class Book
{
    public string Title { get; set; }
    public string ISBN { get; set; }
    public string Authors {  get; set; }
    public decimal Price { get; set; }
    public DateTime PublicationDate { get; set; }

    public Book(string title, string isbn, DateTime publicationDate, string authors, decimal price)
    {
        Title = title;
        ISBN = isbn;
        PublicationDate = publicationDate;
        Authors = authors;
        Price = price;
    }
    public override string ToString()
    {
        return $"{Title} {PublicationDate}  {ISBN}  {Authors}  {Price}";
    }
}
public static class BookFunctions
{
    public static string GetTitle(Book book)
    {
        return book.Title;
    }

  
    public static string GetAuthors(Book book)
    {

        return book.Authors;
    }
    public static decimal GetPrice(Book book)
    {

        return book.Price;
    }
   
   
}
public delegate string GetTitle (Book book);
public delegate string GetAuthors(Book book);
public delegate decimal GetPrice(Book book);
public class LibraryEn
{



    public static void ProcessBooks(List<Book> books, Func<Book, string>del)
    {

        foreach (Book book in books)
            Console.WriteLine(del.Invoke(book));
            
    }


}







