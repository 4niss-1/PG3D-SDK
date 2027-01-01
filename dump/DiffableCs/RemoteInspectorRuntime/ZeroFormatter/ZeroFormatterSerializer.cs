namespace ZeroFormatter;

internal static class ZeroFormatterSerializer
{
	public static class CustomSerializer`1
	{

		public static T Convert(T obj, bool forceConvert = false) { }

		public static T Deserialize(byte[] bytes) { }

		public static T Deserialize(byte[] bytes, int offset) { }

		public static T Deserialize(Stream stream) { }

		public static byte[] Serialize(T obj) { }

		public static int Serialize(ref byte[] buffer, int offset, T obj) { }

		public static void Serialize(Stream stream, T obj) { }

	}

	private const int DefaultMaxSize; //Field offset: 0x0
	private static int maxSize; //Field offset: 0x0

	public static int MaximumLengthOfDeserialize
	{
		 get { } //Length: 77
		 set { } //Length: 182
	}

	private static ZeroFormatterSerializer() { }

	public static T Convert(T obj, bool forceConvert = false) { }

	public static T Deserialize(byte[] bytes) { }

	public static T Deserialize(byte[] bytes, int offset) { }

	public static T Deserialize(Stream stream) { }

	private static ArraySegment<byte> FillFromStream(Stream input) { }

	public static int get_MaximumLengthOfDeserialize() { }

	public static bool IsFormattedObject(T obj) { }

	public static byte[] Serialize(T obj) { }

	public static int Serialize(ref byte[] buffer, int offset, T obj) { }

	public static void Serialize(Stream stream, T obj) { }

	public static void set_MaximumLengthOfDeserialize(int value) { }

	public static void ValidateNewLength(int length) { }

}
