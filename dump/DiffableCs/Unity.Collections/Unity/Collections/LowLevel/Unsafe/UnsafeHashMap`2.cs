namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeHashMapDebuggerTypeProxy`2))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
public struct UnsafeHashMap`2 : IDisposable, IEnumerable<KVPair<TKey, TValue>>, IEnumerable
{
	[NativeDisableUnsafePtrRestriction]
	internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 40
	}

	public void Dispose() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	private IEnumerator<KVPair<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.KVPair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
