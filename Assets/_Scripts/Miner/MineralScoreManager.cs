using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class MineralScoreManager : MonoBehaviour
{
    public static MineralScoreManager Instance;
    
    public int score;
    [SerializeField] private TextMeshProUGUI scoreUI;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        scoreUI.text = $"Score : {score}";
    }

    public void AddScore()
    {
        score++;
        scoreUI.text = $"Score : {score}";
    }
}
