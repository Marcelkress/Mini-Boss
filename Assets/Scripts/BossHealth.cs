using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth;
    public int maxLowHealth;
    public int currentHealth;
    public float healthAnimSpeed = .8f;
    
    [Header("References")] 
    public BossStateMachine bossStateMachine;
    public Slider healthSlider;
    public PlayUIManager ui;

    private bool dead;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GlobalSettings.instance.lowBossHealth)
            maxHealth = maxLowHealth;
            
        healthSlider.maxValue = maxHealth;
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;
        
        currentHealth -= damage;
        UpdateUI();
        
        if (currentHealth <= 0)
        {
            bossStateMachine.ChangeState(new BossDeadState(bossStateMachine));
            ui.EnableWinUI();
            dead = true;
            return;
        }

        if (bossStateMachine.currentState is not BossAttackOneState && bossStateMachine.currentState is not BossAttackTwoState)
        {
            bossStateMachine.ChangeState(new BossHurtState(bossStateMachine));
        }
    }

    void UpdateUI()
    {
        healthSlider.DOValue(currentHealth, healthAnimSpeed);
    }
}
