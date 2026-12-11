namespace oop_kurs.Models;

public class Leader : FactionMember
{
    public int LeadershipBonus { get; init; }

    public override string RoleName => "Лидер";
    
    public Leader(string name, int level, CharacterClass characterClass, int leadershipBonus)                                                                                                       
        : base(name, level, characterClass)                                                                                                                                                         
    {                                                                                                                                                                                               
        LeadershipBonus = leadershipBonus;                                                                                                                                                          
    }                                                                                                                                                                                               

    public override double CalculatePower()
    {
        return base.CalculatePower() + LeadershipBonus;
    }
}

