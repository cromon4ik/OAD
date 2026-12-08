using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Necromancer : Entity.Character
{
    public Necromancer(string name) : base(name, CharacterClass.Necromancer)
    {
        Health = 85;
        Strength = 5;
        Intelligence = 18;
        Agility = 9;
        Defense = 4;
        Mana = 50;
    }

    public override int MainStat => Intelligence;
    public override string MainStatName => "Inteligencja";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Armia Cieni!");
        Console.WriteLine("Nekromanta przywołuje cienie, które ruszają na przeciwnika!");
    }
}
