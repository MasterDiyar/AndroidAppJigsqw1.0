using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    
    public AudioSource audioSource;
    public AudioClip pick;
    public AudioClip put;
    public AudioClip winFANFARI;

    void Awake()
    {
        Instance = this;
    }
    
    internal void PlayPick() => audioSource.PlayOneShot(pick);
    internal void PlayPut() => audioSource.PlayOneShot(put);
    internal void PlayWin() => audioSource.PlayOneShot(winFANFARI);
}
