using System.ComponentModel.DataAnnotations;

namespace ClarkVoterPortal.Models;

public class PrecinctNote
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Choose a precinct.")]
    [StringLength(10)]
    public string PrecinctNum { get; set; } = "";

    [Required(ErrorMessage = "Write a note.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Note must be 5 to 500 characters.")]
    public string Note { get; set; } = "";

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
}