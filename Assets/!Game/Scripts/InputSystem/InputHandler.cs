using System;
using UnityEngine;

public static class InputHandler
{
    #region Fields
    private static InputSystem_Actions _inputActions;
    private static ActionUpdate _update;
    private static Action _updateAction;
    #endregion

    #region Properties
    public static Vector2 MovementInputDirection { get; private set; } = Vector2.zero;
    public static bool AttackButtonPerformed  { get; private set; } = false;
    public static bool JumpButtonPerformed   { get; private set; } = false;
    #endregion

    #region Constructor
    static InputHandler() => Initialize();
    #endregion
    
    #region Methods
    private static void Initialize()
    {
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
        MovementInputDirection = Vector2.zero;
        _update = new ActionUpdate();
        _updateAction = delegate
        {
            MovementInputDirection = _inputActions.Player.Move.ReadValue<Vector2>();
            AttackButtonPerformed = _inputActions.Player.Attack.inProgress;
            JumpButtonPerformed =  _inputActions.Player.Jump.inProgress;
        };
    }

    public static void StartUpdateData() => _update.StartUpdate(_updateAction);

    public static void StopUpdateData() => _update.StopUpdate();
    
    public static void ChangePlayerInputEnableState(bool Enable)
    {
        if (Enable)
            _inputActions.Player.Enable();
        else
            _inputActions.Player.Disable();
    }

    public static void ChangeUIInputEnableState(bool Enable)
    {
        if (Enable)
            _inputActions.UI.Enable();
        else
            _inputActions.UI.Disable();
    }
    #endregion
}