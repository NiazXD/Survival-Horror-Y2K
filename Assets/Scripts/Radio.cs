using UnityEngine;
using TMPro;

public class Radio : MonoBehaviour
{
    public bool playerInside;

    public AudioSource source;
    public AudioClip clip;
    public bool isMusicPlaying = false;

    public TMP_Text text;

    void Start()
    {
        source= GetComponent<AudioSource>();
        text.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            text.enabled = false;
        }
    }

    public void Interact()
    {
        source.PlayOneShot(clip);
    }
}
