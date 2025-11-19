using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Models;

public class Product
{
    [HiddenInput]
    public int Id { get; set; }
    
    [HiddenInput]
    public DateTime Created { get; set; }

    [Required]
    [StringLength(maximumLength: 100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków.")]
    [Display(Name = "Nazwa productu")]
    public string? Name { get; set; }
    
    [Required]
    [Range(minimum: 0.01, maximum: 10000.00, ErrorMessage = "Cena musi być w zakresie od 0.01 do 10000.00.")]
    public decimal Price { get; set; }
    
    [Display(Name = "Priorytet")]
    public Priority Priority { get; set; } 
    
    [Required]
    [StringLength(maximumLength: 100, MinimumLength = 3)]
    [Display(Name = "Producent")]
    public string? Producer { get; set; }

    
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Data Produkcji")]
    public DateTime ProductionDate { get; set; }
    
    
    [StringLength(maximumLength: 500)]
    [Display(Name = "Opis")]
    public string? Description { get; set; }
}