namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeStream : IDisposable
{
	[BurstCompile]
	private struct ConstructJob : IJob
	{
		public UnsafeStream Container; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int> Length; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct ConstructJobList : IJob
	{
		public UnsafeStream Container; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		[ReadOnly]
		public UntypedUnsafeList* List; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct DisposeJob : IJob
	{
		public UnsafeStream Container; //Field offset: 0x0

		public void Execute() { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal Block m_BlockData; //Field offset: 0x0

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	internal void AllocateForEach(int forEachCount) { }

	private void Deallocate() { }

	public void Dispose() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

}
