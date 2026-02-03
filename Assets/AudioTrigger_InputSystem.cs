using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTrigger_InputSystem : MonoBehaviour
{
    public AudioSource audioSource;

    public void OnPlay(InputAction.CallbackContext context)
    {
        if (context.performed)
            audioSource.Play();
    }

    public void OnStop(InputAction.CallbackContext context)
    {
        if (context.performed)
            audioSource.Stop();
    }
}
