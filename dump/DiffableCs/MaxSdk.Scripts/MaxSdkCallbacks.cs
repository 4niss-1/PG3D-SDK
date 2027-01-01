//Type is in global namespace

public static class MaxSdkCallbacks
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0`1
	{
		public Action<T> evt; //Field offset: 0x0
		public T param; //Field offset: 0x0

		public <>c__DisplayClass15_0`1() { }

		internal void <InvokeEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0`2
	{
		public Action<T1, T2> evt; //Field offset: 0x0
		public T1 param1; //Field offset: 0x0
		public T2 param2; //Field offset: 0x0

		public <>c__DisplayClass16_0`2() { }

		internal void <InvokeEvent>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0`3
	{
		public Action<T1, T2, T3> evt; //Field offset: 0x0
		public T1 param1; //Field offset: 0x0
		public T2 param2; //Field offset: 0x0
		public T3 param3; //Field offset: 0x0

		public <>c__DisplayClass17_0`3() { }

		internal void <InvokeEvent>b__0() { }

	}

	public static class AppOpen
	{
		internal static Action<string, AdInfo> onAdLoadedEvent; //Field offset: 0x0
		internal static Action<string, ErrorInfo> onAdLoadFailedEvent; //Field offset: 0x8
		internal static Action<string, AdInfo> onAdDisplayedEvent; //Field offset: 0x10
		internal static Action<string, ErrorInfo, AdInfo> onAdDisplayFailedEvent; //Field offset: 0x18
		internal static Action<string, AdInfo> onAdClickedEvent; //Field offset: 0x20
		internal static Action<string, AdInfo> onAdRevenuePaidEvent; //Field offset: 0x28
		internal static Action<string, AdInfo, AdInfo> onExpiredAdReloadedEvent; //Field offset: 0x30
		internal static Action<string, AdInfo> onAdHiddenEvent; //Field offset: 0x38

		public static event Action<string, AdInfo> OnAdClickedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdDisplayedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, ErrorInfo, AdInfo> OnAdDisplayFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdHiddenEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdLoadedEvent
		{
			 add { } //Length: 303
			 remove { } //Length: 303
		}

		public static event Action<string, ErrorInfo> OnAdLoadFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdRevenuePaidEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo, AdInfo> OnExpiredAdReloadedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static void add_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void add_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void add_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void add_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

		public static void remove_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void remove_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void remove_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void remove_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

	}

	public static class Banner
	{
		internal static Action<string, AdInfo> onAdLoadedEvent; //Field offset: 0x0
		internal static Action<string, ErrorInfo> onAdLoadFailedEvent; //Field offset: 0x8
		internal static Action<string, AdInfo> onAdClickedEvent; //Field offset: 0x10
		internal static Action<string, AdInfo> onAdRevenuePaidEvent; //Field offset: 0x18
		internal static Action<string, string, AdInfo> onAdReviewCreativeIdGeneratedEvent; //Field offset: 0x20
		internal static Action<string, AdInfo> onAdExpandedEvent; //Field offset: 0x28
		internal static Action<string, AdInfo> onAdCollapsedEvent; //Field offset: 0x30

		public static event Action<string, AdInfo> OnAdClickedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdCollapsedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdExpandedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdLoadedEvent
		{
			 add { } //Length: 303
			 remove { } //Length: 303
		}

		public static event Action<string, ErrorInfo> OnAdLoadFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdRevenuePaidEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, string, AdInfo> OnAdReviewCreativeIdGeneratedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static void add_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdCollapsedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdExpandedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void add_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void remove_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdCollapsedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdExpandedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void remove_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

	}

	public static class Interstitial
	{
		internal static Action<string, AdInfo> onAdLoadedEvent; //Field offset: 0x0
		internal static Action<string, ErrorInfo> onAdLoadFailedEvent; //Field offset: 0x8
		internal static Action<string, AdInfo> onAdDisplayedEvent; //Field offset: 0x10
		internal static Action<string, ErrorInfo, AdInfo> onAdDisplayFailedEvent; //Field offset: 0x18
		internal static Action<string, AdInfo> onAdClickedEvent; //Field offset: 0x20
		internal static Action<string, AdInfo> onAdRevenuePaidEvent; //Field offset: 0x28
		internal static Action<string, AdInfo, AdInfo> onExpiredAdReloadedEvent; //Field offset: 0x30
		internal static Action<string, string, AdInfo> onAdReviewCreativeIdGeneratedEvent; //Field offset: 0x38
		internal static Action<string, AdInfo> onAdHiddenEvent; //Field offset: 0x40

		public static event Action<string, AdInfo> OnAdClickedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdDisplayedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, ErrorInfo, AdInfo> OnAdDisplayFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdHiddenEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdLoadedEvent
		{
			 add { } //Length: 303
			 remove { } //Length: 303
		}

		public static event Action<string, ErrorInfo> OnAdLoadFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdRevenuePaidEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, string, AdInfo> OnAdReviewCreativeIdGeneratedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo, AdInfo> OnExpiredAdReloadedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static void add_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void add_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void add_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void add_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

		public static void remove_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void remove_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void remove_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void remove_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

	}

	public static class MRec
	{
		internal static Action<string, AdInfo> onAdLoadedEvent; //Field offset: 0x0
		internal static Action<string, ErrorInfo> onAdLoadFailedEvent; //Field offset: 0x8
		internal static Action<string, AdInfo> onAdClickedEvent; //Field offset: 0x10
		internal static Action<string, AdInfo> onAdRevenuePaidEvent; //Field offset: 0x18
		internal static Action<string, string, AdInfo> onAdReviewCreativeIdGeneratedEvent; //Field offset: 0x20
		internal static Action<string, AdInfo> onAdExpandedEvent; //Field offset: 0x28
		internal static Action<string, AdInfo> onAdCollapsedEvent; //Field offset: 0x30

		public static event Action<string, AdInfo> OnAdClickedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdCollapsedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdExpandedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdLoadedEvent
		{
			 add { } //Length: 303
			 remove { } //Length: 303
		}

		public static event Action<string, ErrorInfo> OnAdLoadFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdRevenuePaidEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, string, AdInfo> OnAdReviewCreativeIdGeneratedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static void add_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdCollapsedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdExpandedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void add_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void remove_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdCollapsedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdExpandedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void remove_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

	}

	public static class Rewarded
	{
		internal static Action<string, AdInfo> onAdLoadedEvent; //Field offset: 0x0
		internal static Action<string, ErrorInfo> onAdLoadFailedEvent; //Field offset: 0x8
		internal static Action<string, AdInfo> onAdDisplayedEvent; //Field offset: 0x10
		internal static Action<string, ErrorInfo, AdInfo> onAdDisplayFailedEvent; //Field offset: 0x18
		internal static Action<string, AdInfo> onAdClickedEvent; //Field offset: 0x20
		internal static Action<string, AdInfo> onAdRevenuePaidEvent; //Field offset: 0x28
		internal static Action<string, AdInfo, AdInfo> onExpiredAdReloadedEvent; //Field offset: 0x30
		internal static Action<string, string, AdInfo> onAdReviewCreativeIdGeneratedEvent; //Field offset: 0x38
		internal static Action<string, Reward, AdInfo> onAdReceivedRewardEvent; //Field offset: 0x40
		internal static Action<string, AdInfo> onAdHiddenEvent; //Field offset: 0x48

		public static event Action<string, AdInfo> OnAdClickedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdDisplayedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, ErrorInfo, AdInfo> OnAdDisplayFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdHiddenEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdLoadedEvent
		{
			 add { } //Length: 303
			 remove { } //Length: 303
		}

		public static event Action<string, ErrorInfo> OnAdLoadFailedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, Reward, AdInfo> OnAdReceivedRewardEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo> OnAdRevenuePaidEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, string, AdInfo> OnAdReviewCreativeIdGeneratedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static event Action<string, AdInfo, AdInfo> OnExpiredAdReloadedEvent
		{
			 add { } //Length: 310
			 remove { } //Length: 310
		}

		public static void add_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void add_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void add_OnAdReceivedRewardEvent(Action<string, Reward, AdInfo> value) { }

		public static void add_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void add_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void add_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

		public static void remove_OnAdClickedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdDisplayFailedEvent(Action<string, ErrorInfo, AdInfo> value) { }

		public static void remove_OnAdHiddenEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadedEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdLoadFailedEvent(Action<string, ErrorInfo> value) { }

		public static void remove_OnAdReceivedRewardEvent(Action<string, Reward, AdInfo> value) { }

		public static void remove_OnAdRevenuePaidEvent(Action<string, AdInfo> value) { }

		public static void remove_OnAdReviewCreativeIdGeneratedEvent(Action<string, string, AdInfo> value) { }

		public static void remove_OnExpiredAdReloadedEvent(Action<string, AdInfo, AdInfo> value) { }

	}

	private static Action<SdkConfiguration> onSdkInitializedEvent; //Field offset: 0x0
	private static Action<bool> onApplicationStateChangedEvent; //Field offset: 0x8

	public static event Action<bool> OnApplicationStateChangedEvent
	{
		 add { } //Length: 310
		 remove { } //Length: 310
	}

	public static event Action<SdkConfiguration> OnSdkInitializedEvent
	{
		 add { } //Length: 303
		 remove { } //Length: 303
	}

	public static void add_OnApplicationStateChangedEvent(Action<bool> value) { }

	public static void add_OnSdkInitializedEvent(Action<SdkConfiguration> value) { }

	private static bool CanInvokeEvent(Delegate evt) { }

	public static void ForwardEvent(string eventPropsStr) { }

	private static void InvokeEvent(Action evt, string eventName, bool keepInBackground) { }

	private static void InvokeEvent(Action<T> evt, T param, string eventName, bool keepInBackground) { }

	private static void InvokeEvent(Action<T1, T2> evt, T1 param1, T2 param2, string eventName, bool keepInBackground) { }

	private static void InvokeEvent(Action<T1, T2, T3> evt, T1 param1, T2 param2, T3 param3, string eventName, bool keepInBackground) { }

	private static void LogSubscribedToEvent(string eventName) { }

	private static void LogUnsubscribedToEvent(string eventName) { }

	public static void remove_OnApplicationStateChangedEvent(Action<bool> value) { }

	public static void remove_OnSdkInitializedEvent(Action<SdkConfiguration> value) { }

	private static bool ShouldInvokeInBackground(bool keepInBackground) { }

}
