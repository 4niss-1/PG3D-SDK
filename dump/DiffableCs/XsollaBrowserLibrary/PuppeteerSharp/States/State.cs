namespace PuppeteerSharp.States;

internal abstract class State
{
	[CompilerGenerated]
	private StateManager <StateManager>k__BackingField; //Field offset: 0x10

	public StateManager StateManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public State(StateManager stateManager) { }

	public virtual void Dispose(LauncherBase p) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState) { }

	public virtual Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public virtual Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	[CompilerGenerated]
	public StateManager get_StateManager() { }

	private Exception InvalidOperation(string operationName) { }

	protected static void Kill(LauncherBase p) { }

	public virtual Task KillAsync(LauncherBase p) { }

	internal virtual void Leave(LauncherBase p) { }

	[CompilerGenerated]
	public void set_StateManager(StateManager value) { }

	public virtual Task StartAsync(LauncherBase p) { }

	public override string ToString() { }

	public virtual Task WaitForExitAsync(LauncherBase p) { }

}
