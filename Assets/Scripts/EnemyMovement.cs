
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

public class EnemyMovement : MonoBehaviour
{
    private IObjectPool<EnemyMovement> enemyPool;

    public Rigidbody enemRB;
    public float enemSpeed = 1.0f;
    public float enemJumpSpeed = 3.0f;
    public int enemDam = 20;
    public int enemHP = 30;

    public Rigidbody playerRB;
    public PlayerMovement playerMove;
    public float yPos = 0.0f;
    public bool isGrounded = true;

    public float Iframes = 1.0f;
    public float time = 0.0f;
    public bool isIframed = false;

    // Start is called once before the first execution of Update
    void Start()
    {
        playerRB = GameObject.FindWithTag("Player").GetComponent<Rigidbody>();
        playerMove = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isIframed)
        {
            time += Time.deltaTime;
            if (time >= Iframes)
            {
                isIframed = false;
                time = 0.0f;
            }
        }
        yPos = enemRB.gameObject.transform.position.y;

        Vector3 temp = Vector3.MoveTowards(
            enemRB.gameObject.transform.position,
            playerRB.gameObject.transform.position,
            enemSpeed * Time.fixedDeltaTime
        );

        enemRB.gameObject.transform.position = new Vector3(temp.x, yPos, temp.z);

        //for normal enemies that aren't janky use this
        //enemRB.transform.LookAt(new Vector3(playerRB.gameObject.transform.position.x, yPos, playerRB.gameObject.transform.position.z));

        enemRB.transform.LookAt(new Vector3(playerRB.gameObject.transform.position.x, yPos, playerRB.gameObject.transform.position.z));
    }

    // Enemy takes damage from player
    public void EnemyHit(int damage)
    {
        if (isIframed == false)
        {
            enemHP -= damage;
            isIframed = true;

            Debug.Log("Enemy hit for " + damage +
                      " damage. Remaining HP: " + enemHP);
        }

        if (enemHP <= 0)
        {
            Debug.Log("Enemy Defeated!");
            enemyPool.Release(this);
            playerMove.eneminHurtbox.Remove(gameObject);
            //Destroy(gameObject);
        }
    }

    public void Jump()
    {
        enemRB.AddForce(0, enemJumpSpeed, 0, ForceMode.Impulse);
        isGrounded = false;
    }

    public void SetPool(IObjectPool<EnemyMovement> pool)
    {
        enemyPool = pool;
    }

    // Enemy damages player on contact
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Contacted Player");
            playerMove.PlayerHit(enemDam);
            enemyPool.Release(this);
        }

        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hurtbox"))
        {
            playerMove.eneminHurtbox.Add(gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hurtbox"))
        {
            playerMove.eneminHurtbox.Remove(gameObject);
        }
    }
}
