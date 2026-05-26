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

    public Book? GetById(int id) => _db.Books.FirstOrDefault(b=> b.Id == id);

    public Book? Update(int id, Book book)
    {
        var existing = _db.Books.FirstOrDefault(b => b.Id == id);
        if (existing == null) return null;

        existing.Naslov = book.Naslov;
        existing.Autor = book.Autor;
        existing.Cena = book.Cena;
        existing.Godina = book.Godina;

        _db.SaveChanges();
        return existing;
    }

    public bool Delete(int id){
        var existing = _db.Books.FirstOrDefault(b => b.Id == id);
        if (existing == null) return false;

        _db.Books.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}