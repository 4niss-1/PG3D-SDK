namespace Prime31.Reflection;

public delegate SetHandler
{

	public SetHandler(object object, nint method) { }

	public virtual void Invoke(object source, object value) { }

}
