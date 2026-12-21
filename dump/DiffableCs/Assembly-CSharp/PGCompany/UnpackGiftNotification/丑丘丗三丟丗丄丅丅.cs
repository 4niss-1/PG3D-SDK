namespace PGCompany.UnpackGiftNotification;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丑丘丗三丟丗丄丅丅 : IEquatable<丑丘丗三丟丗丄丅丅>
{
	[JsonProperty("id")]
	internal readonly string giftId; //Field offset: 0x10
	[JsonProperty("for")]
	internal readonly int playerId; //Field offset: 0x18
	[JsonProperty("ctime")]
	internal readonly int timeSeconds; //Field offset: 0x1C

	[JsonConstructor]
	internal 丑丘丗三丟丗丄丅丅() { }

	internal 丑丘丗三丟丗丄丅丅(string 丛丛丑丑丒丛下丕丛, int 丝丑七丌万丁丆七丏, int 与下丄丏丂丟世不丈) { }

	internal 丑丘丗三丟丗丄丅丅(丑丘丗三丟丗丄丅丅 丌丕专专丁丐七与丝) { }

	public override bool Equals(丑丘丗三丟丗丄丅丅 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public virtual int GetHashCode() { }

	public static bool 七丙丌业丑丈七下一(丑丘丗三丟丗丄丅丅 丙丘丄三丙丗丁丟丑, 丑丘丗三丟丗丄丅丅 丒丟丂与下丅丒丅丝) { }

	public static bool 丑丁三丟世丑与一上(丑丘丗三丟丗丄丅丅 丙丘丄三丙丗丁丟丑, 丑丘丗三丟丗丄丅丅 丒丟丂与下丅丒丅丝) { }

}
