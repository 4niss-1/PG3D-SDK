namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(ActivationPlayableAsset))]
public class ActivationTrack : TrackAsset
{
	public enum PostPlaybackState
	{
		Active = 0,
		Inactive = 1,
		Revert = 2,
		LeaveAsIs = 3,
	}

	[SerializeField]
	private PostPlaybackState m_PostPlaybackState; //Field offset: 0xA0
	private ActivationMixerPlayable m_ActivationMixer; //Field offset: 0xA8

	public PostPlaybackState postPlaybackState
	{
		 get { } //Length: 7
		 set { } //Length: 27
	}

	public ActivationTrack() { }

	internal override bool CanCompileClips() { }

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	public PostPlaybackState get_postPlaybackState() { }

	protected override void OnCreateClip(TimelineClip clip) { }

	public void set_postPlaybackState(PostPlaybackState value) { }

	internal void UpdateTrackMode() { }

}
