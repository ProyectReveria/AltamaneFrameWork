using UnityEngine;
using AltamaneFramework.RMC_Mathematics.rpg;
using UnityEditor.EditorTools;
[CreateAssetMenu(fileName = "SO_Altamane Configs", menuName = "AltamaneDataConfigs")]
public class Stats_Config : ScriptableObject
{
    [Header ("Stats Configs")]

    [Tooltip("Disable Critical Strike Interaction ")]
    public bool _IsCriticalStrikeAllow = true;
    //--- Critical Reduction and Complexity formulas activation --- 
    public bool _isCriticalStrikeReductable = false;
    public bool _isCriticalRateReductable = false;
    //--- end if ---- 
    [Tooltip ("Make all Damage Penetration Flat")]
    public bool _IsDamagePenetrationAllow = true;
    [Tooltip ("Disable Flat Defence Reduction")]
    public bool _IsDamageFlatReductionAllow = true;
    [Tooltip ("Make all stats to be flat aproximation, Activate if the aproximation is Floor or Celing")]
    public bool _IsDataFlat = false;
    //---------Aproximation----------
    
    public bool _IsFloorAproximation = false;
    public bool _IsCelingAproximation = true;

    //-------------EndIf-------------

    [Tooltip("Make the Life Reservation posible to be Negative")]
    public bool _HealthReservacion_AproximationAlwaysToOne = false;
    [Tooltip ("Make the Mana reservation posible to  be negative")]
    public bool _ManaReservacion_AproximationAlwaysToOne = false;

    [Tooltip ("Make DOT not posible to be apply , this do not apply in the intensity, only on the Number of Flat Stacks")]
    public bool _DOT_CanApply = true;
    [Tooltip ("Make all dot's can stack")]
    public bool _Dot_CanStack = true;
    public bool _Dot_CanAffectPlayer = true;
    [Tooltip ("make the neviorment capable of apply DOT")]
    public bool _Enviorment_Dots = true;
    [Tooltip ("make the dots reduce his damage between ticks")]
    public bool _dot_reduction_Between_Ticks;
    [Tooltip ("make the dots scale between ticks")]
    public bool _dot_increase_Between_Ticks;
}
