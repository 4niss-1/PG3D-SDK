namespace ExitGames.Client.Photon;

public delegate SerializeMethod
{

	public SerializeMethod(object object, nint method) { }

	public virtual byte[] Invoke(object customObject) { }

}
