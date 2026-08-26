using System; 
using System.Collections; 
using System.Collections.Generic; 
//using UnityEditor.SceneManagement; 
using UnityEngine; 
using UnityEngine.AddressableAssets; 
using UnityEngine.ResourceManagement.AsyncOperations; 
using UnityEngine.ResourceManagement.ResourceProviders; 
using UnityEngine.SceneManagement; 
 
public class SceneLoader : MonoBehaviour,ISaveable 
{ 
    public Transform playerTrans; 
    public Vector3 firstPosition; 
    public Vector3 menuPosition;
    public GameObject pausePanel; 
 
    [Header("事件监听")] 
    public SceneLoadEventSO loadEventSO; 
    public VoidEventSO newGameEvent; 
    public VoidEventSO backToMenuEvent;
 
    [Header("广播")] 
    public VoidEventSO afterSceneLoadedEvent; 
    public FadeEventSO fadeEvent; 
    public SceneLoadEventSO unloadedSceneEvent;
    public VoidEventSO saveDataEvent; 
 
    [Header("场景")] 
    public GameSceneSO firstLoadScene; 
    public GameSceneSO menuScene; 
    [SerializeField]private GameSceneSO currentLoadScene; 
    private GameSceneSO sceneToLoad; 
    private Vector3 positionToGo; 
    private bool fadeScreen; 
    private bool isLoading;
    private bool isNewGame; 

    // 【==================== 新增 ====================】
    // 如果是按L读取存档，这里记录为true
    // 场景加载完成后再恢复人物数据
    private bool loadSaveDataAfterSceneLoaded;
    // 【==================== 新增结束 ====================】
 
    public float fadeDuration; 
 
    private void Awake() 
    { 
        //就是改为引用加载，不能只加载SO文件.因为SO属于值类型，而非引用类型.这个不是引用变量，是值变量。 
        //currentLoadScene没被加载就不能被卸载 
        //Addressables.LoadSceneAsync(firstLoadScene.sceneReference,LoadSceneMode.Additive); 
        // currentLoadScene = firstLoadScene; 
        // currentLoadScene.sceneReference.LoadSceneAsync(LoadSceneMode.Additive); 
 
    } 
// 做完main menu后修改 
    private void Start() 
    { 
         
        loadEventSO.RaiseLoadRequestEvent(menuScene,menuPosition,true); // 放在awake执行太早了，其他代码还没有生成 
        // NewGame(); 
    } 
 
    private void OnEnable() 
    { 
        loadEventSO.LoadRequestEvent += OnLoadRequestEvent; 
        newGameEvent.OnEventRaised += NewGame;
        backToMenuEvent.OnEventRaised += OnBackToMenuEvent;
 
        ISaveable saveable =this; 
        saveable.RegisterSaveData(); 
    } 
 
    private void OnDisable() 
    { 
        loadEventSO.LoadRequestEvent -= OnLoadRequestEvent; 
        newGameEvent.OnEventRaised -= NewGame;
        backToMenuEvent.OnEventRaised -= OnBackToMenuEvent; 
 
        ISaveable saveable =this; 
        saveable.UnRegisterSaveData(); 
    }

    private void OnBackToMenuEvent()
    {
        if (pausePanel.activeInHierarchy)
        {
            pausePanel.SetActive(false);          
        }
        Time.timeScale = 1;
        sceneToLoad = menuScene;
        loadEventSO.RaiseLoadRequestEvent(sceneToLoad,menuPosition,true);
    }

    private void NewGame() 
    { 
        isNewGame = true;
        // 真正加载第一个游戏场景 
        sceneToLoad = firstLoadScene; 
        // 这里直接加载新场景了，没有呼叫事件。呼叫事件之后才能执行事件里让人物不要控制的内容，所以这里自己呼叫自己接受 
        // OnLoadRequestEvent(sceneToLoad,firstPosition,true); 
        loadEventSO.RaiseLoadRequestEvent(sceneToLoad,firstPosition,true); 
        //场景没那么快加载完，不可以那么快保存
        //saveDataEvent.RaiseEvent();
    } 
 
    /// <summary> 
    /// 场景加载事件请求 
    /// </summary> 
    /// <param name="locationToLoad"></param> 
    /// <param name="posToGo"></param> 
    /// <param name="fadeScreen"></param> 
    private void OnLoadRequestEvent(GameSceneSO locationToLoad, Vector3 posToGo, bool fadeScreen) 
    { 
        if (isLoading) 
        { 
            return; 
        } 
 
        isLoading = true; 
        sceneToLoad = locationToLoad; 
        positionToGo = posToGo; 
        this.fadeScreen = fadeScreen; 
        if(currentLoadScene != null) 
        { 
            StartCoroutine(UnLoadPreviousScene()); 
        } 
        else 
        { 
            LoadNewScene(); 
        } 
    } 
 
    private IEnumerator UnLoadPreviousScene() 
    { 
        if (fadeScreen) 
        { 
            // 实现渐入渐出..逐渐变黑卸载场景 
            fadeEvent.FadeIn(fadeDuration); 
 
        } 
 
        yield return new WaitForSeconds(fadeDuration); 
 
        // 广播事件调整血条显示 
        unloadedSceneEvent.RaiseLoadRequestEvent(sceneToLoad,positionToGo,true); 
 
        yield return currentLoadScene.sceneReference.UnLoadScene(); 
 
        // 关闭人物 
        playerTrans.gameObject.SetActive(false); 
        // 加载新场景 
        LoadNewScene(); 
    } 
 
    private void LoadNewScene() 
    { 
        var loadingOption = sceneToLoad.sceneReference.LoadSceneAsync(LoadSceneMode.Additive,true); 
        loadingOption.Completed += OnLoadCompleted; 
    } 
 
    /// <summary> 
    /// 场景加载完成后 
    /// </summary> 
    /// <param name="handle"></param> 
    /// <exception cref="NotImplementedException"></exception> 
    private void OnLoadCompleted(AsyncOperationHandle<SceneInstance> handle) 
    { 
        currentLoadScene = sceneToLoad; 
 
        playerTrans.position = positionToGo; 
 
        playerTrans.gameObject.SetActive(true); 
        playerTrans.GetComponent<PhysicsCheck>().Check();// 防止人物一开始没检测到地板 
 
        if (fadeScreen) 
        { 
            //todo 渐出变透明 
            fadeEvent.FadeOut(fadeDuration); 
        } 
 
        isLoading =false; 

        // 【==================== 新增开始 ====================】
        if(isNewGame)
        {
            isNewGame = false;

            if(DataManager.instance != null)
            {
                saveDataEvent.RaiseEvent();
            }
        }
        // 【==================== 新增结束 ====================】

        // 【==================== 新增开始 ====================】
        // 如果是按L读取存档
        // 场景加载完成以后再恢复所有人物数据
        if(loadSaveDataAfterSceneLoaded)
        {
            loadSaveDataAfterSceneLoaded = false;

            if(DataManager.instance != null)
            {
                //DataManager.instance.LoadCharacters();
                DataManager.instance.LoadSaveableData();
            }
        }
        // 【==================== 新增结束 ====================】
 
        if(currentLoadScene.sceneType == SceneType.Location) 
            //场景加载完成后事件 
            afterSceneLoadedEvent.RaiseEvent(); 
    } 
 
    public DataDefinition GetDataID() 
    { 
        return GetComponent<DataDefinition>(); 
    } 
 
    public void GetSaveData(Data data) 
    { 
        data.SaveGameScene(currentLoadScene); 
    } 
 
    public void LoadData(Data data) 
    { 
        var playerID = playerTrans.GetComponent<DataDefinition>().ID; 

        // 【==================== 修改开始 ====================】
        if (data.characterPosDict.ContainsKey(playerID)) 
        { 
            positionToGo = data.characterPosDict[playerID]; 
            sceneToLoad = data.GetSavedScene(); 

            if(sceneToLoad == null)
            {
                return;
            }

            // 告诉OnLoadCompleted：
            // 这次场景加载完成后需要恢复存档
            loadSaveDataAfterSceneLoaded = true;

            OnLoadRequestEvent(sceneToLoad,positionToGo,true); 
        } 
        // 【==================== 修改结束 ====================】
    } 
} 
