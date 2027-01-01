namespace Holoville.HOTween.Core;

public static class TweenDelegate
{
	public delegate EaseFunc
	{

		public EaseFunc(object object, nint method) { }

		public virtual float Invoke(float elapsed, float startValue, float changeValue, float duration, float overshootOrAmplitude, float period) { }

	}

	internal delegate FilterFunc
	{

		public FilterFunc(object object, nint method) { }

		public virtual void Invoke(int p_index, bool p_optionalBool) { }

	}

	public delegate HOAction`1
	{

		public HOAction`1(object object, nint method) { }

		public virtual void Invoke(T p_newValue) { }

	}

	public delegate HOFunc`1
	{

		public HOFunc`1(object object, nint method) { }

		public virtual T Invoke() { }

	}

	public delegate TweenCallback
	{

		public TweenCallback(object object, nint method) { }

		public virtual void Invoke() { }

	}

	public delegate TweenCallbackWParms
	{

		public TweenCallbackWParms(object object, nint method) { }

		public virtual void Invoke(TweenEvent p_callbackData) { }

	}


}
