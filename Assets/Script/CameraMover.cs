using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public Animator animator;
    public static bool is1Stay;
    public static bool is2Stay;
    public static bool is3Stay;

    private void FixedUpdate()
    {
        animator.SetBool("is1Stay", is1Stay);
        animator.SetBool("is2Stay", is2Stay);
        animator.SetBool("is3Stay", is3Stay);
    }
}
