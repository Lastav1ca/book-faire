using SajamKnjiga.Api.Domain;
using SajamKnjiga.Api.Repositories;

namespace SajamKnjiga.Api.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;

    public BookService(IBookRepository repo)
    {
        _repo = repo;
    }

    public List<Book> GetAll() => _repo.GetAll();

    public Book Add(Book book) {
        if (string.IsNullOrWhiteSpace(book.Naslov))
            throw new ArgumentException("Naslov je obavezan");
        if (book.Cena < 0)
            throw new ArgumentException("Cena ne može biti negativna.");

        return _repo.Add(book);
    }

    public Book? GetById(int id){
        return _repo.GetById(id);
    }

    public Book? Update(int id, Book book){
        if (string.IsNullOrWhiteSpace(book.Naslov))
            throw new ArgumentException("Naslov je obavezan.");
        if (book.Cena < 0)
            throw new ArgumentException("Cena ne može biti negativna.");

        return _repo.Update(id, book);
    }

    public bool Delete(int id){
        return _repo.Delete(id);
    }
}