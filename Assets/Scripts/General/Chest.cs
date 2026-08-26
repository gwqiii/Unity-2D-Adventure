using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour,IInteractable,ISaveable
{
    private SpriteRenderer spriteRenderer;
    public Sprite openSprite;
    public Sprite closeSprite;
    public bool isDone;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        spriteRenderer.sprite = isDone ? openSprite : closeSprite;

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
        // Debug.Log("Open Chest!");
        if (!isDone)
        {
            OpenChest();
            GetComponent<AudioDefination>()?.PlayAudioClip();
        }
    }

    private void OpenChest()
    {
        spriteRenderer.sprite = openSprite;
        isDone = true;
        this.gameObject.tag = "Untagged";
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

            spriteRenderer.sprite = isDone ? openSprite : closeSprite;

            if(isDone)
            {
                this.gameObject.tag = "Untagged";
            }
        }
    }
}
