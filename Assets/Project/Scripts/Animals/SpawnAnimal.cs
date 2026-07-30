using System.Runtime.CompilerServices;
using UnityEngine;

public class SpawnAnimal : MonoBehaviour
{
    [SerializeField] private Transform _minSpawn;
    [SerializeField] private Transform _maxSpawn;
    [SerializeField] private int _spawnInterval;
    [SerializeField] private Animal[] _animalList;
    [SerializeField] private float _time;

    private void Update()
    {
        _time += Time.deltaTime;

        if (_time > 2)
        {
            Spawn();
            _time = 0;
        }
    }

    private void Spawn()
    {
        float x = Random.Range(_minSpawn.position.x + 0.1f, _maxSpawn.position.x);
        Vector3 spawnPoint = new Vector3(x, _maxSpawn.position.y, _maxSpawn.position.z);

        int animalIndex = Random.Range(0, _animalList.Length);

        Instantiate(_animalList[animalIndex].Mesh, spawnPoint, _maxSpawn.rotation);
    }
}
