using System;
using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("事件监听")]
    public SceneLoadEventSO sceneLoadEvent;
    public VoidEventSO afterSceneLoadEvent;
    public VoidEventSO loadDataEvent;
    public VoidEventSO backToMenuEvent;
    public VoidEventSO gameWinEvent;

    public PlayerInputControl inputControl;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private PhysicsCheck physicsCheck;
    private PlayerAnimation playerAnimation;
    private Character character;
    public Vector2 inputDirection;
    public CapsuleCollider2D coll;

    [Header("基本参数")]
    public float speed;
    public float jumpForce;
    public float hurtForce;
    public float attackPowerCost = 2f;

    [Header("物理材质")]
    public PhysicsMaterial2D normal;
    public PhysicsMaterial2D wall;


    [Header("状态")]
    public bool isHurt;
    public bool isDead;
    public bool isAttack;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        physicsCheck = GetComponent<PhysicsCheck>();
        playerAnimation = GetComponent<PlayerAnimation>();
        coll = GetComponent<CapsuleCollider2D>();
        character = GetComponent<Character>();

        inputControl = new PlayerInputControl();
        
        //跳跃
        inputControl.Gameplay.Jump.started += Jump;

        //攻击
        inputControl.Gameplay.Attack.started += PlayerAttack;

        inputControl.Enable();// 为了再次加载menu的时候人物不会移动，所以从onenable移到awake里面了
    }


    private void OnEnable()
    {
        //inputControl.Enable();
        sceneLoadEvent.LoadRequestEvent += OnLoadEvent;
        afterSceneLoadEvent.OnEventRaised += OnAfterSceneLoadEvent;
        loadDataEvent.OnEventRaised += OnLoadDataEvent;
        backToMenuEvent.OnEventRaised += OnLoadDataEvent;
        gameWinEvent.OnEventRaised += OnGameWinEvent;
    }

    private void OnDisable()
    {
        inputControl.Disable();
        sceneLoadEvent.LoadRequestEvent -= OnLoadEvent;
        afterSceneLoadEvent.OnEventRaised -= OnAfterSceneLoadEvent;
        loadDataEvent.OnEventRaised -= OnLoadDataEvent;
        backToMenuEvent.OnEventRaised -= OnLoadDataEvent;
        gameWinEvent.OnEventRaised -= OnGameWinEvent;
    }

    private void OnGameWinEvent()
    {
        inputControl.Gameplay.Disable();
        inputDirection = Vector2.zero;
        rb.velocity = Vector2.zero;
    }

    private void Update()
    {
        inputDirection = inputControl.Gameplay.Move.ReadValue<Vector2>();

        CheckState();
    }

    private void FixedUpdate()
    {
        if(!isHurt && !isAttack)
            Move();
    }

    // // 测试敌人碰撞
    // void OnTriggerStay2D(Collider2D collision)
    // {
    //     Debug.Log(collision.name);
    // }

    // 场景加载过程停止控制
    private void OnLoadEvent(GameSceneSO arg0, Vector3 arg1, bool arg2)
    {
        inputControl.Gameplay.Disable();
    }

    //读取游戏进度
    private void OnLoadDataEvent()
    {
        StartCoroutine(ResetDead());
    }

    private IEnumerator ResetDead()
    {
        yield return new WaitForSeconds(0.5f);
        isDead = false;
        transform.localScale = new Vector3(1,1,1);
    }

    // 场景加载结束之后启动控制
    private void OnAfterSceneLoadEvent()
    {
        inputControl.Gameplay.Enable();
    }

    private void Move()
    {
        rb.velocity = new Vector2(inputDirection.x * speed * Time.deltaTime,rb.velocity.y);

        int faceDir = (int)transform.localScale.x;

        if(inputDirection.x > 0) faceDir = 1;
        if(inputDirection.x < 0) faceDir = -1;
        // 用组件实现翻转
        // if(inputDirection.x > 0) sr.flipX=false;
        // if(inputDirection.x < 0) sr.flipX=true;

        //人物翻转（利用坐标翻转更好，因为sr组件只是翻转了图片的渲染）
        transform.localScale = new Vector3(faceDir,1,1);
    }
    private void Jump(InputAction.CallbackContext context)
    {
        // Debug.Log("JUMP");
        if(physicsCheck.isGround)
        {
            rb.AddForce(transform.up * jumpForce,ForceMode2D.Impulse);
            GetComponent<AudioDefination>()?.PlayAudioClip();
        }
    }

    private void PlayerAttack(InputAction.CallbackContext context)
    {
        // 新增核心逻辑：在挥剑前，先看看蓝条够不够
        if (character.currentPower >= attackPowerCost)
        {
            // 能量足够，调用我们在Character里写好的消耗方法
            character.ConsumePower(attackPowerCost);
            
            // 正常播放攻击动画和进入攻击状态
            playerAnimation.PlayAttack();
            isAttack = true;
        }
        else
        {
            // 能量不够时的处理（可以自己加个UI提示或者播放个没蓝的音效）
            Debug.Log("能量不足，无法施展攻击！");
        }
    }

    #region UnityEvent
    public void GetHurt(Transform attacker)
    {
        isHurt = true;
        rb.velocity = Vector2.zero;
        Vector2 dir = new Vector2((transform.position.x - attacker.position.x),0).normalized;

        rb.AddForce(dir * hurtForce, ForceMode2D.Impulse);
    }

    public void PlayerDead()
    {
        isDead = true;
        inputControl.Gameplay.Disable(); 
    }
    #endregion

    private void CheckState()
    {
        coll.sharedMaterial = physicsCheck.isGround ? normal : wall;
    }
}
