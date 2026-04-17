using UnityEngine;

/// <summary>
/// Plays audio clips on demand.
/// </summary>
public class SFXManager_gabriel : MonoBehaviour {

    public AudioClip backgroundSound;
    public AudioClip winSound;
    public AudioClip deathSound;
    public AudioClip rainSound;
    public AudioClip dropSound;
    public AudioClip digSound;
    public AudioClip healSound;
    public AudioClip nutrientSound;
    private AudioSource audioSource;

    void Awake(){
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Plays a given sound clip.
    /// </summary>
    /// <param name="audio"></param>
    private void Play(AudioClip audio){
        AudioSource.PlayClipAtPoint(
            audio,
            Camera.main.transform.position, 
            0.5f
        );
    }

    public void PlayWinSound(){
        Play(winSound);
    }
    public void PlayDeathSound(){
        Play(deathSound);
    }
    public void PlayRainSound(){
        Play(rainSound);
    }
     public void PlayDropSound(){
        Play(dropSound);
    }
    public void PlayNutrientSound(){
        Play(nutrientSound);
    }
    public void PlayDigSound(){
        Play(digSound);
    }
    public void PlayBackgroundSound(){
        audioSource.clip = backgroundSound;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlayHealSound(){
        Play(healSound);
    }

    /// <summary>
    /// Stops all currently playing audio sources in the scene.
    /// </summary>
    public void StopCurrentSound(){

        if(audioSource != null && audioSource.isPlaying){
            audioSource.Stop();
        }

        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        foreach(AudioSource source in allAudioSources){
            if(source.isPlaying){
                source.Stop();
            }
        }
    }
}
