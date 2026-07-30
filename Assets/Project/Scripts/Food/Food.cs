using UnityEngine;

public class Food : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private float _lifeTime;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _lifeTime += Time.deltaTime;

        Vector3 velocity = _rigidbody.linearVelocity;
        velocity.z = .04f * 300;
        velocity.y = 0;
        velocity.x = 0;
        _rigidbody.linearVelocity = velocity;

        if (_lifeTime > 3)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
