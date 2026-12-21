namespace PGCompany;

public class ModulePointData
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x18
	[JsonProperty("m")]
	private 丅丂丈丄丆丟专丟万 _indexItemModuleContainer; //Field offset: 0x20

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int IndexItemModule
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public ModulePointData() { }

	internal int get_Index() { }

	internal int get_IndexItemModule() { }

	internal void set_Index(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_IndexItemModule(int 丒丂丐丘丂三丅丐丕) { }

}
