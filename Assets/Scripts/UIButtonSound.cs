using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip navigationSound;
    [SerializeField] private AudioClip confirmSound;

    public float ConfirmSoundDuration => confirmSound != null ? confirmSound.length : 0f;

    public void PlayNavigation()
    {
        if (audioSource != null && navigationSound != null)
        {
            audioSource.PlayOneShot(navigationSound);
        }
    }

    public void PlayConfirm()
    {
        if (audioSource != null && confirmSound != null)
        {
            audioSource.PlayOneShot(confirmSound);
        }
    }
}
