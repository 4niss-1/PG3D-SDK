namespace Firebase.Messaging;

internal class FirebaseNotificationInternal : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal AndroidNotificationParamsInternal android
	{
		 get { } //Length: 392
	}

	public string badge
	{
		 get { } //Length: 321
	}

	public string body
	{
		 get { } //Length: 321
	}

	public IEnumerable<string> body_loc_args
	{
		 get { } //Length: 348
	}

	public string body_loc_key
	{
		 get { } //Length: 321
	}

	public string click_action
	{
		 get { } //Length: 321
	}

	public string color
	{
		 get { } //Length: 321
	}

	public string icon
	{
		 get { } //Length: 321
	}

	public string sound
	{
		 get { } //Length: 321
	}

	public string tag
	{
		 get { } //Length: 321
	}

	public string title
	{
		 get { } //Length: 321
	}

	public IEnumerable<string> title_loc_args
	{
		 get { } //Length: 348
	}

	public string title_loc_key
	{
		 get { } //Length: 321
	}

	internal FirebaseNotificationInternal(nint cPtr, bool cMemoryOwn) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal AndroidNotificationParamsInternal get_android() { }

	public string get_badge() { }

	public string get_body() { }

	public IEnumerable<string> get_body_loc_args() { }

	public string get_body_loc_key() { }

	public string get_click_action() { }

	public string get_color() { }

	public string get_icon() { }

	public string get_sound() { }

	public string get_tag() { }

	public string get_title() { }

	public IEnumerable<string> get_title_loc_args() { }

	public string get_title_loc_key() { }

}
