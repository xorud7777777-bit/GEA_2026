using System.Collections.Generic;
using UnityEngine;

public class Lesson13 : MonoBehaviour
{

    [ContextMenu("상속")]
    void UseChild()
    {
        RangedEnemy archer = new RangedEnemy();
        archer.name = "궁수";
        archer.hp = 20;
        archer.range = 8;
        archer.TakeDamage(5);
        archer.Shoot();
    }


    [ContextMenu("예측 1")]
    void Predict1()
    {
        Enemy a = new Enemy();
        a.name = "슬라임";
        Enemy b = new RangedEnemy();
        b.name = "궁수";
        RangedEnemy c = new RangedEnemy();
        c.name = "저격수";
        a.Attack();
        b.Attack();
        c.Attack();
        c.Shoot();
    }



}
