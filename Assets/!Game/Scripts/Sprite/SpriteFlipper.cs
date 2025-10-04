using System;
using System.Collections.Generic;
using UnityEngine;

public class SpriteFlipper : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private SpriteRenderer _spriteRenderer;
    [SerializeField, Tooltip("Only component of IDirection type!")]
    private Component _source;
    [Header("Flip settings.")]
    [SerializeField]
    private SpriteLookDirection _forwardLookDirection;
    [SerializeField]
    private SpriteLookDirection _backwardLookDirection;

    private IDirection _direction;
    #endregion

    #region Methods

    private void Awake()
    {
        if (_source != null)
        {
            Component iDirectionComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(_source.gameObject, typeof(IDirection));

            if (iDirectionComponent != null)
            {
                _direction = (IDirection)iDirectionComponent;
            }
        }
    }

    private void OnValidate()
    {
        if (_source != null)
        {
            Component iDirectionComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(_source.gameObject, typeof(IDirection));

            if (iDirectionComponent != null)
            {
                _source = iDirectionComponent;
            }
            else
            {
                _source = null;
                Debug.LogError($"Could not find component of type IDirection!");
            }
        }
    }

    private void OnEnable()
    {
        if (_direction != null && _spriteRenderer != null)
        {
            _direction.OnDirectionChangeCallback += dir => FlipSprite(dir);
        }
    }

    private void OnDisable()
    {
        if (_direction != null && _spriteRenderer != null)
        {
            _direction.OnDirectionChangeCallback -= dir => FlipSprite(dir);
        }
    }

    private void FlipSprite(Direction direction)
    {
        SpriteLookDirection lookDirection = null;
        
        if (_forwardLookDirection.LookDirection == direction)
            lookDirection = _forwardLookDirection;

        if (_backwardLookDirection.LookDirection == direction)
            lookDirection = _backwardLookDirection;

        if (lookDirection != null)
        {
            _spriteRenderer.flipX = lookDirection.FlipX;
            _spriteRenderer.flipY = lookDirection.FlipY;
        }
    }
    #endregion
}

[Serializable]
public class SpriteLookDirection
{
    [field: SerializeField] 
    public Direction LookDirection { get; set; } = Direction.Right;
    [field: SerializeField] 
    public bool FlipX { get; set; } = false;
    [field: SerializeField] 
    public bool FlipY { get; set; } = false;
}

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}