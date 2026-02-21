using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    public AudioSource coinSound;
    public AudioSource damageSound;
    public AudioSource healSound;
    public AudioSource backgroundMusic;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }
    }
    
    public void PlayCoinSound()
    {
        if (coinSound != null)
        {
            coinSound.Play();
        }
    }
    
    public void PlayDamageSound()
    {
        if (damageSound != null)
        {
            damageSound.Play();
        }
    }
    
    public void PlayHealSound()
    {
        if (healSound != null)
        {
            healSound.Play();
        }
    }
}