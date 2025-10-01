using UnityEngine;

public class Orc : Monster
{
    public override int LootReward => 5;
    public void InitializeOrc(string name)
    {
        base.Init(name, 40, 8);
    }
    public override void Roar()
    {
        Debug.Log("Augha Arghh");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} attack {target.Name} fun {AttackPower} damage");
    }
    
}
