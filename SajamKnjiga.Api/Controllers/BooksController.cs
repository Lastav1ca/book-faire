using Microsoft.AspNetCore.Mvc;
using SajamKnjiga.Api.Domain;
using SajamKnjiga.Api.Data;

namespace SajamKnjiga.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
	private readonly AppDbContext _db;

	public BooksController(AppDbContext db){
		_db = db;
	}

	[HttpGet]
	public ActionResult<List<Book>> GetAll() => Ok(_db.Books.ToList());

	[HttpPost]
	public ActionResult<Book> Add(Book newBook)
	{
		_db.Books.Add(newBook);
		_db.SaveChanges();
		return CreatedAtAction(nameof(GetAll), new { id = newBook.Id }, newBook);
	}
}