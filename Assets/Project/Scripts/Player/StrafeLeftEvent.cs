using UnityEngine;

public struct StrafeEvent
{
    public Vector2 AxisDirection { get; private set; }

    public StrafeEvent(Vector2 axisDirection)
    {
        AxisDirection = axisDirection;
    }
}
