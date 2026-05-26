using Microsoft.AspNetCore.Mvc;
using SajamKnjiga.Api.Domain;
using SajamKnjiga.Api.Data;
using SajamKnjiga.Api.Services;

namespace SajamKnjiga.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
	private readonly IBookService _bookService;

	public BooksController(IBookService bookService){
		_bookService = bookService;
	}

	[HttpGet]
	public ActionResult<List<Book>> GetAll() => Ok(_bookService.GetAll());

	[HttpPost]
	public ActionResult<Book> Add(Book newBook)
	{
		_bookService.Add(newBook);
		return CreatedAtAction(nameof(GetAll), new { id = newBook.Id }, newBook);
	}
}