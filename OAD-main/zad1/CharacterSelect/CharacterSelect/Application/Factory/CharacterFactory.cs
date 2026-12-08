using CharacterSelect.Domain.Character;
using CharacterSelect.Domain.Entity;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Application.Factory;

public static class CharacterFactory
{
    public static Character Create(CharacterClass cls, string? name)
    {
        string? characterName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        return cls switch
        {
            CharacterClass.Warrior => new Warrior(characterName ?? "Wojownik"),
            CharacterClass.Mage => new Mage(characterName ?? "Mag"),
            CharacterClass.Rogue => new Rogue(characterName ?? "Łotrzyk"),
            CharacterClass.Paladin => new Paladin(characterName ?? "Paladyn"),
            CharacterClass.Archer => new Archer(characterName ?? "Łucznik"),
            CharacterClass.Necromancer => new Necromancer(characterName ?? "Nekromanta"),
            _ => throw new ArgumentOutOfRangeException(nameof(cls), "Nieznana klasa postaci.")
        };
    }
}
