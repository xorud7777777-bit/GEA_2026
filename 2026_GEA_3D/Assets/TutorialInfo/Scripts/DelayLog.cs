using UnityEngine;

public class DelayLog : MonoBehaviour
{
    float timer = 0f;
    bool done = false;

    void Update()
    {
        if (done) return;
        timer += Time.deltaTime;
        if (timer >= 3f)
        {
            done = true;
            Debug.Log("3 초 지남");
        }
    }
}
