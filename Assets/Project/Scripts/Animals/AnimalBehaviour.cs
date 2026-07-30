using UnityEngine;

public class AnimalBehaviour : MonoBehaviour
{
    [SerializeField] private Animal _animal;
    private Rigidbody _rigidbody;
    
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();

        //Vector3 velocity = _rigidbody.linearVelocity;
        //velocity.z = -.1f * _animal.Speed;
        //velocity.y = 0;
        //velocity.x = 0;
        //_rigidbody.linearVelocity = velocity;
    }

    private void Update()
    {
        Vector3 velocity = _rigidbody.linearVelocity;
        velocity.z = -.03f * _animal.Speed;
        velocity.y = 0;
        velocity.x = 0;
        _rigidbody.linearVelocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Food"))
        {
            DestroyAnimal(true);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            DestroyAnimal(false);
        }
    }

    private void DestroyAnimal(bool isDead)
    {
        if (!isDead)
        {
            // event to minus score
        }
        else
        {
            // event to add score 
            // activete vfx
        }

        Destroy(gameObject);

        Debug.Log("Destroy");
    }
}
