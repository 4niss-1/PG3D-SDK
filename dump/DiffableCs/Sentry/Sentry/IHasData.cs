namespace Sentry;

[NullableContext(1)]
public interface IHasData
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<string, object> get_Data() { }

}
