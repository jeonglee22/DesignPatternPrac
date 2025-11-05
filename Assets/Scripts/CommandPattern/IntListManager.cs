using System;
using System.Collections.Generic;
using UnityEngine;

public class IntListManager : MonoBehaviour
{
    [Header("테스트 설정")]
    [SerializeField] private int numberToAdd = 10;

    private List<int> intList = new List<int>();
    private CommandInvoker invoker = new CommandInvoker();
    [SerializeField] private CommandPatternUI commandPatternUI;

    private void Start()
    {
        Debug.Log("=== 커맨드 패턴 Undo/Redo 연습 시작 ===");
        PrintList();
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExecutePushFront();
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            ExecutePushBack();
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            ExecutePopFront();
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            ExecutePopBack();
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            PrintList();
        }
        else if (Input.GetKeyDown(KeyCode.Z))
        {
            ExecuteUndo();
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            ExecuteRedo();
        }
    }


    private void ExecutePushFront()
    {
        PushFrontCommand command = new PushFrontCommand(intList, commandPatternUI.InputNumber);
        invoker.ExecuteCommand(command);
        PrintList();
        commandPatternUI.SetHistoryText($"[Push Front] {commandPatternUI.InputNumber}");
    }

    private void ExecutePopFront()
    {
        PopFrontCommand command = new PopFrontCommand(intList);
        invoker.ExecuteCommand(command);
        PrintList();
        commandPatternUI.SetHistoryText($"[Pop Front]");
    }    

    private void ExecutePushBack()
    {
        PushBackCommand command = new PushBackCommand(intList, commandPatternUI.InputNumber);
        invoker.ExecuteCommand(command);
        PrintList();
        commandPatternUI.SetHistoryText($"[Push Back] {commandPatternUI.InputNumber}");
    }

    private void ExecutePopBack()
    {
        PopBackCommand command = new PopBackCommand(intList);
        invoker.ExecuteCommand(command);
        PrintList();
        commandPatternUI.SetHistoryText($"[Pop Back]");
    }

    private void ExecuteUndo()
    {
        if (invoker.CanUndo())
        {
            invoker.Undo();
            Debug.Log("<color=cyan>↶ Undo</color>");
            commandPatternUI.SetHistoryText($"[Undo]");
            PrintList();
        }
        else
        {
            Debug.LogWarning("Undo할 명령이 없습니다!");
        }
    }

    private void ExecuteRedo()
    {
        if (invoker.CanRedo())
        {
            invoker.Redo();
            Debug.Log("<color=magenta>↷ Redo</color>");
            commandPatternUI.SetHistoryText($"[Redo]");
            PrintList();
        }
        else
        {
            Debug.LogWarning("Redo할 명령이 없습니다!");
        }
    }

    private void PrintList()
    {
        Debug.Log($"현재 리스트: [{string.Join(", ", intList)}] (개수: {intList.Count})");
        commandPatternUI.SetIntListText(intList);
    }
}
