[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

[한국어](README.ko.md) | [English](README.en.md)

# Do The Rituals Yourselves

## Overview

Do The Rituals Yourselves is a Lilly-maintained RimWorld 1.7 fork of WooLyung's original mod. It allows colonists to prepare and start Ritual-system events automatically according to rules configured by the player. It extends the normal ritual flow so that events that would usually be started manually can be scheduled and started when their requirements are met.

The built-in groups cover colony rituals and ideology rituals. Ritual-based events provided by Ideology and Royalty are available when the corresponding DLC is installed.

## Supported game version and requirements

- **RimWorld:** 1.7 only.
- **Required mods and DLC:** None.
- **Optional DLC content:** Ideology and Royalty provide additional ritual-based events. Those events are only available when their DLC is enabled.

## Using the mod

Open the **Rituals** main-tab window to see the available rituals for the selected group.

For each ritual, the window provides:

- **Start Now:** attempts to start the selected ritual immediately. This bypasses the selected ritual policy, while normal participant requirements still apply.
- **Auto Start:** enables or disables automatic starts according to the ritual's selected policy.
- **Ritual Policy:** selects the conditions that must be satisfied before an automatic start.
- **Ritual Spot:** chooses a preferred valid building for the ritual. When no spot is assigned, the mod searches for a valid location and prefers the highest expected quality.
- **Role Assignment:** configures which colonists should be preferred for each ritual role.

When a ritual is already running and another instance is not allowed, the start control can be used to cancel the active ritual.

## Ritual policies

The mod includes an **Always** policy and editable **Daytime Ritual** and **Night Ritual** policies. Players can create, rename, edit, and delete custom policies.

An editable policy can configure:

- Minimum participant count and maximum number of participants without assigned roles.
- Required average participant mood and minimum expected ritual quality.
- Allowed start time, including an inverted time range.
- Eligible participant health and mood ranges.
- Whether resting pawns are excluded.
- Whether participant allowed areas are respected.
- Whether colonists, slaves, and members of other ideologies may participate.

The ritual itself must still satisfy RimWorld's own requirements, such as its active obligation, valid target, required roles, and any blocking issues defined by the ritual.

## Ritual locations and role preferences

A ritual can use automatic location selection or a player-assigned ritual spot. An assigned spot can be reassigned, cleared, or selected on the map from the ritual window.

Role assignment stores pawn preferences for each role. Preferred pawns are assigned first when eligible; other eligible pawns can fill roles when the preferred assignment cannot be completed.

## Extension API

Other mods can add Ritual-based events as automatic ritual groups by implementing subclasses of RitualGroupLister and RitualGroup. Subclasses of RitualGroupLister are discovered automatically; no separate class registration is required.

A RitualGroupLister registers one or more groups and supplies the building Defs used by those groups:

    public abstract class RitualGroupLister
    {
        public abstract bool IsSkipped { get; }
        public abstract IEnumerable<RitualGroup> GetGroups();
        public abstract IEnumerable<ThingDef> GetBuildingDefs();
    }

A RitualGroup represents the rituals displayed together in one group:

    public abstract class RitualGroup
    {
        public RitualGroup(RitualGroupLister lister) { /* keep the owning lister */ }

        public abstract int Priority { get; }
        public abstract string Label { get; }
        public abstract Texture2D Icon { get; }
        public abstract Color Color { get; }

        public abstract IEnumerable<Ritual> GetVisibleRituals();
        public abstract IEnumerable<Ritual> GetAllRituals();

        public virtual bool ValidateSpot(TargetInfo target, Precept_Ritual ritual)
        {
            return false; // Override this with the group's target validation.
        }
    }

- IsSkipped determines whether a lister is active in the current game.
- GetGroups returns the groups to register.
- GetBuildingDefs returns building Defs used by the group.
- Priority controls group sorting.
- Label, Icon, and Color define the group's presentation.
- GetVisibleRituals returns rituals shown in the UI; GetAllRituals returns all rituals managed by the group.
- ValidateSpot determines whether a selected target can host a ritual. Override it for special target rules.

Extension constructors should tolerate optional or incomplete Def data. A missing ThingDef.thingClass is valid for some Defs and must be checked before accessing members on it. A failing third-party lister is logged and skipped so it does not prevent other listers from loading.

## Original project and maintenance

This repository is maintained by Lilly and adapts WooLyung's original Do The Rituals Yourselves mod for RimWorld 1.7. The original author's MIT license and copyright notice are preserved in [LICENSE](LICENSE).

- Original author: **Woolyung (WooLyung)**
- Original source: [WooLyung/DoTheRitualsYourselves](https://github.com/WooLyung/DoTheRitualsYourselves)
- Maintained source: [RimWorldLilly/DoTheRitualsYourselves](https://github.com/RimWorldLilly/DoTheRitualsYourselves)

## License and links

This project is distributed under the MIT License. See [LICENSE](LICENSE) for the license text.

- [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3511385838)
- [Source repository](https://github.com/RimWorldLilly/DoTheRitualsYourselves)
- Original project: [WooLyung/DoTheRitualsYourselves](https://github.com/WooLyung/DoTheRitualsYourselves)
