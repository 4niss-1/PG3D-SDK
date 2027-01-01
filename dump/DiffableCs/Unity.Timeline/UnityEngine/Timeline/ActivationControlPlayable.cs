namespace UnityEngine.Timeline;

public class ActivationControlPlayable : PlayableBehaviour
{
	private enum InitialState
	{
		Unset = 0,
		Active = 1,
		Inactive = 2,
	}

	public enum PostPlaybackState
	{
		Active = 0,
		Inactive = 1,
		Revert = 2,
	}

	public GameObject gameObject; //Field offset: 0x10
	public PostPlaybackState postPlayback; //Field offset: 0x18
	private InitialState m_InitialState; //Field offset: 0x1C

	public ActivationControlPlayable() { }

	public static ScriptPlayable<ActivationControlPlayable> Create(PlayableGraph graph, GameObject gameObject, PostPlaybackState postPlaybackState) { }

	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	public override void OnGraphStart(Playable playable) { }

	public override void OnPlayableDestroy(Playable playable) { }

	public override void ProcessFrame(Playable playable, FrameData info, object userData) { }

}
