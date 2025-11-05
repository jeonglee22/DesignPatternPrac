using System.Collections.Generic;
using UnityEngine;

public class PopFrontCommand : ICommand
{
    private List<int> intList;
    private int popInt;

    public PopFrontCommand(List<int> intList)
    {
        this.intList = intList;
    }

    public void Execute()
    {
        popInt = intList[0];
        intList.RemoveAt(0);
        Debug.Log($"[A 입력 : 앞에 {popInt} 제거]");
    }

    public void Undo()
    {
        intList.Insert(0, popInt);
        Debug.Log($"[Z 입력 : 앞에 {popInt} 제거 되돌리기]");
    }
}
