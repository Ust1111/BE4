using LR3.Backend.Api.Pilots.Contract;
using LR3.Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LR3.Backend.Api.Pilots.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PilotsController : ControllerBase
    {
        [HttpPost]
        public ActionResult<PilotResponseDto> CreatePilot([FromBody] CreatePilotDto contract)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //нового пилота
            var pilot = new Pilot
            {
                Id = _nextId++,  //следующий ID
                Name = contract.Name,
                Description = contract.Description ?? "",  // null – пустая строка
                Team = contract.Team,
                CreatedAt = DateTime.Now  //tекущая дата
            };

            //в список
            _pilots.Add(pilot);

            //ответ
            var response = new PilotResponseDto
            {
                Id = pilot.Id,
                Name = pilot.Name,
                Description = pilot.Description,
                Team = pilot.Team,
                CreatedAt = pilot.CreatedAt
            };

            //возвращаем 201 Created с Location
            return CreatedAtAction(nameof(GetPilotById), new { id = pilot.Id }, response);
        }

        [HttpGet]
        public ActionResult<PilotResponseDto[]> GetAllPilots()
        {
            var pilots = _pilots
                .Select(x => new PilotResponseDto 
                { 
                    Id = x.Id, 
                    Name = x.Name,
                    Description = x.Description,
                    Team = x.Team,
                    CreatedAt = x.CreatedAt 
                })
                .ToArray();

            return Ok(pilots);
        }
        [HttpGet("{id}")]
        public ActionResult<PilotResponseDto> GetPilotById(int id)
        {
            var pilot = _pilots.FirstOrDefault(x => x.Id == id);
            
            if (pilot == null)
            {
                return NotFound($"Пилот с ID {id} не найден");
            }

            return Ok(new PilotResponseDto
            {
                Id = pilot.Id,
                Name = pilot.Name,
                Description = pilot.Description,
                Team = pilot.Team,
                CreatedAt = pilot.CreatedAt
            });
        }
        [HttpPut("{id}")]
        public IActionResult UpdatePilot(int id, [FromBody] UpdatePilotDto contract)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1. Ищем пилота
            var pilot = _pilots.FirstOrDefault(x => x.Id == id);
            
            // 2. Если нет → 404
            if (pilot == null)
            {
                return NotFound($"Пилот с ID {id} не найден");
            }

            // 3. Обновляем данные
            pilot.Name = contract.Name;
            pilot.Description = contract.Description ?? "";
            pilot.Team = contract.Team;
            // CreatedAt НЕ меняем!

            // 4. Возвращаем 204 (No Content) — ничего не возвращаем
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeletePilot(int id)
        {
            // 1. Ищем пилота
            var pilot = _pilots.FirstOrDefault(x => x.Id == id);
            
            // 2. Если нет → 404
            if (pilot == null)
            {
                return NotFound($"Пилот с ID {id} не найден");
            }

            // 3. Удаляем из списка
            _pilots.Remove(pilot);

            // 4. Возвращаем 204 (No Content)
            return NoContent();
        }

        private static List<Pilot> _pilots = new();
        private static int _nextId = 1;
    }
}
