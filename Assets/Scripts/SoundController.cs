using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioClip ClickSound;

    private float GetSoundVolume()
    {
        GameObject go = GameObject.Find("AudioController");
        if (go != null)
        {
            AudioController ac = go.GetComponent<AudioController>();
            if (ac != null)
            {
                return ac.SoundSFX.volume;
            }
        }
        return 1f; // по умолчанию
    }

    public void OnClickSoindButton()
    {
        float vol = GetSoundVolume();
        if (vol <= 0.01f) return;

        if (ClickSound != null)
        {
            AudioSource.PlayClipAtPoint(ClickSound, Vector3.zero, vol);
        }
    }
}