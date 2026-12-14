using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerRollingAudio : MonoBehaviour
{
    private CharacterController controller;
    private AudioSource rollingAudio;

    public float movementThreshold = 0.1f;
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        rollingAudio = GetComponent<AudioSource>();

        rollingAudio.loop = true;
        rollingAudio.playOnAwake = false;
    }

    void LateUpdate()
    {
        Vector3 horizontalVelocity = new Vector3(
            controller.velocity.x,
            0f,
            controller.velocity.z
        );

        bool isMoving = horizontalVelocity.magnitude > movementThreshold;

        if (isMoving)
        {
            if (!rollingAudio.isPlaying)
            {
                rollingAudio.Play();
            }
        }
        else
        {
            if (rollingAudio.isPlaying)
            {
                rollingAudio.Stop();
            }
        }
    } 
}