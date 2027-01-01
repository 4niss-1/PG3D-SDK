namespace FluentValidation.Internal;

public class MessageFormatter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public IDictionary<string, object> values; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal string <ReplacePlaceholdersWithValues>b__0(Match m) { }

	}

	private static readonly Regex _keyRegex; //Field offset: 0x0
	private readonly Dictionary<string, object> _placeholderValues; //Field offset: 0x10
	private object[] _additionalArguments; //Field offset: 0x18
	private bool _shouldUseAdditionalArgs; //Field offset: 0x20

	public object[] AdditionalArguments
	{
		 get { } //Length: 5
	}

	public Dictionary<string, object> PlaceholderValues
	{
		 get { } //Length: 5
	}

	private static MessageFormatter() { }

	public MessageFormatter() { }

	public MessageFormatter AppendArgument(string name, object value) { }

	public MessageFormatter AppendPropertyName(string name) { }

	public MessageFormatter AppendPropertyValue(object value) { }

	public virtual string BuildMessage(string messageTemplate) { }

	public object[] get_AdditionalArguments() { }

	public Dictionary<string, object> get_PlaceholderValues() { }

	protected virtual string ReplacePlaceholdersWithValues(string template, IDictionary<string, object> values) { }

}
