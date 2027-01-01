namespace com.amazon.mas.cpt.ads;

public sealed class IsEqual : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private bool <BooleanValue>k__BackingField; //Field offset: 0x10

	public bool BooleanValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static IsEqual() { }

	public IsEqual() { }

	public static IsEqual CreateFromDictionary(Dictionary<string, object> jsonMap) { }

	public static IsEqual CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public bool get_BooleanValue() { }

	public override Dictionary<string, object> GetObjectDictionary() { }

	public static List<IsEqual> ListFromJson(List<object> array) { }

	public static Dictionary<string, IsEqual> MapFromJson(Dictionary<string, object> jsonMap) { }

	[CompilerGenerated]
	public void set_BooleanValue(bool value) { }

	public string ToJson() { }

}
