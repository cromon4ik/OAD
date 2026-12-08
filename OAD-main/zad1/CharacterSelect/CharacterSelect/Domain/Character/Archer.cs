using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Archer : Entity.Character
{
    public Archer(string name) : base(name, CharacterClass.Archer)
    {
        Health = 90;
        Strength = 8;
        Intelligence = 7;
        Agility = 17;
        Defense = 5;
        Mana = 15;
    }

    public override int MainStat => Agility;
    public override string MainStatName => "Zręczność";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Deszcz Strzał!");
        Console.WriteLine("Łucznik wypuszcza serię strzał w kierunku przeciwnika!");
    }
}
