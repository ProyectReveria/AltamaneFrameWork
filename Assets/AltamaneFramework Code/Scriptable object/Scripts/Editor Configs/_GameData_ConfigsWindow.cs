
// -- Unity --
using UnityEditor;
using UnityEngine;

// -- Altamane Framework --
using AltamaneFramework.UnityEditor.GUI;

public class Stats_Window_Config : EditorWindow
{
    #region Start

    #region Window Interface

    private Stats_Config StatsConfig;

    private void OnEnable()
    {
        StatsConfig = AssetDatabase.LoadAssetAtPath<Stats_Config>("Assets/AltamaneFramework Code/Scriptable object/Scrips [Object]/Configs/SO_Altamane Configs.asset");
    }

    #endregion

    [MenuItem("Altamane FrameWork / Stats Config")]
    public static void ShowWindow()
    {
        GetWindow<Stats_Window_Config>("Stats Config");
    }

    private void OnGUI()
    {
        if (StatsConfig == null)
        {
            EditorGUILayout.HelpBox("Altamane [00002]: Stats_Config.asset is null or Non-Existent", MessageType.Warning);
            return;
        }

        // -- Referencias --
        EditorGUIUtility.labelWidth = 350f; 
        SerializedObject SerializedStatsConfig = new SerializedObject(StatsConfig);

        SerializedStatsConfig.Update();

        // -- UI Draw --

        EditorGUILayout.LabelField("<i>Stats Config</i>", Altamane_UI.AltameneBox_Tile);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Altamane Framework - Stats Configuration Editor", Altamane_UI.AltamaneBox_Help);

        // -- Serialized Properties --

        SerializedProperty IsCriticalStrikeAllow = SerializedStatsConfig.FindProperty("_IsCriticalStrikeAllow");
        SerializedProperty IsDamagePenetrationAllow = SerializedStatsConfig.FindProperty("_IsDamagePenetrationAllow");
        SerializedProperty IsDamageFlatReductionAllow = SerializedStatsConfig.FindProperty("_IsDamageFlatReductionAllow");
        SerializedProperty IsDataFlat = SerializedStatsConfig.FindProperty("_IsDataFlat");
        SerializedProperty IsFloorAprox = SerializedStatsConfig.FindProperty("_IsFloorAproximation");
        SerializedProperty IsCelingAprox = SerializedStatsConfig.FindProperty("_IsCelingAproximation");
        SerializedProperty IsCriticalDamagereducable = SerializedStatsConfig.FindProperty("_isCriticalStrikeReductable");
        SerializedProperty IsCriticalDamageReducable = SerializedStatsConfig.FindProperty("_isCriticalRateReductable");
        SerializedProperty HealthReservacionAproximationAlwaysToOne = SerializedStatsConfig.FindProperty("_HealthReservacion_AproximationAlwaysToOne");
        SerializedProperty ManaReservacionAproximationAlwaysToOne = SerializedStatsConfig.FindProperty("_ManaReservacion_AproximationAlwaysToOne");
        SerializedProperty DotCanApply = SerializedStatsConfig.FindProperty("_DOT_CanApply");
        SerializedProperty DotCanStack = SerializedStatsConfig.FindProperty("_Dot_CanStack");
        SerializedProperty DotCanaffectPlayer = SerializedStatsConfig.FindProperty("_Dot_CanAffectPlayer");
        SerializedProperty EnviormentDots = SerializedStatsConfig.FindProperty("_Enviorment_Dots");
        SerializedProperty ReduceDotsBytick =SerializedStatsConfig.FindProperty("_dot_reduction_Between_Ticks");
            
        SerializedProperty IncreaseDotsBytick =SerializedStatsConfig.FindProperty("_dot_increase_Between_Ticks");

        // -- Stats Configurations --

        EditorGUILayout.LabelField("Stats Configurations", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.PropertyField(IsCriticalStrikeAllow);
        EditorGUILayout.PropertyField(IsDamagePenetrationAllow);
        EditorGUILayout.PropertyField(IsDamageFlatReductionAllow);
        EditorGUILayout.PropertyField(IsDataFlat);
        EditorGUILayout.PropertyField(HealthReservacionAproximationAlwaysToOne);
        EditorGUILayout.PropertyField(ManaReservacionAproximationAlwaysToOne);
        EditorGUILayout.PropertyField(DotCanApply);

        // -- Approximation Configurations --

        if (IsDataFlat.boolValue)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Approximation Configurations", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(IsFloorAprox);
            EditorGUILayout.PropertyField(IsCelingAprox);
        }

        // -- Critical Strike Configurations --

        if (IsCriticalStrikeAllow.boolValue)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Critical Strike Specific Configurations", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(IsCriticalDamagereducable);
            EditorGUILayout.PropertyField(IsCriticalDamageReducable);
        }

        // -- DOT Configurations --

        if (DotCanApply.boolValue)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("DOT Specific Configurations", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(DotCanStack);
            EditorGUILayout.PropertyField(DotCanaffectPlayer);
            EditorGUILayout.PropertyField(EnviormentDots);
            EditorGUILayout.PropertyField(ReduceDotsBytick);
            EditorGUILayout.PropertyField(IncreaseDotsBytick);
        }

        
        SerializedStatsConfig.ApplyModifiedProperties();
    }

    #endregion
}
