namespace Unity.Burst;

internal static class SharedStatic
{
	internal class PreserveAttribute : Attribute
	{

		public PreserveAttribute() { }

	}


	[Preserve]
	public static void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment) { }

}
