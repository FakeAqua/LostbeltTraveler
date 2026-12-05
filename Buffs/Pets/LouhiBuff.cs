using ContinentOfJourney.Items.ThrowerWeapons;
using LostbeltTraveler.Projs.Pets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LostbeltTraveler.Buffs.Pets
{
    public class LouhiBuff:PetsBuff
    {
        public override int PetProjType => ProjectileType<LouhiProj>();
    }
}
