[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

[한국어](README.ko.md) | [English](README.en.md)

# Do The Rituals Yourselves

## 개요

Do The Rituals Yourselves는 WooLyung이 제작한 원본 모드를 바탕으로 Lilly가 RimWorld 1.7용으로 유지·수정하는 포크입니다. 플레이어가 설정한 정책에 따라 정착민들이 의식 시스템 기반 행사를 자동으로 준비하고 시작하도록 합니다.

기본 그룹은 정착지 행사와 이념 행사로 구성됩니다. Ideology 및 Royalty DLC가 설치되어 있으면 해당 DLC에서 제공하는 의식 시스템 기반 행사도 사용할 수 있습니다.

## 지원 버전 및 요구 사항

- **RimWorld:** 1.7 전용.
- **필수 모드 및 DLC:** 없음.
- **선택 DLC 콘텐츠:** Ideology와 Royalty DLC가 추가 의식 기반 행사를 제공합니다. 해당 DLC가 활성화된 경우에만 표시됩니다.

## 사용 방법

메인 탭의 **행사(Rituals)** 창을 열면 선택한 그룹에서 사용할 수 있는 행사를 확인할 수 있습니다.

각 행사에는 다음 설정이 있습니다.

- **즉시 시작(Start Now):** 해당 행사를 바로 시작합니다. 선택된 행사 정책은 무시하지만 기본 참가자 조건은 계속 적용됩니다.
- **자동 시작(Auto Start):** 선택된 행사 정책의 조건이 충족되면 자동으로 시작할지 설정합니다.
- **행사 정책(Ritual Policy):** 자동 시작 전에 충족해야 하는 조건을 선택합니다.
- **행사 장소(Ritual Spot):** 행사에 우선 사용할 유효한 건물을 지정합니다. 장소를 지정하지 않으면 유효한 위치를 검색하고 예상 품질이 가장 높은 장소를 우선합니다.
- **역할 배정(Role Assignment):** 각 행사 역할에 우선 배정할 정착민을 설정합니다.

Options > Mod Settings의 **새 행사 자동 시작 기본값**을 활성화하면 새롭게 등록되는 행사에서 **자동 시작**이 기본으로 체크됩니다. 이미 세이브에 저장된 행사별 자동 시작 설정은 변경하지 않습니다.

동일 행사의 중복 진행이 허용되지 않고 이미 진행 중이라면 시작 버튼 대신 진행 중인 행사를 취소하는 동작이 표시될 수 있습니다.

## 행사 정책

기본으로 **언제나(Always)** 정책과 편집 가능한 **낮 행사(Daytime Ritual)**, **밤 행사(Night Ritual)** 정책이 제공됩니다. 사용자는 사용자 지정 정책을 만들고, 이름을 바꾸고, 편집하거나 삭제할 수 있습니다.

편집 가능한 정책에서는 다음 조건을 설정할 수 있습니다.

- 최소 참가자 수와 역할이 지정되지 않은 참가자의 최대 수.
- 참가자의 평균 기분과 필요한 최소 행사 품질.
- 행사 시작 가능 시간 및 시간 범위 반전.
- 참가 가능한 정착민의 건강 및 기분 범위.
- 휴식 중인 폰을 참가 대상에서 제외할지 여부.
- 폰에게 지정된 허용 구역을 적용할지 여부.
- 정착민, 노예, 다른 이념 구성원의 참가 허용 여부.

행사 자체의 활성 의무, 유효한 장소, 필수 역할 및 해당 행사에서 정의한 차단 조건 등 RimWorld 기본 시작 조건도 충족해야 합니다.

## 행사 장소와 역할 우선순위

행사 장소를 자동으로 선택하게 하거나 플레이어가 직접 지정할 수 있습니다. 지정한 장소는 행사 창에서 다시 지정하거나 해제할 수 있으며, 지도에서 해당 장소를 선택할 수도 있습니다.

역할 배정은 각 역할에 대한 Pawn 우선순위를 저장합니다. 우선 지정한 Pawn이 참가 조건을 충족하면 먼저 배정하며, 우선 배정이 불가능한 경우 다른 참가 가능한 Pawn이 역할을 채울 수 있습니다.

## 확장 API

다른 모드는 RitualGroupLister와 RitualGroup의 하위 클래스를 구현해 의식 시스템 기반 행사를 자동 행사 그룹으로 추가할 수 있습니다. RitualGroupLister 하위 클래스는 자동으로 검색되므로 별도의 클래스 등록이 필요하지 않습니다.

RitualGroupLister는 하나 이상의 그룹을 등록하고 그룹에서 사용하는 건물 Def를 제공합니다.

    public abstract class RitualGroupLister
    {
        public abstract bool IsSkipped { get; }
        public abstract IEnumerable<RitualGroup> GetGroups();
        public abstract IEnumerable<ThingDef> GetBuildingDefs();
    }

RitualGroup은 화면에서 함께 표시되는 행사 그룹을 나타냅니다.

    public abstract class RitualGroup
    {
        public RitualGroup(RitualGroupLister lister) { /* 소유 lister 보관 */ }

        public abstract int Priority { get; }
        public abstract string Label { get; }
        public abstract Texture2D Icon { get; }
        public abstract Color Color { get; }

        public abstract IEnumerable<Ritual> GetVisibleRituals();
        public abstract IEnumerable<Ritual> GetAllRituals();

        public virtual bool ValidateSpot(TargetInfo target, Precept_Ritual ritual)
        {
            return false; // 그룹에 맞는 장소 검증으로 재정의합니다.
        }
    }

- IsSkipped는 현재 게임에서 해당 lister를 사용할지 결정합니다.
- GetGroups는 등록할 그룹 목록을 반환합니다.
- GetBuildingDefs는 그룹에서 사용하는 건물 Def를 반환합니다.
- Priority는 그룹 정렬 순서를 결정합니다.
- Label, Icon, Color는 그룹의 표시 정보를 정의합니다.
- GetVisibleRituals는 UI에 표시할 행사, GetAllRituals는 그룹이 관리하는 전체 행사를 반환합니다.
- ValidateSpot은 선택한 대상에서 행사를 진행할 수 있는지 검사합니다. 별도 장소 규칙이 필요하면 재정의합니다.

확장 클래스의 생성자는 선택적이거나 일부 데이터가 없는 Def를 고려해야 합니다. 일부 ThingDef에는 thingClass가 없을 수 있으므로 해당 멤버에 접근하기 전에 null 검사를 해야 합니다. 제3자 lister의 생성이 실패하면 오류를 기록하고 해당 lister만 건너뛰어 다른 그룹의 로딩을 유지합니다.

## 원본 프로젝트 및 유지보수

이 저장소는 WooLyung의 원본 Do The Rituals Yourselves를 바탕으로 Lilly가 RimWorld 1.7용으로 유지·수정합니다. 원작자의 MIT 라이선스와 저작권 고지는 [LICENSE](LICENSE)에 보존되어 있습니다.

- 원작자: **Woolyung (WooLyung)**
- 원본 소스: [WooLyung/DoTheRitualsYourselves](https://github.com/WooLyung/DoTheRitualsYourselves)
- 유지보수 소스: [RimWorldLilly/DoTheRitualsYourselves](https://github.com/RimWorldLilly/DoTheRitualsYourselves)

## 라이선스 및 링크

이 프로젝트는 MIT License로 배포됩니다. 자세한 내용은 [LICENSE](LICENSE)를 확인하세요.

- [Steam 창작마당](https://steamcommunity.com/sharedfiles/filedetails/?id=3511385838)
- [소스 저장소](https://github.com/RimWorldLilly/DoTheRitualsYourselves)
- 원본 프로젝트: [WooLyung/DoTheRitualsYourselves](https://github.com/WooLyung/DoTheRitualsYourselves)
