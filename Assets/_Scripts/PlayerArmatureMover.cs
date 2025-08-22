using StarterAssets;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerArmatureMover : NetworkBehaviour
{
    [SerializeField] private CharacterController cc;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private StarterAssetsInputs starterAsset;
    [SerializeField] private ThirdPersonController controller;

    [SerializeField] private GameObject bombPrefab;
    
    void Awake()
    {
        cc.enabled = false;
        playerInput.enabled = false;
        starterAsset.enabled = false;
        controller.enabled = false;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        if (IsOwner)
        {
            cc.enabled = true;
            playerInput.enabled = true;
            starterAsset.enabled = true;
            controller.enabled = true;
        }
    }
    
    void Update()
    {
        if (!IsOwner)
            return;
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            AddScoreServerRpc();
        }
        
        if (Input.GetKeyDown(KeyCode.B)) // 폭탄
        {
            ThrowBombServerRpc();
        }
    }

    [ServerRpc]
    void ThrowBombServerRpc()
    {
        GameObject bombInstance = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        NetworkObject networkObject = bombInstance.GetComponent<NetworkObject>();
        networkObject.Spawn();
    }

    [ServerRpc]
    private void AddScoreServerRpc()
    {
        ScoreManager.Instance.AddScore();
    }
}