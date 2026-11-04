using App.Services.Ghosts.Core;
using App.Services.Ghosts.Core.Types;

namespace App.Services.Ghosts.Assembly
{
    public interface IGhostAssemblyService
    {
        void AddPart(PartType partType, GhostType ghostType);
        Ghost Create();
    }
}