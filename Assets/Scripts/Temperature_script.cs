using UnityEngine;
using TMPro;
using FrostBit;
using System.Reflection;

public class Temperature_script : MonoBehaviour
{
    [SerializeField] private GenericSlot slot;
    [SerializeField] private TMP_Text tempText;

    private string val = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PropertyInfo[] proInfo = slot.LastDeviceData.GetType().GetProperties();
        foreach (PropertyInfo p in proInfo)
        {
            if (p.Name == "Temperature")
            {
                val = p.GetValue(slot.LastDeviceData, null).ToString();
            }
        }
        tempText.text = val;
    }
}
