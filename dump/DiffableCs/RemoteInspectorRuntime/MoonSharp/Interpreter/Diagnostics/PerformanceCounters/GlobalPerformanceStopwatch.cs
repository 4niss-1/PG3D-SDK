namespace MoonSharp.Interpreter.Diagnostics.PerformanceCounters;

internal class GlobalPerformanceStopwatch : IPerformanceStopwatch
{
	private class GlobalPerformanceStopwatch_StopwatchObject : IDisposable
	{
		private Stopwatch m_Stopwatch; //Field offset: 0x10
		private GlobalPerformanceStopwatch m_Parent; //Field offset: 0x18

		public GlobalPerformanceStopwatch_StopwatchObject(GlobalPerformanceStopwatch parent) { }

		public void Dispose() { }

	}

	private int m_Count; //Field offset: 0x10
	private long m_Elapsed; //Field offset: 0x18
	private PerformanceCounter m_Counter; //Field offset: 0x20

	public GlobalPerformanceStopwatch(PerformanceCounter perfcounter) { }

	public PerformanceResult GetResult() { }

	private void SignalStopwatchTerminated(Stopwatch sw) { }

	public IDisposable Start() { }

}
