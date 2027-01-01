namespace UnityEngine.Localization;

internal class LocalizationBehaviour
{
	private const long k_MaxMsPerUpdate; //Field offset: 0x0
	private const bool k_DisableThrottling; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"frame", "handle"})]
	private Queue<ValueTuple<int, AsyncOperationHandle>> m_ReleaseQueue; //Field offset: 0x20

	public LocalizationBehaviour() { }

	private void DoReleaseNextFrame(AsyncOperationHandle handle) { }

	public static void ForceRelease() { }

	protected override string GetGameObjectName() { }

	private void LateUpdate() { }

	public static void ReleaseNextFrame(AsyncOperationHandle handle) { }

	private static long TimeSinceStartupMs() { }

}
