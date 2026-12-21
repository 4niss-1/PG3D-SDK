//Type is in global namespace

[ExecuteInEditMode]
public class GEGuiApplyer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丛丂丑丈丌丁丙业万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GEGuiApplyer <>4__this; //Field offset: 0x20
		private int <framesCount>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丛丂丑丈丌丁丙业万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public string resourceName; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	internal bool beenApplyed; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	internal GameEventOpenChestBase openChestBanner; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	internal AbstractGameEventGui gameEventGui; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	internal GameEventSetsViewBase setsViewBase; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	internal InAppBonusLobbyButtonDependingObject bonusLobbyButton; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	internal GameEventExtendedEventInfoView gameEventExtendedEventInfoView; //Field offset: 0x50
	private 业丕丆三丁丏丒且丒 lastContext; //Field offset: 0x58
	internal bool SkipCheckCanApply; //Field offset: 0x60

	internal 业丕丆三丁丏丒且丒 Context
	{
		internal get { } //Length: 406
	}

	public GEGuiApplyer() { }

	internal 业丕丆三丁丏丒且丒 get_Context() { }

	protected override void OnDisable() { }

	internal override void OnEnable() { }

	internal override void 丄丁一丒一丅业丝丒() { }

	internal override bool 丆丗丛上丝丆丞下丅() { }

	[IteratorStateMachine(typeof(丛丂丑丈丌丁丙业万))]
	internal override IEnumerator 丗业丛丌丆丗丘丒丛() { }

	internal override bool 丞丐业丒万且丐上丄() { }

}
