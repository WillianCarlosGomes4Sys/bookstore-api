using BookstoreApi.DTOs;
using BookstoreApi.Models;

namespace BookstoreApi.Services
{
    public interface IBookService
    {
        Task<ApiResponse<BookResponseDto>> CreateBookAsync(CreateBookDto createBookDto);
        Task<ApiResponse<List<BookResponseDto>>> GetAllBooksAsync();
        Task<ApiResponse<BookResponseDto>> GetBookByIdAsync(int id);
        Task<ApiResponse<BookResponseDto>> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
        Task<ApiResponse<bool>> DeleteBookAsync(int id);
    }
}
