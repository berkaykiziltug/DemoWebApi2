using DemoWebApi2.Dtos;
using DemoWebApi2.Models;

namespace DemoWebApi2.Interfaces
{
    public interface ICharacterService
    {
        Task<List<CharacterResponseDto>> GetAllCharactersAsync();
        Task<CharacterResponseDto?> GetCharacterByIdAsync(int id);
        Task<CharacterResponseDto> AddCharacterAsync(CreateCharacterRequest character);
        Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequestDto character);
        Task<bool> DeleteCharacterAsync(int id);
    }
}
