using LR3.Backend.Models;

namespace LR3.Backend.Api.Pilots.Contract
{
    public class PilotResponseDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public string? Description { get; init; }
        public required Team Team { get; init; }
        public required DateTime CreatedAt { get; init; } 
    }
}
