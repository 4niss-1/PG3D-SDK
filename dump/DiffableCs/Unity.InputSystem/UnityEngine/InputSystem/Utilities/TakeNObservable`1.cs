namespace UnityEngine.InputSystem.Utilities;

internal class TakeNObservable`1 : IObservable<TValue>
{
	private class Take : IObserver<TValue>
	{
		private IObserver<TValue> m_Observer; //Field offset: 0x0
		private int m_Remaining; //Field offset: 0x0

		public Take(TakeNObservable<TValue> observable, IObserver<TValue> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TValue evt) { }

	}

	private IObservable<TValue> m_Source; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0

	public TakeNObservable`1(IObservable<TValue> source, int count) { }

	public IDisposable Subscribe(IObserver<TValue> observer) { }

}
