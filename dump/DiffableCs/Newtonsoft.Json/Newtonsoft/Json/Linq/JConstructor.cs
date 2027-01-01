namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class JConstructor : JContainer
{
	[Nullable(2)]
	private string _name; //Field offset: 0x58
	private readonly List<JToken> _values; //Field offset: 0x60

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 5
	}

	[Nullable(2)]
	public override JToken Item
	{
		 get { } //Length: 289
		 set { } //Length: 305
	}

	[Nullable(2)]
	public string Name
	{
		[NullableContext(2)]
		 get { } //Length: 5
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public override JTokenType Type
	{
		 get { } //Length: 6
	}

	internal JConstructor(JConstructor other, JsonCloneSettings settings) { }

	public JConstructor(string name) { }

	internal override JToken CloneToken(JsonCloneSettings settings = null) { }

	internal override bool DeepEquals(JToken node) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public override JToken get_Item(object key) { }

	[NullableContext(2)]
	public string get_Name() { }

	public override JTokenType get_Type() { }

	internal override int GetDeepHashCode() { }

	[NullableContext(2)]
	internal override int IndexOfItem(JToken item) { }

	public static JConstructor Load(JsonReader reader, JsonLoadSettings settings) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	public override void set_Item(object key, JToken value) { }

	[NullableContext(2)]
	public void set_Name(string value) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}
