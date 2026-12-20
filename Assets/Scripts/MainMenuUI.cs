using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public string playSceneName;
    public RectTransform lPanel, lPanelTarget;

    
    [Header("controls panel")] 
    public float animationSpeed;
    public RectTransform controlsPanel;
    public RectTransform targetPosition, closedPos;

    [Header("Buttons")] 
    public GameObject firstSelectedControlsButton;
    public GameObject firstSelectedAfterControlsButton, firstSelectedMainButton;

    [Header("Audio")] 
    public AudioClip navigateClip;
    public AudioClip pressClip;
    
    
    
    private AudioSource source;
    private bool controlsActive = false;
    private PlayerInput input;

    private void Start()
    {
        input = GetComponent<PlayerInput>();
        input.SwitchCurrentActionMap("UI");
        
        source = GetComponent<AudioSource>();
        
        var uiModule = EventSystem.current.GetComponent<InputSystemUIInputModule>(); 
        uiModule.actionsAsset = input.actions;
        
        EventSystem.current.SetSelectedGameObject(firstSelectedMainButton);
    }
    
    public void Play()
    {
        Invoke(nameof(LoadPlayScene), 0.1f);
    }

    private void LoadPlayScene()
    {
        SceneManager.LoadScene(playSceneName);
    }

    public void Quit()
    {
        lPanel.DOAnchorPos(lPanelTarget.anchoredPosition, animationSpeed);
        input.enabled = false;
    }

    public void ToggleControls()
    {
        if (!controlsActive)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedControlsButton);
            controlsPanel.DOAnchorPos(targetPosition.anchoredPosition, animationSpeed);
            controlsActive = true;
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedAfterControlsButton);
            controlsPanel.DOAnchorPos(closedPos.anchoredPosition, animationSpeed);
            controlsActive = false;
        }
    }
    
    public void OnCancel()
    {
        if (controlsActive)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedAfterControlsButton);
            controlsPanel.DOAnchorPos(closedPos.anchoredPosition, animationSpeed);
            controlsActive = false;
            PlayPressClip();
        }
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
