using Microsoft.EntityFrameworkCore;
using SajamKnjiga.Api.Domain;

namespace SajamKnjiga.Api.Repositories;

public interface IBookRepository
{
    List<Book> GetAll();
    Book Add(Book book);
    Book? GetById(int id);
    Book? Update(int id, Book book);
    bool Delete(int id);
}