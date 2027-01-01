namespace Sentry;

[NullableContext(1)]
public interface IHasExtra
{

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<string, object> get_Extra() { }

	public void SetExtra(string key, object value) { }

}
