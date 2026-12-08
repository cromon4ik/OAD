using System;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Entity;

public abstract class Character
{
    public string Name { get; set; }
    public CharacterClass Class { get; }
    public int Health { get; protected set; }
    public int Strength { get; protected set; }
    public int Intelligence { get; protected set; }
    public int Agility { get; protected set; }

    // Dwie dodatkowe statystyki wymagane w zadaniu.
    public int Defense { get; protected set; }
    public int Mana { get; protected set; }

    // Każda klasa wskazuje statystykę, z której obliczane są obrażenia.
    public abstract int MainStat { get; }
    public abstract string MainStatName { get; }

    protected Character(string name, CharacterClass @class)
    {
        Name = string.IsNullOrWhiteSpace(name) ? @class.ToString() : name.Trim();
        Class = @class;
    }

    public virtual void Describe()
    {
        Console.WriteLine($"[{Class}] {Name}");
        Console.WriteLine($"  HP: {Health}");
        Console.WriteLine($"  STR: {Strength}  INT: {Intelligence}  AGI: {Agility}");
        Console.WriteLine($"  Obrona: {Defense}  Mana: {Mana}");
        Console.WriteLine($"  Główna statystyka: {MainStatName} = {MainStat}");
    }

    public virtual void Attack()
    {
        int damage = MainStat * 3;
        Console.WriteLine($"{Name} wykonuje atak!");
        Console.WriteLine($"Obrażenia: {damage}");
    }

    public abstract void UseSpecial();
}
