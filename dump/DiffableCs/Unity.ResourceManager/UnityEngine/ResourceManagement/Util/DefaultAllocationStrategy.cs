namespace UnityEngine.ResourceManagement.Util;

public class DefaultAllocationStrategy : IAllocationStrategy
{

	public DefaultAllocationStrategy() { }

	public object New(Type type, int typeHash) { }

	public void Release(int typeHash, object obj) { }

}
