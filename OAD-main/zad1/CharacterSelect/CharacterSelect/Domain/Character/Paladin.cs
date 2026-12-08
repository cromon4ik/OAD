using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Paladin : Entity.Character
{
    public Paladin(string name) : base(name, CharacterClass.Paladin)
    {
        Health = 130;
        Strength = 12;
        Intelligence = 10;
        Agility = 6;
        Defense = 18;
        Mana = 25;
    }

    public override int MainStat => Strength;
    public override string MainStatName => "Siła";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Boska Ochrona!");
        Console.WriteLine("Paladyn otacza się światłem i wzmacnia swoją obronę!");
    }
}
