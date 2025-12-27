using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public float playAfter;
    public int[] id;
    public bool pitch;

    void Start()
    {
        Invoke("plau", playAfter);
    }

    void plau()
    {
        SoundsController.PlaySound(id, pitch);
    }
}
