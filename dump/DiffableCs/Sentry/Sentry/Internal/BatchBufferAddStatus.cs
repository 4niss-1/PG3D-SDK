namespace Sentry.Internal;

internal enum BatchBufferAddStatus
{
	AddedFirst = 0,
	Added = 1,
	AddedLast = 2,
	IgnoredCapacityExceeded = 3,
	IgnoredIsFlushing = 4,
	IgnoredIsDisposed = 5,
}
