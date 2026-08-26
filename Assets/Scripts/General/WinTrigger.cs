using UnityEngine;

public class WinTrigger : MonoBehaviour, IInteractable
{
    public VoidEventSO gameWinEvent;

    public void TriggerAction()
    {
        if (gameWinEvent == null)
        {
            Debug.LogError("WinTrigger 没有绑定 GameWinEvent。", this);
            return;
        }

        gameWinEvent.RaiseEvent();
    }
}