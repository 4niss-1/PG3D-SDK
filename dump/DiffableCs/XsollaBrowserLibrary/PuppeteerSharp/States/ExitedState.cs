namespace PuppeteerSharp.States;

internal class ExitedState : State
{

	public ExitedState(StateManager stateManager) { }

	public void EnterFrom(LauncherBase p, State fromState) { }

	public override Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public override Task KillAsync(LauncherBase p) { }

	public override Task WaitForExitAsync(LauncherBase p) { }

}
