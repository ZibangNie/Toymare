using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonInit : MonoBehaviour
{
    // Both the menu and lobby contain a bootstrap. Keep it scene-local.
    // PUN owns the connection across scene changes.
    void Start()
    {
        if (gameObject.scene.name != "LobbyScene") return;

        PhotonNetwork.AutomaticallySyncScene = true;
        switch (PhotonNetwork.NetworkClientState)
        {
            case ClientState.PeerCreated:
            case ClientState.Disconnected:
                if (!PhotonNetwork.ConnectUsingSettings())
                    Debug.LogError("Photon connection could not start. Check PhotonServerSettings.");
                break;
            case ClientState.ConnectedToMasterServer:
                PhotonNetwork.JoinLobby();
                break;
            // A connection in progress will call PhotonRoomService.OnConnectedToMaster.
            // If already in the lobby, the UI reads IsReady immediately.
        }
    }
}
