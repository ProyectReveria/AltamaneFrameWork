using UnityEngine;

using AltamaneFramework.RMC_Structures.Stats;
using AltamaneFramework.RMC_Mathematics.EfectManager;

using System;
using System.Collections;


namespace AltamaneFramework.RMC_Mathematics.rpg
{
    public class General_Mathematics : RMC_DataDrive_Stats
    {
        #region Utility
        /// <summary>
        /// This Function directly do the Aproximation to Flat using the configs
        /// </summary>
        /// <param name="damage"> damage to aproximate</param>
        /// <param name="Config"></param>
        /// <returns></returns>
        public static float  _AproximationonFlatNumbers_(float damage, Stats_Config Config)
        {
            float Final_Damage = damage; 
            if (Config._IsDataFlat == false)
            {
                return damage;
            } 
            if (Config._IsCelingAproximation)
            {
                Final_Damage = Mathf.Ceil(Final_Damage);
            } 
            else if (Config._IsFloorAproximation)
            {
                Final_Damage = Mathf.Floor(Final_Damage);
            }
            return Final_Damage;
        }

        //poner el xml
        public static float  _PenetrationSimplification (float _Penetration)
        {
            float mult = 0; 
            _Penetration -= 1; //Take in count "1" has 100% defence Penetration
            while (_Penetration > 1)
            {
                mult += 1; 
                _Penetration -= 1;
            }

            return mult + _Penetration;
        }
        //poner el xml
        public static IEnumerator TimeBeetwenDOTS(float timebetweendots, float damage_reduceperStack, float Dot_Stack, Stats_Config config, Player_Manager player_Manager, Func<float> DOT_Damage)
        {
            float Local_Damage = DOT_Damage();
            if (config._Dot_CanStack)
            {
                while (Dot_Stack >= 1)
                {
                    yield return new WaitForSeconds(timebetweendots);
                if (config._dot_increase_Between_Ticks)
                {
                    player_Manager.playerlife -= Local_Damage + (Local_Damage * (damage_reduceperStack * Dot_Stack));
                }
                else if (config._dot_reduction_Between_Ticks)
                {
                    player_Manager.playerlife -= Local_Damage - (Local_Damage * (damage_reduceperStack * Dot_Stack));
                } 
                else
                {
                    player_Manager.playerlife -= Local_Damage;
                }
                    Dot_Stack -= 1;
                }
            } 
        }
        #endregion
        #region  Receptor and Emisor
        #endregion
        #region HP and Mana interactions
        /// <summary>
        /// Calculates the remaining life after applying reservations.
        /// </summary>
        /// <param name="hp">Damage the player can receive before defeat.</param>
        /// <param name="ReserveLife">Reservation of life from skills.</param>
        /// <param name="_HpreservationCanBeMinorToOne">
        /// Defines whether life reservation can reduce HP to zero or below.
        /// </param>
        /// <returns>
        /// Remaining HP, or null if the reservation condition is met.
        /// </returns>
        public static float? Hp_Status(float hp, float[] ReserveLife, bool _HpreservationCanBeMinorToOne)
        {
            float status = hp; 
            float Total_Reservation = 0; 

            foreach (float i in ReserveLife)
            {
                Total_Reservation += i; 

                if (hp <= Total_Reservation && _HpreservationCanBeMinorToOne)
                {
                    return null;
                }
            }

            return status - Total_Reservation; 
        }
        #endregion
        /// <summary>
        ///  Calculate remaining mana after applying reservation.
        /// </summary>
        /// <param name="mana"> Determinate how much skills player can use from mana cost</param>
        /// <param name="ManaReservation"> Reservation of mana from skills</param>
        /// <param name="_MANAreservationCanBeMinorToOne"> 
        /// Define wheather mana reservation can reduce hp to zero or below
        /// </param>
        /// <returns>
        /// Remaining mana, or null if the reservation condition is met.
        /// </returns>
        public float? Mana_Status(float mana, float[] ManaReservation, bool _MANAreservationCanBeMinorToOne)
        {
            float status = mana; 
            float Total_Reservation = 0; 

            foreach (float i in ManaReservation)
            {
                Total_Reservation += i; 

                if (mana <= Total_Reservation && _MANAreservationCanBeMinorToOne)
                {
                    return null;
                }
            }

            return status - Total_Reservation; 
        }
        /// <summary>
        /// Determinate how the Physical Damage is Apply 
        /// 
        /// if the damage Penetration is not allow or Flatreduction is not allow, put 0 has it's value.
        /// </summary>
        /// <param name="_PhysicalDamage"> The float number of damage is done</param>
        /// <param name="physical_FlatReduction"> the float number of flat reduction of damage is reduce</param>
        /// <param name="physical_PorcentualReduction"> 
        /// the number of damage is penetrate from defence, this value exist between 0.1 and 0.9, after 1 the value of penetration is equal to damage multiply by porcentual reduction</param>
        /// <param name="physical_Defence"> the number of damage reduction is apply to damage </param> 
        /// <param name="iframes"> if Invulnerability frames are active  </param> 
        /// <param name="Config"> The Stats Config Scriptable object </param>
        /// <returns> total number of damage after reduction </returns>
        public float Physical_Aplication(float _PhysicalDamage, float _physical_FlatReduction, float _physical_PorcentualReduction, float _physical_Defence, bool iframes, Stats_Config Config)
        {
            float Final_Damage = _PhysicalDamage; 
            float PenMult;

            if (iframes)
            {
                return Final_Damage = 0; 
            }

            //-- First Flat Reduction
            
            if (Config._IsDamageFlatReductionAllow)
            {
                _physical_Defence -= _physical_FlatReduction; 
            }

            //-- second porcentual
            if (_physical_PorcentualReduction >= 1 && Config._IsDamagePenetrationAllow)
            {
                PenMult = _PenetrationSimplification(_physical_PorcentualReduction); 

                Final_Damage = Final_Damage * PenMult; 
            } else if (Config._IsDamagePenetrationAllow)
            {
                Final_Damage = (Final_Damage * _physical_PorcentualReduction) - _physical_Defence;

                if (Final_Damage <= 0)
                {
                    Final_Damage = 1;
                }
            }
            Final_Damage = _AproximationonFlatNumbers_(Final_Damage, Config);

            return Final_Damage;
            
        }

        /// <summary>

        /// </summary>
        /// <param name="_SpecialDamageType">Damage Deal in Special Type</param>
        /// <param name="_Special_FlatReduction"> The Special Defence reduction in Flat number</param>   
        /// <param name="_Special_PorcentualReduction"> 
        /// the number of damage is penetrate from defence, this value exist between 0.1 and 0.9, after 1 the value of penetration is equal to damage multiply by porcentual reduction </param>
        /// <param name="_specialDefence"> The number of damage is reduce from damage</param>
        /// <param name="_EntityUnicDefence"> the number of unic damage reduction from special sources in one netity, this value exist between 0.1 and 0.9, after 1 the value of penetration is equal to damage multiply by porcentual reduction, this apply once in flat and penetration </param>
        /// <param name="Config"> The Stats Config Scriptable object </param>
        /// <param name="iframes">if Invulnerability frames are active  </param>
        /// 
        /// <returns> Special damage </returns>
        public float SpecialDamage( float _SpecialDamageType, float _Special_FlatReduction, float _Special_PorcentualReduction, float _specialDefence, float _EntityUnicDefence, bool iframes,Stats_Config Config )
        {
            float final_damage = _SpecialDamageType; 
            // -- Flat and entity unic defence

            if (_EntityUnicDefence <= 1 && Config._IsDamageFlatReductionAllow)
            {
                _EntityUnicDefence -= 1; 
                if (_EntityUnicDefence == 0)
                {
                    _EntityUnicDefence = 1; 
                }
                _specialDefence = _specialDefence - (_Special_FlatReduction + (_Special_FlatReduction * _EntityUnicDefence));
            } else if (Config._IsDamageFlatReductionAllow)
            {
                _specialDefence = _specialDefence * _EntityUnicDefence;
            }
            

            if (_Special_PorcentualReduction <= 1 && Config._IsDamagePenetrationAllow)
            {
                _Special_PorcentualReduction -= 1; 
                if (_Special_PorcentualReduction == 0)
                {
                    _Special_PorcentualReduction = 1;
                }

                final_damage = (((_SpecialDamageType - _specialDefence) + ( _SpecialDamageType * _Special_PorcentualReduction)) * _EntityUnicDefence);

                if (final_damage < 1)
                {
                    final_damage = 1;
                }
            } else if (Config._IsDamagePenetrationAllow)
            {
                 final_damage = ((_SpecialDamageType - _specialDefence) * _Special_PorcentualReduction ) * _EntityUnicDefence;

            }
            if (iframes)
            {
                return 0;

            }
            final_damage = _AproximationonFlatNumbers_(final_damage, Config);
            return final_damage;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="DotProbability"></param>
        /// <param name="timebetweendots"></param>
        /// <param name="config"></param>
        /// <param name="_Damage"></param>
        /// <param name="_FlatReduction"></param>
        /// <param name="_PorcentualReduction"></param>
        /// <param name="_Defence"></param>
        /// <param name="iframes"></param>
        /// <param name="isInstant"></param>
        /// <param name="Runner"></param>
        public void Apply_DotsAndStackDots(Dot_Information DotInfo, Player_Manager player_Manager, MonoBehaviour Runner,Stats_Config config)
        {

            float Dot_stack = _OnlyNumberOfDot_(DotInfo.DotProbability, config);
            DOT_DamgeAplicationPerTick(DotInfo._is_instant,DotInfo.damage_reduceperStack,DotInfo.timebetweendots,Dot_stack,() => DOT_Damage(DotInfo._Damage,DotInfo._FlatReduction,DotInfo._Penetration,DotInfo._Defence , config ), player_Manager,config, Runner);

        }

        public static float _OnlyNumberOfDot_(float DotProbability, Stats_Config config)
        {
            float Dot_Stack = 0;
            float BaseProbe = 0.1f;
            while (DotProbability >= 1 && config._Dot_CanStack)
            {
                DotProbability -= 1;
                Dot_Stack += 1;
            }
            if (DotProbability < 0.1)
            {
                return Dot_Stack;
            }
            float _HitRNG_ = UnityEngine.Random.Range(BaseProbe, DotProbability);

            if (_HitRNG_ <= DotProbability)
            {
                Dot_Stack += 1;
            }

            Dot_Stack = _AproximationonFlatNumbers_(Dot_Stack, config);

            return Dot_Stack;
        }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="instant"></param>
    /// <param name="damage_reduceperStack"></param>
    /// <param name="timebetweendots"></param>
    /// <param name="Dot_Stack"></param>
    /// <param name="DOT_Damage"></param>
    /// <param name="player_Manager"></param>
    /// <param name="config"></param>
    /// <param name="runner">The script runing this</param>
        public static void DOT_DamgeAplicationPerTick (bool instant, float damage_reduceperStack, float timebetweendots , float Dot_Stack, Func<float> DOT_Damage, Player_Manager player_Manager, Stats_Config config, MonoBehaviour runner)
        {
            if (instant == true)
            {
                if (config._dot_increase_Between_Ticks)
                {
                    player_Manager.playerlife -= (DOT_Damage() + (DOT_Damage() *(damage_reduceperStack * Dot_Stack))) * Dot_Stack;
                }
                else if (config._dot_reduction_Between_Ticks)
                {
                    player_Manager.playerlife -= (DOT_Damage() * damage_reduceperStack) * Dot_Stack;
                }else
                {
                    player_Manager.playerlife -= DOT_Damage() * Dot_Stack;
                }
                return;
            } else
            {
                runner.StartCoroutine(TimeBeetwenDOTS(timebetweendots,damage_reduceperStack,Dot_Stack,config,player_Manager, DOT_Damage ));
            }
            

        }
        
        /// <summary>
        /// [advice] DO not use this function, this one alreary apply on the NumberofDots, but if is necesary to use it diferent use the _OnlyNumberOfDot_ function and multiply the value it's give to the DOT_Damage
        /// </summary>
        /// <param name="_Damage">Damag per tick</param>
        /// <param name="_FlatReduction"> defence reduce per tick</param>
        /// <param name="_Penetration"> defence penetratet per tick</param>
        /// <param name="_Defence"> de damage reduce in each tick </param>
        /// <param name="iframes">iframes bool value</param>
        /// <param name="Config"></param>
        /// <returns></returns>
        public static float DOT_Damage(float _Damage, float _FlatReduction, float _Penetration, float _Defence, Stats_Config Config)
        {

            float _Dotdamage = _Damage;
            
            if (!Config._DOT_CanApply)
            {
                return 0;
            }

            if (Config._IsDamageFlatReductionAllow)
            {
                _Defence -= _FlatReduction;
                _Dotdamage -= _Defence;
            }

            if (Config._IsDamagePenetrationAllow)
            {
                float multiply = 0; 
                if (_Penetration > 1)
                {
                    multiply = _PenetrationSimplification(_Penetration);

                    _Dotdamage = (_Dotdamage * multiply);
                }else
                {
                    _Dotdamage = _Dotdamage +  ( _Dotdamage * _Penetration);
                }
            }

            if (_Dotdamage <= 1)
            {
                _Dotdamage = 1;
            }
            return _Dotdamage;
        }
        //poner el XML
        public float Aligthment_damageAugmentation (float AligthmentDamage, float AligthmentMultiplication_ValueStatus_OnPlayer, Stats_Config config)
        {
            if (config._DOT_CanApply == false)
            {
                throw new Exception ("DOt can't be apply");
            }
            int Aligthment_Multiplicator = 0;
            float finaldamage = 0; 
            while (AligthmentMultiplication_ValueStatus_OnPlayer > 1)
            {
                Aligthment_Multiplicator += 1;
                AligthmentMultiplication_ValueStatus_OnPlayer -= 1; 
            }


            if (Aligthment_Multiplicator != 0 && AligthmentMultiplication_ValueStatus_OnPlayer != 0)
            {
                finaldamage = (AligthmentDamage * (AligthmentMultiplication_ValueStatus_OnPlayer + 1)) + (AligthmentDamage * Aligthment_Multiplicator);
            } 
            else if (Aligthment_Multiplicator != 0 && AligthmentMultiplication_ValueStatus_OnPlayer == 0)
            {
                finaldamage = AligthmentDamage + (AligthmentDamage * Aligthment_Multiplicator);
            } 
            else if (Aligthment_Multiplicator == 0 && AligthmentMultiplication_ValueStatus_OnPlayer != 0){
                finaldamage = AligthmentDamage + (AligthmentDamage * AligthmentMultiplication_ValueStatus_OnPlayer);
            } 

            else
            {
                finaldamage = AligthmentDamage; 
            }



            return _AproximationonFlatNumbers_(finaldamage, config); 
            
        }
    }
}


