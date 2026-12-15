
using UnityEngine;

public class SlotAudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource reelSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip leverPull;
    [SerializeField] private AudioClip reelSpin;
    [SerializeField] private AudioClip reelStop;
    [SerializeField] private AudioClip winSound;

    public void PlayButtonClick()
    {
        PlayEffect(buttonClick);
    }

    public void PlayLeverPull()
    {
        PlayEffect(leverPull);
    }

    public void StartReelSound()
    {
        if (reelSpin == null)
            return;

        reelSource.clip = reelSpin;
        reelSource.loop = true;
        reelSource.Play();
    }

    public void StopReelSound()
    {
        reelSource.Stop();
    }

    public void PlayReelStop()
    {
        PlayEffect(reelStop);
    }

    public void PlayWinSound()
    {
        PlayEffect(winSound);
    }

    // Play individual effects without interrupting others.
    private void PlayEffect(AudioClip clip)
    {
        if (clip != null)
            effectsSource.PlayOneShot(clip);
    }
}
