using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Mage : Entity.Character
{
    public Mage(string name) : base(name, CharacterClass.Mage)
    {
        Health = 80;
        Strength = 4;
        Intelligence = 16;
        Agility = 10;
        Defense = 3;
        Mana = 40;
    }

    public override int MainStat => Intelligence;
    public override string MainStatName => "Inteligencja";

    public override void UseSpecial()
    {
        Console.WriteLine($"{Name} używa umiejętności: Kula Ognia!");
        Console.WriteLine("Mag przywołuje Kulę Ognia! Przeciwnik zostaje trafiony płomieniem!");
    }
}
