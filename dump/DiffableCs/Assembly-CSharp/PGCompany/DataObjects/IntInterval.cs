namespace PGCompany.DataObjects;

[JsonConverter(typeof(丛丂丁一七丝丕丅丏))]
internal class IntInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	private 丝且世丝丐业丏丂丟 _from; //Field offset: 0x10
	private 丝且世丝丐业丏丂丟 _to; //Field offset: 0x18

	internal int From
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal int To
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	[Obsolete("for serialization only")]
	internal IntInterval() { }

	internal IntInterval(int 丑丗丛专东丐下专丐, int 下丛丏且丒丕丄丒丕) { }

	public object Clone() { }

	internal int get_From() { }

	internal int get_To() { }

	internal void set_From(int 丁丗世下七丒丑丏丒) { }

	internal void set_To(int 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	internal bool 一丝丟丗业丒丟丁丄(int 丝丁万丒七丄丈七丙) { }

	internal bool 一丝丟丗业丒丟丁丄(decimal 丝丁万丒七丄丈七丙) { }

	internal bool 一丝丟丗业丒丟丁丄(float 丝丁万丒七丄丈七丙) { }

	internal static IntInterval 万丅世丘丁丕丕丞丗(string 且七丕丏丒丅丝七丑) { }

	internal static IntInterval 万丅世丘丁丕丕丞丗(int 丑丗丛专东丐下专丐, int 下丛丏且丒丕丄丒丕) { }

}
