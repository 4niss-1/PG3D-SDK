namespace Holoville.HOTween;

public class Sequence : ABSTweenComponent
{
	private class HOTSeqItem
	{
		public readonly SeqItemType seqItemType; //Field offset: 0x10
		public readonly TweenCallback callback; //Field offset: 0x18
		public readonly TweenCallbackWParms callbackWParms; //Field offset: 0x20
		public readonly object[] callbackParms; //Field offset: 0x28
		public float startTime; //Field offset: 0x30
		private readonly float _duration; //Field offset: 0x34
		public readonly ABSTweenComponent twMember; //Field offset: 0x38

		public float duration
		{
			 get { } //Length: 26
		}

		public HOTSeqItem(float p_startTime, ABSTweenComponent p_twMember) { }

		public HOTSeqItem(float p_startTime, float p_duration) { }

		public float get_duration() { }

	}

	private enum SeqItemType
	{
		Interval = 0,
		Tween = 1,
		Callback = 2,
	}

	private bool hasCallbacks; //Field offset: 0x168
	private int prevIncrementalCompletedLoops; //Field offset: 0x16C
	private float prevElapsed; //Field offset: 0x170
	private List<HOTSeqItem> items; //Field offset: 0x178

	internal override bool steadyIgnoreCallbacks
	{
		 get { } //Length: 5
		 set { } //Length: 193
	}

	public Sequence() { }

	public Sequence(SequenceParms p_parms) { }

	public float Append(IHOTweenComponent p_twMember) { }

	private float Append(IHOTweenComponent p_twMember, float p_duration) { }

	private static void CheckSpeedBasedTween(IHOTweenComponent p_twMember) { }

	internal override void Complete(bool p_autoRemoveFromHOTween) { }

	internal override void FillPluginsList(List<ABSTweenPlugin> p_plugs) { }

	internal override bool get_steadyIgnoreCallbacks() { }

	public List<Tweener> GetTweenersByTarget(object p_target) { }

	internal override List<IHOTweenComponent> GetTweensById(string p_id) { }

	internal override List<IHOTweenComponent> GetTweensByIntId(int p_intId) { }

	public override List<object> GetTweenTargets() { }

	protected override bool GoTo(float p_time, bool p_play, bool p_forceUpdate, bool p_ignoreCallbacks) { }

	public float Insert(float p_time, IHOTweenComponent p_twMember) { }

	private float Insert(float p_time, IHOTweenComponent p_twMember, float p_duration) { }

	public override bool IsLinkedTo(object p_target) { }

	public override bool IsTweening(int p_id) { }

	public override bool IsTweening(string p_id) { }

	public override bool IsTweening(object p_target) { }

	internal override void Kill(bool p_autoRemoveFromHOTween) { }

	internal void Remove(ABSTweenComponent p_tween) { }

	public override void Restart() { }

	public override void Rewind() { }

	private void Rewind(bool p_play) { }

	internal override void set_steadyIgnoreCallbacks(bool value) { }

	internal override void SetIncremental(int p_diffIncr) { }

	protected override void Startup() { }

	private void TweenStartupIteration() { }

	internal override bool Update(float p_shortElapsed, bool p_forceUpdate, bool p_isStartupIteration, bool p_ignoreCallbacks) { }

}
