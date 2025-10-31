using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorEnter : MonoBehaviour
{
    [SerializeField] AudioClip openingDoorSFX;


    void Start()
    {
        GetComponent<Animator>().SetTrigger("Open");
    }

    void OpenDoorSFX()
    {
        AudioSource.PlayClipAtPoint(openingDoorSFX, Camera.main.transform.position);
    }
}
