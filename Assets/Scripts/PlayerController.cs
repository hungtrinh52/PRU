using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;

    public GameObject[] skillPrefabs; // Skill 1 = index 0, Skill 2 = index 1, ...

    private SkillManager skillManager;

    private bool isGrounded;
    private Animator animator;
    private Rigidbody2D rb;
    private GameManager gameManager;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        skillManager = GetComponent<SkillManager>();
        gameManager = FindAnyObjectByType<GameManager>();
        if (firePoint == null) Debug.Log("firePoint null");
        if (skillManager == null) Debug.Log("skillManager null");
        
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(gameManager.IsGameOver()) return;
        HandleMovement();
        HandleJump();
        UpdateAnimation();
        // Skill 1 - U
        if (Input.GetKeyDown(KeyCode.U) && skillManager.IsUnlocked(0))
            UseSkill(0);

        // Skill 2 - I
        if (Input.GetKeyDown(KeyCode.I) && skillManager.IsUnlocked(1))
            UseSkill(1);

        // Skill 3 - O
        /* if (Input.GetKeyDown(KeyCode.O) && skillManager.IsUnlocked(2))
             UseSkill(2);*/
    }
    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        if(moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if(moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);    
    }
    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }
    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.velocity.x) > 0.1f;
        bool isJumping = !isGrounded;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }

    private void UseSkill(int index)
    {
        if (index >= skillPrefabs.Length || skillPrefabs[index] == null)
        {
            Debug.Log("Prefab null hoặc index vượt giới hạn");
            return;
        }
        GameObject skill = Instantiate(skillPrefabs[index], firePoint.position, firePoint.rotation);
        Rigidbody2D rbSkill = skill.GetComponent<Rigidbody2D>();
        if (rbSkill == null) Debug.Log("Rigidbody2D không tồn tại trên prefab");
        else
        {
            float dir = transform.localScale.x;
            rbSkill.velocity = new Vector2(dir * bulletSpeed, 0);
            Vector3 scale = skill.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * dir;
            skill.transform.localScale = scale;
        }
    }


}
