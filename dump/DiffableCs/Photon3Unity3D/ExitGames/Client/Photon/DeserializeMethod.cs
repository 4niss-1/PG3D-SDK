namespace ExitGames.Client.Photon;

public delegate DeserializeMethod
{

	public DeserializeMethod(object object, nint method) { }

	public virtual object Invoke(byte[] serializedCustomObject) { }

}
