using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LostbeltTraveler.Globals.Database.Interfaces
{
    public interface IOverrideInventoryDraw
    {
        public float OverrideRotation => PiOver4;
        public float OverrideScale => 1.5f;
    }

}
