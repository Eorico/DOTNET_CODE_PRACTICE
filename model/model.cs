using System.ComponentModel.DataAnnotations;

namespace models;

// Day 2 Program

// [Required] — field must have a value
// [StringLength] — limits text length
// [Range] — numeric limits
// [EmailAddress], [Phone], [Url] — format validation
// [Key], [ForeignKey], [Table] — EF Core mapping
public class Cat
{
    [Required]
    [Range(3, 5)]
    public int catId { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 4)]
    public string catName { get; set; } = "Unknown";
    [Required]
    public string catBreed { get; set; } = "Unknown";
    [Required]
    public int catAge { get; set; }
    [Required]
    public string catColor { get; set; } = "Unknown";  
    [Required]
    public double catWeigth { get; set; }
    public bool catIsVaccinated { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 4)]
    public string catOwnerName { get; set; } = "Unknown";
}