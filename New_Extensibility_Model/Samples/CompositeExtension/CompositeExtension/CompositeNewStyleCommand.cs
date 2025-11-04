using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft;
using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Extensibility.Shell;

namespace CompositeExtension
{
    [VisualStudioContribution]
    internal class CompositeNewStyleCommand : ToggleCommand
    {
        private readonly TraceSource logger;

        public CompositeNewStyleCommand(TraceSource traceSource)
        {
            this.logger = Requires.NotNull(traceSource, nameof(traceSource));
        }

        /// <inheritdoc />
        public override CommandConfiguration CommandConfiguration => new(displayName: "CompositeNewStyleCommand")
        {
            Flags = CommandFlags.CanToggle,
            Placements = [CommandPlacement.KnownPlacements.ExtensionsMenu,
               CommandPlacement.VsctParent(new Guid("{D309F791-903F-11D0-9EFC-00A0C911004F}"), id: 0x000002c0, priority: 0x520),
                CommandPlacement.VsctParent(new Guid("{C9DD4A58-47FB-11D2-83E7-00C04F9902C1}"), id: 0x00000117, priority: 0x320),
                CommandPlacement.VsctParent(new Guid(PackageGuids.guidCompositeExtensionPackageCmdSetString), PackageIds.MyMenuGroup, priority: 0x323),
                
               
                ],
            Icon = new(ImageMoniker.KnownValues.Extension, IconSettings.IconAndText),
        };

        /// <inheritdoc />
        public override Task InitializeAsync(CancellationToken cancellationToken)
        {
            return base.InitializeAsync(cancellationToken);
        }

        /// <inheritdoc />
        public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken cancellationToken)
        {
            await this.Extensibility.Shell().ShowPromptAsync("Hello from in-proc", PromptOptions.OK, cancellationToken);
        }
    }
}
