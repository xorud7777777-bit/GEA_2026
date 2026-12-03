using System.Collections;
using UnityEngine;

public class Countdown : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(Count(3));
    }
    IEnumerator Count(int from)
    {
        for (int i = from; i > 0; i--)
        {
            Debug.Log(i);
            yield return new WaitForSeconds(1f);
        }
        Debug.Log("시작!");
    }
}
