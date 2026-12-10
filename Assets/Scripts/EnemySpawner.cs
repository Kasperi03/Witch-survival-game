using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] List<Enemy> _enemyPrefabs = new();
    [SerializeField] float _spawnCooldown;
    float _currentcooldown;
    [SerializeField] Tilemap _groundTiles;
    [SerializeField] float _spawnCooldownReductionMultiplier;
    List<Vector3> _spawnPositions = new();

    void Start()
    {
        SetEnemySpawnPositions();
        InvokeRepeating(nameof(HandleGameDifficultyIncrease), 1f, 1f);
    }
    void SetEnemySpawnPositions()
    {
        foreach (Vector3Int position in _groundTiles.cellBounds.allPositionsWithin)
        {
            if (_groundTiles.HasTile(position))
            {
                _spawnPositions.Add(_groundTiles.GetCellCenterWorld(position));
            }
            
        }
    }
    void Update()
    {
        HandleEnemySpawning();
    }

    void HandleEnemySpawning()
    {
        _currentcooldown -= Time.deltaTime;

        if(_currentcooldown > Time.time)
        return;

        _currentcooldown = Time.time + _spawnCooldown;
        SpawnEnemyToRandomLocation();
    }

    Vector3 GetRandomPosition()
    {
        return _spawnPositions[Random.Range(0, _spawnPositions.Count)];
    }

    void SpawnEnemyToRandomLocation()
    {
        Enemy randomEnemy = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Count)];
        Instantiate(randomEnemy, GetRandomPosition(), Quaternion.identity);
    }

    void HandleGameDifficultyIncrease()
    {
        _spawnCooldown *= _spawnCooldownReductionMultiplier;
    }
}
