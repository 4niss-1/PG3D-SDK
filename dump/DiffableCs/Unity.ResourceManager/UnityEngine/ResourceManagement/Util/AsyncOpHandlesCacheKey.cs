namespace UnityEngine.ResourceManagement.Util;

internal sealed class AsyncOpHandlesCacheKey : IOperationCacheKey, IEquatable<IOperationCacheKey>
{
	private readonly HashSet<AsyncOperationHandle> m_Handles; //Field offset: 0x10

	public AsyncOpHandlesCacheKey(IList<AsyncOperationHandle> handles) { }

	public override bool Equals(object obj) { }

	public bool Equals(IOperationCacheKey other) { }

	private bool Equals(AsyncOpHandlesCacheKey other) { }

	public override int GetHashCode() { }

}
