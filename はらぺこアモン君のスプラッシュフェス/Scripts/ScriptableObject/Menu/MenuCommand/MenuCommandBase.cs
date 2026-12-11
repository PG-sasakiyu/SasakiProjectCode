using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MenuCommandBase : ScriptableObject, IMenuCommand
{
    public abstract void Execute();
}
