//Type is in global namespace

[ExecuteInEditMode]
public class GEGuiApplyer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 与丛不万三不一丌东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GEGuiApplyer <>4__this; //Field offset: 0x20
		private int <framesCount>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 与丛不万三不一丌东(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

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
	private 丁不一丒丂丗丆东丂 lastContext; //Field offset: 0x58
	internal bool SkipCheckCanApply; //Field offset: 0x60

	internal 丁不一丒丂丗丆东丂 Context
	{
		 get { } //Length: 406
	}

	public GEGuiApplyer() { }

	internal 丁不一丒丂丗丆东丂 get_Context() { }

	protected virtual void OnDisable() { }

	internal virtual void OnEnable() { }

	internal virtual void 七万丒丈与丗丅不上() { }

	internal virtual bool 丌三世专下一东丈东() { }

	[IteratorStateMachine(typeof(与丛不万三不一丌东))]
	internal virtual IEnumerator 不下丈不且业丂丑丐() { }

	internal virtual bool 丏不丛丅丈下专丄丕() { }

}
