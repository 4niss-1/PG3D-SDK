namespace Facebook.Unity;

public delegate InitDelegate
{

	public InitDelegate(object object, nint method) { }

	public virtual void Invoke() { }

}
