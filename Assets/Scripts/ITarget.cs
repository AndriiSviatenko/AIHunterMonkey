using UnityEngine;

public interface ITarget
{
    Transform Transform { get; }
    bool IsAlive { get; }
    void ApplyDamage(float value);
}