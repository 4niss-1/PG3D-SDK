namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
public struct BitArray128 : IBitArray
{
	[SerializeField]
	private ulong data1; //Field offset: 0x0
	[SerializeField]
	private ulong data2; //Field offset: 0x8

	public bool allFalse
	{
		 get { } //Length: 18
	}

	public bool allTrue
	{
		 get { } //Length: 18
	}

	public uint capacity
	{
		 get { } //Length: 6
	}

	public string humanizedData
	{
		 get { } //Length: 478
	}

	public bool Item
	{
		 get { } //Length: 33
		 set { } //Length: 63
	}

	public BitArray128(ulong initValue1, ulong initValue2) { }

	public BitArray128(IEnumerable<uint> bitIndexTrue) { }

	public IBitArray BitAnd(IBitArray other) { }

	public IBitArray BitNot() { }

	public IBitArray BitOr(IBitArray other) { }

	public override bool Equals(object obj) { }

	public bool get_allFalse() { }

	public bool get_allTrue() { }

	public uint get_capacity() { }

	public string get_humanizedData() { }

	public bool get_Item(uint index) { }

	public override int GetHashCode() { }

	public static BitArray128 op_BitwiseAnd(BitArray128 a, BitArray128 b) { }

	public static BitArray128 op_BitwiseOr(BitArray128 a, BitArray128 b) { }

	public static bool op_Equality(BitArray128 a, BitArray128 b) { }

	public static bool op_Inequality(BitArray128 a, BitArray128 b) { }

	public static BitArray128 op_OnesComplement(BitArray128 a) { }

	public void set_Item(uint index, bool value) { }

}
