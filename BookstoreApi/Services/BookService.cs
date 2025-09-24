using BookstoreApi.DTOs;
using BookstoreApi.Models;

namespace BookstoreApi.Services
{
    public class BookService : IBookService
    {
        private readonly List<Book> _books;
        private int _nextId = 1;

        public BookService()
        {
            _books = new List<Book>();
            SeedData();
        }

        public async Task<ApiResponse<BookResponseDto>> CreateBookAsync(CreateBookDto createBookDto)
        {
            try
            {
                var book = new Book
                {
                    Id = _nextId++,
                    Title = createBookDto.Title,
                    Author = createBookDto.Author,
                    Genre = createBookDto.Genre,
                    Price = createBookDto.Price,
                    StockQuantity = createBookDto.StockQuantity,
                    CreatedAt = DateTime.UtcNow
                };

                _books.Add(book);

                var responseDto = MapToResponseDto(book);
                return ApiResponse<BookResponseDto>.SuccessResult(responseDto, "Livro criado com sucesso");
            }
            catch (Exception ex)
            {
                return ApiResponse<BookResponseDto>.ErrorResult($"Erro ao criar livro: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<BookResponseDto>>> GetAllBooksAsync()
        {
            try
            {
                var books = _books.Select(MapToResponseDto).ToList();
                return ApiResponse<List<BookResponseDto>>.SuccessResult(books, "Livros recuperados com sucesso");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<BookResponseDto>>.ErrorResult($"Erro ao recuperar livros: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BookResponseDto>> GetBookByIdAsync(int id)
        {
            try
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null)
                {
                    return ApiResponse<BookResponseDto>.ErrorResult("Livro não encontrado");
                }

                var responseDto = MapToResponseDto(book);
                return ApiResponse<BookResponseDto>.SuccessResult(responseDto, "Livro encontrado com sucesso");
            }
            catch (Exception ex)
            {
                return ApiResponse<BookResponseDto>.ErrorResult($"Erro ao buscar livro: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BookResponseDto>> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
        {
            try
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null)
                {
                    return ApiResponse<BookResponseDto>.ErrorResult("Livro não encontrado");
                }

                book.Title = updateBookDto.Title;
                book.Author = updateBookDto.Author;
                book.Genre = updateBookDto.Genre;
                book.Price = updateBookDto.Price;
                book.StockQuantity = updateBookDto.StockQuantity;
                book.UpdatedAt = DateTime.UtcNow;

                var responseDto = MapToResponseDto(book);
                return ApiResponse<BookResponseDto>.SuccessResult(responseDto, "Livro atualizado com sucesso");
            }
            catch (Exception ex)
            {
                return ApiResponse<BookResponseDto>.ErrorResult($"Erro ao atualizar livro: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteBookAsync(int id)
        {
            try
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book == null)
                {
                    return ApiResponse<bool>.ErrorResult("Livro não encontrado");
                }

                _books.Remove(book);
                return ApiResponse<bool>.SuccessResult(true, "Livro excluído com sucesso");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Erro ao excluir livro: {ex.Message}");
            }
        }

        private static BookResponseDto MapToResponseDto(Book book)
        {
            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Price = book.Price,
                StockQuantity = book.StockQuantity,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };
        }

        private void SeedData()
        {
            _books.Add(new Book
            {
                Id = _nextId++,
                Title = "O Senhor dos Anéis",
                Author = "J.R.R. Tolkien",
                Genre = BookGenre.Fantasia,
                Price = 49.90m,
                StockQuantity = 10,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            });

            _books.Add(new Book
            {
                Id = _nextId++,
                Title = "1984",
                Author = "George Orwell",
                Genre = BookGenre.CienciaFiccao,
                Price = 29.90m,
                StockQuantity = 15,
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            });

            _books.Add(new Book
            {
                Id = _nextId++,
                Title = "Orgulho e Preconceito",
                Author = "Jane Austen",
                Genre = BookGenre.Romance,
                Price = 34.90m,
                StockQuantity = 8,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            });
        }
    }
}
