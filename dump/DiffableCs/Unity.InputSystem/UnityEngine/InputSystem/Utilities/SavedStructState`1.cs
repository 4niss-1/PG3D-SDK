namespace UnityEngine.InputSystem.Utilities;

internal sealed class SavedStructState`1 : ISavedState
{
	public delegate TypedRestore
	{

		public TypedRestore(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref T state, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref T state, IAsyncResult result) { }

		public virtual void Invoke(ref T state) { }

	}

	private T m_State; //Field offset: 0x0
	private TypedRestore<T> m_RestoreAction; //Field offset: 0x0
	private Action m_StaticDisposeCurrentState; //Field offset: 0x0

	internal SavedStructState`1(ref T state, TypedRestore<T> restoreAction, Action staticDisposeCurrentState = null) { }

	public void RestoreSavedState() { }

	public void StaticDisposeCurrentState() { }

}
