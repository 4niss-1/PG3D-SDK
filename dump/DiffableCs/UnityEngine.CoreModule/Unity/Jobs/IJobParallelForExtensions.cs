namespace Unity.Jobs;

[Extension]
public static class IJobParallelForExtensions
{
	internal struct ParallelForJobStruct`1
	{
		public delegate ExecuteJobFunction
		{

			public ExecuteJobFunction(object object, nint method) { }

			public virtual void Invoke(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

		private static ParallelForJobStruct`1() { }

		public static void Execute(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[BurstDiscard]
		internal static void Initialize() { }

	}


	private static nint GetReflectionData() { }

	[Extension]
	public static JobHandle Schedule(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}
