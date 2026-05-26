using SajamKnjiga.Api.Domain;
using SajamKnjiga.Api.Data;

namespace SajamKnjiga.Api.Repositories;

public class BookRepository : IBookRepository{

    private readonly AppDbContext _db;

    public BookRepository(AppDbContext db){
		_db = db;
	}

    public List<Book> GetAll() => _db.Books.ToList();

    public Book Add(Book book){
        _db.Books.Add(book);
        _db.SaveChanges();
        return book;
    }
}