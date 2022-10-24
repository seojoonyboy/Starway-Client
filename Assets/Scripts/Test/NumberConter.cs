using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumberConter : MonoBehaviour
{
    public TextMeshProUGUI text;
    public int countFPS = 30;
    public float duration = 1f;

    private int _value;

    public TMP_InputField InputField;

    public string NumberFormat = "N0";

    public static NumberConter Instance = null;

    public int Value
    {
        get
        {
            return _value;
        }
        set
        {
            UpdateText(value);
            _value = value;
        }
    }


    private void Awake()
    {
        if (NumberConter.Instance != null) return;
        NumberConter.Instance = this;
    }

    public void UpdateText(int newValue)
    {
        StartCoroutine(CountText(newValue));
    }

    IEnumerator CountText(int newValue)
    {
        WaitForSeconds Wait = new WaitForSeconds(1f / countFPS);
        int previousValue = _value;
        int stepAmount;

        if(newValue - previousValue < 0)
        {
            stepAmount = Mathf.FloorToInt((newValue - previousValue) / (countFPS * duration));
        }
        else
        {
            stepAmount = Mathf.CeilToInt((newValue - previousValue) / (countFPS * duration));
        }

        if(previousValue < newValue)
        {
            while(previousValue < newValue)
            {
                previousValue += stepAmount;

                if(previousValue > newValue)
                {
                    previousValue = newValue;
                }

                text.SetText(previousValue.ToString(NumberFormat));

                yield return Wait;
            }
        }
        else
        {
            while (previousValue > newValue)
            {
                previousValue += stepAmount;

                if (previousValue > newValue)
                {
                    previousValue = newValue;
                }

                text.SetText(previousValue.ToString(NumberFormat));

                yield return Wait;
            }
        }
    }

    public void SetNumber()
    {
        int number;

        if(int.TryParse(InputField.text, out number))
        {
            //Value = number;
            UpdateText(number);
        }
    }            
}
