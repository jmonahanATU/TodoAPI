using System.ComponentModel.DataAnnotations;

namespace TodoAPI.DTOs;

public class TodoUpdateDto
{
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string? Title { get; set; }  // Nullable - optional field
    
    public bool? IsComplete { get; set; }  // Nullable - optional field
}