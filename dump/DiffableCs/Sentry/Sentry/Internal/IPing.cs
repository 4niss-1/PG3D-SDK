namespace Sentry.Internal;

[NullableContext(1)]
internal interface IPing
{

	public Task<bool> IsAvailableAsync(CancellationToken cancellationToken) { }

}
