using System.Collections;
using System.Collections.Generic;
using PaddleGame;
using UnityEngine;

public class DirectionChanger : MonoBehaviour
{
    public InputManager inputManager;
    [SerializeField] private bool inverse = true;
    
    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Player")
        {
            if (inputManager != null)
            {
                inputManager.SetInverseDirection(inverse);
            }
        }
    }
}
