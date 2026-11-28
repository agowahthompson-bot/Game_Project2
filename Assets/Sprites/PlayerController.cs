using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Components
    private Rigidbody2D rb;
    private Animator ani;
    
    //Movement
    public float moveSpeed = 7f;
    public float jumpforce = 14f;
    private Vector2 direction = Vector2.zero;
    private Vector2 velocity = Vector2.zero;
    private bool is_grounded = true;
    
    //Boundary Limits
    public bool use_bounds = true;
    public float min_x = -8f;
    public float max_x = 8f;
    public float min_y = -4.5f;
    public float max_y = 4.5f;

    //Jump Audio
    public AudioSource jump_audio_source;
    public AudioClip jump_sound;
    public float jump_sound_cooldown = 0.15f;
    private float last_jump_sound_time = -999f;
     
    void Start()
    {
            //Get Components
            rb = GetComponent<Rigidbody2D>();
            ani = GetComponent<Animator>();
    }

    void Update()
{
        //Flip Sprite Scale based on Input
        if (direction.x > 0)
        {
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }
        else if (direction.x < 0)
        {
           transform.localScale = new Vector3(-0.3f, 0.3f, 1f);
        }
    
        // Animator
        if (ani != null)
        {
            // Ducking input (Down Arrow or S)
            bool isDucking = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
            ani.SetBool("IsDucking", isDucking);
        }
    }

    void FixedUpdate()
    {
        // Left/Right Input
        direction.x = Input.GetAxisRaw("Horizontal");
        Debug.Log("Horizontal: " + direction.x);
        direction.y = 0f;
        direction = direction.normalized;

        //Construct Velocity Vector
        velocity = direction * moveSpeed;

        //Move Horizontal
        if (rb != null)
        {
        rb.linearVelocity = new Vector2(velocity.x, rb.linearVelocity.y);
        }
    }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            string obj_name = collision.gameObject.name.ToLower();

        // Automatic bounce ONLY when landing on a platform from above
        if (obj_name.Contains("platform") && collision.relativeVelocity.y >= 0f)
        {
            Debug.Log("Bouncing on platform! Applying jumpforce: " + jumpforce);
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
            }
            is_grounded = false;

            TryPlayJumpSound();
        }
    }

    private void TryPlayJumpSound()
    {
        if (jump_audio_source == null || jump_sound == null)
            return;

        if (Time.time - last_jump_sound_time < jump_sound_cooldown)
            return;

        last_jump_sound_time = Time.time;
        jump_audio_source.Stop();
        jump_audio_source.PlayOneShot(jump_sound);
    }
}