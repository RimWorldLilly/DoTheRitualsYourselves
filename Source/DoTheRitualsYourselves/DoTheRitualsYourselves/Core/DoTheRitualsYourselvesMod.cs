using UnityEngine;
using Verse;

namespace DoTheRitualsYourselves.Core
{
    public class DoTheRitualsYourselvesMod : Mod
    {
        public static DoTheRitualsYourselvesSettings Settings { get; private set; }

        public static bool DefaultAutoStart => Settings?.autoStartByDefault ?? false;

        public DoTheRitualsYourselvesMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<DoTheRitualsYourselvesSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled(
                "DoTheRitualsYourselves.Settings.AutoStartByDefault.Label".Translate(),
                ref Settings.autoStartByDefault,
                "DoTheRitualsYourselves.Settings.AutoStartByDefault.Tip".Translate());
            listing.End();
        }

        public override string SettingsCategory()
        {
            return "Do The Rituals Yourselves";
        }
    }
}
