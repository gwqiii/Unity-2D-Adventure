using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStateBar : MonoBehaviour
{
    public Image healthImage;
    public Image healthDelayImage;
    public Image powerImage;

    private Character currentCharacter;

    private void Update()
    {
        if(healthDelayImage.fillAmount > healthImage.fillAmount)
        {
            healthDelayImage.fillAmount -= Time.deltaTime;
        }
        else
        {
            healthDelayImage.fillAmount = healthImage.fillAmount;
        }

        if (currentCharacter != null)
        {
            powerImage.fillAmount = currentCharacter.currentPower / currentCharacter.maxPower;
        }
    }

    // /// <summary>
    // /// 接受Health的变更百分比
    // /// </summary>
    // /// <param name="persentage">百分比：Current/Max</param>
    // public void OnHealthChange(float persentage)
    // {
    //     healthImage.fillAmount = persentage;
    // }

    /// <summary>
    /// 统一接收 Character 传过来的所有状态
    /// </summary>
    public void OnHealthChange(Character character)
    {
        // 存下这个角色引用，给 Update 里的能量条用
        currentCharacter = character;

        // 血量是瞬间变化的，直接在这里算百分比
        healthImage.fillAmount = character.currentHealth / character.maxHealth;
    }
}
