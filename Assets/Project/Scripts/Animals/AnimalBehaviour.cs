using UnityEngine;

public class AnimalBehaviour : MonoBehaviour
{
    [SerializeField] private Animal _animal;
    private Rigidbody _rigidbody;
    
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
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
            Debug.Log("Dead");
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
            GameContext.SceneEvents.Publish(new MinusScoreEvent(_animal.MinusScore));
        }
        else
        {
            GameContext.SceneEvents.Publish(new AddScoreEvent(_animal.PlusScore));
            // activete vfx
        }

        Destroy(gameObject);

        Debug.Log("Destroy");
    }
}
