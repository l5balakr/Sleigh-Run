
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SleighVisuals : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector3 previousPosition;

    [SerializeField] private float flipDeadzone = 0.001f;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        previousPosition = transform.position;
    }

    void LateUpdate()
    {
        float movementX =
            transform.position.x - previousPosition.x;

        // Moving right
        if (movementX > flipDeadzone)
        {
            spriteRenderer.flipX = false;
        }
        // Moving left
        else if (movementX < -flipDeadzone)
        {
            spriteRenderer.flipX = true;
        }

        previousPosition = transform.position;
    }
}
