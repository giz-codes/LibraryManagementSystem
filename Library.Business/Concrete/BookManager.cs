using Library.Business.Abstract;
using Library.DataAccess.Context;
using Library.Core.Entities;

namespace Library.Business.Concrete;

public class BookManager : IBookService
{
    private readonly AppDbContext _context;

    public BookManager(AppDbContext context)
    {
        _context = context;
    }

    public List<Book> GetAll() => _context.Books.ToList();

    public Book GetById(int id) => _context.Books.Find(id);

    public void Add(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
    }

    public void Update(Book book)
    {
        _context.Books.Update(book);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var book = _context.Books.Find(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}
