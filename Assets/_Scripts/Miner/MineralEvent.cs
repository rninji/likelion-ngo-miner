using System;
using Unity.Netcode;
using UnityEngine;

public class MineralEvent : NetworkBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ulong clientId = other.GetComponent<NetworkObject>().OwnerClientId;
            NetworkScoreManager.Instance.AddTotalScore(clientId);
            
            GetComponent<NetworkObject>().Despawn(gameObject);
        }
    }
}
