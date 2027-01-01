namespace AppsFlyerSDK;

public class AppsFlyerConsent
{
	[CompilerGenerated]
	private Nullable<bool> <isUserSubjectToGDPR>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<bool> <hasConsentForDataUsage>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private Nullable<bool> <hasConsentForAdsPersonalization>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Nullable<bool> <hasConsentForAdStorage>k__BackingField; //Field offset: 0x16

	public Nullable<bool> hasConsentForAdsPersonalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Nullable<bool> hasConsentForAdStorage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Nullable<bool> hasConsentForDataUsage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public Nullable<bool> isUserSubjectToGDPR
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public AppsFlyerConsent(Nullable<bool> isUserSubjectToGDPR = null, Nullable<bool> hasConsentForDataUsage = null, Nullable<bool> hasConsentForAdsPersonalization = null, Nullable<bool> hasConsentForAdStorage = null) { }

	[Obsolete("Use the new constructor with optional booleans instead.")]
	private AppsFlyerConsent(bool isGDPR, bool hasForDataUsage, bool hasForAdsPersonalization) { }

	[Obsolete("Use new AppsFlyerConsent(...) instead.")]
	public static AppsFlyerConsent ForGDPRUser(bool hasConsentForDataUsage, bool hasConsentForAdsPersonalization) { }

	[Obsolete("Use new AppsFlyerConsent(...) instead.")]
	public static AppsFlyerConsent ForNonGDPRUser() { }

	[CompilerGenerated]
	public Nullable<bool> get_hasConsentForAdsPersonalization() { }

	[CompilerGenerated]
	public Nullable<bool> get_hasConsentForAdStorage() { }

	[CompilerGenerated]
	public Nullable<bool> get_hasConsentForDataUsage() { }

	[CompilerGenerated]
	public Nullable<bool> get_isUserSubjectToGDPR() { }

	[CompilerGenerated]
	private void set_hasConsentForAdsPersonalization(Nullable<bool> value) { }

	[CompilerGenerated]
	private void set_hasConsentForAdStorage(Nullable<bool> value) { }

	[CompilerGenerated]
	private void set_hasConsentForDataUsage(Nullable<bool> value) { }

	[CompilerGenerated]
	private void set_isUserSubjectToGDPR(Nullable<bool> value) { }

}
