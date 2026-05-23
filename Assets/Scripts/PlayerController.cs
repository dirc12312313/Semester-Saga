using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 3f;
    public float sprintMultiplier = 5f;
    public LayerMask solidObjectsLayer;

    private bool isMoving;
    private bool inputLocked;
    private Vector2 input;
    private Animator animator;
    private Rigidbody2D rb;

    public bool IsMoving => isMoving;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        if (isMoving || inputLocked) return;

        // ✅ Get full 2D input (diagonals allowed)
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        // Normalize vector so diagonal isn't faster
        input = input.normalized;

        if (input != Vector2.zero)
        {
            animator.SetFloat("moveX", input.x);
            animator.SetFloat("moveY", input.y);

            // Apply sprint multiplier when Shift is held
            float currentSpeed = moveSpeed;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                currentSpeed *= sprintMultiplier;

            Vector2 targetPos = rb.position + input;

            if (IsWalkable(targetPos))
                StartCoroutine(Move(targetPos, currentSpeed));
        }

        animator.SetBool("isMoving", isMoving);
    }

    private IEnumerator Move(Vector2 targetPos, float speed)
    {
        isMoving = true;

        while ((targetPos - rb.position).sqrMagnitude > Mathf.Epsilon)
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position, targetPos, speed * Time.deltaTime);
            rb.MovePosition(newPos);
            yield return null;
        }

        rb.MovePosition(targetPos);
        isMoving = false;
    }

    private bool IsWalkable(Vector2 targetPos)
    {
        // Slightly smaller box helps avoid clipping on corners
        Vector2 boxSize = new Vector2(0.75f, 0.75f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(targetPos, boxSize, 0f, solidObjectsLayer);

        foreach (Collider2D hit in hits)
        {
            if (!hit.isTrigger)
                return false;
        }

        return true;
    }

    // 🧩 Called by MapTransition after teleport
    public void StopMovement(float lockDuration = 0.25f)
    {
        StopAllCoroutines();
        isMoving = false;
        input = Vector2.zero;
        animator.SetBool("isMoving", false);
        StartCoroutine(LockInputTemporarily(lockDuration));
    }

    private IEnumerator LockInputTemporarily(float t)
    {
        inputLocked = true;
        yield return new WaitForSeconds(t);
        inputLocked = false;
    }
}
