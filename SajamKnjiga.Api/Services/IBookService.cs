using SajamKnjiga.Api.Domain;

namespace SajamKnjiga.Api.Services;

public interface IBookService
{
    List<Book> GetAll();
    Book Add(Book book);
}