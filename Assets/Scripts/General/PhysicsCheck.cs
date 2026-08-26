using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheck : MonoBehaviour
{
    private CapsuleCollider2D coll;
    [Header("检测参数")]
    public bool manual;
    public Vector2 bottomOffset;
    public Vector2 frontOffset;
    public float checkRaduis;
    public LayerMask groundLayer;
    [Header("状态")]
    public bool isGround;
    public bool touchFrontWall;

    private void Awake()
    {
        coll = GetComponent<CapsuleCollider2D>();
        //自动墙体检测
        if (!manual)
        {
            frontOffset = new Vector2((transform.localScale.x * coll.bounds.size.x/2)+coll.offset.x,coll.bounds.size.y/2);
        }
    }

    private void Update()
    {
        Check();
    }

    public void Check()
    {
        //检测地面(加上误差bottomoffset要乘上方向，不然一反转就不对了)
        isGround = Physics2D.OverlapCircle((Vector2)transform.position + transform.localScale * bottomOffset,checkRaduis,groundLayer);
        //墙体判断
        touchFrontWall = Physics2D.OverlapCircle((Vector2)transform.position + transform.localScale * frontOffset, checkRaduis, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere((Vector2)transform.position + transform.localScale * bottomOffset,checkRaduis);
        Gizmos.DrawWireSphere((Vector2)transform.position + transform.localScale * frontOffset,checkRaduis);
    }
}
