namespace PuppeteerSharp.States;

internal class InitialState : State
{

	public InitialState(StateManager stateManager) { }

	public override Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	private Exception InvalidOperation(string v) { }

	public override Task KillAsync(LauncherBase p) { }

	public override Task StartAsync(LauncherBase p) { }

	public override Task WaitForExitAsync(LauncherBase p) { }

}
