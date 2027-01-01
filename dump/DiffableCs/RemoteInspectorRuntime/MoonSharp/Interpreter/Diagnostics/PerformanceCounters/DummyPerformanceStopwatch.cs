namespace MoonSharp.Interpreter.Diagnostics.PerformanceCounters;

internal class DummyPerformanceStopwatch : IPerformanceStopwatch, IDisposable
{
	public static DummyPerformanceStopwatch Instance; //Field offset: 0x0
	private PerformanceResult m_Result; //Field offset: 0x10

	private static DummyPerformanceStopwatch() { }

	private DummyPerformanceStopwatch() { }

	public void Dispose() { }

	public PerformanceResult GetResult() { }

	public IDisposable Start() { }

}
