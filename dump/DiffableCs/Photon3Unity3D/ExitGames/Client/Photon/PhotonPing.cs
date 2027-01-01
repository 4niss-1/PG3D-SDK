namespace ExitGames.Client.Photon;

public abstract class PhotonPing : IDisposable
{
	public string DebugString; //Field offset: 0x10
	public bool Successful; //Field offset: 0x18
	protected internal bool GotResult; //Field offset: 0x19
	protected internal int PingLength; //Field offset: 0x1C
	protected internal byte[] PingBytes; //Field offset: 0x20
	protected internal byte PingId; //Field offset: 0x28

	protected PhotonPing() { }

	public virtual void Dispose() { }

	public virtual bool Done() { }

	protected internal void Init() { }

	public virtual bool StartPing(string ip) { }

}
