namespace ExitGames.Client.Photon;

public class Protocol
{
	internal static readonly Dictionary<Type, CustomType> TypeDict; //Field offset: 0x0
	internal static readonly Dictionary<byte, CustomType> CodeDict; //Field offset: 0x8
	private static readonly float[] memFloatBlock; //Field offset: 0x10
	private static readonly byte[] memDeserialize; //Field offset: 0x18

	private static Protocol() { }

	public static void Deserialize(out int value, byte[] source, ref int offset) { }

	public static void Deserialize(out short value, byte[] source, ref int offset) { }

	public static void Deserialize(out float value, byte[] source, ref int offset) { }

	public static void Serialize(short value, byte[] target, ref int targetOffset) { }

	public static void Serialize(int value, byte[] target, ref int targetOffset) { }

	public static void Serialize(float value, byte[] target, ref int targetOffset) { }

	public static bool TryRegisterType(Type type, byte typeCode, SerializeStreamMethod serializeFunction, DeserializeStreamMethod deserializeFunction) { }

}
