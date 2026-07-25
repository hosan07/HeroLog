# HERO LOG

Unity 6000.3.19f1 기반의 세로형 모바일 방치 RPG 프로젝트입니다.

## 개발 환경

- Unity 6000.3.19f1
- Universal Render Pipeline 2D
- Android / iOS
- 기준 해상도 390×844

## 프로젝트 열기

Unity Hub에서 이 저장소의 루트 폴더를 선택하고 Unity 6000.3.19f1로 엽니다.

## 현재 실행 씬

- `Assets/_Project/HeroLog/Scenes/HeroLogMain.unity`
- Play를 누르면 전진형 배경과 오른쪽 몬스터 조우 방식의 자동전투가 실행됩니다.
- 궁수 1인 파티로 시작하며, 전투로 120 골드를 모아 전사를 구매할 수 있습니다.
- 전사 구매 시 필드에 즉시 합류하고 파티 전투력과 실제 공격 피해량이 함께 상승합니다.
- `GROW` 탭에서는 보유한 궁수·전사의 레벨과 개별 스탯을 따로 성장시킬 수 있습니다.
- 레벨업 결과는 개별·파티 전투력과 실제 공격 피해량에 즉시 반영됩니다.

## 테스트

Unity 메뉴에서 `HERO LOG > Tests > Run EditMode Tests`를 실행합니다.

현재 자동전투, 오른쪽 몬스터 생명주기, 동적 파티 공격력,
직업 순차 해금·구매·즉시 배치, 모험가별 독립 성장을 검증하는
EditMode 테스트 26개가 있습니다.

## Git에 포함하지 않는 항목

`Library`, `Temp`, `Logs`, `Build`, 로컬 IDE 설정, 서명 키와 인증 정보는 저장소에 포함하지 않습니다.
