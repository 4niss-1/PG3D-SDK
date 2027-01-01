namespace Sentry.Internal;

internal interface IUpdatable`1 : IUpdatable
{

	[NullableContext(1)]
	public void UpdateFrom(T source) { }

}
