using System;
using System.Collections.Generic;
using App.Services._Base;
using App.Services.Ghosts.Core;
using App.Services.Ghosts.Core.Types;
using App.Services.Ghosts.Entity;
using UnityEngine;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssemblyService : IGameService, IGhostAssemblyService
    {
        private GhostAssembly _current;

        public void CreateAssembly() => _current = new GhostAssembly();

        public void AddPart(PartType partType, GhostType ghostType)
        {
            Debug.Log("added part " +  partType + " of type " + ghostType);
        }

        public Ghost Create()
        {
            return null;
        }
    }
}