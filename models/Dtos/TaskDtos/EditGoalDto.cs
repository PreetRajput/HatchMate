using System.ComponentModel.DataAnnotations;

namespace models.Dtos.TaskDtos;

public sealed class EditGoalDto
{
    [Required]
    public string Text { get; set; } = "";
}
