using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CommandPatternUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI historyText;
    [SerializeField] private TextMeshProUGUI IntListText;
    [SerializeField] private TMP_InputField addNumberField;

    private int inputNumber;
    public int InputNumber => inputNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        addNumberField.onValueChanged.AddListener(s => OnIntInputValueChanged(s));
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnIntInputValueChanged(string intInput)
    {
        int.TryParse(intInput, out inputNumber);
    }

    public void SetHistoryText(string str)
    {
        StringBuilder sb = new StringBuilder(historyText.text);
        sb.Append("->");
        sb.Append(str);
        historyText.text = sb.ToString();
    }
    
    public void SetIntListText(List<int> intList)
    {
        StringBuilder sb = new StringBuilder();
        foreach (var item in intList)
        {
            sb.Append($"[{item}] ");
        }
        IntListText.text = sb.ToString();
    }
}
