using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class NetworkScoreManager : NetworkBehaviour
{
    public static NetworkScoreManager Instance;

    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI totalScoreUI;
    
    public int score;
    private NetworkVariable<int> totalScore = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private void Awake()
    {
        Instance = this;

    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        scoreUI.text = $"Score : {score}";
        totalScoreUI.text = $"Total Score : {totalScore.Value}";
        
        totalScore.OnValueChanged += UpdateTotalScore;
    }
    

    
    public void AddTotalScore(ulong scoredClientId)
    {
        totalScore.Value++;

        ClientRpcParams clientRpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams { TargetClientIds = new[] { scoredClientId } }
        };
        AddLocalScoreClientRpc(clientRpcParams);
    }
    
    void UpdateTotalScore(int prevValue, int newValue)
    {
        totalScoreUI.text = $"Total Score : {newValue}";
    }
    
    [ClientRpc]
    public void AddLocalScoreClientRpc(ClientRpcParams clientRpcParams = default)
    {
        score++;
        scoreUI.text = $"Score : {score}";
    }
}
