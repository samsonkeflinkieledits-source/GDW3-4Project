
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    public GameObject swingSwordAudio;
    public Rigidbody rbPlayer;
    public GameObject dirPos;
    public GameObject RPos;
    public GameObject UPos;
    public GameObject cam;

    public float playerSpeed = 0.25f;
    public float airSpeed = 0.5f;
    public float jumpSpeed = 3.0f;
    public float slideSpeed = 15.0f;

    public float xPos = 0.0f;
    public float yPos = 0.0f;
    public float zPos = 0.0f;

    public float forwardVal = 0.0f;
    public float rightVal = 0.0f;
    public float upVal = 0.0f;
    public float slideVal = 0.0f;

    public bool isGrounded = false;
    public bool isSliding = false;

    float SlideTimer = 0.0f;
    public float SlideCooldown = 1.0f;

    public float HealthMax = 100.0f;
    float healthCurr;

    // Enemy detection list
    public List<GameObject> eneminHurtbox = new List<GameObject>();

    // Attack Variables
    public int attackDamage = 25;
    public float attackRange = 2.0f;
    public float attackCooldown = 0.5f;
    public float attackRadius = 0.75f;

    private float attackTimer = 0.0f;

    // Start
    void Start()
    {
        healthCurr = HealthMax;

        if (rbPlayer == null)
            rbPlayer = GetComponent<Rigidbody>();

        if (rbPlayer == null)
            Debug.LogError("Player Rigidbody is missing!");

        if (cam == null)
            Debug.LogError("Player camera reference is missing!");

        if (dirPos == null || RPos == null)
            Debug.LogError("Movement position references are missing!");
    }

    // Update
    void Update()
    {
        if (rbPlayer == null || !gameObject.activeInHierarchy)
            return;

        SlideTimer += Time.deltaTime;
        attackTimer += Time.deltaTime;

        // Forward movement
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                forwardVal = isGrounded ? playerSpeed : airSpeed;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                forwardVal = isGrounded ? -playerSpeed : -airSpeed;
            }

            // Right movement
            if (Keyboard.current.dKey.isPressed)
            {
                rightVal = isGrounded ? playerSpeed : airSpeed;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                rightVal = isGrounded ? -playerSpeed : -airSpeed;
            }

            // Jump
            if (Keyboard.current.spaceKey.isPressed && isGrounded)
            {
                upVal = jumpSpeed;
            }

            // Slide
            if (Keyboard.current.ctrlKey.isPressed &&
                !isSliding && isGrounded)
            {
                Sliding();
            }
        }

        // Sword Attack
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (attackTimer >= attackCooldown)
            {
                Attack();
                attackTimer = 0.0f;
            }
        }

        // Slide cooldown
        if (SlideTimer >= SlideCooldown && isSliding)
        {
            isSliding = false;

            if (cam != null)
                cam.transform.localPosition = new Vector3(0, 0.5f, 0);

            Debug.Log("Slide Done");
            slideVal = 0;
        }

        // Ground detection
        if (yPos > rbPlayer.transform.position.y)
        {
            isGrounded = false;
        }

        xPos = rbPlayer.transform.position.x;
        yPos = rbPlayer.transform.position.y;
        zPos = rbPlayer.transform.position.z;

        // Clean destroyed enemies from list
        CleanEnemyList();
    }

    // Physics Update
    private void FixedUpdate()
    {
        if (rbPlayer == null || dirPos == null || RPos == null)
            return;

        rbPlayer.transform.position = Vector3.MoveTowards(
            rbPlayer.transform.position,
            dirPos.transform.position,
            forwardVal
        );

        rbPlayer.transform.position = Vector3.MoveTowards(
            rbPlayer.transform.position,
            RPos.transform.position,
            rightVal
        );

        if (upVal != 0.0f)
        {
            rbPlayer.AddForce(0, upVal, 0, ForceMode.Impulse);
            isGrounded = false;
        }

        forwardVal = 0.0f;
        rightVal = 0.0f;
        upVal = 0.0f;
    }

    // Sliding
    void Sliding()
    {
        if (rbPlayer == null || dirPos == null || cam == null)
            return;

        slideVal = slideSpeed;

        Vector3 dir = -(
            rbPlayer.transform.position -
            dirPos.transform.position
        ).normalized;

        Vector3 dirfinal = dir * slideVal;

        rbPlayer.AddForce(dirfinal, ForceMode.Impulse);

        SlideTimer = 0.0f;

        cam.transform.localPosition = new Vector3(0, 0.25f, 0);

        isSliding = true;

        Debug.Log("Just slided, slid? slode? " + slideVal);

        slideVal = 0.0f;
    }

    // Remove destroyed or inactive enemies
    void CleanEnemyList()
    {
        for (int i = eneminHurtbox.Count - 1; i >= 0; i--)
        {
            GameObject enemy = eneminHurtbox[i];

            if (enemy == null || !enemy.activeInHierarchy)
            {
                eneminHurtbox.RemoveAt(i);
            }
        }
    }

    // Sword Attack
    void Attack()
    {
        Debug.Log("Attacked");

        // Play sword sound
        if (swingSwordAudio != null)
        {
            AudioSource audio = swingSwordAudio.GetComponent<AudioSource>();

            if (audio != null)
                audio.Play();
        }

        // Clean list before attacking
        CleanEnemyList();

        // Check enemies inside hurtbox
        for (int i = eneminHurtbox.Count - 1; i >= 0; i--)
        {
            GameObject enemy = eneminHurtbox[i];

            if (enemy == null)
            {
                eneminHurtbox.RemoveAt(i);
                continue;
            }

            if (!enemy.activeInHierarchy)
            {
                eneminHurtbox.RemoveAt(i);
                continue;
            }

            if (enemy.CompareTag("Enemy"))
            {
                EnemyMovement enemyHealth =
                    enemy.GetComponent<EnemyMovement>();

                if (enemyHealth != null)
                {
                    enemyHealth.EnemyHit(attackDamage);

                    Debug.Log("Enemy Hit!");
                }
                else
                {
                    Debug.LogWarning("EnemyMovement component missing!");
                }
            }
        }
    }

    // Player takes damage
    public void PlayerHit(int Damage)
    {
        if (!gameObject.activeInHierarchy)
            return;

        healthCurr -= Damage;

        Debug.Log("Hit for " + Damage +
                  " " + healthCurr + " remaining");

        if (healthCurr <= 0)
        {
            healthCurr = 0;
            Debug.Log("Player Defeated!");

            gameObject.SetActive(false);
        }
    }

    // Enemy contact detection
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    // Visualize Attack Range
    private void OnDrawGizmosSelected()
    {
        if (rbPlayer != null)
        {
            Gizmos.color = Color.red;

            Vector3 attackPosition = rbPlayer.transform.position +
                                     rbPlayer.transform.forward * attackRange;

            Gizmos.DrawWireSphere(attackPosition, attackRadius);
        }
    }
}
