namespace ExitGames.Client.Photon;

public delegate SerializeStreamMethod
{

	public SerializeStreamMethod(object object, nint method) { }

	public virtual short Invoke(StreamBuffer outStream, object customObject) { }

}
