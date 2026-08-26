using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePoint : MonoBehaviour,IInteractable,ISaveable
{
    [Header("广播")]
    public VoidEventSO saveDataEvent;

    [Header("基本变量")]
    public SpriteRenderer spriteRenderer;
    public GameObject lightObj;
    public Sprite darkSprite;
    public Sprite lightSprite;
    public bool isDone;


    private void OnEnable()
    {
        spriteRenderer.sprite = isDone ? lightSprite : darkSprite;
        lightObj.SetActive(isDone);

        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }

    private void OnDisable()
    {
        ISaveable saveable = this;
        saveable.UnRegisterSaveData();
    }

    public void TriggerAction()
    {
        if (!isDone)
        {
            isDone = true;
            spriteRenderer.sprite = lightSprite;
            lightObj.SetActive(true);
            GetComponent<AudioDefination>()?.PlayAudioClip();

            // todo保存数据
            saveDataEvent.RaiseEvent();

            this.gameObject.tag = "Untagged";
        }
    }

    public DataDefinition GetDataID()
    {
        return GetComponent<DataDefinition>();
    }

    public void GetSaveData(Data data)
    {
        if(GetDataID() == null || string.IsNullOrEmpty(GetDataID().ID))
        {
            return;
        }

        if (data.boolSavedData.ContainsKey(GetDataID().ID))
        {
            data.boolSavedData[GetDataID().ID] = isDone;
        }
        else
        {
            data.boolSavedData.Add(GetDataID().ID,isDone);
        }
    }

    public void LoadData(Data data)
    {
        if(GetDataID() == null || string.IsNullOrEmpty(GetDataID().ID))
        {
            return;
        }

        if (data.boolSavedData.ContainsKey(GetDataID().ID))
        {
            isDone = data.boolSavedData[GetDataID().ID];

            spriteRenderer.sprite = isDone ? lightSprite : darkSprite;

            if(isDone)
            {
                lightObj.SetActive(true);
                this.gameObject.tag = "Untagged";
            }
        }
        
    }
}
