namespace Unity.Jobs;

[Extension]
public static class IJobExtensions
{
	internal struct JobStruct`1
	{
		internal delegate ExecuteJobFunction
		{

			public ExecuteJobFunction(object object, nint method) { }

			public virtual void Invoke(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

		private static JobStruct`1() { }

		public static void Execute(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[BurstDiscard]
		internal static void Initialize() { }

	}


	public static void EarlyJobInit() { }

}
