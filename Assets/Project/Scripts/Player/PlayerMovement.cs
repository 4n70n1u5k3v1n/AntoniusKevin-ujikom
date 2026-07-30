using System;
using UnityEngine;

public class Player : MonoBehaviour, IInitializable, IDisposable
{
    private Rigidbody _rigidbody;
    [SerializeField] private int _speed;
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject _foodPrefab;
    [SerializeField] private Transform _foodSpawn;


    public void Initialize()
    {
        GameContext.SceneEvents.Subscribe<StrafeEvent>(Strafe);
        //GameContext.SceneEvents.Subscribe<PauseMenuEvent>();
        GameContext.SceneEvents.Subscribe<ThrowEvent>(Throw);
    }

    public void Dispose()
    {
        GameContext.SceneEvents.Unsubscribe<StrafeEvent>(Strafe);
        //GameContext.SceneEvents.Unsubscribe<PauseMenuEvent>();
        GameContext.SceneEvents.Unsubscribe<ThrowEvent>(Throw);
    }

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Strafe(StrafeEvent eventData)
    {
        if (eventData.AxisDirection.x != 0)
        {
            Vector3 velocity = _rigidbody.linearVelocity;
            velocity.x = eventData.AxisDirection.x * _speed * Time.deltaTime * 10;
            _rigidbody.linearVelocity = velocity;

            if(eventData.AxisDirection.x > 0)
            {
                _animator.SetInteger("Direction", 1);
            }
            else if(eventData.AxisDirection.x < 0)
            {
                _animator.SetInteger("Direction", -1);
            }
            else
            {
                _animator.SetInteger("Direction", 0);
            }
        }
        else
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _animator.SetInteger("Direction", 0);
        }
    }

    public void Throw(ThrowEvent eventData)
    {
        Instantiate(_foodPrefab, _foodSpawn);
        _animator.SetTrigger("Throw");
    }
}
