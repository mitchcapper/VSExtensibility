namespace CompositeExtension
{
	using System;
	using System.Diagnostics;
	using System.Runtime.InteropServices;
	using System.Threading;
	using System.Threading.Tasks;
	using Microsoft.VisualStudio;
	using Microsoft.VisualStudio.Extensibility;
	using Microsoft.VisualStudio.Extensibility.Shell;
	using Microsoft.VisualStudio.Shell;
	[PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
	[Guid(PackageGuids.guidCompositeExtensionPackageString)]
	[ProvideAutoLoad(VSConstants.UICONTEXT.NoSolution_string, PackageAutoLoadFlags.BackgroundLoad)]
	[ProvideAutoLoad(VSConstants.UICONTEXT.SolutionExists_string, PackageAutoLoadFlags.BackgroundLoad)]
	[ProvideMenuResource("Menus.ctmenu", 1)]
	public sealed class CompositExtensionPackage : AsyncPackage
	{


		protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
		{
			await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

			// Initialize the traditional command
			await CompositeTraditionalCommand.InitializeAsync(this);

			
			var manSvc = await this.GetServiceAsync(typeof(VisualStudioExtensibility));
			var provided = manSvc.GetType().AssemblyQualifiedName;
			var expected = typeof(VisualStudioExtensibility).AssemblyQualifiedName;
			if (manSvc is not VisualStudioExtensibility worked)
			{
				Debug.WriteLine($"Unable to get VisualStudioExtensibility they provided: {provided} but expected: {expected}");
			}
			await base.InitializeAsync(cancellationToken, progress);
			//VisualStudioExtensibility extensibility = await this.GetServiceAsync<VisualStudioExtensibility, VisualStudioExtensibility>();
			//await extensibility.Shell().ShowPromptAsync("Hello from in-proc", PromptOptions.OK, cancellationToken);
		}
	}
}
