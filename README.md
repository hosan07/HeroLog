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
- Play를 누르면 v001 배경·궁수·슬라임을 사용한 자동전투 프로토타입이 실행됩니다.
- 궁수가 자동 공격하고 슬라임 체력, 웨이브, 골드가 갱신됩니다.

## 테스트

Unity 메뉴에서 `HERO LOG > Tests > Run EditMode Tests`를 실행합니다.

현재 자동전투 시간 누적, 몬스터 처치, 스테이지 진행, 잘못된 시간 입력을 검증하는 EditMode 테스트 4개가 있습니다.

## Git에 포함하지 않는 항목

`Library`, `Temp`, `Logs`, `Build`, 로컬 IDE 설정, 서명 키와 인증 정보는 저장소에 포함하지 않습니다.
