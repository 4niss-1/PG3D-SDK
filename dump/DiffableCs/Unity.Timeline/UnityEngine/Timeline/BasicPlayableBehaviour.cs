namespace UnityEngine.Timeline;

[Obsolete("For best performance use PlayableAsset and PlayableBehaviour.")]
public class BasicPlayableBehaviour : ScriptableObject, IPlayableAsset, IPlayableBehaviour
{

	public virtual double duration
	{
		 get { } //Length: 80
	}

	public virtual IEnumerable<PlayableBinding> outputs
	{
		 get { } //Length: 78
	}

	public BasicPlayableBehaviour() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public virtual double get_duration() { }

	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	public virtual void OnGraphStart(Playable playable) { }

	public virtual void OnGraphStop(Playable playable) { }

	public virtual void OnPlayableCreate(Playable playable) { }

	public virtual void OnPlayableDestroy(Playable playable) { }

	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

}
