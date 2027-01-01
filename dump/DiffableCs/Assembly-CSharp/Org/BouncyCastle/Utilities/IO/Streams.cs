namespace Org.BouncyCastle.Utilities.IO;

public sealed class Streams
{
	private const int BufferSize; //Field offset: 0x0

	private Streams() { }

	public static void Drain(Stream inStr) { }

	public static void PipeAll(Stream inStr, Stream outStr) { }

	public static long PipeAllLimited(Stream inStr, long limit, Stream outStr) { }

	public static byte[] ReadAll(Stream inStr) { }

	public static byte[] ReadAllLimited(Stream inStr, int limit) { }

	public static int ReadFully(Stream inStr, byte[] buf) { }

	public static int ReadFully(Stream inStr, byte[] buf, int off, int len) { }

}
