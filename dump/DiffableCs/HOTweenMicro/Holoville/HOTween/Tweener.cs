namespace Holoville.HOTween;

public class Tweener : ABSTweenComponent
{
	private float _elapsedDelay; //Field offset: 0x168
	internal EaseType _easeType; //Field offset: 0x16C
	internal AnimationCurve _easeAnimationCurve; //Field offset: 0x170
	internal float _easeOvershootOrAmplitude; //Field offset: 0x178
	internal float _easePeriod; //Field offset: 0x17C
	internal bool _pixelPerfect; //Field offset: 0x180
	internal bool _speedBased; //Field offset: 0x181
	internal float _delay; //Field offset: 0x184
	internal float delayCount; //Field offset: 0x188
	internal TweenCallback onPluginOverwritten; //Field offset: 0x190
	internal TweenCallbackWParms onPluginOverwrittenWParms; //Field offset: 0x198
	internal object[] onPluginOverwrittenParms; //Field offset: 0x1A0
	internal List<ABSTweenPlugin> plugins; //Field offset: 0x1A8
	private object _target; //Field offset: 0x1B0
	private bool isPartialled; //Field offset: 0x1B8
	private EaseType _originalEaseType; //Field offset: 0x1BC
	private PlugVector3Path pv3Path; //Field offset: 0x1C0
	[CompilerGenerated]
	private bool <isFrom>k__BackingField; //Field offset: 0x1C8

	public float easeOvershootOrAmplitude
	{
		 get { } //Length: 9
	}

	public float easePeriod
	{
		 get { } //Length: 9
	}

	public bool isFrom
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public bool pixelPerfect
	{
		 get { } //Length: 8
	}

	public bool speedBased
	{
		 get { } //Length: 8
	}

	public object target
	{
		 get { } //Length: 8
	}

	internal Tweener(object p_target, float p_duration, TweenParms p_parms) { }

	internal override void Complete(bool p_autoRemoveFromHOTween) { }

	internal override void FillPluginsList(List<ABSTweenPlugin> p_plugs) { }

	internal void ForceSetSpeedBasedDuration() { }

	public float get_easeOvershootOrAmplitude() { }

	public float get_easePeriod() { }

	[CompilerGenerated]
	public bool get_isFrom() { }

	public bool get_pixelPerfect() { }

	public bool get_speedBased() { }

	public object get_target() { }

	internal override List<IHOTweenComponent> GetTweensById(string p_id) { }

	internal override List<IHOTweenComponent> GetTweensByIntId(int p_intId) { }

	public override List<object> GetTweenTargets() { }

	protected override bool GoTo(float p_time, bool p_play, bool p_forceUpdate, bool p_ignoreCallbacks) { }

	public override bool IsLinkedTo(object p_target) { }

	public override bool IsTweening(object p_target) { }

	public override bool IsTweening(string p_id) { }

	public override bool IsTweening(int p_id) { }

	internal override void Kill(bool p_autoRemoveFromHOTween) { }

	protected override void OnStart() { }

	public void Play(bool p_skipDelay) { }

	public void PlayForward(bool p_skipDelay) { }

	public override void Restart() { }

	public void Restart(bool p_skipDelay) { }

	public void Rewind(bool p_skipDelay) { }

	private void Rewind(bool p_play, bool p_skipDelay) { }

	public override void Rewind() { }

	[CompilerGenerated]
	internal void set_isFrom(bool value) { }

	internal override void SetIncremental(int p_diffIncr) { }

	private void SkipDelay() { }

	protected override void Startup() { }

	private void Startup(bool p_force) { }

	internal bool Update(float p_shortElapsed, bool p_forceUpdate, bool p_isStartupIteration, bool p_ignoreCallbacks, bool p_ignoreDelay = false) { }

	internal override bool Update(float p_shortElapsed, bool p_forceUpdate, bool p_isStartupIteration, bool p_ignoreCallbacks) { }

}
