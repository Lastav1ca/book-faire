using SajamKnjiga.Api.Domain;

namespace SajamKnjiga.Api.Services;

public interface IBookService
{
    List<Book> GetAll();
    Book Add(Book book);
    Book? GetById(int id);
    Book? Update(int id, Book book);
    bool Delete(int id);
}