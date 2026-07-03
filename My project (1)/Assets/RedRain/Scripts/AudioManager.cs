/*
AudioManager
Version 1.0

1. a central gameobject to handle audio;
*/

using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour {

    AudioSource AS;

    //set up on Awake
    void Awake()
    {

        AS = GetComponent<AudioSource>();

        if (AS == null)
        {
            AS = gameObject.AddComponent<AudioSource>();
        }

        AS.playOnAwake = false;
    }

    /// <summary>
    /// Plays the audio.
    /// </summary>
    /// <param name="audioClip">Audio clip.</param>
	public void PlayAudio(AudioClip audioClip)
    {
        AS.PlayOneShot(audioClip);
    }  

    /// <summary>
    /// Plays the audio.
    /// </summary>
    /// <param name="audioClip">Audio clip.</param>
    /// <param name="volume">Volume.</param>
    public void PlayAudio(AudioClip audioClip, float volume)
    {
        AS.PlayOneShot(audioClip,volume);
    }   



    //allows us to refer to this gameobject via a script with out referencing it in a variable
    #region SINGLETON PATTERN
    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<AudioManager>();
                
                if (_instance == null)
                {
                    GameObject go = new GameObject();
                    AudioManager AM = go.AddComponent<AudioManager>();

                    _instance = AM;
                }
            }
            
            return _instance;
        }
    }
    #endregion
}
