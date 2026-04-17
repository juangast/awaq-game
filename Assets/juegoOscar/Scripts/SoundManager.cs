using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip scrub;
    public AudioClip spray;
    public AudioClip ding;
    public AudioClip wrong;
    public AudioClip click;
    public AudioClip bell;

    public void PlayScrub()
    {
        AudioSource.PlayClipAtPoint(scrub,Camera.main.transform.position);
    }

    public void PlaySpray()
    {
        AudioSource.PlayClipAtPoint(spray,Camera.main.transform.position);
    }

    public void PlayDing()
    {
        AudioSource.PlayClipAtPoint(ding,Camera.main.transform.position,0.5f);
    }

    public void PlayError()
    {
        AudioSource.PlayClipAtPoint(wrong,Camera.main.transform.position,0.7f);
    }

    public void PlayClick()
    {
        AudioSource.PlayClipAtPoint(click,Camera.main.transform.position);
    }

    public void PlayBell()
    {
        AudioSource.PlayClipAtPoint(bell,Camera.main.transform.position);
    }
}
