using UnityEngine;
using AltamaneFramework.RMC_Structures.Stats;
using System;

public class Player_Manager : MonoBehaviour
{
    
    [Header ("Stats")] 
    [SerializeField] private SO_PlayerStats PlayerStats;

    #region Status on all stats; 
    public RMC_DataDrive_Stats.PlayerStatus_OnData P_status;

    // Aq

    public float _Aquaricity_status = 0;

    #endregion 

    [Header ("Player Life is Ceil / floor [true/ false]")]
    [SerializeField] private bool IsCeilHP = true;

    public float playerlife;



    #region  unity Runtime

    void Start()
    {
        //iniciate status
        P_status.manaStatus = PlayerStats._TestBrand_.Mana; 
        P_status.dodge_Status = PlayerStats._TestBrand_.dodgeRait;
        P_status._Porcentual_Dodge_Status = PlayerStats._TestBrand_.PorcentualDodgeRait;
        _Aquaricity_status += PlayerStats._TestBrand_.Aquaracy;

        //ceil

        if (IsCeilHP)
        {
            playerlife = Mathf.Ceil(playerlife);
        } else
        {
            playerlife = Mathf.Floor(playerlife);
        }
        

    }

    void Update()
    {

        //agregar un evento para cada ves se agrega algo, a si esto no ocurre cada frame
        if (P_status.Status_inteligence != 0 && P_status.Status_inteligence > 0)
        {
            P_status.manaStatus += P_status.Status_inteligence * 10; 
        }
        if (P_status.Status_Dextry != 0 && P_status.Status_Dextry > 0)
        {
            P_status.dodge_Status += P_status.Status_Dextry * 0.50f;

            // Crear la formula de Dodge  rate % basado en la wiki: https://www.poewiki.net/wiki/Evasion
        }
                if (P_status.Status_Strengte != 0 && P_status.Status_Strengte > 0)
        {
            P_status.HP_Status += P_status.Status_Strengte * 10; 
        }
        //hacer hope
    }

    #endregion

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    #region Talents_Addition

    void Add_object(Action<object> talent_Object)
    {
        
    }

    #endregion
}
