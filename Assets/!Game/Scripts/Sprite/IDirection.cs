using System;
using UnityEngine;

public interface IDirection
{
    public Action<Direction> OnDirectionChangeCallback { get; set; }
}
