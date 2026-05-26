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

	[HttpGet("{id}")]
	public ActionResult<Book> GetById(int id)
	{
		var book = _bookService.GetById(id);
		if(book == null) return NotFound();
		return Ok(book);
	}

	[HttpPut("{id}")]
	public ActionResult<Book> Update(int id, Book book)
	{
		var updated = _bookService.Update(id, book);
		if(updated == null) return NotFound();
		return Ok(updated);
	}

	[HttpDelete("{id}")]
	public IActionResult Delete(int id)
	{
		var success = _bookService.Delete(id);
    	if (!success) return NotFound();
    	return NoContent();
	}
}