namespace UnityEngine.Timeline;

internal class ActivationPlayableAsset : PlayableAsset, ITimelineClipAsset
{

	public ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public ActivationPlayableAsset() { }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	public ClipCaps get_clipCaps() { }

}
