using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.InputSystem;
using System.IO; 
 
[DefaultExecutionOrder(-100)] //为了保证Data Manager可以优先其他代码执行，为它添加特性【DefaultExecutionOrder(-100)】。很多小伙伴没有留意后面会提到的这个内容，发现有ISaveable的注册报错。 
 
public class DataManager : MonoBehaviour 
{ 
    public static DataManager instance; 
 
    [Header("事件监听")] 
    public VoidEventSO saveDataEvent; 
    public VoidEventSO loadDataEvent;
    public VoidEventSO newGameEvent;
 
    private List<ISaveable> saveableList = new List<ISaveable>(); 
    private Data saveData; 

    // 【==================== 新增 ====================】
    // 保存文件的位置
    private string savePath;
    // 【==================== 新增结束 ====================】
 
    private void Awake() 
    { 
        if(instance == null) 
        { 
            instance = this; 

            // 【==================== 修改开始 ====================】
            // Data Manager在切换场景之后仍然需要存在
            // 你不需要把Data Manager从MANAGERS下面拖出来
            DontDestroyOnLoad(transform.root.gameObject);
            // 【==================== 修改结束 ====================】
        } 
        else 
        { 
            Destroy(this.gameObject); 

            return;
        } 
 
        saveData = new Data(); 

        // 【==================== 新增开始 ====================】
        savePath = Path.Combine(Application.persistentDataPath,"saveData.json");

        Debug.Log("存档路径：" + savePath);
        // 【==================== 新增结束 ====================】
    } 
 
    private void OnEnable() 
    { 
        saveDataEvent.OnEventRaised += Save;
        loadDataEvent.OnEventRaised += Load; 

        // 【==================== 新增 ====================】
        newGameEvent.OnEventRaised += NewGame;
    } 
 
    private void OnDisable() 
    { 
        saveDataEvent.OnEventRaised -= Save; 
        loadDataEvent.OnEventRaised -= Load;

        // 【==================== 新增 ====================】
        newGameEvent.OnEventRaised -= NewGame;
    } 
 
    private void Update() 
    { 
        if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame) 
        { 
            Load(); 
        } 
    } 
 
    public void RegisterSaveData(ISaveable saveable) 
    { 
        if (!saveableList.Contains(saveable)) 
        { 
            saveableList.Add(saveable); 
        } 
    } 
 
    public void UnRegisterSaveData(ISaveable saveable) 
    { 
        saveableList.Remove(saveable); 
    } 
 
    public void Save() 
    { 
         // 【==================== 修改开始 ====================】
    // 保留之前已经保存过的宝箱、存档点状态
    Dictionary<string,bool> boolSavedData = saveData.boolSavedData;

    // 每次存档都重新生成一个完整的存档快照
    saveData = new Data();

    // 把之前已经保存过的宝箱、存档点状态放回来
    saveData.boolSavedData = boolSavedData;
    // 【==================== 修改结束 ====================】

        foreach (var saveable in saveableList) 
        { 
            saveable.GetSaveData(saveData); 
        } 

        // 【==================== 修改开始 ====================】
        // 已经死亡的敌人会SetActive(false)
        // 所以已经不在saveableList中
        // 这里把所有Character找出来，包括inactive对象
        Character[] characters = FindObjectsOfType<Character>(true);

        foreach (var character in characters)
        {
            if (!saveableList.Contains(character))
            {
                character.GetSaveData(saveData);
            }
        }
        // 【==================== 修改结束 ====================】
 
        foreach (var item in saveData.characterPosDict) 
        { 
            Debug.Log(item.Key + " " + item.Value); 
        } 

        // 【==================== 新增 ====================】
        SaveToFile();
    } 
 
    public void Load() 
    { 
        // 【==================== 修改开始 ====================】
        // 先从本地文件读取存档
        if(!LoadFromFile())
        {
            Debug.LogWarning("没有找到存档文件，无法读取游戏进度。");
            return;
        }

        // 不直接读取Character
        // 先让SceneLoader读取保存时的场景
        SceneLoader sceneLoader = FindObjectOfType<SceneLoader>();

        if(sceneLoader != null)
        {
            sceneLoader.LoadData(saveData);
        }
        // 【==================== 修改结束 ====================】
    }

    // 【==================== 新增开始 ====================】
    // 新游戏
    public void NewGame()
    {
        // 清除当前内存中的旧数据
        saveData = new Data();

        // 删除旧的本地存档
        if(File.Exists(savePath))
        {
            File.Delete(savePath);
        }

        Debug.Log("开始新游戏，旧存档已经清除。");
    }
    // 【==================== 新增结束 ====================】

    // 【==================== 新增开始 ====================】
    // 把当前Data保存成JSON文件
    private void SaveToFile()
    {
        if(saveData == null)
        {
            return;
        }

        string json = JsonUtility.ToJson(saveData,true);

        File.WriteAllText(savePath,json);

        Debug.Log("游戏数据已经保存到：" + savePath);
        Debug.Log(json);
    }
    // 【==================== 新增结束 ====================】

    // 【==================== 新增开始 ====================】
    // 从JSON文件读取Data
    private bool LoadFromFile()
    {
        if(!File.Exists(savePath))
        {
            return false;
        }

        string json = File.ReadAllText(savePath);

        saveData = JsonUtility.FromJson<Data>(json);

        if(saveData == null)
        {
            Debug.LogError("读取存档失败，Data为空。");
            return false;
        }

        Debug.Log("游戏数据已经从本地读取。");
        Debug.Log(json);

        return true;
    }
    // 【==================== 新增结束 ====================】

    // 【==================== 新增开始 ====================】
    // 场景加载完成之后调用
    // 恢复所有ISaveable的位置、血量、能量、开关状态
    public void LoadSaveableData()
    {
        if(saveData == null)
        {
            return;
        }

        MonoBehaviour[] objects = FindObjectsOfType<MonoBehaviour>(true);

        foreach (var obj in objects)
        {
            if(obj is ISaveable saveable && obj is not SceneLoader)
            {
                saveable.LoadData(saveData);
            }
        }
    }
    // 【==================== 新增结束 ====================】
} 
