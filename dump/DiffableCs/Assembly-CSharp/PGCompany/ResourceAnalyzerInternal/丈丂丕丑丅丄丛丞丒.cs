namespace PGCompany.ResourceAnalyzerInternal;

[JsonObject(MemberSerialization::Fields (2))]
internal class 丈丂丕丑丅丄丛丞丒
{
	public enum 丝世丁丌丘下丙丁丈 : int
	{
		None = 0,
		Same = 1,
		New = 2,
	}

	internal long 不七丙上万专丒且万; //Field offset: 0x10
	internal string 丁丙丛不丏三万丙业; //Field offset: 0x18
	internal 丝世丁丌丘下丙丁丈 一丙不世丟上丏丐不; //Field offset: 0x20

	internal 丈丂丕丑丅丄丛丞丒(long 上丟下丈丑丛丂下丁, string 丆万丘丑七专丆七且, 丝世丁丌丘下丙丁丈 下丄业一东万丞丐一 = 0) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public virtual int GetHashCode() { }

}
