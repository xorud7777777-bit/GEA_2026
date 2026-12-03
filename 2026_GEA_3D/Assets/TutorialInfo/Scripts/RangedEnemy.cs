using UnityEngine;

public class RangedEnemy : Enemy
{
    public int range;

    public void Shoot()
    {
        Debug.Log(name + " 발사, 사거리 " + range);
    }


    public override void Attack()
    {
        Debug.Log(name + "의 원거리 공격");
    }



}
