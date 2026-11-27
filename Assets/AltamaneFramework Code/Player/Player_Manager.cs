using UnityEngine;

public class Player_Manager : MonoBehaviour
{
    
    [Header ("Stats")] 
    [SerializeField] private SO_PlayerStats PlayerStats;

    [Header ("Player Life is Ceil / floor [true/ false]")]
    [SerializeField] private bool IsCeilHP = true;

    public float playerlife;



    #region  unity Runtime

    void Start()
    {
        if (IsCeilHP)
        {
            playerlife = Mathf.Ceil(playerlife);
        } else
        {
            playerlife = Mathf.Ceil(playerlife);
        }
        

    }

    #endregion
}
