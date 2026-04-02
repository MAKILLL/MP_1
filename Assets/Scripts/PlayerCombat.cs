using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private int _damage = 10;

    private void Update()
    {
        if (!IsOwner) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            AttackOpponentServerRpc();
        }
    }

    [ServerRpc]
    private void AttackOpponentServerRpc(ServerRpcParams rpcParams = default)
    {
        ulong attackerId = rpcParams.Receive.SenderClientId;

        PlayerNetwork[] allPlayers = Object.FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None);

        foreach (var player in allPlayers)
        {
            if (player.OwnerClientId != attackerId)
            {
                player.HP.Value = Mathf.Max(0, player.HP.Value - _damage);
                Debug.Log($"Игрок {attackerId} ударил игрока {player.OwnerClientId}");
            }
        }
    }
}