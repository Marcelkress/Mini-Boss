using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public PlayerStateMachine player;
    public bool isInvincible;
    
    [Header("Health")]
    public int maxHealth;
    public int currentHealth;
    public int healAmount;
    public int healFlaskAmount;
    public bool isDead;
    
    [Header("UI")] 
    public Slider healthSlider;
    public float sliderDuration = 0.5f;
    public GameObject[] flaskElements;
    public PlayUIManager playUIManager;

    [Header("Sounds")] 
    public AudioClip healClip;
    public AudioClip healFailClip, takeHitClip, deathClip;
    
    private int healFlasksLeft;
    private AudioSource source;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isDead = false;  
        player = GetComponent<PlayerStateMachine>();
        source = GetComponent<AudioSource>();
        healFlasksLeft = healFlaskAmount;
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        UpdateUI();
    }

    public bool HealFlaskCheck()
    {
        if (healFlasksLeft > 0)
            return true;

        source.PlayOneShot(healFailClip);
        return false;
    }

    public void Heal()
    {
        currentHealth += healAmount;
        healFlasksLeft--;
        source.PlayOneShot(healClip);

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
        
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible)
            return;
        
        // Changes the players state to hurt state. This overrides ANY state the player was in before.
        player.ChangeState(new HurtState(player));
        
        currentHealth -= damage;
        UpdateUI();
        source.PlayOneShot(takeHitClip);
        
        if (currentHealth <= 0)
        {
            source.PlayOneShot(deathClip);
            isDead = true;
            playUIManager.EnableRetryUI();
        }
    }

    public void SetInvincibility(bool invincible)
    {
        isInvincible = invincible;
    }

    void UpdateUI()
    {
        healthSlider.DOValue(currentHealth, sliderDuration);

        for (int i = 0; i < flaskElements.Length; i++)
        {
            flaskElements[i].SetActive(i < healFlasksLeft);
        }
    }
}
