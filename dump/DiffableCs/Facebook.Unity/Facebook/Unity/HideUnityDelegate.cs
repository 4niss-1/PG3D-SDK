namespace Facebook.Unity;

public delegate HideUnityDelegate
{

	public HideUnityDelegate(object object, nint method) { }

	public virtual void Invoke(bool isUnityShown) { }

}
