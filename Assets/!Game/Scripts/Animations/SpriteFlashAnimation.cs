using System;
using DG.Tweening;
using UnityEngine;

public class SpriteFlashAnimation : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField] 
    private SpriteRenderer _spriteRenderer;
    [Header("Settings.")]
    [SerializeField]
    private SpriteColorLerp[] _spriteColorLerps = Array.Empty<SpriteColorLerp>();
    
    private Sequence _sequence;
    #endregion

    #region Methods
    public void PlayAnimation()
    {
        if (_spriteRenderer == null)
            return;
        
        if(_spriteColorLerps.Length == 0)
            return;

        KillAnimation();
        
        _sequence = DOTween.Sequence();
        
        foreach (SpriteColorLerp spriteColorLerp in _spriteColorLerps)
        {
            Tween tween = _spriteRenderer.DOColor(spriteColorLerp.TargetColor, spriteColorLerp.Duration).SetEase(spriteColorLerp.Ease);
            _sequence.Append(tween);
        }
        
        _sequence.Play();
    }

    private void KillAnimation()
    {
        if (_sequence != null && _sequence.IsPlaying())
        {
            _sequence.Kill();
            _sequence = null;
        }
    }

    private void OnDisable() => KillAnimation();
    #endregion
}

[Serializable]
public class SpriteColorLerp
{
    [field: SerializeField]
    public Color TargetColor { get; set; }

    [field: SerializeField] 
    public float Duration { get; set; } = 1f;

    [field: SerializeField] 
    public Ease Ease { get; set; } = Ease.Linear;
}