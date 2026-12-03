using System.Collections.Generic;
using UnityEngine;

public class LifeCycle : MonoBehaviour
{
    int frame = 0;
    void Update()
    {
        frame++;
        if (frame <= 2) Debug.Log("Update " + frame);
    }

    void Start()
    {
        Debug.Log("Start");
    }

    void Awake() { Debug.Log("Awake"); }
}
