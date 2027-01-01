namespace Unity.Services.Core.Internal;

internal abstract class AsyncOperationBase : CustomYieldInstruction
{

	public abstract bool IsCompleted
	{
		 get { } //Length: 0
	}

	public override bool keepWaiting
	{
		 get { } //Length: 33
	}

	public abstract bool get_IsCompleted() { }

	public override bool get_keepWaiting() { }

}
