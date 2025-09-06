using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed;
    [SerializeField] float sprintMultiplier, crouchMultiplier, acceleration;
    [Space(10)]
    [SerializeField] float jumpHeight;
    [SerializeField] float coyoteTime, wallslideGravity, jump_buffer;
    [Space(10)]
    [Header("Setup")]
    [SerializeField] bool timed = true;
    [SerializeField] float lifetime;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] GameObject flame, body;
    HUDnavigation HUDTimer;
    AudioHandler audioHandler;

    Rigidbody2D physics_body;
    SpriteRenderer bodysprite, flamesprite;
    Animator body_animator, flame_animator;
    Transform groundCheck;
    BoxCollider2D flame_hitbox, hitbox;
    Vector2 wallCheck = new Vector2(0.16f, 0.3f), groundCheckSize = new Vector2(0.2f, 0.03f), wallCheckSize = new Vector2(0.03f, 0.4f), movement;
    float direction, speed_multiplier, last_grounded, current_lifetime, death_time = 1f, restart_time = 1f, last_jump, wall_jump;
    bool canCancel = false, restarting = false, wall_sliding;
    TransitionHandler transitions;

    void Start()
    {
        StartCoroutine(WaitForUnity());
        HUDTimer = FindAnyObjectByType<UIDocument>().GetComponent<HUDnavigation>();
        current_lifetime = lifetime;
        physics_body = GetComponent<Rigidbody2D>();
        bodysprite = body.GetComponent<SpriteRenderer>();
        flamesprite = flame.GetComponent<SpriteRenderer>();
        body_animator = body.GetComponent<Animator>();
        flame_animator = flame.GetComponent<Animator>();
        hitbox = GetComponent<BoxCollider2D>();
        flame_hitbox = flame.GetComponent<BoxCollider2D>();
        transitions = GameObject.FindGameObjectWithTag("TransitionHandler").GetComponent<TransitionHandler>();
        groundCheck = transform;
        speed_multiplier = 1f;
    }
    private IEnumerator WaitForUnity()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        GetComponent<PlayerInput>().enabled = true;
        audioHandler = FindAnyObjectByType<AudioHandler>();
        audioHandler.PlayMatch();
    }

    void Update()
    {
        last_grounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0, groundLayer) ? coyoteTime : last_grounded;
        wall_sliding = Physics2D.OverlapBox((Vector2)groundCheck.position + wallCheck, wallCheckSize, 0, groundLayer) && last_grounded <= 0f;
        last_grounded -= Time.deltaTime;
        last_jump -= Time.deltaTime;

        if (last_grounded > 0f || wall_sliding)
        {
            wall_jump = 1f;
            body_animator.SetBool("IsJumping", false);
            flame_animator.SetBool("IsJumping", false);
        }

        if (timed)
        {
            current_lifetime -= Time.deltaTime * speed_multiplier;
        }
        HUDTimer.remaining_lifetime = current_lifetime / lifetime;
        if (current_lifetime < 0)
        {
            GetComponent<PlayerInput>().enabled = false;
            transitions.End();
            flame.SetActive(false);
            body_animator.SetBool("IsDead", true);
            death_time -= Time.deltaTime;
            if (death_time < 0)
            {
                die();
            }
        }
        if (Mathf.Round(physics_body.linearVelocityX) != 0)
        {
            bodysprite.flipX = Mathf.Round(physics_body.linearVelocityX) < 0;
            flamesprite.flipX = Mathf.Round(physics_body.linearVelocityX) < 0;
            wallCheck.x = Mathf.Abs(wallCheck.x) * Mathf.Sign(Mathf.Round(physics_body.linearVelocityX));
            body_animator.SetBool("IsWalking", true);
            flame_animator.SetBool("IsWalking", true);
        }
        else
        {
            physics_body.linearVelocityX = 0;
            body_animator.SetBool("IsWalking", false);
            flame_animator.SetBool("IsWalking", false);
        }
        if (restarting)
        {
            restart_time -= Time.deltaTime;
            if (restart_time < 0f)
            {
                die();
            }
        }
    }

    private void FixedUpdate()
    {
        if (last_jump > 0)
        {
            if (last_grounded > 0f || wall_sliding)
            {
                physics_body.linearVelocityY = 0;
                if (last_grounded > 0f)
                {
                    physics_body.AddForce(new Vector2(0, jumpHeight), ForceMode2D.Impulse);
                }
                else
                {
                    wall_jump = 0f;
                    physics_body.AddForce(new Vector2(((-jumpHeight) * Mathf.Sign(wallCheck.x)), jumpHeight * 0.9f), ForceMode2D.Impulse);
                }
                wall_sliding = false;
                last_grounded = 0f;
                last_jump = 0;
                canCancel = true;

                audioHandler.PlayJump();
                body_animator.SetBool("IsJumping", true);
                flame_animator.SetBool("IsJumping", true);
            }
        }
        if (wall_sliding && direction == Mathf.Sign(wallCheck.x))
        {
            physics_body.gravityScale = wallslideGravity;
            movement = Vector2.up * (-3f - physics_body.linearVelocityY);

            body_animator.SetBool("IsWallsliding", true);
            //flame_animator.SetBool("IsWallsliding", true);
        }
        else
        {
            physics_body.gravityScale = 1f;
            float speed_dif = (direction * speed * speed_multiplier) - physics_body.linearVelocityX;
            if (wall_jump < 1f)
            {
                speed_dif = speed_dif * wall_jump;
                wall_jump += Time.deltaTime;
            }
            movement = Vector2.right * (speed_dif * acceleration);

            body_animator.SetBool("IsWallsliding", false);
            //flame_animator.SetBool("IsWallsliding", false);
        }
        physics_body.AddForce(movement);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>().x;
    }

    public void OnRetry(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            restarting = true;
            transitions.End();
        }
        else if (context.canceled)
        {
            restarting = false;
            restart_time = 1f;
            transitions.Stop();
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            last_jump = jump_buffer;
        }
        else if (context.canceled && physics_body.linearVelocityY > 0 && canCancel)
        {
            physics_body.linearVelocityY = 0;
            canCancel = false;
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            flame_hitbox.size = new Vector2(0.3f, 0.4f);
            flame_hitbox.offset = new Vector2(0f, 0.12f);
            flame.GetComponent<FlameInteraction>().damage = 2f;
            speed_multiplier = speed_multiplier * sprintMultiplier;
            body_animator.SetBool("IsSprinting", true);
            flame_animator.SetBool("IsSprinting", true);
            HUDTimer.AnimateSprint();
        }
        else if (context.canceled)
        {
            flame_hitbox.size = new Vector2(0.2f, 0.2f);
            flame_hitbox.offset = new Vector2(0, 0.04f);
            flame.GetComponent<FlameInteraction>().damage = 1f;
            speed_multiplier = 1;
            body_animator.SetBool("IsSprinting", false);
            flame_animator.SetBool("IsSprinting", false);
            HUDTimer.ResetAnimation();
        }
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            flame_hitbox.size = new Vector2(0.1f, 0.1f);
            flame_hitbox.offset = new Vector2(0, 0f);
            flame.GetComponent<FlameInteraction>().damage = 0.5f;
            speed_multiplier = speed_multiplier * crouchMultiplier;
            body_animator.SetBool("IsCrouching", true);
            flame_animator.SetBool("IsCrouching", true);
            HUDTimer.AnimateCrouch();
        }
        else if (context.canceled)
        {
            flame_hitbox.size = new Vector2(0.2f, 0.2f);
            flame_hitbox.offset = new Vector2(0, 0.04f);
            flame.GetComponent<FlameInteraction>().damage = 1f;
            speed_multiplier = 1;
            body_animator.SetBool("IsCrouching", false);
            flame_animator.SetBool("IsCrouching", false);
            HUDTimer.ResetAnimation();
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            HUDTimer.Pause();
        }
    }

    public void TakeDamage(float ammount)
    {
        audioHandler.PlayHurt();
        current_lifetime -= ammount;
    }

    void die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
