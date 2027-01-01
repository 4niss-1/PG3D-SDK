namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct PdbChecksumDebugDirectoryData
{
	[CompilerGenerated]
	private readonly string <AlgorithmName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ImmutableArray<byte> <Checksum>k__BackingField; //Field offset: 0x8

	[Nullable(1)]
	public string AlgorithmName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 4
	}

	public ImmutableArray<byte> Checksum
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal PdbChecksumDebugDirectoryData(string algorithmName, ImmutableArray<byte> checksum) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_AlgorithmName() { }

	[CompilerGenerated]
	public ImmutableArray<byte> get_Checksum() { }

}
