namespace com.amazon.mas.cpt.ads;

public sealed class AdPosition : Jsonable
{
	private static AmazonLogger logger; //Field offset: 0x0
	[CompilerGenerated]
	private Ad <Ad>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <XCoordinate>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <YCoordinate>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <Width>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Height>k__BackingField; //Field offset: 0x24

	public Ad Ad
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Height
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Width
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int XCoordinate
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int YCoordinate
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static AdPosition() { }

	public AdPosition() { }

	public static AdPosition CreateFromDictionary(Dictionary<string, object> jsonMap) { }

	public static AdPosition CreateFromJson(string jsonMessage) { }

	[CompilerGenerated]
	public Ad get_Ad() { }

	[CompilerGenerated]
	public int get_Height() { }

	[CompilerGenerated]
	public int get_Width() { }

	[CompilerGenerated]
	public int get_XCoordinate() { }

	[CompilerGenerated]
	public int get_YCoordinate() { }

	public override Dictionary<string, object> GetObjectDictionary() { }

	public static List<AdPosition> ListFromJson(List<object> array) { }

	public static Dictionary<string, AdPosition> MapFromJson(Dictionary<string, object> jsonMap) { }

	[CompilerGenerated]
	public void set_Ad(Ad value) { }

	[CompilerGenerated]
	public void set_Height(int value) { }

	[CompilerGenerated]
	public void set_Width(int value) { }

	[CompilerGenerated]
	public void set_XCoordinate(int value) { }

	[CompilerGenerated]
	public void set_YCoordinate(int value) { }

	public string ToJson() { }

}
