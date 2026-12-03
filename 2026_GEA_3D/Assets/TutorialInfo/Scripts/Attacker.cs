using UnityEngine;

public class Attacker : MonoBehaviour
{
    public Health target;   // Inspector 에서 연결

    void Start()
    {
        if (target != null) target.TakeDamage(1);
    }
}
