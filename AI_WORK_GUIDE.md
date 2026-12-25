# Do The Rituals Yourselves — AI 작업 가이드

[공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

## 프로젝트 정보

- 저장소: https://github.com/RimWorldLilly/DoTheRitualsYourselves
- 모드 이름: Do The Rituals Yourselves
- PackageId: **Lilly.DoTheRitualsYourselves**
- 지원 게임 버전: RimWorld 1.7만 지원
- 빌드 도구: .NET SDK 10
- 대상 프레임워크: **net10.0**
- 프로젝트: **Source/DoTheRitualsYourselves/DoTheRitualsYourselves/DoTheRitualsYourselves.csproj**
- 빌드 진입점: 저장소 루트 **Build.bat**
- 산출물: **Assemblies/DoTheRitualsYourselves.dll**
- 언어: English, Korean
- 원작자: Woolyung (WooLyung). 이 저장소는 Lilly가 유지·수정하는 RimWorld 1.7 포크다.
- 원본 저장소: https://github.com/WooLyung/DoTheRitualsYourselves
- 라이선스: MIT. Woolyung Lee의 원본 저작권 고지와 LICENSE 원문을 보존하고, Lilly의 수정·유지보수 고지를 함께 둔다.

## 모드 식별자 및 원작 크레딧

- About의 PackageId는 `Lilly.DoTheRitualsYourselves`다. 원본 `Woolyung.DoTheRitualsYourselves`와 별개의 모드 식별자다.
- PackageId 변경은 기존 세이브의 저장된 모드 목록에서 원본 ID를 새 ID와 동일하게 취급하지 않으므로, 기존 저장 게임의 모드 목록 경고/누락 표시가 발생할 수 있다.
- `About/PublishedFileId.txt`는 원래 Workshop 항목 `3511385838`을 유지한다.
- About author는 Lilly와 원작자 Woolyung을 함께 표시한다. 원본 MIT 라이선스와 원저작권 고지를 삭제하거나 교체하지 않는다.
- 모드 아이콘 리소스는 `Textures/Lilly_64.png`, About의 `modIconPath` 값은 확장자와 경로를 제외한 `Lilly_64`다.

## 주요 폴더 구조

- About/About.xml: 모드 메타데이터, PackageId, 1.7 지원 표기 및 설명.
- About/Preview.png: 창작마당 미리보기 이미지.
- Assemblies/: 빌드된 모드 DLL.
- Defs/MainButtonDefs/: 행사 메인 탭 정의.
- Languages/English/, Languages/Korean (한국어)/: 게임 내 번역.
- Source/DoTheRitualsYourselves/: 솔루션.
- Source/DoTheRitualsYourselves/DoTheRitualsYourselves/: 실제 C# 프로젝트와 코드.
- Build.bat: 1.7 게임 DLL, UnityStubs, Harmony 3.0 DLL 존재 여부 확인 후 Release 빌드.
- .github/workflows/build.yml: .NET SDK 10 및 RimWorldModBase 참조 DLL을 사용하는 CI 빌드.

버전별 1.5/, 1.6/, 1.7/ 폴더 구조를 다시 만들지 않는다. 모드 루트 자체가 RimWorld 1.7 파일 구조다.

## 기능 구현 위치

- Core/DoTheRitualsYourselvesMod.cs: Verse.Mod 진입점, Mod Settings 초기화 및 모드 옵션 UI.
- Core/DoTheRitualsYourselvesSettings.cs: 자동 시작 기본값 옵션의 ModSettings 저장.
- Core/RitualStarter.cs: 의식 시작 가능 여부, 참가자 배정 및 예상 품질 계산.
- Lister/RitualLister.cs: RitualGroupLister 하위 클래스를 Reflection으로 검색하고 그룹을 등록한다.
- Lister/GroupLister/ColonyRitualGroupLister.cs: 정착지 의식 그룹에 속하는 건물 Def 검색.
- Lister/GroupLister/IdeoRitualGroupLister.cs: 이념별 의식 그룹 등록.
- Lister/Group/ColonyRitualGroup.cs, IdeoRitualGroup.cs: 의식 그룹 구현.
- Lister/Rituals/Ritual.cs: 의식 메타데이터, 정책 및 시작 처리의 공통 래퍼.
- Lister/Rituals/AbilityRitual.cs, ManualIdRitual.cs: 기본 의식으로 직접 표현되지 않는 의식 유형의 래퍼.
- RitualPolicies/: 상시 및 편집 가능한 행사 정책과 참여 조건 검사.
- ExtraData/RitualExtraData.cs: 행사별 자동 실행, 정책, 장소, 역할 설정 데이터. 새로 생성되거나 저장값이 없는 행사에는 모드 옵션의 자동 시작 기본값을 적용하며, 이미 저장된 행사별 값은 보존한다.
- WorldComponents/WorldComponent_AutoRituals.cs: 월드 틱 중 자동 시작 검사 및 행사별 상태 저장.
- WorldComponents/WorldComponent_RitualPolicy.cs: 사용자 정책 목록과 ID 저장.
- Windows/MainTabWindow_AutoRituals.cs: 행사 그룹/목록, 즉시 시작, 자동 시작, 정책, 장소, 역할 UI.
- Windows/Dialog_EditRitualPolicy.cs: 정책 편집 UI.
- Windows/Dialog_AssignRole.cs: 역할별 Pawn 우선순위 UI.
- Languages/: 게임 내 UI 및 메시지 번역.

## 확장 API 및 주의사항

다른 모드는 RitualGroupLister와 RitualGroup을 상속해 행사 그룹을 추가할 수 있다. RitualLister는 AllSubclasses()로 lister 유형을 자동 검색한다.

- 확장 클래스 생성자는 DefDatabase의 모든 ThingDef가 유효한 클래스 타입을 가진다고 가정하면 안 된다.
- ThingDef.thingClass는 null일 수 있다. 클래스 계층 검사 전에 반드시 null을 확인한다.
- 현재 ColonyRitualGroupLister.IsColonyRitualBuilding은 thingClass 존재 여부를 확인한 뒤 Building_Throne 상속 관계를 검사한다.
- lister 인스턴스는 종류별로 독립 생성한다. 한 확장 클래스의 생성 예외가 나머지 그룹의 로딩을 중단하지 않도록 RitualLister에서 개별 예외 처리와 로그를 유지한다.
- 새 확장 유형을 추가할 때 공개 API, 호출 순서, 그룹 우선순위, 건물 Def 목록과 대상 검증을 함께 검토한다.
- 다른 모드에 대한 Assembly 참조나 필수 의존성을 임의로 추가하지 않는다.

## 빌드 및 참조

프로젝트 참조는 RimWorldModBase의 1.7 기준을 따른다.

- Assembly-CSharp.dll: RimWorld 설치 루트.
- UnityStubs.dll: RimWorld 설치 루트.
- 0Harmony.dll: Steam Workshop Harmony 3.0, 2009463077/1.7/Assemblies/.
- RimWorldWin64_Data/Managed/Assembly-CSharp.dll을 사용하지 않는다.
- 근거 없이 UnityEngine.CoreModule.dll을 추가하지 않는다.
- 개인 PC의 드라이브 문자나 절대경로를 프로젝트에 넣지 않는다.
- Build.bat은 모드 루트 기준 상대경로를 사전 검사하며, csproj HintPath는 프로젝트 디렉터리 기준으로 계산한다. Build.bat에서 상대경로 속성을 그대로 MSBuild에 넘기지 않는다.

GitHub Actions는 RimWorldLilly/RimWorldModBase/dll에서 참조 DLL을 체크아웃해 빌드한다. 빌드 실패 또는 산출 DLL 누락 시 커밋하지 않는다. DLL 변경이 있을 때 About 버전과 CHANGELOG도 누적 커밋 수에 맞춰 함께 기록한다.

## 알려진 수정 이력 및 검증 상태

- 1.6 오류 로그에서 ColonyRitualGroupLister.IsColonyRitualBuilding 28행의 def.thingClass.IsSubclassOf(...)가 NullReferenceException을 일으키는 것을 확인했다. thingClass가 없는 Def를 처리하도록 수정했다.
- lister 인스턴스 생성 실패를 개별적으로 격리해 특정 확장 모드가 전체 RitualLister 초기화를 중단시키지 않도록 했다.
- 현재 작업 실행 환경에는 .NET SDK 10이 없어 로컬 컴파일을 실행할 수 없다. CI 결과와 게임 실행 테스트 결과를 확인된 사실로 구분해 기록한다.

## 작업 완료 시

- 코드 변경과 연관된 XML, 번역, About 및 양 언어 README를 함께 확인한다.
- 버전 및 CHANGELOG 규칙은 RimWorldModBase의 rimworld-release-management 스킬을 따른다.
- 구현, 컴파일, 게임 내 실행, UI 테스트를 서로 구분해 보고한다.
