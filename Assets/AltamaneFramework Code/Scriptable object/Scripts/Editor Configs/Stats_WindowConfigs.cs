// -- unity --
using UnityEditor;
using UnityEngine;
// -- AltamaneFrameWork --
using AltamaneFramework.UnityEditor.GUI;

public class Stats_WindowConfigs : EditorWindow
{
    #region Start

    #region Window Interface
    private SO_PlayerStats PlayerStats; 
    private void OnEnable()
    {
        PlayerStats = AssetDatabase.LoadAssetAtPath<SO_PlayerStats>("Assets/AltamaneFramework Code/Scriptable object/Scrips [Object]/Stats/SO_PlayerStats.asset");
    }
    #endregion
    [MenuItem("Altamane FrameWork / Entity stats")]
    
    public static void ShowWindow()
    {
        GetWindow<Stats_WindowConfigs>("Game Stats");
    }

    private void OnGUI()
    {

        //--endof
        if (PlayerStats == null)
        {
            EditorGUILayout.HelpBox("Altamane [00001]: SO_playerStats.asset is null or Non-Existent", MessageType.Warning);
            return;
        }
        // -- Referencias --
         SerializedObject SerializedPlayerStats = new SerializedObject(PlayerStats);
        //-- UI Draw --

        SerializedPlayerStats.Update();
        EditorGUILayout.LabelField( "<i>Game Stats<i>", Altamane_UI.AltameneBox_Tile);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Altamane Framework - Stats Editor for the game", Altamane_UI.AltamaneBox_Help);

        SerializedProperty playerData = SerializedPlayerStats.FindProperty("Class_1_Warrior");

        // --stats label -- 
        float previousLabelWith = EditorGUIUtility.labelWidth;

        EditorGUIUtility.labelWidth = 260f; 
        EditorGUILayout.PropertyField(playerData,true);

        EditorGUIUtility.labelWidth = previousLabelWith;

        // -- end if -- 

        SerializedPlayerStats.ApplyModifiedProperties();
    }

    #endregion


}
