using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

public class Sign : MonoBehaviour
{
    private PlayerInputControl playerInput;
    private Animator anim;
    public Transform playerTrans;
    public GameObject signSprite;
    public SpriteRenderer sr;
    private IInteractable targetItem;
    private bool canPress;

    private void Awake()
    {
        sr =signSprite.GetComponent<SpriteRenderer>();
        anim = signSprite.GetComponent<Animator>();

        playerInput = new PlayerInputControl();
    }

    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
        playerInput.Gameplay.Confirm.started +=OnConfirm;
        
        playerInput.Enable();
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
        playerInput.Gameplay.Confirm.started -=OnConfirm;

        playerInput.Disable();
    }

    private void Update()
    {
        sr.enabled = canPress;
        signSprite.transform.localScale = playerTrans.localScale;
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        // if (canPress)
        // {
        //     targetItem.TriggerAction();
        // }
        //改进
        PlayerController playerController = playerTrans.GetComponent<PlayerController>();

        PhysicsCheck physicsCheck = playerTrans.GetComponent<PhysicsCheck>();

        if (!canPress || targetItem == null || playerController == null || physicsCheck == null)
        {
            return;
        }

        if (playerController.isHurt || playerController.isDead || !physicsCheck.isGround)
        {
            return;
        }

        targetItem.TriggerAction();
    }

    /// <summary>
    /// 切换设备同时切换动画
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="actionChange"></param>
    private void OnActionChange(object obj, InputActionChange actionChange)
    {
        if(actionChange == InputActionChange.ActionStarted)
        {
            // Debug.Log(((InputAction)obj).activeControl.device);

            var d = ((InputAction)obj).activeControl.device;

            switch (d.device)
            {
                case Keyboard:
                    anim.Play("keyboard");
                    break;

                case DualShockGamepad:
                    anim.Play("ps");
                    break;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            canPress=true;
            targetItem = other.GetComponent<IInteractable>();
        }
        else
        {
            canPress=false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canPress=false;
    }

}
