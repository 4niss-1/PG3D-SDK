namespace Sentry;

[NullableContext(1)]
public interface IHasTags
{

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<string, string> get_Tags() { }

	public void SetTag(string key, string value) { }

}
