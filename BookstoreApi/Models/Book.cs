using System.ComponentModel.DataAnnotations;

namespace BookstoreApi.Models
{
    public class Book : BaseEntity
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "O autor é obrigatório")]
        [StringLength(100, ErrorMessage = "O autor deve ter no máximo 100 caracteres")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "O gênero é obrigatório")]
        public BookGenre Genre { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "A quantidade em estoque é obrigatória")]
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa")]
        public int StockQuantity { get; set; }
    }

    public enum BookGenre
    {
        Ficcao = 1,
        Romance = 2,
        Misterio = 3,
        Fantasia = 4,
        CienciaFiccao = 5,
        Terror = 6,
        Aventura = 7,
        Drama = 8,
        Comedia = 9,
        Biografia = 10
    }
}
