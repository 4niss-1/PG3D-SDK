namespace com.amazon.mas.cpt.ads;

public sealed class Placement : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private Dock <Dock>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HorizontalAlign <HorizontalAlign>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private AdFit <AdFit>k__BackingField; //Field offset: 0x18

	public AdFit AdFit
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Dock Dock
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public HorizontalAlign HorizontalAlign
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static Placement() { }

	public Placement() { }

	public static Placement CreateFromDictionary(Dictionary<string, object> jsonMap) { }

	public static Placement CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public AdFit get_AdFit() { }

	[CompilerGenerated]
	public Dock get_Dock() { }

	[CompilerGenerated]
	public HorizontalAlign get_HorizontalAlign() { }

	public override Dictionary<string, object> GetObjectDictionary() { }

	public static List<Placement> ListFromJson(List<object> array) { }

	public static Dictionary<string, Placement> MapFromJson(Dictionary<string, object> jsonMap) { }

	[CompilerGenerated]
	public void set_AdFit(AdFit value) { }

	[CompilerGenerated]
	public void set_Dock(Dock value) { }

	[CompilerGenerated]
	public void set_HorizontalAlign(HorizontalAlign value) { }

	public string ToJson() { }

}
