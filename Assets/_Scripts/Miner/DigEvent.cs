using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DigEvent : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LayerMask tileLayer;
    [SerializeField] private Transform[] hitPoints;

    void Awake()
    {
        tilemap = FindFirstObjectByType<Tilemap>();
    }
    
    void OnDig()
    {
        foreach (Transform hitPoint in hitPoints)
        {
            Collider2D coll = Physics2D.OverlapCircle(hitPoint.position, 0.1f, tileLayer);
            if (coll != null)
            {
                Vector3Int cellPos = tilemap.WorldToCell(hitPoint.position);
                NetworkTilemap.Instance.RemoveTile(cellPos);
                return;
            }
        }
    }
}