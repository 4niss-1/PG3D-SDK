namespace Prime31.Reflection;

public delegate GetHandler
{

	public GetHandler(object object, nint method) { }

	public virtual object Invoke(object source) { }

}
