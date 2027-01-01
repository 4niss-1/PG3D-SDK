namespace UnityEngine.Jobs;

[Extension]
public static class IJobParallelForTransformExtensions
{
	internal struct TransformParallelForLoopStruct`1
	{
		public delegate ExecuteJobFunction
		{

			public ExecuteJobFunction(object object, nint method) { }

			public virtual void Invoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		private struct TransformJobData
		{
			public nint TransformAccessArray; //Field offset: 0x0
			public int IsReadOnly; //Field offset: 0x0

		}

		internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

		private static TransformParallelForLoopStruct`1() { }

		public static void Execute(ref T jobData, nint jobData2, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[BurstDiscard]
		internal static void Initialize() { }

	}


	private static nint GetReflectionData() { }

	[Extension]
	public static JobHandle Schedule(T jobData, TransformAccessArray transforms, JobHandle dependsOn = null) { }

}
