using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Book
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Назва обов'язкова")]
    [StringLength(200, ErrorMessage = "Максимум 200 символів")]
    public string Title { get; set; } = "";
    
    [Required]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN має бути 13 символів")]
    public string ISBN { get; set; } = "";
    
    [Range(1500, 2025, ErrorMessage = "Рік від 1500 до поточного")]
    public int PublishYear { get; set; }
    
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    
    public List<BookGenre> BookGenres { get; set; } = new();
}

