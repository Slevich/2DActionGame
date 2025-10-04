using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DeathTrigger : MonoBehaviour
{
    #region Fields
    private static readonly int deadDamage = 1000;
    #endregion

    #region Methods
    private void OnTriggerEnter2D(Collider2D other)
    {
        Component infoContainerComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(other.gameObject, typeof(InfoContainer));
        
        if(infoContainerComponent == null)
            return;

        Health health = ((InfoContainer)infoContainerComponent).Health;
        
        if(health == null)
            return;
        
        health.CauseDamage(deadDamage);
        
        Component spriteFlashAnimationComponent = ComponentsSearcher.GetSingleComponentOfTypeFromObjectAndChildren(other.gameObject, typeof(SpriteFlashAnimation));
        
        if(spriteFlashAnimationComponent == null)
            return;
        
        ((SpriteFlashAnimation)spriteFlashAnimationComponent).PlayAnimation();
    }
    #endregion
}
