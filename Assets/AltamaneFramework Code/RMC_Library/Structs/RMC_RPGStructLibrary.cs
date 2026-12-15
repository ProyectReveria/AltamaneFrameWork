using UnityEngine;

namespace AltamaneFramework.RMC_Structures.Stats
{
    [System.Serializable]
    public class RMC_DataDrive_Stats
    {
        //Status Struck
        public struct PlayerStatus_OnData
        {
                    //hp
            public float HP_Status; 
            // mana
            public float manaStatus; 
            //dodge rait on falt -> Porcentual
            public float dodge_Status; 
            public float _Porcentual_Dodge_Status; 
            // int
            public int Status_inteligence ; 
            // dex
            public int Status_Dextry ; 
            // str
            public int Status_Strengte ; 
            // hope
            public int Status_Hope ;
        }
        //crear una clase para los aditivos
        public enum EntityClass
        {
            Warrior,
            Mage_Warrior, 
            Druide,  
            Mage, 
            Warlock, 
            Discover_Finder, 

            Enemy,
        }
        [System.Serializable]
        public struct EntityStats
        {
            #region class
            public EntityClass Class; 

            public int inteligence; 
            public int Dextry;
            public int Strengte;
            public int Hope;

            #endregion
            #region  Defence Stats
            //---Defence Stats--- 
            public float HitPoints; // HP
            public float dodgeRait; 
            public float PorcentualDodgeRait;
            public float Mana; 
            public float Physical_Flat; 
            public float Physical_Porcentual; 
                //---Elemental Resistance
            public float Fire_Resistance; // 
            public float cold_Resistance; 
            public float Ligthning_Resistance;
            #endregion

            #region  Ofensive Stats
            //---Ofensive Stats--- 

            /// ?<remarks>
            /// In Game Mathematics (At least in Reduction Material) we have two important words:
            /// 
            ///     Penetration: Is the Percentage Value the Defence is Reduce.
            /// 
            ///     FlatReduction: Is the Flat Value the Defence is reduce.
            /// 
            /// Before using one or another (or both in cases like "ARPG" or "MOBA" formula) 
            /// take in count Penetration is Exponencial scale.
            /// 
            /// 
            /// ?</remarks>
            #endregion

            #region  Damage Types
            public float Physical_Damage;
            public float Physical_DamagePenetration; 
            public float Physical_FlatReduction; 

            public float Fire_Damage;
            public float Fire_DamagePenetration; 
            public float Fire_FlatReduction; 

            //Cold
            public float Cold_Damage;
            public float Cold_DamagePenetration; 
            public float Cold_FlatReduction; 

            public float Ligthning_Damage;
            public float Ligthning_DamagePenetration; 
            public float Ligthning_FlatReduction; 

            public float UnickFireResistance;
            public float UnickColdResistance;
            public float UnickLigthningResistance;
            #endregion

            //#if 
            #region Critical Statas
            public float Critical_Rate;
            public float Critical_Damage;
            public float Critical_Resitance; 
            public float critical_Damage_Resistance;
            #endregion

            #region  ofensive variables

            public float Aquaracy; 
            #endregion 
                
        }
    }
}