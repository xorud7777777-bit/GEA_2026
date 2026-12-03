using UnityEngine;

public class Item
{
    public string name;

    public virtual void Use()
    {
        Debug.Log(name + " 사용");
    }
}
