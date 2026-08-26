using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataDefinition : MonoBehaviour
{
    public PersistentType persistentType;
    public string ID;

    private void OnValidate()
    {
        // 这是为了解决guid会更改的问题，或者把id那个判断条件改为null也能够实现
        if(persistentType == PersistentType.ReadWrite)
        {
            if(ID == string.Empty)
            {
                ID = System.Guid.NewGuid().ToString();
            }
        }
        else
        {
            ID = string.Empty;
        }
    }
}
