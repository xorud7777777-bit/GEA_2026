public class Fighter
{
    public string name;
    public int hp;
    public int attack;
    public int defense;

    public Fighter(string name, int hp, int attack, int defense)
    {
        // 1. 작성
        this.name = name;
        this.hp = hp;
        this.attack = attack;
        this.defense = defense;
    }

    public int GetDamageTo(Fighter target)
    {
        // 2. 작성
        int damage = attack - target.defense;
        if (damage < 1) damage = 1;
        return damage;
    }

    public void TakeDamage(int damage)
    {
        // 3. 작성
        hp -= damage;
        if (hp < 0) hp = 0;
    }

    public bool IsDead()
    {
        // 4. 작성
        return hp <= 0;
    }
}