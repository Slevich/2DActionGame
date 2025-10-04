using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatesSoundsManager : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private StateMachineController _stateMachineController;
    [Header("Settings.")]
    [SerializeField]
    private StatesSounds[] _statesSounds = Array.Empty<StatesSounds>();
    
    private StatesSounds _currentStatesSounds = null;
    #endregion
    
    #region Methods
    public void PlayCurrentStateSound()
    {
        if(_currentStatesSounds == null)
            return;
        
        if(_audioSource == null)
            return;

        AudioClip clip = null;

        if (_currentStatesSounds.Sounds.Length == 0)
        {
            return;
        }
        else if (_currentStatesSounds.Sounds.Length == 1)
        {
            clip =  _currentStatesSounds.Sounds[0];
        }
        else if (_currentStatesSounds.Sounds.Length > 1)
        {
            int index = UnityEngine.Random.Range(0, _currentStatesSounds.Sounds.Length);
            clip = _currentStatesSounds.Sounds[index];
        }
        
        if(clip != null)
            _audioSource.PlayOneShot(clip);
    }

    private void ChangeCurrentStateSound(States newState)
    {
        IEnumerable<StatesSounds> matchSounds = _statesSounds.Where(sound => sound.State == newState);

        if (matchSounds.Count() > 0)
        {
            _currentStatesSounds = matchSounds.First();
        }
    }

    private void OnEnable()
    {
        if(_stateMachineController != null)
            _stateMachineController.OnCurrentStateChangedEvent.AddListener(ChangeCurrentStateSound);
    }

    private void OnDisable()
    {
        if(_stateMachineController != null)
            _stateMachineController.OnCurrentStateChangedEvent.RemoveListener(ChangeCurrentStateSound);
    }

    #endregion
}

[Serializable]
public class StatesSounds
{
    [field: SerializeField] 
    public States State { get; set; } = States.Idle;
    [field: SerializeField]
    public AudioClip[] Sounds { get; set; } = Array.Empty<AudioClip>();
}