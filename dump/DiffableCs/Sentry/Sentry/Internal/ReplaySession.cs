namespace Sentry.Internal;

internal class ReplaySession : IReplaySession
{
	[Nullable(1)]
	public static readonly IReplaySession Instance; //Field offset: 0x0

	public Nullable<SentryId> ActiveReplayId
	{
		 get { } //Length: 15
	}

	private static ReplaySession() { }

	private ReplaySession() { }

	public Nullable<SentryId> get_ActiveReplayId() { }

}
