namespace System.Collections.Generic;

internal interface IAsyncEnumerator`1 : IAsyncDisposable
{

	[Nullable(1)]
	public T Current
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public T get_Current() { }

	public ValueTask<bool> MoveNextAsync() { }

}
