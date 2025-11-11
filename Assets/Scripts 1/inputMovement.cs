using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class BallManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;

    private void FixedUpdate()
    {
        Hareket();
    }

    private void Hareket()
    {
        float horizontal =  Input.GetAxis("Horizontal");
        Vector3 direction = new Vector3(horizontal, 0f, 0F);
        transform.Translate(direction * (moveSpeed * Time.deltaTime) , Space.World);
    }
}