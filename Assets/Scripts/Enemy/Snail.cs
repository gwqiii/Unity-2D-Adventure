using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Snail : Enemy
{
    public Attack attack;
    // 🌟 新增：专门用来存放当前正在执行的受伤协程
    private Coroutine hurtCoroutine;
    private bool isHide;

    protected override void Awake()
    {
        base.Awake();
        patrolState = new SnailPatrolState();
        attack = GetComponent<Attack>();
    }

    public override void OnTakeDamage(Transform attackTrans)
    {
        // 核心修复：如果蜗牛已经在壳内，直接忽略所有的挨打逻辑！
        // 这句话就是代码层面的“绝对无敌”
        if (isHide) return;
        
        attacker = attackTrans;
        //转身
        if (attackTrans.position.x - transform.position.x > 0)
        {
            transform.localScale = new Vector3(-1,1,1);
        }
        if (attackTrans.position.x - transform.position.x < 0)
        {
            transform.localScale = new Vector3(1,1,1);
        }

        //受伤被击退
        isHurt = true;
        isHide = true;
        anim.SetTrigger("hurt");
        Vector2 dir= new Vector2(transform.position.x - attackTrans.position.x,0).normalized;
        rb.velocity = new Vector2(0,rb.velocity.y);
        
        // 🌟 核心修复逻辑：如果发现上一个协程还在跑，立刻停止它！
        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
        }
        
        // 🌟 把新开启的协程存进变量里，方便下次挨打时查杀
        hurtCoroutine = StartCoroutine(OnHurt(dir));
    }

    private IEnumerator OnHurt(Vector2 dir)
    {
        
        attack.enabled = false;// 进壳后蜗牛没有攻击力
        // 1. 瞬间给予一个击退力
        rb.AddForce(dir * hurtForce, ForceMode2D.Impulse);
        // 2. 等待短暂的滑行时间（和原来一样，只让它飞 0.45 秒）
        yield return new WaitForSeconds(0.45f);
        // 3. 关键动作：踩刹车！把水平速度强制归零，防止它继续像溜冰一样往后滑
        rb.velocity = new Vector2(0, rb.velocity.y);
        // 4. 刹停之后，继续等待剩下的 1.55 秒 (总共 2 秒)
        yield return new WaitForSeconds(1.55f);
        // 5. 2 秒结束，蜗牛出壳，如果受伤正常执行受伤逻辑
        isHide = false;
        attack.enabled = true;
        // 6. 整整4秒结束，蜗牛出完壳，可以继续移动巡逻了
        yield return new WaitForSeconds(2.0f);
        isHurt = false;
    }
}
