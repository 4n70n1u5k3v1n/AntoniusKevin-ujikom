using System;
using UnityEngine;

public class InputManager : MonoBehaviour, IInitializable, IDisposable
{
    private InputSystem_Actions _input;

    public void Initialize()
    {
        _input = new InputSystem_Actions();
        _input.Enable();

        _input.Player.Throw.performed += _ => GameContext.SceneEvents.Publish<ThrowEvent>(new ThrowEvent());
        _input.Player.Pause.performed += _ => GameContext.SceneEvents.Publish<PauseMenuEvent>(new PauseMenuEvent());
    }

    public void Dispose()
    {
        _input.Disable();
    }

    private void Update()
    {
        GameContext.SceneEvents.Publish<StrafeEvent>(new StrafeEvent(_input.Player.Move.ReadValue<Vector2>()));
    }
}