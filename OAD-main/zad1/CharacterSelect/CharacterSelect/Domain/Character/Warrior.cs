using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Warrior : Entity.Character
{
    public Warrior(string name) : base(name, CharacterClass.Warrior)
    {
        Health = 120;
        Strength = 14;
        Intelligence = 6;
        Agility = 8;
        Defense = 12;
        Mana = 0;
    }

    public override int MainStat => Strength;
    public override string MainStatName => "Siła";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Berserk!");
        Console.WriteLine("Wojownik wpada w szał bojowy i przygotowuje się do potężnego ciosu!");
    }
}
