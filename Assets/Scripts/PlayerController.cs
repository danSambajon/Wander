using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float collisionOffset = 0.05f;
    public ContactFilter2D movementFilter;
    public bool canMove = true;

    Vector2 movementInput;
    Rigidbody2D rb;
    List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();
    Animator animator;
    SpriteRenderer spriterenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriterenderer = GetComponent<SpriteRenderer>();
    }

    // Checks for update every 0.02 seconds
    private void FixedUpdate()
    {
        if (canMove)
        {
            // Check for movement input
            if (movementInput != Vector2.zero)
            {
                // Try moving diagonally
                bool success = TryMove(movementInput);

                // If collided, try horizontally, then vertically
                if (!success)
                {
                    if (movementInput.x != 0)
                        success = TryMove(new Vector2(movementInput.x, 0));

                    if (!success && movementInput.y != 0)
                        success = TryMove(new Vector2(0, movementInput.y));
                }

                animator.SetBool("isMoving", success);
            }
            else
            {
                animator.SetBool("isMoving", false);
            }

            if (movementInput.x > 0)
            {
                spriterenderer.flipX = false;
            }
            else if (movementInput.x < 0)
            {
                spriterenderer.flipX = true;
            }
        }
    }
    
    // Moves then returns true if nothing to collide, else stay and return false
    private bool TryMove (Vector2 direction)
    {
        if (direction == Vector2.zero)
        {
            return false;
        }

        // Stores the number of bodies collided
        int count = rb.Cast(direction, movementFilter, castCollisions, moveSpeed * Time.fixedDeltaTime + collisionOffset);

        // If none, move then return true
        if (count == 0)
        {
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
            return true;
        }
        else
        {
            return false;
        }
    }

    // This is automatically called when movement action is fired
    void OnMove(InputValue movementValue)
    {
        // Movement direction is stored here
        movementInput = movementValue.Get<Vector2>();
    }

    void OnAttack()
    {
        animator.SetTrigger("isAttacking");
    }

    void LockMovement()
    {
        canMove = false;
    }

    void UnlockMovement()
    {
        canMove = true;
    }
}
