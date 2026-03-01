using System.ComponentModel.DataAnnotations;
using LR3.Backend.Models;

namespace LR3.Backend.Api.Pilots.Contract
{
    public class CreatePilotDto
    {
        [Required(ErrorMessage = "Имя обязательно")]
        [MaxLength(50, ErrorMessage = "Максимум 50 символов")]
        [MinLength(2, ErrorMessage = "Минимум 2 символа")]
        public required string Name { get; init; }

        [MaxLength(200)]
        public string? Description { get; init; } 

        [Required(ErrorMessage = "Команда обязательна")]
        public required Team Team { get; init; }
    }
}