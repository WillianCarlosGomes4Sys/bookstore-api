using Microsoft.AspNetCore.Mvc;
using BookstoreApi.DTOs;
using BookstoreApi.Services;
using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 400)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 500)]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookDto createBookDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<BookResponseDto>.ErrorResult("Dados inválidos", errors));
                }

                var result = await _bookService.CreateBookAsync(createBookDto);
                
                if (!result.Success)
                {
                    return BadRequest(result);
                }

                _logger.LogInformation("Livro criado com sucesso: {BookId}", result.Data?.Id);
                return CreatedAtAction(nameof(GetBookById), new { id = result.Data?.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar livro");
                return StatusCode(500, ApiResponse<BookResponseDto>.ErrorResult("Erro interno do servidor"));
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<List<BookResponseDto>>), 500)]
        public async Task<IActionResult> GetAllBooks()
        {
            try
            {
                var result = await _bookService.GetAllBooksAsync();
                
                if (!result.Success)
                {
                    return StatusCode(500, result);
                }

                _logger.LogInformation("Recuperados {Count} livros", result.Data?.Count ?? 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao recuperar livros");
                return StatusCode(500, ApiResponse<List<BookResponseDto>>.ErrorResult("Erro interno do servidor"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 404)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 500)]
        public async Task<IActionResult> GetBookById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(ApiResponse<BookResponseDto>.ErrorResult("ID deve ser maior que zero"));
                }

                var result = await _bookService.GetBookByIdAsync(id);
                
                if (!result.Success)
                {
                    if (result.Message.Contains("não encontrado"))
                    {
                        return NotFound(result);
                    }
                    return StatusCode(500, result);
                }

                _logger.LogInformation("Livro {BookId} recuperado com sucesso", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao recuperar livro {BookId}", id);
                return StatusCode(500, ApiResponse<BookResponseDto>.ErrorResult("Erro interno do servidor"));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 400)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 404)]
        [ProducesResponseType(typeof(ApiResponse<BookResponseDto>), 500)]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto updateBookDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(ApiResponse<BookResponseDto>.ErrorResult("ID deve ser maior que zero"));
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<BookResponseDto>.ErrorResult("Dados inválidos", errors));
                }

                var result = await _bookService.UpdateBookAsync(id, updateBookDto);
                
                if (!result.Success)
                {
                    if (result.Message.Contains("não encontrado"))
                    {
                        return NotFound(result);
                    }
                    return BadRequest(result);
                }

                _logger.LogInformation("Livro {BookId} atualizado com sucesso", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar livro {BookId}", id);
                return StatusCode(500, ApiResponse<BookResponseDto>.ErrorResult("Erro interno do servidor"));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<bool>), 404)]
        [ProducesResponseType(typeof(ApiResponse<bool>), 500)]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(ApiResponse<bool>.ErrorResult("ID deve ser maior que zero"));
                }

                var result = await _bookService.DeleteBookAsync(id);
                
                if (!result.Success)
                {
                    if (result.Message.Contains("não encontrado"))
                    {
                        return NotFound(result);
                    }
                    return StatusCode(500, result);
                }

                _logger.LogInformation("Livro {BookId} excluído com sucesso", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir livro {BookId}", id);
                return StatusCode(500, ApiResponse<bool>.ErrorResult("Erro interno do servidor"));
            }
        }
    }
}
