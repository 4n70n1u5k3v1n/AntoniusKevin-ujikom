using UnityEngine;

public class AnimalBehaviour : MonoBehaviour
{
    [SerializeField] private Animal _animal;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Food"))
        {
            DestroyAnimal(true);
        }
        else if (collision.gameObject.CompareTag("Wall")) ;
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
    }
}
