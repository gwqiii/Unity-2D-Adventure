using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerStateBar playerStateBar;

    [Header("事件监听")]
    public CharacterEventSO healthEvent;
    public SceneLoadEventSO unloadedSceneEvent;
    public VoidEventSO loadDataEvent;
    public VoidEventSO gameOverEvent;
    public VoidEventSO backToMenuEvent;
    public FloatEventSO syncVolumeEvent;
    public VoidEventSO gameWinEvent;

    [Header("广播")]
    public VoidEventSO pauseEvent;

    [Header("组件")]
    public GameObject gameOverPanel;
    public GameObject restartBtn;
    public GameObject mobileTouch;
    public Button settingsBtn;
    public GameObject pausePanel;
    public Slider volumeSlider;
    public GameObject winGamePanel;

    private void Awake()
    {
        #if UNITY_STANDALONE
            mobileTouch.SetActive(false);
        #endif

        settingsBtn.onClick.AddListener(TogglePausePanel);
    }
    private void OnEnable()
    {
        healthEvent.OnEventRaised += OnHealthEvent;
        unloadedSceneEvent.LoadRequestEvent += OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised += OnLoadDataEvent;
        gameOverEvent.OnEventRaised += OnGameOverEvent;
        backToMenuEvent.OnEventRaised += OnLoadDataEvent;
        syncVolumeEvent.OnEventRaised += OnSyncVolumeEvent;
        gameWinEvent.OnEventRaised += OnGameWinEvent;
    }

    private void OnDisable()
    {
        healthEvent.OnEventRaised -= OnHealthEvent;
        unloadedSceneEvent.LoadRequestEvent -= OnUnLoadedSceneEvent;
        loadDataEvent.OnEventRaised -= OnLoadDataEvent;
        gameOverEvent.OnEventRaised -= OnGameOverEvent;
        backToMenuEvent.OnEventRaised -= OnLoadDataEvent;
        syncVolumeEvent.OnEventRaised -= OnSyncVolumeEvent;
        gameWinEvent.OnEventRaised -= OnGameWinEvent;
    }

    private void OnGameWinEvent()
    {
        winGamePanel.SetActive(true);
        Time.timeScale = 0;
    }

    private void OnSyncVolumeEvent(float amount)
    {
        volumeSlider.value = (amount+80)/100;
    }

    private void TogglePausePanel()
    {
        if (pausePanel.activeInHierarchy)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            pauseEvent.RaiseEvent();
            pausePanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    private void OnGameOverEvent()
    {
        gameOverPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(restartBtn);

    }

    private void OnLoadDataEvent()
    {
        gameOverPanel.SetActive(false);
        winGamePanel.SetActive(false);
        Time.timeScale = 1;
    }

    private void OnUnLoadedSceneEvent(GameSceneSO sceneToLoad, Vector3 arg1, bool arg2)
    {
        var isMenu = sceneToLoad.sceneType == SceneType.Menu;
        playerStateBar.gameObject.SetActive(!isMenu);

        // 【==================== 新增 ====================】
        // 移动端：主菜单不显示操作按键，进入游戏场景才显示
        if (Application.isMobilePlatform)
        {
            mobileTouch.SetActive(!isMenu);
        }
        // 【==================== 新增结束 ====================】
    }

    private void OnHealthEvent(Character character)
    {
        // var persentage = character.currentHealth/character.maxHealth;
        // playerStateBar.OnHealthChange(persentage); 

        // 以前是在这里算百分比，现在直接把整个 character 扔给状态栏
        playerStateBar.OnHealthChange(character);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
