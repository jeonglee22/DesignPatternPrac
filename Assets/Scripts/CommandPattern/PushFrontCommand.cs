using System.Collections.Generic;
using UnityEngine;

public class PushFrontCommand : ICommand
{
    private List<int> intList;
    private int pushInt;

    public PushFrontCommand(List<int> intList, int numberToAdd)
    {
        this.intList = intList;
        pushInt = numberToAdd;
    }

    public void Execute()
    {
        intList.Insert(0, pushInt);
        Debug.Log($"[Q 입력 : 앞에 {pushInt} 추가]");
    }

    public void Undo()
    {
        intList.RemoveAt(0);
        Debug.Log($"[Z 입력 : 앞에 {pushInt} 추가 되돌리기]");
    }
}
