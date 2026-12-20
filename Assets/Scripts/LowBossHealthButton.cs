using System;
using UnityEngine;
using UnityEngine.UI;

public class LowBossHealthButton : MonoBehaviour
{
    public Sprite greenSprite, redSprite;

    public Image uiImage;

    private bool low;

    private void Start()
    {
        if (GlobalSettings.instance.lowBossHealth)
        {
            uiImage.sprite = greenSprite;
            low = true;
        }
        else
        {
            uiImage.sprite = redSprite;
            low = false;
        }
    }

    public void ToggleBossHealth()
    {
        if (low)
        {
            low = false;

            GlobalSettings.instance.lowBossHealth = false;

            uiImage.sprite = redSprite;
        }
        else
        {
            low = true;

            GlobalSettings.instance.lowBossHealth = true;

            uiImage.sprite = greenSprite;
        }
        
    }
}
