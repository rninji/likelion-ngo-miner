using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DigEvent : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private LayerMask tileLayer;
    [SerializeField] private Transform[] hitPoints;

    void OnDig()
    {
        foreach (Transform hitPoint in hitPoints)
        {
            Collider2D coll = Physics2D.OverlapCircle(hitPoint.position, 0.1f, tileLayer);
            if (coll != null)
            {
                Vector3Int cellPos = tilemap.WorldToCell(hitPoint.position); // 현재 위치 기준으로 가장 가까운 셀의 위치
                tilemap.SetTile(cellPos, null); // 해당 셀의 타일을 null로 설정
                return;
            }
        }
    }
}