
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

    private bool isDefeated = false;

    // Start is called once before the first execution of Update
    void Start()
    {
        // Get enemy Rigidbody
        if (enemRB == null)
        {
            enemRB = GetComponent<Rigidbody>();
        }

        // Find Player
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerRB = player.GetComponent<Rigidbody>();
            playerMove = player.GetComponent<PlayerMovement>();
        }
        else
        {
            Debug.LogError("Player GameObject with tag 'Player' not found!");
        }

        // Check required components
        if (enemRB == null)
        {
            Debug.LogError("Enemy Rigidbody is missing!");
        }

        if (playerRB == null)
        {
            Debug.LogError("Player Rigidbody is missing!");
        }

        if (playerMove == null)
        {
            Debug.LogError("PlayerMovement component is missing!");
        }
    }

    // Update is called once per physics frame
    void FixedUpdate()
    {
        if (isDefeated)
            return;

        if (enemRB == null || playerRB == null)
            return;

        // Handle enemy invincibility frames
        if (isIframed)
        {
            time += Time.fixedDeltaTime;

            if (time >= Iframes)
            {
                isIframed = false;
                time = 0.0f;
            }
        }

        // Keep enemy at its current Y position
        yPos = enemRB.transform.position.y;

        // Move enemy toward player
        Vector3 temp = Vector3.MoveTowards(
            enemRB.transform.position,
            playerRB.transform.position,
            enemSpeed * Time.fixedDeltaTime
        );

        enemRB.transform.position = new Vector3(
            temp.x,
            yPos,
            temp.z
        );

        // Face the player
        enemRB.transform.LookAt(
            new Vector3(
                playerRB.transform.position.x,
                yPos,
                playerRB.transform.position.z
            )
        );
    }

    // Enemy takes damage from player
    public void EnemyHit(int damage)
    {
        if (isDefeated || isIframed)
            return;

        enemHP -= damage;
        isIframed = true;

        Debug.Log("Enemy hit for " + damage +
                  " damage. Remaining HP: " + enemHP);

        if (enemHP <= 0)
        {
            EnemyDefeated();
        }
    }

    // Handle enemy defeat
    private void EnemyDefeated()
    {
        if (isDefeated)
            return;

        isDefeated = true;

        Debug.Log("Enemy Defeated!");

        // Remove enemy from player's hurtbox list
        if (playerMove != null && playerMove.eneminHurtbox != null)
        {
            playerMove.eneminHurtbox.Remove(gameObject);
        }

        // Release enemy back into object pool
        if (enemyPool != null)
        {
            enemyPool.Release(this);
        }
        else
        {
            Debug.LogWarning("Enemy Pool is missing. Destroying enemy instead.");
            Destroy(gameObject);
        }
    }

    // Enemy jumping
    public void Jump()
    {
        if (enemRB == null || !isGrounded || isDefeated)
            return;

        enemRB.AddForce(
            0,
            enemJumpSpeed,
            0,
            ForceMode.Impulse
        );

        isGrounded = false;
    }

    // Assign object pool
    public void SetPool(IObjectPool<EnemyMovement> pool)
    {
        enemyPool = pool;
    }

    // Enemy damages player on contact
    private void OnCollisionEnter(Collision collision)
    {
        if (isDefeated)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Contacted Player");

            // Damage player
            if (playerMove != null)
            {
                playerMove.PlayerHit(enemDam);
            }
            else
            {
                Debug.LogError("PlayerMovement reference is missing!");
            }

            // Return enemy to pool
            if (enemyPool != null)
            {
                enemyPool.Release(this);
            }
            else
            {
                Debug.LogWarning("Enemy Pool is missing. Destroying enemy instead.");
                Destroy(gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    // Detect when enemy enters player hurtbox
    private void OnTriggerEnter(Collider other)
    {
        if (isDefeated)
            return;

        if (other.CompareTag("Hurtbox"))
        {
            if (playerMove != null && playerMove.eneminHurtbox != null)
            {
                if (!playerMove.eneminHurtbox.Contains(gameObject))
                {
                    playerMove.eneminHurtbox.Add(gameObject);
                }
            }
        }
    }

    // Detect when enemy exits player hurtbox
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hurtbox"))
        {
            if (playerMove != null && playerMove.eneminHurtbox != null)
            {
                playerMove.eneminHurtbox.Remove(gameObject);
            }
        }
    }
}
