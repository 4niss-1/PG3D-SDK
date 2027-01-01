namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[SupportsChildTracks((Type) null, 2147483647)]
[TrackClipType(typeof(TrackAsset))]
public class GroupTrack : TrackAsset
{

	public override IEnumerable<PlayableBinding> outputs
	{
		 get { } //Length: 78
	}

	public GroupTrack() { }

	internal override bool CanCompileClips() { }

	public override IEnumerable<PlayableBinding> get_outputs() { }

}
