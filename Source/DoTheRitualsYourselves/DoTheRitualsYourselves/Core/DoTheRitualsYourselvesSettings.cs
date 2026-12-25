using Verse;

namespace DoTheRitualsYourselves.Core
{
    public class DoTheRitualsYourselvesSettings : ModSettings
    {
        public bool autoStartByDefault = false;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref autoStartByDefault, "AutoStartByDefault", false);
            base.ExposeData();
        }
    }
}
