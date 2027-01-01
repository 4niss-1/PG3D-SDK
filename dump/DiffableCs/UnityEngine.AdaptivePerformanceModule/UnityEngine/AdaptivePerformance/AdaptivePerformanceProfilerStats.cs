namespace UnityEngine.AdaptivePerformance;

public static class AdaptivePerformanceProfilerStats
{
	[IsReadOnly]
	public struct CustomProfilerMarker`1
	{
		private readonly ProfilerMarker m_Marker; //Field offset: 0x0
		private readonly byte m_Type; //Field offset: 0x0

		public CustomProfilerMarker`1(string name, ProfilerMarkerDataUnit dataUnit) { }

		private static byte GetProfilerMarkerDataType() { }

		public void Sample(T value) { }

	}

	public struct ScalerInfo
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <scalerName>e__FixedBuffer
		{
			public byte FixedElementField; //Field offset: 0x0

		}

		[FixedBuffer(typeof(byte), 320)]
		public <scalerName>e__FixedBuffer scalerName; //Field offset: 0x0
		public uint enabled; //Field offset: 0x140
		public int overrideLevel; //Field offset: 0x144
		public int currentLevel; //Field offset: 0x148
		public int maxLevel; //Field offset: 0x14C
		public float scale; //Field offset: 0x150
		public uint applied; //Field offset: 0x154

	}

	public static readonly ProfilerCategory AdaptivePerformanceProfilerCategory; //Field offset: 0x0
	public static CustomProfilerMarker<float> CurrentCPUMarker; //Field offset: 0x8
	public static CustomProfilerMarker<float> AvgCPUMarker; //Field offset: 0x18
	public static CustomProfilerMarker<float> CurrentGPUMarker; //Field offset: 0x28
	public static CustomProfilerMarker<float> AvgGPUMarker; //Field offset: 0x38
	public static CustomProfilerMarker<int> CurrentCPULevelMarker; //Field offset: 0x48
	public static CustomProfilerMarker<int> CurrentGPULevelMarker; //Field offset: 0x58
	public static CustomProfilerMarker<float> CurrentFrametimeMarker; //Field offset: 0x68
	public static CustomProfilerMarker<float> AvgFrametimeMarker; //Field offset: 0x78
	public static CustomProfilerMarker<int> WarningLevelMarker; //Field offset: 0x88
	public static CustomProfilerMarker<float> TemperatureLevelMarker; //Field offset: 0x98
	public static CustomProfilerMarker<float> TemperatureTrendMarker; //Field offset: 0xA8
	public static CustomProfilerMarker<int> BottleneckMarker; //Field offset: 0xB8
	public static CustomProfilerMarker<int> PerformanceModeMarker; //Field offset: 0xC8
	public static readonly Guid kAdaptivePerformanceProfilerModuleGuid; //Field offset: 0xD8
	public static readonly int kScalerDataTag; //Field offset: 0xE8
	private static List<ScalerInfo> scalerInfos; //Field offset: 0xF0
	private static Dictionary<string, int> scalerInfosIndex; //Field offset: 0xF8

	private static AdaptivePerformanceProfilerStats() { }

	public static void EmitScalerDataToProfilerStream(string scalerName, bool enabled, int overrideLevel, int currentLevel, float scale, bool applied, int maxLevel) { }

	public static void FlushScalerDataToProfilerStream() { }

}
