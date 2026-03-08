using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUnitOfWork.Core;
using RepositoryPatternWithUnitOfWork.Core.Interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;

namespace RepositoryPatternWithUnitOfWork.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        // private readonly IBaseRepository<Author> _baseRepository; // inject the generic repository for Author

        private readonly IUnitOfWork _unitOfWork;
        public AuthorsController( /* IBaseRepository<Author> baseRepository */  IUnitOfWork unitOfWork )
        {
           // _baseRepository = baseRepository;
           _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAllAuthors()
        {
            var authors = _unitOfWork.Authors.GetAll();
            return Ok(authors);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetAuthorById(int id)
        {
            var author = _unitOfWork.Authors.GetById(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [HttpGet("async/{id:int}")]
        public async Task<IActionResult> GetAuthorByIdAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }


        [HttpGet("find/{name}")]
        public IActionResult FindAuthorByName(string name)
        {
            var author = _unitOfWork.Authors.Find(a => a.Name == name);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [HttpGet("findall/{name}")]
        public IActionResult FindAllAuthorsByName(string name)
        {
            var authors = _unitOfWork.Authors.FindAll(a => a.Name.Contains(name));
            if (authors == null || !authors.Any())
            {
                return NotFound();
            }
            return Ok(authors);
        }
    }
}
