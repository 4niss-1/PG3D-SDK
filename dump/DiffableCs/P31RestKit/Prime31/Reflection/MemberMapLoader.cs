namespace Prime31.Reflection;

public delegate MemberMapLoader
{

	public MemberMapLoader(object object, nint method) { }

	public virtual void Invoke(Type type, SafeDictionary<string, MemberMap> memberMaps) { }

}
