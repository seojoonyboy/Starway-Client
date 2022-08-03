## 설명

스타웨이 김호중 클라이언트 소스. 해당 소스는 Unity Engine으로 제작되었으며, C# 기반으로 합니다.

## 환경

  - Unity 2021.2.16f1 LTS
  - SVN 버전 관리 -> Git 이전
  - (Origin SVN Repository : svn://snowballsnas.local/SB_ArtistarPuzzle)

## 버전 관리
  - 주요 브랜치 2개는 항상 유지됩니다.
    - master (main)
    - develop
      + develop/버전
      + 예) develop/1.0.1.4 데브 빌드 1.0.1 의 4번째 빌드

  - 보조 브랜치
    - feature : 새로운 기능을 추가할 때
      + feature/주제
      + 예) feature/addPassEvent 패스이벤트 시스템을 추가하는 feature 브랜치
    - release : 배포용 빌드 (안정성 검증이 어느정도 끝난 브랜치)
      + release/버전
      + 예) release/1.0.2 릴리즈용 빌드 1.0.2
    - hotfix : 긴급 수정 (버그 수정)
      + /세부 내용
      + 예) hotfix/issue03 깃헙 이슈 3번에 대한 긴급 수정

## 패턴
MVP 패턴

  - Model (GameStorage.cs)
  - View ({...}View.cs)
  - Presenter ({...}Controller.cs)

Observer 패턴

## 코드 컨벤션

  - 들여쓰기 : space와 tab을 섞어서 사용하지 않는다. (tap = space * 4)
  - 명명 규칙 : 카멜 케이스
  - 전역 변수 : 앞에 this를 붙인다. (예 : this.mainTexture)
