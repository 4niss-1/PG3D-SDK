namespace System.Data;

internal sealed class AutoIncrementBigInteger : AutoIncrementValue
{
	private BigInteger _current; //Field offset: 0x18
	private long _seed; //Field offset: 0x28
	private BigInteger _step; //Field offset: 0x30

	internal override object Current
	{
		 get { } //Length: 69
		 set { } //Length: 119
	}

	internal override Type DataType
	{
		 get { } //Length: 77
	}

	internal override long Seed
	{
		 get { } //Length: 5
		 set { } //Length: 254
	}

	internal override long Step
	{
		 get { } //Length: 96
		 set { } //Length: 464
	}

	public AutoIncrementBigInteger() { }

	private bool BoundaryCheck(BigInteger value) { }

	internal override object get_Current() { }

	internal override Type get_DataType() { }

	internal override long get_Seed() { }

	internal override long get_Step() { }

	internal override void MoveAfter() { }

	internal override void set_Current(object value) { }

	internal override void set_Seed(long value) { }

	internal override void set_Step(long value) { }

	internal override void SetCurrent(object value, IFormatProvider formatProvider) { }

	internal override void SetCurrentAndIncrement(object value) { }

}
