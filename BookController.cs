using Microsoft.AspNetCore.Mvc;
using BookApi.Models;
using BookApi.Data;
using System.Security.Cryptography.X509Certificates;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context) => _context = context;


        [HttpGet]
        public IActionResult Get() => Ok(_context.books.ToList());

        [HttpPost]
        public IActionResult Post(Book book)
        {
            _context.books.Add(book);
            _context.books.SaveChanges();
            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Book book)
        {
            var change = _context.books.Find(id);
            if (change == null)
            {
                return NotFound();
            }
            change.Title = book.Title;
            change.Author = book.Author;
            change.Year = book.Year;

            _context.SaveChanges();
            return Ok(change);
        }
[Http()]
public IActionResult Delete(int id,BookApi book)


    }
}