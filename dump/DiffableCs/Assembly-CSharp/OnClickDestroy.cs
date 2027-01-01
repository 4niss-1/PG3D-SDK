//Type is in global namespace

[RequireComponent(typeof(PhotonView))]
public class OnClickDestroy : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丙丄且丞丗丘丙上丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OnClickDestroy <>4__this; //Field offset: 0x20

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
		public 丙丄且丞丗丘丙上丞(int <>1__state) { }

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

	public bool DestroyByRpc; //Field offset: 0x28

	public OnClickDestroy() { }

	[IteratorStateMachine(typeof(丙丄且丞丗丘丙上丞))]
	[与专丁丙丑丕丑丞丗]
	internal IEnumerator DestroyRpc() { }

	public void OnClick() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

}
