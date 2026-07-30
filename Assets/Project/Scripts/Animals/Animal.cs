using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Animal")]
public class Animal : ScriptableObject
{
    [SerializeField] private GameObject _mesh;
    [SerializeField] private int _plusScore;
    [SerializeField] private int _minusScore;
    [SerializeField] private int _speed;

    public GameObject Mesh => _mesh;
    public int PlusScore => _plusScore;
    public int MinusScore => _minusScore;
    public int Speed => _speed;
}
