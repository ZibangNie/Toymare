using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonRoomService : MonoBehaviourPunCallbacks, IRoomService
{
    public event Action<string> OnJoined;
    public event Action<string> OnJoinFailed;
    public event Action<int> OnPlayerCountChanged;
    public event Action OnReady;

    public bool IsReady => PhotonNetwork.InLobby && !joining;
    private bool joining;

    public override void OnConnectedToMaster()
    {
        if (gameObject.scene.name == "LobbyScene" &&
            PhotonNetwork.NetworkClientState == ClientState.ConnectedToMasterServer)
            PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        joining = false;
        OnReady?.Invoke();
    }

    public void JoinOrCreate(string roomName)
    {
        if (!IsReady || string.IsNullOrWhiteSpace(roomName)) return;
        joining = PhotonNetwork.JoinOrCreateRoom(roomName.Trim(), new RoomOptions(), TypedLobby.Default);
        if (!joining) OnJoinFailed?.Invoke("暂时无法加入房间，请重试");
    }

    public override void OnJoinedRoom()
    {
        joining = false;
        var room = PhotonNetwork.CurrentRoom;
        OnJoined?.Invoke(room.Name);
        OnPlayerCountChanged?.Invoke(room.PlayerCount);
        // AutomaticallySyncScene handles clients joining an active match.
    }

    public override void OnJoinRoomFailed(short returnCode, string message) => JoinFailed(message);
    public override void OnCreateRoomFailed(short returnCode, string message) => JoinFailed(message);

    private void JoinFailed(string message)
    {
        joining = false;
        OnJoinFailed?.Invoke(message);
        if (PhotonNetwork.NetworkClientState == ClientState.ConnectedToMasterServer)
            PhotonNetwork.JoinLobby();
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        joining = false;
        OnJoinFailed?.Invoke($"连接断开（{cause}），请返回菜单重试");
    }

    public void Leave()
    {
        // Cancel also covers a join request that has not finished yet.
        if (joining) PhotonNetwork.Disconnect();
        else if (PhotonNetwork.InRoom) PhotonNetwork.LeaveRoom(false);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) =>
        OnPlayerCountChanged?.Invoke(PhotonNetwork.CurrentRoom.PlayerCount);

    public override void OnPlayerLeftRoom(Player otherPlayer) =>
        OnPlayerCountChanged?.Invoke(PhotonNetwork.CurrentRoom.PlayerCount);
}
