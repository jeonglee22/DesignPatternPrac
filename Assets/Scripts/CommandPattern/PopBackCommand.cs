using System.Collections.Generic;
using UnityEngine;

public class PopBackCommand : ICommand
{
    private List<int> intList;
    private int popInt;

    public PopBackCommand(List<int> intList)
    {
        this.intList = intList;  
    }

    public void Execute()
    {
        popInt = intList[intList.Count - 1];
        intList.RemoveAt(intList.Count - 1);
        Debug.Log($"[S 입력 : 뒤에 {popInt} 제거]");
    }

    public void Undo()
    {
        intList.Add(popInt);
        Debug.Log($"[Z 입력 : 뒤에 {popInt} 제거 되돌리기]");
    }
}
