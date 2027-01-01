namespace PuppeteerSharp.States;

internal class StartedState : State
{

	public StartedState(StateManager stateManager) { }

	public override Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeout) { }

	public override Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public override Task KillAsync(LauncherBase p) { }

	public override Task StartAsync(LauncherBase p) { }

}
