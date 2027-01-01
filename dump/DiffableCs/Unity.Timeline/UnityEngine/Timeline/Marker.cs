namespace UnityEngine.Timeline;

public abstract class Marker : ScriptableObject, IMarker
{
	[SerializeField]
	[TimeField(UseEditMode::ApplyEditMode (1))]
	[Tooltip("Time for the marker")]
	private double m_Time; //Field offset: 0x18
	[CompilerGenerated]
	private TrackAsset <parent>k__BackingField; //Field offset: 0x20

	public TrackAsset parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public double time
	{
		 get { } //Length: 6
		 set { } //Length: 96
	}

	protected Marker() { }

	[CompilerGenerated]
	public TrackAsset get_parent() { }

	public double get_time() { }

	public virtual void OnInitialize(TrackAsset aPent) { }

	[CompilerGenerated]
	private void set_parent(TrackAsset value) { }

	public void set_time(double value) { }

	private void UnityEngine.Timeline.IMarker.Initialize(TrackAsset parentTrack) { }

}
