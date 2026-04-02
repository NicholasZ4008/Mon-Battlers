using UnityEngine;

public class BattleMonster
{
    public enum Status
    {
        None,
        Poisoned,
        Frozen,
        Burned
    }
    
    //mutable temporary battle values
    public float hp;
    public float phy_atk;
    public float phy_def;
    public float elem_atk;
    public float elem_def;
    public float cng;
    public float wpwr;
    public float spd;
    public Status status;

    // Constructor for temporary Mon based on SO
    public BattleMonster(Monster monster)
    {
        // mutable values read from the read-only monster values
        hp = monster.Health;
        phy_atk = monster.Physical_Attack;
        phy_def = monster.Physical_Defense;
        elem_atk = monster.Elemental_Attack;
        elem_def = monster.Elemental_Defense;
        cng = monster.Cunning;
        wpwr = monster.Willpower;
        spd = monster.Speed;
        status = Status.None;
    }
}
