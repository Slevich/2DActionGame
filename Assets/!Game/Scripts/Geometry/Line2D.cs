using System;
using UnityEngine;

public class Line2D : MonoBehaviour
{
    #region Fields
    [Header("Settings.")] 
    [SerializeField, Range(-100f, 100f)]
    private float _lineEndXOffset = 0f;
    [SerializeField, Range(-100f, 100f)]
    private float _lineEndYOffset = 0f;
    #endregion

    #region Properties
    public Vector3 Origin => transform.position;
    public Vector3 End => Origin + new Vector3(_lineEndXOffset, _lineEndYOffset);
    #endregion
    
    #region Methods
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(Origin, End);
    }
    #endregion
}
