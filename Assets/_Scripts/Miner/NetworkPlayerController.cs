using System;
using System.Collections;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkPlayerController : NetworkBehaviour
{
    public enum ActionType { Idle, Move, Attack }
    private NetworkVariable<ActionType> currentAnimState = new NetworkVariable<ActionType>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    
    [SerializeField] private GameObject[] animObjs;
    private Rigidbody2D rb;
    
    private Vector3 moveInput;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float jumpPower = 7f;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        rb = GetComponent<Rigidbody2D>();
        
        if (!IsServer)
        {
            rb.isKinematic = true;
        }
        if (IsOwner)
        {
            Camera.main.GetComponent<CameraFollow>().target = transform;
        }
        else
        {
            GetComponent<PlayerInput>().enabled = false;
        }
        currentAnimState.OnValueChanged += UpdateAnimation; // 애니메이션 동기화
    }

    private void Update()
    {
        if (IsOwner)
            MoveServerRpc(moveInput);
    }

    [ServerRpc]
    void MoveServerRpc(Vector3 moveInput)
    {
        if (currentAnimState.Value == ActionType.Attack)
            return;

        if (moveInput.x == 0 && IsOwner)
        {
            currentAnimState.Value = ActionType.Idle;
        }
        else if (moveInput.x != 0)
        {
            currentAnimState.Value = ActionType.Move;
            
            var dirX = moveInput.x < 0 ? 1 : -1;
            transform.localScale = new Vector3(dirX, 1, 1);
            
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    [ServerRpc]
    void JumpServerRpc()
    {
        rb.AddForceY(jumpPower, ForceMode2D.Impulse);
    }

    void OnMove(InputValue value)
    {
        var moveValue = value.Get<Vector2>();
        moveInput = new Vector3(moveValue.x, 0, 0);
    }

    void OnJump()
    {
        if (IsOwner)
            JumpServerRpc();
    }

    void OnAttack()
    {
        if(IsOwner && currentAnimState.Value != ActionType.Attack)
            AttackServerRpc();
    }

    [ServerRpc]
    void AttackServerRpc()
    {
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        currentAnimState.Value = ActionType.Attack;
        yield return new WaitForSeconds(1f);
        currentAnimState.Value = ActionType.Idle;
    }

    void UpdateAnimation(ActionType prevState, ActionType newState)
    {
        for(int i=0;i<animObjs.Length; i++)
            animObjs[i].SetActive(i == (int)newState);
    }
}
