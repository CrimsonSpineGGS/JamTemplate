using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerController : Singleton<PlayerController>
{
    public bool CanMove = true;
    public bool CanLook = false;
    [Header("Movement Parameters")]
    [SerializeField] private float walkSpeed = 5f;
    public bool dying = false;

    [Header("Look Parameters")]
    [SerializeField, Range(0f, 10f)] private float lookSpeedX = 2.0f;
    [SerializeField, Range(0f, 10f)] private float lookSpeedY = 2.0f;
    [SerializeField, Range(0f, 180f)] private float upperLookLimit = 80f;
    [SerializeField, Range(0f, 180f)] private float lowerLookLimit = 80f;

    [Header("Footsteps Parameters")]
    [SerializeField] private bool enableFootsteps = true;
    [SerializeField] private float baseStepSpeed = 0.5f;
    [SerializeField] private PauseManager pauseManager;

    private float footstepTimer = 0f;
    private float GetCurrentOffset => baseStepSpeed;

    private Camera playerCamera;
    private CharacterController characterController;
    private Vector3 moveDirection;
    private Vector2 currentInput;
    private float rotationX = 0f;

    void Awake()
    {
        base.Awake();
        playerCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Start()
    {
        // TutoManager.Instance.ShowTuto();
    }

    void Update()
    {
        if (CanMove)
        {
            HandleMovementInput();

            if (CanLook)
                HandleMouseLook();

            if (enableFootsteps)
            {
                HandleFootsteps();
            }

            ApplyFinalMovements();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseManager.PauseOpen();
        }
    }

    private void HandleMovementInput()
    {
        currentInput = new Vector2(walkSpeed * Input.GetAxisRaw("Vertical"), walkSpeed * Input.GetAxis("Horizontal"));

        float moveDirectionY = moveDirection.y;
        moveDirection = (transform.TransformDirection(Vector3.forward) * currentInput.x) + (transform.TransformDirection(Vector3.right) * currentInput.y);
        moveDirection.y = moveDirectionY;
        moveDirection = moveDirection.normalized * Mathf.Clamp(moveDirection.magnitude, 0, walkSpeed);
    }

    private void HandleMouseLook()
    {
        rotationX -= Input.GetAxis("Mouse Y") * lookSpeedY;
        rotationX = Mathf.Clamp(rotationX, -upperLookLimit, lowerLookLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeedX, 0);
    }

    private void HandleFootsteps()
    {
        if (!characterController.isGrounded) return;

        if (currentInput == Vector2.zero)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            AudioManager.Instance.PlayStep();
            footstepTimer = GetCurrentOffset;
        }
    }

    private void ApplyFinalMovements()
    {
        if (!characterController.isGrounded)
            moveDirection.y += Physics.gravity.y * Time.deltaTime;

        characterController.Move(moveDirection * Time.deltaTime);
    }

    private IEnumerator DeathSequence()
    {
        if (dying)
            yield return null;

        dying = true;

        yield return new WaitForSeconds(5f);

        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlayMusic(AudioManager.Instance.MusicMainMenu);
        SceneManager.LoadScene("MainMenu");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor(bool lockCursor)
    {
        if (lockCursor)
            Cursor.lockState = CursorLockMode.Locked;
        else
            Cursor.lockState = CursorLockMode.Confined;

        Cursor.visible = !lockCursor;
    }

    // private void fadeInGameOverText()
    // {
    //     LeanTween.value(
    //         gameOverText.gameObject,
    //         gameOverText.color.a,
    //         1f,
    //         1f
    //     )
    //     .setEase(LeanTweenType.easeInOutQuad)
    //     .setOnUpdate((float alpha) =>
    //     {
    //         Color color = gameOverText.color;
    //         color.a = alpha;
    //         gameOverText.color = color;
    //     });
    // }
}
