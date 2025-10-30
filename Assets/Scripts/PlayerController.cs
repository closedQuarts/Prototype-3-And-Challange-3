using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody playerRb;
    private Animator playerAn;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    private AudioSource playerAudio;
    public float JumpForce = 10.0f;
    public float GravityModifier = 1.0f;
    public bool OnGround = true;
    public bool GameOver = false;
    
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAn = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        Physics.gravity *= GravityModifier;
        //playerRb.AddForce(Vector3.up * 1000);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && OnGround && GameOver == false)
        {
            playerRb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            playerAn.SetTrigger("Jump_trig");
            OnGround = false;
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSound);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            OnGround = true;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver = true;
            playerAn.SetBool("Death_b", true);
            playerAn.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtParticle.Stop();
            playerAudio.PlayOneShot(crashSound);
            Debug.Log("Game Over!");
        }
    }
}
