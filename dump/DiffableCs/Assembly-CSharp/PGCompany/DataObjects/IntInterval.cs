namespace PGCompany.DataObjects;

[JsonConverter(typeof(丝丅七丅上丏七丛丟))]
internal class IntInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	private 丅丂丈丄丆丟专丟万 _from; //Field offset: 0x10
	private 丅丂丈丄丆丟专丟万 _to; //Field offset: 0x18

	internal int From
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int To
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	[Obsolete("for serialization only")]
	internal IntInterval() { }

	internal IntInterval(int 丘丞丏下且丛丒上丈, int 丟丛上丗三丒丗丘丁) { }

	public override object Clone() { }

	internal int get_From() { }

	internal int get_To() { }

	internal void set_From(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_To(int 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	internal bool 丘业丟下世丈与丈丄(int 东万丝丗东丏七丅丆) { }

	internal bool 丘业丟下世丈与丈丄(decimal 东万丝丗东丏七丅丆) { }

	internal bool 丘业丟下世丈与丈丄(float 东万丝丗东丏七丅丆) { }

	internal static IntInterval 丟丄丗丑不三丏丄万(string 丂丙丞丄丗丌丗丆业) { }

	internal static IntInterval 丟丄丗丑不三丏丄万(int 丘丞丏下且丛丒上丈, int 丟丛上丗三丒丗丘丁) { }

}
