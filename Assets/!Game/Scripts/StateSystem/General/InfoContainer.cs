using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class InfoContainer : MonoBehaviour
{
    #region Properties
    [field: SerializeField] 
    public ColliderTag Tag { get; set; } = ColliderTag.Player;
    [field: SerializeField]
    public Health Health { get; set; }
    #endregion
}

public enum ColliderTag
{
    Player,
    Enemy
}