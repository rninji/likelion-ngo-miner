using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class NetworkTilemap : NetworkBehaviour
{
    public static NetworkTilemap Instance;
    
    [SerializeField] private GameObject[] minerals;

    private Tilemap tilemap;

    private NetworkList<Vector3Int> destroyedTiles = new NetworkList<Vector3Int>();

    private void Awake()
    {
        Instance = this;
        tilemap = GetComponent<Tilemap>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        foreach (Vector3Int destroyedTile in destroyedTiles)
        {
            tilemap.SetTile(destroyedTile, null);
        }

        destroyedTiles.OnListChanged += OnTileDestroyed;
    }

    public void RemoveTile(Vector3Int cellPos)
    {
        if (!IsServer)
            return;
        
        // 타일 삭제
        destroyedTiles.Add(cellPos);
        
        // 아이템 생성
        float randIns = Random.Range(0f, 1f);
        if (randIns <= 0.7)
        {
            int ranIndex = Random.Range(0, minerals.Length);
            Vector3 mineralPos = new Vector3(0.5f, 0.5f, 0) + cellPos;
            GameObject mineral = Instantiate(minerals[ranIndex], mineralPos, Quaternion.identity);
            mineral.GetComponent<NetworkObject>().Spawn(mineral);
        }
    }

    void OnTileDestroyed(NetworkListEvent<Vector3Int> changeEvent)
    {
        if (changeEvent.Type == NetworkListEvent<Vector3Int>.EventType.Add)
        {
            tilemap.SetTile(changeEvent.Value, null);
        }
    }
}
