namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
internal struct UnsafeQueueData
{
	public nint m_FirstBlock; //Field offset: 0x0
	public nint m_LastBlock; //Field offset: 0x8
	public int m_MaxItems; //Field offset: 0x10
	public int m_CurrentRead; //Field offset: 0x14
	public byte* m_CurrentWriteBlockTLS; //Field offset: 0x18

	public static void DeallocateQueue(UnsafeQueueData* data, AllocatorHandle allocator) { }

}
