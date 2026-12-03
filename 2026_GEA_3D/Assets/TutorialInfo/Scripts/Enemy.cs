using UnityEngine;

public class Enemy
{
    public string name;
    public int hp;

    public void TakeDamage(int damage)
    {
        hp -= damage;
        Debug.Log(name + " 체력 " + hp);
    }

    public virtual void Attack()
    {
        Debug.Log(name + "의 공격");
    }


}
