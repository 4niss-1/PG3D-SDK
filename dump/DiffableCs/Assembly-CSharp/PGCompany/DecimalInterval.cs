namespace PGCompany;

[JsonConverter(typeof(一丆丙万东丏丁丞丄))]
internal class DecimalInterval : ICloneable
{
	public const string DELIMER; //Field offset: 0x0
	internal decimal From; //Field offset: 0x10
	internal decimal To; //Field offset: 0x20

	internal DecimalInterval() { }

	internal DecimalInterval(decimal 丑丗丛专东丐下专丐, decimal 下丛丏且丒丕丄丒丕) { }

	public object Clone() { }

	public override string ToString() { }

	internal bool 一丝丟丗业丒丟丁丄(int 丝丁万丒七丄丈七丙) { }

	internal bool 一丝丟丗业丒丟丁丄(decimal 丝丁万丒七丄丈七丙) { }

	internal bool 一丝丟丗业丒丟丁丄(float 丝丁万丒七丄丈七丙) { }

	internal static DecimalInterval 万丅世丘丁丕丕丞丗(string 且七丕丏丒丅丝七丑) { }

}
