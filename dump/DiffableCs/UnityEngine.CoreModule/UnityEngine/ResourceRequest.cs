namespace UnityEngine;

[RequiredByNativeCode]
public class ResourceRequest : AsyncOperation
{
	internal static class BindingsMarshaller
	{

		public static ResourceRequest ConvertToManaged(nint ptr) { }

	}

	internal string m_Path; //Field offset: 0x20
	internal Type m_Type; //Field offset: 0x28

	public Object asset
	{
		 get { } //Length: 20
	}

	public ResourceRequest() { }

	protected ResourceRequest(nint ptr) { }

	public Object get_asset() { }

	protected virtual Object GetResult() { }

}
