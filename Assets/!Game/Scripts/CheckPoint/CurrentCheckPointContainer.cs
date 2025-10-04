using System;
using UnityEngine;

public class CurrentCheckPoint : MonoBehaviour
{
    #region Fields
    private static CurrentCheckPoint _instance;
    #endregion
    
    #region Properties
    public static CurrentCheckPoint Instance
    {
        get
        {
            if(_instance == null)
                _instance = FindFirstObjectByType<CurrentCheckPoint>();
            
            return _instance;
        }
    }

    public CheckPoint Point { get; set; } = null;
    #endregion
    
    #region Methods
    private void Awake()
    {
        if(_instance != null && _instance != this)
            Destroy(gameObject);

        Point = null;
    }
    #endregion
}
