using UnityEngine;

[RequireComponent(typeof(PlayerController), typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip footStepSFX;
    [SerializeField] private float walkStepInterval = 0.35f;
    [SerializeField] private float sprintStepInterval = 0.22f;
    [SerializeField] private float volume = 0.8f;

    private PlayerController movement;
    private AudioSource audioSource;
    private float stepTimer;

    private void Awake()
    {
        movement = GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || footStepSFX == null || movement == null || !movement.IsMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer > 0f)
            return;

        audioSource.PlayOneShot(footStepSFX, volume);
        stepTimer = IsSprinting() ? sprintStepInterval : walkStepInterval;
    }

    private bool IsSprinting()
    {
        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }
}
