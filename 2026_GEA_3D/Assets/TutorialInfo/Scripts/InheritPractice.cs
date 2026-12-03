using System.Collections.Generic;
using UnityEngine;

public class InheritPractice : MonoBehaviour
{
    [ContextMenu("상속 실습")]
    void UseItems()
    {
        Item stone = new Item();
        stone.name = "돌";
        Potion potion = new Potion();
        potion.name = "빨간 물약";
        potion.heal = 30;
        stone.Use();
        potion.Use();
    }



}
