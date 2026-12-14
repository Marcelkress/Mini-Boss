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

    [Header("Input")] 
    
    private AudioSource source;
    private bool controlsActive = false;
    private PlayerInput input;

    private void Start()
    {
        input = GetComponent<PlayerInput>();
        input.SwitchCurrentActionMap("UI");
        
        var module = EventSystem.current.GetComponent<InputSystemUIInputModule>();
        var move = module.move.action;
        Debug.Log($"Module move enabled: {move.enabled}, asset: {move.actionMap.asset.GetInstanceID()}, PlayerInput asset: {input.actions.GetInstanceID()}");
        
        move.started   += ctx => Debug.Log("started "   + ctx.ReadValue<Vector2>());
        move.performed += ctx => Debug.Log("performed " + ctx.ReadValue<Vector2>());
        move.canceled  += ctx => Debug.Log("canceled "  + ctx.ReadValue<Vector2>());
        
        source = GetComponent<AudioSource>();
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
        Application.Quit();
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
