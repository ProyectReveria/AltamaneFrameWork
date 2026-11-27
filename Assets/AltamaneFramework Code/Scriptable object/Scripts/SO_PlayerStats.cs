//---Altamane Library
using AltamaneFramework.RMC_Structures.Stats;
//--System

//--Unity
using UnityEngine;

[CreateAssetMenu(fileName = "SO_PlayerStats", menuName = "Altamane Stats")]

[System.Serializable]
public class SO_PlayerStats : ScriptableObject
{
    [Header ("PlayerStats")]
    public RMC_DataDrive_Stats.EntityStats Class_1_Warrior;
}
