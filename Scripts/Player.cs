using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public CharacterController controller;
    public Transform groundCheck;
    public LayerMask groundMask;
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float gravity = -9.8f;
    public float jumpHeight = 3f;
    public float groundDistance = 0.4f;
    
    public Animator animator;
    
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    
    [Header("Coin Settings")]
    public int coins = 0;
    public TextMeshProUGUI coinText;
    public int healCost = 10;
    public float healAmount = 50f;
    [HideInInspector]
    public Button healButton;
    
    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button mainMenuButton;
    
    private Vector3 velocity;
    private bool isGrounded;
    private bool isRunning;
    private float lastDamageTime = 0f;
    public float damageCooldown = 1f;
    
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateCoinUI();
        UpdateHealButton();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        InGameMenu.DisableCursor();
        
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(ReturnToMenu);
        }
        
        if (animator == null)
            animator = GetComponent<Animator>();
    }
    
    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        bool isJumping = false;
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            isJumping = true;
        }
        
        if (Input.GetKey("c"))
        {
            controller.height = 1.8f;
        }
        else
        {
            controller.height = 2.77f;
        }
        
        isRunning = Input.GetKey(KeyCode.LeftShift) && z > 0;
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        
        UpdateAnimations(x, z, isJumping);
        
        if (Input.GetKeyDown(KeyCode.R) && gameOverPanel.activeSelf)
        {
            ReturnToMenu();
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        UpdateHealthUI();
        
        AudioManager.Instance?.PlayDamageSound();
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            GameOver();
        }
    }
    
    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateCoinUI();
        UpdateHealButton();
        
        AudioManager.Instance?.PlayCoinSound();
    }
    
    public void Heal()
    {
        if (coins >= healCost && currentHealth < maxHealth)
        {
            coins -= healCost;
            currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
            UpdateHealthUI();
            UpdateCoinUI();
            UpdateHealButton();
            
            AudioManager.Instance?.PlayHealSound();
        }
    }
    
    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth / maxHealth;
        }
        
        if (healthText != null)
        {
            healthText.text = $"Health: {currentHealth:F0}/{maxHealth:F0}";
        }
    }
    
    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {coins}";
        }
    }
    
    private void UpdateHealButton()
    {
        if (healButton != null)
        {
            healButton.interactable = coins >= healCost && currentHealth < maxHealth;
        }
    }
    
    private void UpdateAnimations(float x, float z, bool isJumping)
    {
        float moveMagnitude = new Vector2(x, z).magnitude;
        if (isRunning) moveMagnitude += 1f;
        
        animator.SetBool("isGrounded", isGrounded);
        animator.SetFloat("speed", moveMagnitude);
        
        if (isJumping)
        {
            animator.SetTrigger("jump");
        }
    }
    
    private void GameOver()
    {
        InGameMenu.EnableCursor();
        
        Mouse mouseLook = FindObjectOfType<Mouse>();
        if (mouseLook != null)
        {
            mouseLook.enabled = false;
        }
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
    
    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            AddCoin(1);
            Destroy(other.gameObject);
        }
    }
}