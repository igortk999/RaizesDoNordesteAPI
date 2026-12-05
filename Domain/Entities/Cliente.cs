using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordesteAPI.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}