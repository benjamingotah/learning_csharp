Book book1 = new("The Thing Around Your Neck", "Chimamanda Ngozie Adichie",2004);
Book book2 = new("The God's are Not to Blame", "Chinua Achibe", 1965);
book1.DisplayInfo();
book2.DisplayInfo();


public class Book(string title, string author, int yearPublished )
{
    public string Title { get; } = title;
    public string Author { get; } = author;
    public int YearPublished { get; }= yearPublished;

    public void DisplayInfo() {
    Console.WriteLine( $"The title of the book is {Title}. The author is {Author} and the year published is {YearPublished}."  );
    }
}
