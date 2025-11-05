using System.Collections.Generic;
using UnityEngine;

public class PushBackCommand : ICommand
{
    private int pushInt;
    private List<int> intList;

    public PushBackCommand(List<int> intList, int push)
    {
        pushInt = push;
        this.intList = intList; 
    }

    public void Execute()
    {
        intList.Add(pushInt);
        Debug.Log($"[W 입력 : 뒤에 {pushInt} 추가]");
    }

    public void Undo()
    {
        intList.RemoveAt(intList.Count - 1);
        Debug.Log($"[Z 입력 : 뒤에 {pushInt} 추가 되돌리기]");
    }
}
