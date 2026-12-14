using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource soundEffectsSource;
    public AudioSource ovenSource;

    [Header("Sound Effects")]
    public AudioClip interactionSound;
    public AudioClip pageFlipSound;
    public AudioClip deliveryCompleteSound;
    public AudioClip kneadingSound;
    public AudioClip cuttingSound;
    public AudioClip shapingSound;
    public AudioClip ovenBakingSound;
    public AudioClip tutorialDing;

    void Awake()
    {
        Instance = this;
    }
    public void PlayInteraction()
    {
        soundEffectsSource.PlayOneShot(interactionSound);
    }
    public void PlayPageFlip()
    {
        soundEffectsSource.PlayOneShot(pageFlipSound);
    }
    public void PlayDeliveryComplete()
    {
        soundEffectsSource.PlayOneShot(deliveryCompleteSound);
    }
    public void PlayKneading()
    {
        soundEffectsSource.PlayOneShot(kneadingSound);
    }

    public void PlayCutting()
    {
        soundEffectsSource.PlayOneShot(cuttingSound);
    }
    public void PlayShaping()
    {
        soundEffectsSource.PlayOneShot(shapingSound);
    }
    public void StartOvenSound()
    {
        if (ovenSource.clip != ovenBakingSound)
        ovenSource.clip = ovenBakingSound;

        if (!ovenSource.isPlaying)
        ovenSource.Play();
    }

    public void StopOvenSound()
    {
        ovenSource.Stop();
    }
    public void PlayTutorialDing()
    {
        soundEffectsSource.PlayOneShot(tutorialDing);
    }
}