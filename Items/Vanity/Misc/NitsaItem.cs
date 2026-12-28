using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LostbeltTraveler.Items.Vanity.Misc
{
    public class NitsaItem:AccVanityItem
    {
        public override VanityData VanityData => new VanityData(
            Color.LightPink,
            Color.Violet,
            Color.White
            );
        public override bool HasFlavorTooltip => true;
        public override Color ParticleColor1 => base.ParticleColor1;
        public override Color ParticleColor2 => base.ParticleColor2;
        public override string VanityName => "Nitsa";
    }
}
