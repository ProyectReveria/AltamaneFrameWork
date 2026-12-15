using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

using AltamaneFramework.RMC_Mathematics.rpg; 

namespace AltamaneFramework.RMC_Mathematics.EfectManager
{   
    // esto va en el detector del proyectil para extraer le Dictionary de el enemigo
    public interface Aligthments_Broker
    {
        public void _Detect_Aligthment_Dictonary()
        {
            
        }
    }
    [System.Serializable]
    public struct Dot_Information
    {
        public float duration; 
        public float DotProbability; 
        public float timebetweendots; 
        public float damage_reduceperStack; 
        public float _Damage; 
        public float _FlatReduction; 
        public float _Penetration;
        public float _Defence; 
        public bool _is_Iframded; 
        public bool _is_instant; 
        public GameObject _origin; 

        public int? MaxNumber_ofShockEnemys;
        
    }
    public enum Aligthments
    {
        Burn, 
        Shock,
        Freeze,
        Poison,
        Bleed
    }

    public class RMC_RPGEffectStack_Application_OnElementalAligthments 
    {
        
        /// <summary>
        /// Add the aligmtn to the list of affect dots in objective.
        /// 
        /// </summary>
        /// <param name="Aligthment"> dot type</param>
        /// <param name="DOT_info"> all dot params to be apply</param>
        /// <param name="EntityAligthmentDictoionary"> the entity objetive diccionary</param>
        public void Add_Aligthment_toList(Aligthments Aligthment, Dot_Information DOT_info, Dictionary<Aligthments,List<Dot_Information>> EntityAligthmentDictoionary)
        {
            
            if (!EntityAligthmentDictoionary.ContainsKey(Aligthment))
            {
                EntityAligthmentDictoionary.Add(Aligthment, new List<Dot_Information>());
                EntityAligthmentDictoionary[Aligthment].Add(DOT_info);
            }else if (EntityAligthmentDictoionary.ContainsKey(Aligthment))
            {
                EntityAligthmentDictoionary[Aligthment].Add(DOT_info);
            }
            
        }

        /// <summary>
        /// Direcly create one new Aligthment Dictionary on Aligthment 
        /// </summary>
        /// <returns></returns>
        
        

        public  Dictionary<Aligthments,List<Dot_Information>> add_EnemyAligthmentsList()
        {
            return new  Dictionary<Aligthments,List<Dot_Information>>();
        }
        

        public virtual void apply_Shock(Dot_Information DOt_info, GameObject[] ShockRange_Collide, GameObject origin, LayerMask enemylayer, float enemyData) //Enemy DAta is a temporal value for testing purposes, make the enemygameobject or structure
        {
            Stats_Config Configs = UnityEngine.Object.FindAnyObjectByType<Stats_Config>();

            List<GameObject> validObjetives = new List<GameObject>();

            if (DOt_info.MaxNumber_ofShockEnemys == null)
            {
                throw new Exception("Shock DOT Do not have Shock Max Number");
                
            }

            foreach (GameObject i in ShockRange_Collide)
            {
                if ((enemylayer.value & ( 1 << i.layer)) != 0)
                {
                    validObjetives.Add(i);
                }
                if (validObjetives.Count() == DOt_info.MaxNumber_ofShockEnemys)
                {
                    return; 
                }
            } 


            float Damage_To_Apply = General_Mathematics.DOT_Damage(DOt_info._Damage, DOt_info._FlatReduction, DOt_info._Penetration, enemyData, Configs);
            float numberofDOTS = General_Mathematics._OnlyNumberOfDot_(DOt_info.DotProbability,Configs );

            foreach (GameObject objetives in validObjetives)
            {
                for (int i = 0; i < numberofDOTS; ++i)
                {
                    
                }
            }




        }

    }

}
