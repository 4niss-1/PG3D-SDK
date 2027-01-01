namespace UnityEngine.Analytics;

[NativeHeader("UnityAnalyticsScriptingClasses.h")]
[NativeHeader("Modules/UnityAnalytics/Public/UnityAnalytics.h")]
[RequiredByNativeCode]
public static class AnalyticsSessionInfo
{
	public delegate IdentityTokenChanged
	{

		public IdentityTokenChanged(object object, nint method) { }

		public virtual void Invoke(string token) { }

	}

	public delegate SessionStateChanged
	{

		public SessionStateChanged(object object, nint method) { }

		public virtual void Invoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static SessionStateChanged sessionStateChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static IdentityTokenChanged identityTokenChanged; //Field offset: 0x8

	[RequiredByNativeCode]
	internal static void CallIdentityTokenChanged(string token) { }

	[RequiredByNativeCode]
	internal static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

}
