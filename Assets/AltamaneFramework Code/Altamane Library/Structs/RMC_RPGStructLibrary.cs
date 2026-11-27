using UnityEngine;

namespace AltamaneFramework.RMC_Structures.Stats
{
    [System.Serializable]
    public class Class_And_Enemy_Stats
    {
        #region  Defence Stats
        //---Defence Stats--- 
        public float HealingPoint; // HP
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
        public float cold_Damage;
        public float cold_DamagePenetration; 
        public float cold_FlatReduction; 

        public float Ligthning_Damage;
        public float Ligthning_DamagePenetration; 
        public float Ligthning_FlatReduction; 
        #endregion

        //#if 
        #region Critical Statas

        #endregion
            
    }
}