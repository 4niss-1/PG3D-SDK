namespace UnityEngine.Timeline;

internal abstract class RuntimeClipBase : RuntimeElement
{

	public abstract double duration
	{
		 get { } //Length: 0
	}

	public override long intervalEnd
	{
		 get { } //Length: 196
	}

	public override long intervalStart
	{
		 get { } //Length: 157
	}

	public abstract double start
	{
		 get { } //Length: 0
	}

	protected RuntimeClipBase() { }

	public abstract double get_duration() { }

	public override long get_intervalEnd() { }

	public override long get_intervalStart() { }

	public abstract double get_start() { }

}
