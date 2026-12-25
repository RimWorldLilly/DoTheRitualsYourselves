using DoTheRitualsYourselves.Lister.Group;
using DoTheRitualsYourselves.Lister.GroupLister;
using System;
using System.Collections.Generic;
using Verse;

namespace DoTheRitualsYourselves
{
    [StaticConstructorOnStartup]
    public static class RitualLister
    {
        private static List<RitualGroupLister> groupListers = new List<RitualGroupLister>();

        static RitualLister()
        {
            foreach (Type type in typeof(RitualGroupLister).AllSubclasses())
            {
                if (type.IsAbstract)
                    continue;

                // A third-party extension must not prevent every other ritual
                // group from being registered when its constructor fails.
                try
                {
                    if (Activator.CreateInstance(type) is RitualGroupLister lister)
                        groupListers.Add(lister);
                    else
                        Log.Error($"[DoTheRitualsYourselves] Could not create ritual group lister: {type.FullName}");
                }
                catch (Exception ex)
                {
                    Log.Error($"[DoTheRitualsYourselves] Failed to initialize ritual group lister '{type.FullName}'. Other groups will still be loaded.\n{ex}");
                }
            }
        }

        public static List<RitualGroup> GetRitualGroups()
        {
            List<RitualGroup> result = new List<RitualGroup>();
            foreach (RitualGroupLister lister in groupListers)
                if (!lister.IsSkipped)
                    result.AddRange(lister.GetGroups());
            result.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            return result;
        }

        public static IEnumerable<Thing> GetRitualBuildings(this Map map, List<ThingDef> defs)
        {
            foreach (ThingDef def in defs)
                foreach (Thing thing in map.listerThings.ThingsOfDef(def))
                    yield return thing;
        }
    }
}
