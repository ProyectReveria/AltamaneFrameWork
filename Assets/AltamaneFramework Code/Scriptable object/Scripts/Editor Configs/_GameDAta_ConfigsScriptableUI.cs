
using UnityEditor;
using UnityEngine;

namespace AltamaneFramework.UnityEditor.GUI
{
    public class Config_Editor : Editor
    {
        public static void DrawStatsConfig(SerializedObject serializedObject)
        {
            serializedObject.Update();

            // --- Serialized Property Detection ---
            SerializedProperty IsCriticalStrikeAllow =serializedObject.FindProperty("_IsCriticalStrikeAllow");

            SerializedProperty IsDamagePenetrationAllow =serializedObject.FindProperty("_IsDamagePenetrationAllow");

            SerializedProperty IsDamageFlatReductionAllow =serializedObject.FindProperty("_IsDamageFlatReductionAllow");

            SerializedProperty IsDataFlat =serializedObject.FindProperty("_IsDataFlat");

            SerializedProperty IsFloorAprox =serializedObject.FindProperty("_IsFloorAproximation");

            SerializedProperty IsCelingAprox =serializedObject.FindProperty("_IsCelingAproximation");

            SerializedProperty IsCriticalDamagereducable =serializedObject.FindProperty("_IsCriticalStrikeAllow");

            SerializedProperty IsCriticalDamageReducable =serializedObject.FindProperty("_isCriticalRateReductable");

            SerializedProperty HealthReservacionAproximationAlwaysToOne =serializedObject.FindProperty("_HealthReservacion_AproximationAlwaysToOne");

            SerializedProperty ManaReservacionAproximationAlwaysToOne =serializedObject.FindProperty("_ManaReservacion_AproximationAlwaysToOne");

            SerializedProperty DotCanApply =serializedObject.FindProperty("_DOT_CanApply");

            SerializedProperty DotCanStack =serializedObject.FindProperty("_Dot_CanStack");

            SerializedProperty DotCanaffectPlayer =serializedObject.FindProperty("_Dot_CanAffectPlayer");

            SerializedProperty EnviormentDots =serializedObject.FindProperty("_Enviorment_Dots");

            SerializedProperty ReduceDotsBytick =serializedObject.FindProperty("_dot_reduction_Between_Ticks");
            
            SerializedProperty IncreaseDotsBytick =serializedObject.FindProperty("_dot_increase_Between_Ticks");

            // --- Main Configurations ---
            EditorGUILayout.LabelField("Stats Configs", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Config Scriptable Object, change the behavior of how the stats work");

            EditorGUILayout.Space();

            EditorGUILayout.PropertyField(IsCriticalStrikeAllow);
            EditorGUILayout.PropertyField(IsDamagePenetrationAllow);
            EditorGUILayout.PropertyField(IsDamageFlatReductionAllow);
            EditorGUILayout.PropertyField(IsDataFlat);

            EditorGUILayout.PropertyField(HealthReservacionAproximationAlwaysToOne);

            EditorGUILayout.PropertyField(ManaReservacionAproximationAlwaysToOne);

            EditorGUILayout.PropertyField(DotCanApply);

            // --- Approximation Configurations ---
            if (IsDataFlat.boolValue)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Aproximation Configs",EditorStyles.boldLabel);

                EditorGUILayout.PropertyField(IsFloorAprox);
                EditorGUILayout.PropertyField(IsCelingAprox);
            }

            // --- Critical Strike Configurations ---
            if (IsCriticalStrikeAllow.boolValue)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Critical Strike specificacions config",EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(IsCriticalDamagereducable);
                EditorGUILayout.PropertyField(IsCriticalDamageReducable);
                EditorGUILayout.Space();
            }

            // --- DOT Configurations ---
            if (DotCanApply.boolValue)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Dot Specific Configs",EditorStyles.boldLabel);

                EditorGUILayout.PropertyField(DotCanStack);
                EditorGUILayout.PropertyField(DotCanaffectPlayer);
                EditorGUILayout.PropertyField(EnviormentDots);
                EditorGUILayout.PropertyField(ReduceDotsBytick);
                EditorGUILayout.PropertyField(IncreaseDotsBytick);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }

    // --- ScriptableObject Inspector ---
    [CustomEditor(typeof(Stats_Config))]
    public class Stats_Config_Inspector : Config_Editor
    {
        public override void OnInspectorGUI()
        {
            DrawStatsConfig(serializedObject);
        }
    }
}
