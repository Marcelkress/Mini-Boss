using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class PlayUIManager : MonoBehaviour
{
    [Header("Player references")]
    public PlayerInput playerInput;

    [Header("UI references")] 
    public RectTransform deathPanel;
    public RectTransform winPanel;
    public GameObject notAwardedText;
    public RectTransform targetPosition;
    public float animationSpeed = 0.5f;
    public GameObject selectedButtonDeath, selectedButtonWin;

    [Header("Sound")] public AudioClip navigateClip;
    public AudioClip pressClip;

    private AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        
        var uiModule = EventSystem.current.GetComponent<InputSystemUIInputModule>();

        // Use the exact instance the PlayerInput is using
        uiModule.actionsAsset = playerInput.actions;
        
        notAwardedText.SetActive(false);
    }

    public void EnableRetryUI()
    {
        deathPanel.DOAnchorPos(targetPosition.anchoredPosition, animationSpeed);
        playerInput.SwitchCurrentActionMap("UI");
        EventSystem.current.SetSelectedGameObject(selectedButtonDeath);
    }

    public void EnableWinUI()
    {
        winPanel.DOAnchorPos(targetPosition.anchoredPosition, animationSpeed);
        playerInput.SwitchCurrentActionMap("UI");
        EventSystem.current.SetSelectedGameObject(selectedButtonWin);

        if (GlobalSettings.instance.lowBossHealth == true)
        {
            notAwardedText.SetActive(true);
        }
    }
    
    public void Retry()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Quit()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    public void OnNavigate(InputValue value)
    {
        if (value.Get<Vector2>() != Vector2.zero)
            source.PlayOneShot(navigateClip);
    }

    public void PlayPressClip()
    {
        source.PlayOneShot(pressClip);
    }
}
