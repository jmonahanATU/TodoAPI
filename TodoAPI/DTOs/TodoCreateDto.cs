using System.ComponentModel.DataAnnotations;

namespace TodoAPI.DTOs;

public class TodoCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;
}