using UnityEditor;
using UnityEngine;

public class AltamaneGameManager : MonoBehaviour
{
    [System.NonSerialized]
    public Stats_Config Stats_Config;


    void Awake()
    {
        Stats_Config = Resources.Load<Stats_Config>("AltamaneFramework Code/Scriptable object/Scrips [Object]/Configs/SO_Altamane Configs");
    }


}
