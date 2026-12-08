using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioScript : MonoBehaviour
{
    public AudioSource source; 
    public AudioClip clip;

    //start is called before the first frame update
    public void Awake ()
    {
        source = GetComponent<AudioSource>();
    }
    public void OnTriggerEnter(Collider other)
    {
        source.Play();
    }

}


 
