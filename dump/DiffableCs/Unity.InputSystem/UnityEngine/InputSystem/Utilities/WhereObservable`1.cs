namespace UnityEngine.InputSystem.Utilities;

internal class WhereObservable`1 : IObservable<TValue>
{
	private class Where : IObserver<TValue>
	{
		private WhereObservable<TValue> m_Observable; //Field offset: 0x0
		private readonly IObserver<TValue> m_Observer; //Field offset: 0x0

		public Where(WhereObservable<TValue> observable, IObserver<TValue> observer) { }

		public void OnCompleted() { }

		public void OnError(Exception error) { }

		public void OnNext(TValue evt) { }

	}

	private readonly IObservable<TValue> m_Source; //Field offset: 0x0
	private readonly Func<TValue, bool> m_Predicate; //Field offset: 0x0

	public WhereObservable`1(IObservable<TValue> source, Func<TValue, bool> predicate) { }

	public IDisposable Subscribe(IObserver<TValue> observer) { }

}
