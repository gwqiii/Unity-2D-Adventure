using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class Character : MonoBehaviour,ISaveable
{
    [Header("事件监听")]
    public VoidEventSO newGameEvent;

    [Header("基本属性")]
    public float maxHealth;
    public float currentHealth;
    public float maxPower;
    public float currentPower;
    public float powerRecoverSpeed;
    
    [Header("受伤无敌")]
    public float wudiDuration;
    private float wudiCounter;
    public bool wudi;

    public UnityEvent<Character> OnHealthChange;
    public UnityEvent<Transform> OnTakeDamage;
    public UnityEvent OnDie;

    private void Start()
    {
        // currentHealth = maxHealth;
        // currentPower = maxPower;
        // OnHealthChange?.Invoke(this);
    }

    private void OnEnable()
    {
        newGameEvent.OnEventRaised += NewGame;
        currentHealth = maxHealth;
        currentPower = maxPower;
        OnHealthChange?.Invoke(this);

        ISaveable saveable =this;
        saveable.RegisterSaveData();
    }

    private void OnDisable()
    {
        newGameEvent.OnEventRaised -= NewGame;

        ISaveable saveable =this;
        saveable.UnRegisterSaveData();
    }

    private void NewGame()
    {
        currentHealth = maxHealth;
        currentPower = maxPower;
        // 游戏一开始，把装满血和能量的自己 (this) 广播给 UI
        OnHealthChange?.Invoke(this);
    }

    private void Update()
    {
        if (wudi)
        {
            wudiCounter -= Time.deltaTime;
            if (wudiCounter <= 0)
            {
                wudi = false;
            }
        }

        if(currentPower < maxPower)
        {
            currentPower +=Time.deltaTime * powerRecoverSpeed;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            if(currentHealth <= 0)
            {
                return;
            }
            //死亡、更新血量
            currentHealth = 0;
            OnHealthChange?.Invoke(this);
            OnDie?.Invoke();
        }
    }

    public void TakeDamage(Attack attacker)
    {
        if(wudi) return;

        // Debug.Log(attacker.damage);
        if(currentHealth - attacker.damage > 0)
        {
            currentHealth -= attacker.damage;
            Triggerwudi();
            // 执行受伤
            OnTakeDamage?.Invoke(attacker.transform);
        }
        else
        {
            if(currentHealth <= 0)
            {
                return;
            }
            currentHealth = 0;
            // 触发死亡
            OnDie?.Invoke();
        }
        
        OnHealthChange?.Invoke(this);
    }


    private void Triggerwudi()
    {
        if (!wudi)
        {
            wudi = true;
            wudiCounter = wudiDuration;
        }
    }

    /// <summary>
    /// 给外部调用的扣除能量方法
    /// </summary>
    public void ConsumePower(float cost)
    {
        currentPower -= cost;
        // 把能量死死锁在 0 到 maxPower 之间，防止变成负数
        currentPower = Mathf.Clamp(currentPower, 0, maxPower);
        
        // 注意：这里不需要 Invoke 任何事件！UI 那边的 Update 会立刻发现并缩短进度条
    }

    public DataDefinition GetDataID()
    {
        return GetComponent<DataDefinition>();
    }

    public void GetSaveData(Data data)
    {
        // 【==================== 修改开始 ====================】
        // 防止没有DataDefinition或者没有ID时直接报错
        if(GetDataID() == null || string.IsNullOrEmpty(GetDataID().ID))
        {
            return;
        }
        // 【==================== 修改结束 ====================】

        if (data.characterPosDict.ContainsKey(GetDataID().ID))
        {
            data.characterPosDict[GetDataID().ID] = transform.position;
            data.floatSaveData[GetDataID().ID + "health"] = this.currentHealth;
            data.floatSaveData[GetDataID().ID + "power"] = this.currentPower;
        }
        else
        {
            data.characterPosDict.Add(GetDataID().ID,transform.position);
            data.floatSaveData.Add(GetDataID().ID + "health",this.currentHealth);
            data.floatSaveData.Add(GetDataID().ID + "power",this.currentPower);
        }
    }

    public void LoadData(Data data)
    {
        // 【==================== 修改开始 ====================】
        // 防止没有DataDefinition或者没有ID时直接报错
        if(GetDataID() == null || string.IsNullOrEmpty(GetDataID().ID))
        {
            return;
        }
        // 【==================== 修改结束 ====================】

        if (data.characterPosDict.ContainsKey(GetDataID().ID))
        {
            transform.position = data.characterPosDict[GetDataID().ID];

            // 【==================== 修改开始 ====================】
            // 读取血量前先判断数据是否存在
            if(data.floatSaveData.ContainsKey(GetDataID().ID + "health"))
            {
                this.currentHealth = data.floatSaveData[GetDataID().ID + "health"];
            }

            // 读取能量前先判断数据是否存在
            if(data.floatSaveData.ContainsKey(GetDataID().ID + "power"))
            {
                this.currentPower = data.floatSaveData[GetDataID().ID + "power"];
            }

            // 如果存档时人物已经死亡
            // 那么读档后也保持死亡
            if(this.currentHealth <= 0)
            {
                this.gameObject.SetActive(false);
            }
            else
            {
                // 通知UI更新
                OnHealthChange?.Invoke(this);
            }
            // 【==================== 修改结束 ====================】
        }
        
    }
}
