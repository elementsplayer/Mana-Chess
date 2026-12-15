using Unity.Collections;
using Unity.Netcode;

public class Player : NetworkBehaviour
{
    PlayerDataManager playerDataManager;

    public NetworkVariable<FixedString64Bytes> playerName = new NetworkVariable<FixedString64Bytes>(
        "Player",
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            playerDataManager = FindAnyObjectByType<PlayerDataManager>();
            PlayerData data = playerDataManager.GetData();
            string name = data.playerName;
            SubmitNameServerRpc(name);
        }
    }

    [ServerRpc]
    void SubmitNameServerRpc(string name)
    {
        playerName.Value = name;
    }
}
