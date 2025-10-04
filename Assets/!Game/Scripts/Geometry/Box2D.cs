using System;
using UnityEngine;

public class Box2D : MonoBehaviour
{
    #region Fields
    [Header("Settings.")] 
    [SerializeField, Range(0f, 10f)] 
    private float _width = 1f;
    [SerializeField, Range(0f, 10f)] 
    private float _height = 1f;
    #endregion

    #region Properties
    public Vector2 Center => transform.position;
    public float Width => _width;
    public float Height => _height;
    public Vector2 Size => new Vector2(Width, Height);
    #endregion
    
    #region Methods

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Vector3 size = new Vector3(Width, Height, 0f);
        Gizmos.DrawWireCube(Center, size);
    }
    #endregion
}
