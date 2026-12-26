using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolableObject : MonoBehaviour
{
    public float lastUsedTime;

    public void MarkUsed()
    {
        lastUsedTime = Time.time;
    }
}
