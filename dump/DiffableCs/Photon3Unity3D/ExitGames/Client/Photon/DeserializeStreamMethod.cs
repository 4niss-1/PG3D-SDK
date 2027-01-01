namespace ExitGames.Client.Photon;

public delegate DeserializeStreamMethod
{

	public DeserializeStreamMethod(object object, nint method) { }

	public virtual object Invoke(StreamBuffer inStream, short length) { }

}
