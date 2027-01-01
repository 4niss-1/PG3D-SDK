namespace Org.BouncyCastle.Crypto.Tls;

public class SupplementalDataEntry
{
	protected readonly int mDataType; //Field offset: 0x10
	protected readonly byte[] mData; //Field offset: 0x18

	public virtual byte[] Data
	{
		 get { } //Length: 5
	}

	public virtual int DataType
	{
		 get { } //Length: 4
	}

	public SupplementalDataEntry(int dataType, byte[] data) { }

	public virtual byte[] get_Data() { }

	public virtual int get_DataType() { }

}
