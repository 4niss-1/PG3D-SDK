namespace UnityEngine.ResourceManagement.Util;

public class LRUCacheAllocationStrategy : IAllocationStrategy
{
	private int m_poolMaxSize; //Field offset: 0x10
	private int m_poolInitialCapacity; //Field offset: 0x14
	private int m_poolCacheMaxSize; //Field offset: 0x18
	private List<List<object>> m_poolCache; //Field offset: 0x20
	private Dictionary<int, List<object>> m_cache; //Field offset: 0x28

	public LRUCacheAllocationStrategy(int poolMaxSize, int poolCapacity, int poolCacheMaxSize, int initialPoolCacheCapacity) { }

	private List<object> GetPool() { }

	public object New(Type type, int typeHash) { }

	public void Release(int typeHash, object obj) { }

	private void ReleasePool(List<object> pool) { }

}
