using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUnitOfWork.Core;
using RepositoryPatternWithUnitOfWork.Core.Const;
using RepositoryPatternWithUnitOfWork.Core.Interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;

namespace RepositoryPatternWithUnitOfWork.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //   private readonly IBaseRepository<Book> _baseRepsotoy; // inject the generic repository for Book

        private readonly IUnitOfWork _unitOfWork;
        public BooksController(/*IBaseRepository<Book> baseRepository */ IUnitOfWork unitOfWork)
        {
           // _baseRepsotoy = baseRepository;
           _unitOfWork = unitOfWork;
        }


        [HttpGet("GetAll")]
        public IActionResult GetAllBooks()
        {
            var books = _unitOfWork.Books.GetAll();
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetBookById(int id)
        {
            var book = _unitOfWork.Books.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("async/{id:int}")]

        public async Task<IActionResult> GetBookByIdAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }


        [HttpGet("find/{title:alpha}")]
        public IActionResult FindBookByTitle(string title)
        {
            var book = _unitOfWork.Books.Find(b => b.Title == title, new[] { "Author" });
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("findall/{authorId:int}")]
        public IActionResult FindAllBooksByAuthorId(int authorId)
        {
            var books = _unitOfWork.Books.FindAll(b => b.AuthorId == authorId, new[] { "Author" });
            if (books == null || !books.Any())
            {
                return NotFound();
            }
            return Ok(books);
        }


        [HttpGet("GetOrdered")]

        public IActionResult GetOrdered()
        {
            return Ok(_unitOfWork.Books.FindAll(b =>b.Title.Contains( "New Book" ),null ,null,b => b.Id ,OrderBy.Descending) );
        }

        [HttpPost("Add")]
        public IActionResult AddBook(Book book) {
            return Ok(_unitOfWork.Books.Add(new Book { Title="Test",AuthorId=1}));
        }
        [HttpPost("AddRange")]
        public IActionResult UpdateBook(Book book) {
            return Ok(_unitOfWork.Books.AddRange(book));
        }
    }
}
