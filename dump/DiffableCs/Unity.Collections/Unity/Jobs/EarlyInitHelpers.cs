namespace Unity.Jobs;

public class EarlyInitHelpers
{
	public delegate EarlyInitFunction
	{

		public EarlyInitFunction(object object, nint method) { }

		public virtual void Invoke() { }

	}

	private static List<EarlyInitFunction> s_PendingDelegates; //Field offset: 0x0

	private static EarlyInitHelpers() { }

	public static void FlushEarlyInits() { }

	public static void JobReflectionDataCreationFailed(Exception ex) { }

}
