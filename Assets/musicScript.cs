using System.Threading.Tasks;
using UnityEngine;

public class musicScript : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clip2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async Task Start()
    {
        int audioRunTime = (int)(audioSource.clip.length/audioSource.pitch * 1000f);
        await Task.Delay(audioRunTime);
        audioSource.clip = clip2;
        audioSource.Play();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
