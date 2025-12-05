using System.Threading;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D myRigidBody;
    public float deathTorque = 0.5f;
    public static bool playerDead = false;
    [SerializeField] private float speed = 10f;
    [SerializeField] private ParticleSystem jetpackBullets;
    // Start is called before the first frame update

    private bool IsFlyingInput()
    {
        return Input.GetKey(KeyCode.Space)
            || Input.GetKey(KeyCode.UpArrow)
            || Input.GetKey(KeyCode.Mouse0)
            || Input.GetKey(KeyCode.W);
    }

    // Update is called once per frame
    void Update()
    {
        if (IsFlyingInput() && !playerDead)
        {
            myRigidBody.AddForce(Vector2.up * speed, ForceMode2D.Force);
            
            if (!jetpackBullets.isPlaying)
            {
                jetpackBullets.Clear();
                jetpackBullets.Play();
            }
        }
        else
        {
            if (jetpackBullets.isPlaying)
            {
                jetpackBullets.Stop();
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        myRigidBody.constraints = RigidbodyConstraints2D.None;
        if (!playerDead && other.gameObject.CompareTag("Laser"))
        {
            playerDead = true;
            GameManager.isSlowingDown = true;
            
            float randomTorque = Random.Range(-deathTorque, deathTorque);
            myRigidBody.AddTorque(randomTorque, ForceMode2D.Impulse);
        }
    }
}
