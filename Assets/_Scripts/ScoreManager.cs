using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ScoreManager : NetworkBehaviour
{
    public static ScoreManager Instance;
        
    public NetworkVariable<int> globalScore = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [SerializeField] private TextMeshProUGUI scoreTextUI;
    
    private void Awake()
    {
        Instance = this;
        
        scoreTextUI = FindFirstObjectByType<TextMeshProUGUI>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        globalScore.OnValueChanged += OnScoreChanged;
        scoreTextUI.text = globalScore.Value.ToString();
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        globalScore.OnValueChanged -= OnScoreChanged;
    }
    
    void OnScoreChanged(int oldValue, int newValue)
    {
        scoreTextUI.text = newValue.ToString();
    }
    
    public void AddScore()
    {
        if (!IsServer)
            return;
        
        globalScore.Value++;
    }
}
