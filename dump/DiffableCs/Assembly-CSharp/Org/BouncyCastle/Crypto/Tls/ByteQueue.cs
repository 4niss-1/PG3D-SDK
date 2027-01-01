namespace Org.BouncyCastle.Crypto.Tls;

public class ByteQueue
{
	private const int DefaultCapacity; //Field offset: 0x0
	private byte[] databuf; //Field offset: 0x10
	private int skipped; //Field offset: 0x18
	private int available; //Field offset: 0x1C

	public int Available
	{
		 get { } //Length: 4
	}

	public ByteQueue() { }

	public ByteQueue(int capacity) { }

	public void AddData(byte[] data, int offset, int len) { }

	public int get_Available() { }

	public static int NextTwoPow(int i) { }

	public void Read(byte[] buf, int offset, int len, int skip) { }

	public void RemoveData(int i) { }

	public void RemoveData(byte[] buf, int off, int len, int skip) { }

	public byte[] RemoveData(int len, int skip) { }

}
