namespace ExitGames.Client.Photon;

internal class SocketUdp : IPhotonSocket, IDisposable
{
	private Socket sock; //Field offset: 0x40
	private readonly object syncer; //Field offset: 0x48

	public SocketUdp(PeerBase npeer) { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public void Dispose() { }

	internal void DnsAndConnect() { }

	public override PhotonSocketError Receive(out byte[] data) { }

	public void ReceiveLoop() { }

	public override PhotonSocketError Send(byte[] data, int length) { }

}
