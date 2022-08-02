## 설명

스타웨이 김호중 클라이언트 소스. 해당 소스는 Unity Engine으로 제작되었으며, C# 기반으로 합니다.

## 환경

  - Unity 2021.2.16f1 LTS
  - SVN 버전 관리 -> Git 이전
  - (Origin SVN Repository : svn://snowballsnas.local/SB_ArtistarPuzzle)

## 버전 관리 (구조)
  - 작성 예정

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
