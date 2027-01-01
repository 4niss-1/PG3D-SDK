namespace com.amazon.mas.cpt.ads;

public sealed class ApplicationKey : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private string <StringValue>k__BackingField; //Field offset: 0x10

	public string StringValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static ApplicationKey() { }

	public ApplicationKey() { }

	public static ApplicationKey CreateFromDictionary(Dictionary<string, object> jsonMap) { }

	public static ApplicationKey CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public string get_StringValue() { }

	public override Dictionary<string, object> GetObjectDictionary() { }

	public static List<ApplicationKey> ListFromJson(List<object> array) { }

	public static Dictionary<string, ApplicationKey> MapFromJson(Dictionary<string, object> jsonMap) { }

	[CompilerGenerated]
	public void set_StringValue(string value) { }

	public string ToJson() { }

}
