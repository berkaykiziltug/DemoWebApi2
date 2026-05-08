using DemoWebApi2.Dtos;
using DemoWebApi2.Interfaces;
using DemoWebApi2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApi2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharacterController : ControllerBase
    {
        private readonly ICharacterService _characterService;

        public CharacterController(ICharacterService characterService)
        {
            _characterService = characterService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CharacterResponseDto>>> GetCharacters() => Ok(await _characterService.GetAllCharactersAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<CharacterResponseDto>> GetCharacterById(int id)
        {
            var character = await _characterService.GetCharacterByIdAsync(id);
            if (character == null)
            {
                return NotFound("Character with the given id was not found");
            }
            return Ok(character);
        }

        [HttpPost]
        public async Task<ActionResult<CharacterResponseDto>> CreateCharacter(CreateCharacterRequest request)
        {
            var createdCharacter = await _characterService.AddCharacterAsync(request);

            return CreatedAtAction(nameof(GetCharacterById), new { id = createdCharacter.Id }, createdCharacter);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCharacter(int id, UpdateCharacterRequestDto character)
        {
            var updatedCharacter = await _characterService.UpdateCharacterAsync(id, character);
            return updatedCharacter ? NoContent() : NotFound("Character With the given Id was not found");

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCharacter(int id)
        {
            var deletedCharacter = await _characterService.DeleteCharacterAsync(id);
            return deletedCharacter ? NoContent() : NotFound("Character With the given Id was not found");
        }

    }
}
