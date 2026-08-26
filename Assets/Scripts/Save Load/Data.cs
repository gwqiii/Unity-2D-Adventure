using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterPosSaveData
{
    public string ID;
    public Vector3 position;
}

[Serializable]
public class FloatSaveData
{
    public string ID;
    public float value;
}

[Serializable]
public class BoolSaveData
{
    public string ID;
    public bool value;
}

[Serializable]
public class Data : ISerializationCallbackReceiver
{
    public string sceneToSave;

    public Dictionary<string,Vector3> characterPosDict = new Dictionary<string, Vector3>();
    public Dictionary<string,float> floatSaveData = new Dictionary<string, float>();

    // 🌟 新增：专门用来存物体开关状态（宝箱、存档点点亮）
    public Dictionary<string, bool> boolSavedData = new Dictionary<string, bool>();

    // 【==================== 新增开始 ====================】
    // JsonUtility不能直接保存Dictionary
    // 所以保存时把Dictionary转换成List
    [SerializeField]
    private List<CharacterPosSaveData> characterPosSaveList = new List<CharacterPosSaveData>();

    [SerializeField]
    private List<FloatSaveData> floatSaveList = new List<FloatSaveData>();

    [SerializeField]
    private List<BoolSaveData> boolSaveList = new List<BoolSaveData>();
    // 【==================== 新增结束 ====================】

    public void SaveGameScene(GameSceneSO saveScene)
    {
        sceneToSave = JsonUtility.ToJson(saveScene);
        Debug.Log(sceneToSave);
    }

    public GameSceneSO GetSavedScene()
    {
        var newScene = ScriptableObject.CreateInstance<GameSceneSO>();
        JsonUtility.FromJsonOverwrite(sceneToSave,newScene);

        return newScene;
    }

    // 【==================== 新增开始 ====================】
    // 保存Data之前，把Dictionary转换成List
    public void OnBeforeSerialize()
    {
        characterPosSaveList.Clear();
        floatSaveList.Clear();
        boolSaveList.Clear();

        foreach (var item in characterPosDict)
        {
            characterPosSaveList.Add(new CharacterPosSaveData
            {
                ID = item.Key,
                position = item.Value
            });
        }

        foreach (var item in floatSaveData)
        {
            floatSaveList.Add(new FloatSaveData
            {
                ID = item.Key,
                value = item.Value
            });
        }

        foreach (var item in boolSavedData)
        {
            boolSaveList.Add(new BoolSaveData
            {
                ID = item.Key,
                value = item.Value
            });
        }
    }

    // 从JSON读取Data之后，把List重新恢复成Dictionary
    public void OnAfterDeserialize()
    {
        characterPosDict.Clear();
        floatSaveData.Clear();
        boolSavedData.Clear();

        foreach (var item in characterPosSaveList)
        {
            characterPosDict[item.ID] = item.position;
        }

        foreach (var item in floatSaveList)
        {
            floatSaveData[item.ID] = item.value;
        }

        foreach (var item in boolSaveList)
        {
            boolSavedData[item.ID] = item.value;
        }
    }
    // 【==================== 新增结束 ====================】
}
