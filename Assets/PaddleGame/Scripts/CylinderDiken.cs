using System.Collections;
using System.Collections.Generic;
using PaddleGame;
using UnityEngine;

public class CylinderDiken : MonoBehaviour
{
    [SerializeField] private RotatingObstacle rotatingObstacle;
    [SerializeField] private Vector3 moveDirection;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float moveDistance;
    [SerializeField] private Triggerer triggerer;


    private Vector3 startPos;
    private Vector3 endPos;

    private bool isActive = false;

    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        endPos = startPos + moveDistance * moveDirection;
        triggerer.action = this.TriggerObstacle;
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            transform.position = Vector3.MoveTowards(transform.position, endPos, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, endPos) < 0.1f)
            {
                ResetObject();
            }
        }
    }

    public void TriggerObstacle()
    {
        rotatingObstacle.enabled = true;
        isActive = true;
    }

    private void ResetObject()
    {
        rotatingObstacle.enabled = false;
        isActive = false;
        transform.position = startPos;
    }

}
