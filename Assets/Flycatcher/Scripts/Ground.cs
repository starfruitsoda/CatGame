using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ground : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        MovementController.isGrounded = true;
        Debug.Log("Grounded!");
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        MovementController.isGrounded = false;
        Debug.Log("Left Ground.");
    }
}
