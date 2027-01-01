namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
{
	private readonly List<JToken> _values; //Field offset: 0x58

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 5
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	public override JToken Item
	{
		 get { } //Length: 289
		 set { } //Length: 305
	}

	public JToken Item
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public override JTokenType Type
	{
		 get { } //Length: 6
	}

	public JArray() { }

	internal JArray(JArray other, JsonCloneSettings settings) { }

	public JArray(object content) { }

	public void Add(JToken item) { }

	public void Clear() { }

	internal override JToken CloneToken(JsonCloneSettings settings = null) { }

	public bool Contains(JToken item) { }

	public void CopyTo(JToken[] array, int arrayIndex) { }

	internal override bool DeepEquals(JToken node) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public bool get_IsReadOnly() { }

	public override JToken get_Item(object key) { }

	public JToken get_Item(int index) { }

	public override JTokenType get_Type() { }

	internal override int GetDeepHashCode() { }

	public IEnumerator<JToken> GetEnumerator() { }

	public int IndexOf(JToken item) { }

	[NullableContext(2)]
	internal override int IndexOfItem(JToken item) { }

	public void Insert(int index, JToken item) { }

	public static JArray Load(JsonReader reader, JsonLoadSettings settings) { }

	public static JArray Load(JsonReader reader) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	public bool Remove(JToken item) { }

	public void RemoveAt(int index) { }

	public override void set_Item(object key, JToken value) { }

	public void set_Item(int index, JToken value) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}
