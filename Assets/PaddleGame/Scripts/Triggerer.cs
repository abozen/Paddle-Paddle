using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Triggerer : MonoBehaviour
{
    public Action action;
    [SerializeField] string targetTag = "Player";


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != targetTag) return;

        action?.Invoke();
        Debug.Log("Action: " + action.ToString());
    }
}
