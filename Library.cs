public class Library
{
    List<Book> books = [];
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }
    public void SearchBookByAuthor(string author)
    {
       for (int i = 0; i < books.Count; i++)
       {
        if(books[i].Author == author)
            {
                Console.WriteLine(books[i].Title);
            }
       }
    }
    public void SearchBookByYear(int y)
    {
        for (int i = 0; i < books.Count; i++)
        {
            if(books[i].Year == y)
            {
                Console.WriteLine(books[i].Year);
            }
        }
    }
    public void SearchBookByGenre(string g)
    {
        for (int i = 0; i < books.Count; i++)
        {
            if(books[i].Genre == g)
            {
                Console.WriteLine(books[i].Genre);
            }
        }
    }
    public int GetBoolCount()
    {
        return books.Count;
    }
}