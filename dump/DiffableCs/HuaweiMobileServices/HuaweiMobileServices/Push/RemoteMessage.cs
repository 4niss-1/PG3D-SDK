namespace HuaweiMobileServices.Push;

public class RemoteMessage : JavaObjectWrapper
{
	public class Notification : JavaObjectWrapper
	{

		public virtual bool AutoCancel
		{
			 get { } //Length: 103
		}

		public virtual Nullable<int> BadgeNumber
		{
			 get { } //Length: 103
		}

		public virtual string Body
		{
			 get { } //Length: 87
		}

		public virtual string[] BodyLocalizationArgs
		{
			 get { } //Length: 87
		}

		public virtual string BodyLocalizationKey
		{
			 get { } //Length: 87
		}

		public virtual string ChannelId
		{
			 get { } //Length: 87
		}

		public virtual string ClickAction
		{
			 get { } //Length: 87
		}

		public virtual string Color
		{
			 get { } //Length: 87
		}

		public virtual bool DefaultLight
		{
			 get { } //Length: 103
		}

		public virtual bool DefaultSound
		{
			 get { } //Length: 103
		}

		public virtual bool DefaultVibrate
		{
			 get { } //Length: 103
		}

		public virtual string Icon
		{
			 get { } //Length: 87
		}

		public virtual string ImageUrl
		{
			 get { } //Length: 87
		}

		public virtual Nullable<int> Importance
		{
			 get { } //Length: 103
		}

		public virtual string IntentUri
		{
			 get { } //Length: 87
		}

		public virtual string Link
		{
			 get { } //Length: 87
		}

		public virtual bool LocalOnly
		{
			 get { } //Length: 103
		}

		public virtual int NotifyId
		{
			 get { } //Length: 103
		}

		public virtual string Sound
		{
			 get { } //Length: 87
		}

		public virtual string Tag
		{
			 get { } //Length: 87
		}

		public virtual string Ticker
		{
			 get { } //Length: 87
		}

		public virtual string Title
		{
			 get { } //Length: 87
		}

		public virtual string[] TitleLocalizationArgs
		{
			 get { } //Length: 87
		}

		public virtual string TitleLocalizationKey
		{
			 get { } //Length: 87
		}

		public virtual Nullable<int> Visibility
		{
			 get { } //Length: 103
		}

		public virtual Nullable<long> When
		{
			 get { } //Length: 137
		}

		public Notification(AndroidJavaObject javaObject) { }

		public virtual bool get_AutoCancel() { }

		public virtual Nullable<int> get_BadgeNumber() { }

		public virtual string get_Body() { }

		public virtual string[] get_BodyLocalizationArgs() { }

		public virtual string get_BodyLocalizationKey() { }

		public virtual string get_ChannelId() { }

		public virtual string get_ClickAction() { }

		public virtual string get_Color() { }

		public virtual bool get_DefaultLight() { }

		public virtual bool get_DefaultSound() { }

		public virtual bool get_DefaultVibrate() { }

		public virtual string get_Icon() { }

		public virtual string get_ImageUrl() { }

		public virtual Nullable<int> get_Importance() { }

		public virtual string get_IntentUri() { }

		public virtual string get_Link() { }

		public virtual bool get_LocalOnly() { }

		public virtual int get_NotifyId() { }

		public virtual string get_Sound() { }

		public virtual string get_Tag() { }

		public virtual string get_Ticker() { }

		public virtual string get_Title() { }

		public virtual string[] get_TitleLocalizationArgs() { }

		public virtual string get_TitleLocalizationKey() { }

		public virtual Nullable<int> get_Visibility() { }

		public virtual Nullable<long> get_When() { }

	}

	public const int PRIORITY_UNKNOWN; //Field offset: 0x0
	public const int PRIORITY_HIGH; //Field offset: 0x0
	public const int PRIORITY_NORMAL; //Field offset: 0x0

	public string AnalyticInfo
	{
		 get { } //Length: 87
	}

	public Map<string, string> AnalyticInfoMap
	{
		 get { } //Length: 103
	}

	public string CollapseKey
	{
		 get { } //Length: 87
	}

	public string Data
	{
		 get { } //Length: 87
	}

	public string From
	{
		 get { } //Length: 87
	}

	public Notification GetNotification
	{
		 get { } //Length: 103
	}

	public string MessageId
	{
		 get { } //Length: 87
	}

	public string MessageType
	{
		 get { } //Length: 87
	}

	public int OriginalUrgency
	{
		 get { } //Length: 103
	}

	public long SentTime
	{
		 get { } //Length: 106
	}

	public string To
	{
		 get { } //Length: 87
	}

	public string Token
	{
		 get { } //Length: 87
	}

	public int Ttl
	{
		 get { } //Length: 103
	}

	public int Urgency
	{
		 get { } //Length: 103
	}

	public RemoteMessage(AndroidJavaObject javaObject) { }

	public string get_AnalyticInfo() { }

	public Map<string, string> get_AnalyticInfoMap() { }

	public string get_CollapseKey() { }

	public string get_Data() { }

	public string get_From() { }

	public Notification get_GetNotification() { }

	public string get_MessageId() { }

	public string get_MessageType() { }

	public int get_OriginalUrgency() { }

	public long get_SentTime() { }

	public string get_To() { }

	public string get_Token() { }

	public int get_Ttl() { }

	public int get_Urgency() { }

}
