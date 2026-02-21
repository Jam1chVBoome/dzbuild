using UnityEngine;
using UnityEngine.UI;

public class InGameMenu : MonoBehaviour
{
    public GameObject inGameMenuPanel;
    public Button healButton;
    public Button resumeButton;
    public Button mainMenuButton;
    public Player player;
    
    private bool isMenuOpen = false;
    private Mouse mouseLook;
    
    void Start()
    {

        mouseLook = FindObjectOfType<Mouse>();
        
        if (inGameMenuPanel != null)
        {
            inGameMenuPanel.SetActive(false);
        }
        
        if (healButton != null)
        {
            healButton.onClick.AddListener(OnHealButtonClicked);
        }
        
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(CloseMenu);
        }
        
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            
            if (isMenuOpen)
            {
                CloseMenu();
            }
            else
            {
                OpenMenu();
            }
        }
        
        if (Input.GetKeyDown(KeyCode.Escape) && isMenuOpen)
        {
            CloseMenu();
        }
    }
    
    void OpenMenu()
    {
        isMenuOpen = true;
        Time.timeScale = 0f;
        EnableCursor();
        if (mouseLook != null)
        {
            mouseLook.enabled = false;
        }
        
        if (inGameMenuPanel != null)
        {
            inGameMenuPanel.SetActive(true);
        }
        
        UpdateHealButton();
    }
    
    void CloseMenu()
    {
        isMenuOpen = false;
        Time.timeScale = 1f;
        
        DisableCursor();
        
        if (mouseLook != null)
        {
            mouseLook.enabled = true;
        }
        
        if (inGameMenuPanel != null)
        {
            inGameMenuPanel.SetActive(false);
        }
    }
    
    void OnHealButtonClicked()
    {
        if (player != null)
        {
            player.Heal();
            UpdateHealButton();
        }
    }
    
    void UpdateHealButton()
    {
        if (healButton != null && player != null)
        {
            healButton.interactable = player.coins >= player.healCost && player.currentHealth < player.maxHealth;
        }
    }
    
    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
    
    public static void EnableCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public static void DisableCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}