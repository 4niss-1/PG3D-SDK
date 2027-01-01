namespace Facebook.Unity;

public class FBLocation
{
	[CompilerGenerated]
	private string <ID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18

	public string ID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal FBLocation(string id, string name) { }

	internal static FBLocation FromDictionary(string prefix, IDictionary<string, string> dictionary) { }

	[CompilerGenerated]
	public string get_ID() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	private void set_ID(string value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public override string ToString() { }

}
