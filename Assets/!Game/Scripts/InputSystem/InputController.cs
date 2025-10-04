using System;
using UnityEngine;

public class InputController : MonoBehaviour
{
    private void OnEnable() => InputHandler.StartUpdateData();
    private void OnDisable() => InputHandler.StopUpdateData();
}
