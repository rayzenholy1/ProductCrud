using System.ComponentModel.DataAnnotations;

namespace ProductCrud.DTOs;

public class ProductReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ProductCreateDto
{
    [Required(ErrorMessage = "Назва обов'язкова")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Категорія обов'язкова")]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;
}

public class ProductUpdateDto
{
    [Required(ErrorMessage = "Назва обов'язкова")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Кількість не може бути від'ємною")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Категорія обов'язкова")]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;
}

public class ProductPatchDto
{
    [MaxLength(200)]
    public string? Name { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal? Price { get; set; }

    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }
}
