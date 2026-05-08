using DemoWebApi2.Context;
using DemoWebApi2.Dtos;
using DemoWebApi2.Interfaces;
using DemoWebApi2.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebApi2.Services
{
    public class CharacterService : ICharacterService
    {
        private readonly AppDbContext _context;

        public CharacterService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CharacterResponseDto> AddCharacterAsync(CreateCharacterRequest character)
        {
            var _character = new Character
            {
                Name = character.Name,
                Game = character.Game,
                Role = character.Role
            };
            _context.Characters.AddAsync(_character);
            await _context.SaveChangesAsync();

            return new CharacterResponseDto
            {
                Id = _character.Id,
                Name = _character.Name,
                Game = _character.Game,
                Role = _character.Role
            };
           
        }   

        public async Task<bool> DeleteCharacterAsync(int id)
        {
            var existingCharacter = _context.Characters.Find(id);
            if (existingCharacter == null) return false;
            
            _context.Characters.Remove(existingCharacter);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CharacterResponseDto>> GetAllCharactersAsync() => await _context.Characters.Select(c => new CharacterResponseDto
        {
            Id= c.Id,
            Name = c.Name,
            Game = c.Game,
            Role = c.Role
        }).ToListAsync();
       
        public async Task<CharacterResponseDto?> GetCharacterByIdAsync(int id)
        {
            var result = await _context.Characters.Where(c => c.Id == id).Select(c => new CharacterResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Game = c.Game,
                Role = c.Role
            }).FirstOrDefaultAsync();
            return result;
        }

        public async Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequestDto character)
        {
            var existingCharacter = await _context.Characters.FindAsync(id);
            if (existingCharacter != null)
            {
                existingCharacter.Name = character.Name;
                existingCharacter.Game = character.Game;
                existingCharacter.Role = character.Role;
                _context.Characters.Update(existingCharacter);
                await _context.SaveChangesAsync();
                return true;

            }
            else
            {
                return false;
            }
        }
    }
}
