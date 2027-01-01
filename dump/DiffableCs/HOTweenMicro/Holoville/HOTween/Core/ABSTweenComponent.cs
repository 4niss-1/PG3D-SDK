namespace Holoville.HOTween.Core;

public abstract class ABSTweenComponent : IHOTweenComponent
{
	internal string _id; //Field offset: 0x10
	internal int _intId; //Field offset: 0x18
	internal bool _autoKillOnComplete; //Field offset: 0x1C
	internal bool _enabled; //Field offset: 0x1D
	internal float _timeScale; //Field offset: 0x20
	internal int _loops; //Field offset: 0x24
	internal LoopType _loopType; //Field offset: 0x28
	internal UpdateType _updateType; //Field offset: 0x2C
	internal bool _isPaused; //Field offset: 0x30
	internal bool ignoreCallbacks; //Field offset: 0x31
	internal bool _steadyIgnoreCallbacks; //Field offset: 0x32
	internal Sequence contSequence; //Field offset: 0x38
	internal bool startupDone; //Field offset: 0x40
	internal TweenCallback onStart; //Field offset: 0x48
	internal TweenCallbackWParms onStartWParms; //Field offset: 0x50
	internal object[] onStartParms; //Field offset: 0x58
	internal TweenCallback onUpdate; //Field offset: 0x60
	internal TweenCallbackWParms onUpdateWParms; //Field offset: 0x68
	internal object[] onUpdateParms; //Field offset: 0x70
	internal TweenCallback onPluginUpdated; //Field offset: 0x78
	internal TweenCallbackWParms onPluginUpdatedWParms; //Field offset: 0x80
	internal object[] onPluginUpdatedParms; //Field offset: 0x88
	internal TweenCallback onPause; //Field offset: 0x90
	internal TweenCallbackWParms onPauseWParms; //Field offset: 0x98
	internal object[] onPauseParms; //Field offset: 0xA0
	internal TweenCallback onPlay; //Field offset: 0xA8
	internal TweenCallbackWParms onPlayWParms; //Field offset: 0xB0
	internal object[] onPlayParms; //Field offset: 0xB8
	internal TweenCallback onRewinded; //Field offset: 0xC0
	internal TweenCallbackWParms onRewindedWParms; //Field offset: 0xC8
	internal object[] onRewindedParms; //Field offset: 0xD0
	internal TweenCallback onStepComplete; //Field offset: 0xD8
	internal TweenCallbackWParms onStepCompleteWParms; //Field offset: 0xE0
	internal object[] onStepCompleteParms; //Field offset: 0xE8
	internal TweenCallback onComplete; //Field offset: 0xF0
	internal TweenCallbackWParms onCompleteWParms; //Field offset: 0xF8
	internal object[] onCompleteParms; //Field offset: 0x100
	protected int _completedLoops; //Field offset: 0x108
	protected float _duration; //Field offset: 0x10C
	protected float _originalDuration; //Field offset: 0x110
	protected float _originalNonSpeedBasedDuration; //Field offset: 0x114
	protected float _fullDuration; //Field offset: 0x118
	protected float _elapsed; //Field offset: 0x11C
	protected float _fullElapsed; //Field offset: 0x120
	protected bool _destroyed; //Field offset: 0x124
	protected bool _isEmpty; //Field offset: 0x125
	protected bool _isReversed; //Field offset: 0x126
	protected bool _isLoopingBack; //Field offset: 0x127
	protected bool _hasStarted; //Field offset: 0x128
	protected bool _isComplete; //Field offset: 0x129
	protected float prevFullElapsed; //Field offset: 0x12C
	protected int prevCompletedLoops; //Field offset: 0x130
	internal bool manageBehaviours; //Field offset: 0x134
	internal bool manageGameObjects; //Field offset: 0x135
	internal Behaviour[] managedBehavioursOn; //Field offset: 0x138
	internal Behaviour[] managedBehavioursOff; //Field offset: 0x140
	internal GameObject[] managedGameObjectsOn; //Field offset: 0x148
	internal GameObject[] managedGameObjectsOff; //Field offset: 0x150
	internal bool[] managedBehavioursOriginalState; //Field offset: 0x158
	internal bool[] managedGameObjectsOriginalState; //Field offset: 0x160

	public bool autoKillOnComplete
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int completedLoops
	{
		 get { } //Length: 7
	}

	public bool destroyed
	{
		 get { } //Length: 8
	}

	public float duration
	{
		 get { } //Length: 9
	}

	public string id
	{
		 get { } //Length: 5
	}

	public int intId
	{
		 get { } //Length: 4
	}

	public bool isComplete
	{
		 get { } //Length: 8
	}

	public bool isEmpty
	{
		 get { } //Length: 8
	}

	public bool isSequenced
	{
		 get { } //Length: 9
	}

	public LoopType loopType
	{
		 get { } //Length: 4
	}

	internal virtual bool steadyIgnoreCallbacks
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float timeScale
	{
		 get { } //Length: 6
	}

	public UpdateType updateType
	{
		 get { } //Length: 4
	}

	protected ABSTweenComponent() { }

	internal abstract void Complete(bool p_doAutoKill) { }

	public void Complete() { }

	internal abstract void FillPluginsList(List<ABSTweenPlugin> p_plugs) { }

	public bool get_autoKillOnComplete() { }

	public int get_completedLoops() { }

	public bool get_destroyed() { }

	public float get_duration() { }

	public string get_id() { }

	public int get_intId() { }

	public bool get_isComplete() { }

	public bool get_isEmpty() { }

	public bool get_isSequenced() { }

	public LoopType get_loopType() { }

	internal virtual bool get_steadyIgnoreCallbacks() { }

	public float get_timeScale() { }

	public UpdateType get_updateType() { }

	internal abstract List<IHOTweenComponent> GetTweensById(string p_id) { }

	internal abstract List<IHOTweenComponent> GetTweensByIntId(int p_intId) { }

	public abstract List<object> GetTweenTargets() { }

	protected abstract bool GoTo(float p_time, bool p_play, bool p_forceUpdate, bool p_ignoreCallbacks) { }

	internal bool GoTo(float p_time, bool p_forceUpdate, bool p_ignoreCallbacks) { }

	public bool GoTo(float p_time, bool p_forceUpdate) { }

	public abstract bool IsLinkedTo(object p_target) { }

	public abstract bool IsTweening(object p_target) { }

	public abstract bool IsTweening(int p_id) { }

	public abstract bool IsTweening(string p_id) { }

	public void Kill() { }

	internal virtual void Kill(bool p_autoRemoveFromHOTween) { }

	protected void ManageObjects(bool isPlay) { }

	protected void OnComplete() { }

	internal void OnCompleteDispatch() { }

	protected void OnPause() { }

	protected void OnPlay() { }

	protected void OnPluginUpdated(ABSTweenPlugin p_plugin) { }

	protected void OnRewinded() { }

	protected virtual void OnStart() { }

	protected void OnStepComplete() { }

	protected void OnUpdate() { }

	public void Pause() { }

	public void Play() { }

	public void PlayBackwards() { }

	public void PlayForward() { }

	private void PlayIfPaused() { }

	public abstract void Restart() { }

	public void Reverse(bool p_forcePlay = false) { }

	public abstract void Rewind() { }

	public void set_autoKillOnComplete(bool value) { }

	internal virtual void set_steadyIgnoreCallbacks(bool value) { }

	protected void SetElapsed() { }

	protected void SetFullDuration() { }

	internal abstract void SetIncremental(int p_diffIncr) { }

	protected void SetLoops() { }

	protected virtual void Startup() { }

	internal bool Update(float p_elapsed, bool p_forceUpdate, bool p_isStartupIteration) { }

	internal bool Update(float p_elapsed, bool p_forceUpdate) { }

	internal abstract bool Update(float p_elapsed, bool p_forceUpdate, bool p_isStartupIteration, bool p_ignoreCallbacks) { }

	internal bool Update(float p_elapsed) { }

}
