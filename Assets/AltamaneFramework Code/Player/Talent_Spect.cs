using UnityEngine;

public struct Talent_Stats
{
    float _Hp_OnTalentAdition; 
    

    //critical Stats
    float _CR_Adition; //Critical Rate
    float _CD_adition; //Critical Damage
}

public abstract class Talent_Spect : MonoBehaviour
{
    public Talent_Spect Talent_Array;

    public float On_CritInteraction(Talent_Spect Talent_Spect, float _Critical_Status, float _Critical_Porcentual_Rate )
    {
        float critical_FinalNumber = 0; 


        return critical_FinalNumber;

    }
    
}
