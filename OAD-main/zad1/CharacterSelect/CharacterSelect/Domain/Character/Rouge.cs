using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Rogue : Entity.Character
{
    public Rogue(string name) : base(name, CharacterClass.Rogue)
    {
        Health = 95;
        Strength = 9;
        Intelligence = 8;
        Agility = 15;
        Defense = 6;
        Mana = 10;
    }

    public override int MainStat => Agility;
    public override string MainStatName => "Zręczność";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Cios w Cień!");
        Console.WriteLine("Łotrzyk znika w cieniu i wyprowadza zaskakujący atak!");
    }
}
