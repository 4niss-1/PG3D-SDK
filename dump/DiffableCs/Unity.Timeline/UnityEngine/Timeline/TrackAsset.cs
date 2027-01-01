namespace UnityEngine.Timeline;

[IgnoreOnPlayableTrack]
public abstract class TrackAsset : PlayableAsset, ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<TimelineClip> <>9__125_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortClips>b__125_0(TimelineClip clip1, TimelineClip clip2) { }

	}

	[CompilerGenerated]
	private sealed class <get_outputs>d__69 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private PlayableBinding <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x38
		public TrackAsset <>4__this; //Field offset: 0x40

		private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 19
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 78
		}

		[DebuggerHidden]
		public <get_outputs>d__69(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[DebuggerHidden]
		private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static class TrackAssetUpgrade
	{

	}

	private struct TransientBuildData
	{
		public List<TrackAsset> trackList; //Field offset: 0x0
		public List<TimelineClip> clipList; //Field offset: 0x8
		public List<IMarker> markerList; //Field offset: 0x10

		public void Clear() { }

		public static TransientBuildData Create() { }

	}

	internal enum Versions
	{
		Initial = 0,
		RotationAsEuler = 1,
		RootMotionUpgrade = 2,
		AnimatedTrackProperties = 3,
	}

	private const int k_LatestVersion; //Field offset: 0x0
	private static readonly TransientBuildData s_BuildData; //Field offset: 0x0
	internal const string kDefaultCurvesName; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate; //Field offset: 0x20
	private static readonly TrackAsset[] s_EmptyCache; //Field offset: 0x28
	private static readonly Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x18
	[FormerlySerializedAs("m_animClip")]
	[HideInInspector]
	[Obsolete("Please use m_InfiniteClip (on AnimationTrack) instead.", False)]
	[SerializeField]
	internal AnimationClip m_AnimClip; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private bool m_Locked; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private bool m_Muted; //Field offset: 0x29
	[HideInInspector]
	[SerializeField]
	private string m_CustomPlayableFullTypename; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private AnimationClip m_Curves; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private PlayableAsset m_Parent; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<ScriptableObject> m_Children; //Field offset: 0x48
	private int m_ItemsHash; //Field offset: 0x50
	private TimelineClip[] m_ClipsCache; //Field offset: 0x58
	private DiscreteTime m_Start; //Field offset: 0x60
	private DiscreteTime m_End; //Field offset: 0x68
	private bool m_CacheSorted; //Field offset: 0x70
	private bool m_BlendsValid; //Field offset: 0x71
	private Nullable<bool> m_SupportsNotifications; //Field offset: 0x72
	private IEnumerable<TrackAsset> m_ChildTrackCache; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	protected internal List<TimelineClip> m_Clips; //Field offset: 0x80
	[HideInInspector]
	[SerializeField]
	private MarkerList m_Markers; //Field offset: 0x88

	internal static event Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal bool blendsValid
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal TimelineClip[] clips
	{
		 get { } //Length: 199
	}

	public AnimationClip curves
	{
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	internal string customPlayableTypename
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public sealed override double duration
	{
		 get { } //Length: 159
	}

	public double end
	{
		 get { } //Length: 143
	}

	public bool hasClips
	{
		 get { } //Length: 75
	}

	public bool hasCurves
	{
		 get { } //Length: 128
	}

	public virtual bool isEmpty
	{
		 get { } //Length: 154
	}

	public bool isSubTrack
	{
		 get { } //Length: 251
	}

	public bool locked
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool lockedInHierarchy
	{
		 get { } //Length: 432
	}

	public bool muted
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool mutedInHierarchy
	{
		 get { } //Length: 432
	}

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(<get_outputs>d__69))]
		 get { } //Length: 113
	}

	public PlayableAsset parent
	{
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	public double start
	{
		 get { } //Length: 143
	}

	internal List<ScriptableObject> subTracksObjects
	{
		 get { } //Length: 5
	}

	public bool supportsNotifications
	{
		 get { } //Length: 144
	}

	public TimelineAsset timelineAsset
	{
		 get { } //Length: 414
	}

	private Object UnityEngine.Timeline.ICurvesOwner.asset
	{
		 get { } //Length: 4
	}

	private Object UnityEngine.Timeline.ICurvesOwner.assetOwner
	{
		 get { } //Length: 7
	}

	private string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName
	{
		 get { } //Length: 44
	}

	private TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack
	{
		 get { } //Length: 4
	}

	private void __internalAwake() { }

	private static TrackAsset() { }

	protected TrackAsset() { }

	[CompilerGenerated]
	internal static void add_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGenerated]
	internal static void add_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	internal void AddChild(TrackAsset child) { }

	internal void AddClip(TimelineClip newClip) { }

	internal void AddMarker(ScriptableObject e) { }

	protected internal virtual int CalculateItemsHash() { }

	internal virtual bool CanCompileClips() { }

	private bool CanCompileNotifications() { }

	private bool CanCreateMixerRecursive() { }

	public virtual bool CanCreateTrackMixer() { }

	internal void ClearClipsInternal() { }

	internal void ClearMarkers() { }

	internal void ClearSubTracksInternal() { }

	internal virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend) { }

	internal TimelineClip CreateAndAddNewClipOfType(Type requestedType) { }

	public TimelineClip CreateClip() { }

	internal TimelineClip CreateClip(Type requestedType) { }

	private TimelineClip CreateClipFromAsset(ScriptableObject playableAsset) { }

	internal TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset) { }

	internal TimelineClip CreateClipOfType(Type requestedType) { }

	public void CreateCurves(string curvesClipName) { }

	public TimelineClip CreateDefaultClip() { }

	public IMarker CreateMarker(Type type, double time) { }

	public T CreateMarker(double time) { }

	internal virtual Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	internal TimelineClip CreateNewClipContainerInternal() { }

	private Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable) { }

	public sealed override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	protected virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip) { }

	internal Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable) { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	public bool DeleteClip(TimelineClip clip) { }

	public bool DeleteMarker(IMarker marker) { }

	internal bool DeleteMarkerRaw(ScriptableObject marker) { }

	private void GatherCompilableTracks(IList<TrackAsset> tracks) { }

	private void GatherNotifications(List<IMarker> markers) { }

	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	internal bool get_blendsValid() { }

	internal TimelineClip[] get_clips() { }

	public AnimationClip get_curves() { }

	internal string get_customPlayableTypename() { }

	public sealed override double get_duration() { }

	public double get_end() { }

	public bool get_hasClips() { }

	public bool get_hasCurves() { }

	public virtual bool get_isEmpty() { }

	public bool get_isSubTrack() { }

	public bool get_locked() { }

	public bool get_lockedInHierarchy() { }

	public bool get_muted() { }

	public bool get_mutedInHierarchy() { }

	[IteratorStateMachine(typeof(<get_outputs>d__69))]
	public override IEnumerable<PlayableBinding> get_outputs() { }

	public PlayableAsset get_parent() { }

	public double get_start() { }

	internal List<ScriptableObject> get_subTracksObjects() { }

	public bool get_supportsNotifications() { }

	public TimelineAsset get_timelineAsset() { }

	protected static int GetAnimationClipHash(AnimationClip clip) { }

	public IEnumerable<TrackAsset> GetChildTracks() { }

	public IEnumerable<TimelineClip> GetClips() { }

	private int GetClipsHash() { }

	internal virtual void GetEvaluationTime(out double outStart, out double outDuration) { }

	internal GameObject GetGameObjectBinding(PlayableDirector director) { }

	public IMarker GetMarker(int idx) { }

	public int GetMarkerCount() { }

	public IEnumerable<IMarker> GetMarkers() { }

	internal IEnumerable<ScriptableObject> GetMarkersRaw() { }

	internal double GetNotificationDuration() { }

	internal virtual void GetSequenceTime(out double outStart, out double outDuration) { }

	private int GetTimeRangeHash() { }

	internal virtual int Hash() { }

	private bool HasNotifications() { }

	internal void Invalidate() { }

	internal bool IsCompilable() { }

	internal void MoveLastTrackBefore(TrackAsset asset) { }

	protected virtual void OnAfterTrackDeserialize() { }

	protected virtual void OnBeforeTrackSerialize() { }

	internal void OnClipMove(ITimelineClipAsset clip) { }

	protected virtual void OnCreateClip(TimelineClip clip) { }

	internal virtual void OnUpgradeFromVersion(int oldVersion) { }

	[CompilerGenerated]
	internal static void remove_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGenerated]
	internal static void remove_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	internal void RemoveClip(TimelineClip clip) { }

	internal bool RemoveSubTrack(TrackAsset child) { }

	internal void set_blendsValid(bool value) { }

	internal void set_curves(AnimationClip value) { }

	internal void set_customPlayableTypename(string value) { }

	public void set_locked(bool value) { }

	public void set_muted(bool value) { }

	internal void set_parent(PlayableAsset value) { }

	internal void SortClips() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private Object UnityEngine.Timeline.ICurvesOwner.get_asset() { }

	private Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	private string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	private TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	private void UpdateChildTrackCache() { }

	private void UpdateDuration() { }

	private void UpgradeToLatestVersion() { }

	internal bool ValidateClipType(Type clipType) { }

}
