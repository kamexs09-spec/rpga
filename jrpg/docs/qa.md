# 시연판 0.1 검증 기록

## 실행 환경

Windows x64, Unity 6000.7.1f1. 에디터 배치 빌드가 정상 종료했다. 실제 플레이어에서 확인 모드 `Miren.exe -miren-check`를 실행해 시작 화면과 전투, 4인 연계 공격의 렌더링을 검사했다. 이 옵션은 저장을 비활성화하고 임시 캐시에 화면을 저장한 뒤 자동 종료한다. 화면을 숨긴 채 실행하면 그래픽 장치에서 프레임이 생략될 수 있다. 별도 Windows Forms 시연판도 Roslyn으로 컴파일했다.

## 보통 난이도 조정

직업 변경과 장비 없이 8명 중 4명을 고른 70개 조합을 비교했다. 매번 ‘힘껏 치기’를 쓰고 MP가 모자랄 때만 일반 공격을 한다. 마지막 보스의 변경 전 승률은 54/70이었다. 적 HP를 196, 298, 376으로 단계화하고 중간 및 최종 보스의 공격력과 흡수량을 낮췄다.

| 전투 | 조정 후 승리 | 평균 라운드 | 종료 시 파티 체력 | 최초 네 명의 라운드 |
| --- | ---: | ---: | ---: | ---: |
| 침수된 파수기 | 70/70 | 2.01 | 92.3% | 2 |
| 산성의 괴수 | 70/70 | 3.14 | 70.8% | 3 |
| 카시르 | 70/70 | 4.19 | 55.5% | 4 |

초보자의 같은 기본 기술을 반복해도 진행할 수 있게 맞췄다. 일반 공격만 쓰면 보통 최종전은 57/70이다. 쉬움은 일반 공격만으로 전투마다 70/70을 통과했다. 어려움 최종전에서는 일반 공격 25/70, 기본 기술 우선 69/70이었다. 하위 직업이나 특정 출전 인원을 강제하지 않는 설계다.

## 재현할 검사

- `Tests/Balance.cs`는 70개 조합 × 3개 적 × 3개 전략 × 3개 난이도, 총 1,890건을 실행한다. 세 번째 전략은 초보자를 숙련한 상태로 가장 큰 합격기를 우선한다. 가능한 합격기가 없으면 기본 기술을 선택한다.
- `Tests/BattleTests.cs`는 직업·계승·특기·합격기·전멸 등 규칙과 별도로 210건의 전투를 확인한다.
- `Tests/JourneyTests.cs`는 같은 C# 게임 로직을 사용해 타이틀에서 엔딩까지 세 난이도를 각각 진행한다. 수문 실패와 복구, 시대 이동, 8명 합류 및 교대, 전직, 모의 전투, 장비 8개, 저장과 재개, 엔딩 이후 귀환을 검사한다. 그래픽 장치 대신 테스트용 캔버스에서 버튼 좌표에 입력한다.
- 배경음악 2종과 효과음 9종은 세 가지 샘플레이트에서 합성 샘플의 수치 범위를 확인했다. 음향 믹싱과 실제 난이도 체감은 플레이 피드백이 필요하다.

프로젝트 폴더에서 Rider에 포함된 Roslyn으로 실행하는 PowerShell 예시다.

```powershell
$csc = Get-ChildItem -File -Path "$env:ProgramFiles\JetBrains\JetBrains Rider*\tools\MSBuild\Current\Bin\Roslyn\csc.exe" | Select-Object -First 1 -ExpandProperty FullName
$scripts = Get-ChildItem -Path Assets\Scripts\*.cs | Where-Object Name -ne 'ChronicleHost.cs' | Select-Object -ExpandProperty FullName
foreach ($name in 'Balance','BattleTests','JourneyTests','SpriteTests','CommandTests','EquipmentTests','InventoryTests','MarketTests','TownTests','CoastTests','FieldBattleTests','RegionTests','GrowthTests','SquadTests') {
    $output = Join-Path $env:TEMP "Miren$name.exe"
    & $csc /nologo /codepage:65001 /langversion:7.3 /target:exe "/out:$output" @scripts "Tests\$name.cs"
    if ($LASTEXITCODE -ne 0) { throw "Compile failed $name" }
    & $output
    if ($LASTEXITCODE -ne 0) { throw "Test failed $name" }
}
```

시연판의 정해진 조합을 자동으로 검증한 결과다. 12장 전체를 완성한 뒤 초회 플레이 시간을 측정하고 구간별 재도전 비율을 따로 비교해야 한다.

## 2026-12-29 재검사

기존 세 검사와 SpriteTests를 통과했다. 9명 × 5동작 × 8프레임 및 보스 3종 × 3동작 × 8프레임을 두 번씩 그려 캐시 재사용을 포함한 864건의 구간 시작과 종료, 좌표, 팔레트를 확인했다. Windows 시연판 빌드와 오프스크린 캡처 3종 성공. Unity 전용 셰이더의 사용자 작성 HLSL 함수 3개는 Windows D3DCompile 호환 모드에서 Unity 내장 변수 및 구조체를 대체해 검사했다. 실제 Unity 렌더 검증과 구분한다.

Unity 6000.7.1f1 Windows x64 빌드와 -miren-check 표시 창 검사 종료 코드 0. 1280×720 캡처 [타이틀](unity-title.png) · [전투](unity-battle.png) · [합격기](unity-combo.png). 숨긴 창은 프레임을 얻지 못했다. GPU 프로파일링 및 품질별 비교는 남아 있다.

## 2차 통합 검사

6개 검사 정상 종료. CommandTests에서 6개 메뉴와 취소, 8명 전직 후 숙련 마법 유지, 도주 난수 0.5 실패와 0.499 성공, 파티 재시도 잠금, 다음 라운드 해제, 필수 전투 차단을 확인했다. EquipmentTests에서 5부위, 능력치, 전용 장비 8종, UI와 자동 저장, 구버전 이전을 확인했다. 전체 진행 3개 난이도, 밸런스 시뮬레이션, 전투 규칙, 스프라이트 검사도 재실행했다.

Unity 에디터와 Windows판 빌드 및 -miren-check 8장 캡처 성공. 전투 30프레임 예열 후 120프레임 평균 경과시간은 1280×720에서 품질 0과 5가 각각 13.34ms, 1920×1080에서 각각 13.91ms였다. 품질 0은 수직 동기화 0, 품질 5는 1이다. 전체 프레임 간격이며 GPU 단독 비용이나 최적화 전후 차이는 측정하지 않았다.

## 3차 통합 검사

Unity Windows와 별도 Windows판 빌드 성공. Unity -miren-check 1280×720 검사 종료 0. [미렌항](stage3-harbor.png) · [가방](stage3-bag.png) · [전투 품목](stage3-items.png) · [대상](stage3-target.png).

7개 검사 정상 종료. InventoryTests는 수량, 저장값 검증, 최대치와 부활 조건, 무효 대상 시 행동 보존을 확인한다. JourneyTests는 경계 이동, 시계탑 잠금, 단일 보급, 위치 복귀, 구출 신호, 대상 취소, 소모 저장, 640년 재방문 및 난이도 3종의 엔딩을 확인했다. SpriteTests는 걷기를 포함해 1,008건 통과했다.

## 미렌항 4차 통합 검사

9종 통과. MarketTests는 거래 비용, 보유 한도, 장착 중 판매 거부, 장신구 위치와 캐릭터별 소유, 저장·복원을 확인한다. TownTests는 MIREN-3 불러오기, 의뢰 거절과 수락, 중간 저장 및 보상 중복 방지, 다섯 시대 재방문과 대사, 잘못된 구역 거부를 확인한다. JourneyTests에서 시계탑 내부를 거쳐 3개 난이도로 엔딩까지 진행했다. 주민 접근 위치 보정 후 TownTests와 JourneyTests를 재실행했다. Unity와 별도 Windows판 빌드 성공. Unity -miren-check 종료 코드 0, 1280×720 캡처는 art.md 참조.

## 2026-12-30 5차

자동 검사 11종 정상 종료. FieldBattleTests에서 3·4명과 난이도별 대상, 턴, 도주를 확인했다. CoastTests에서 이전 저장 이전, 골목 이동과 충돌, 카메라 클릭 변환, 승리 보상, 도주 무보상, 재등장과 해안 좌표 복귀를 확인했다. JourneyTests의 난이도 3종 엔딩 확인. Unity 6000.7.1f1 Windows 빌드와 Preview 빌드 성공. Unity -miren-check 종료 코드 0. 새 캡처는 art.md 참조. 드롭 확률은 설정값이며 실측 통계는 내지 않았다.

## 6차 통합 검사

14개 검사 정상 종료. RegionTests에서 지역과 시대 조합 25개·지점 75개의 타이머, 필드 표지 이동, Tab과 클릭 대상 선택, 출전 경험치와 희귀 장비 저장, MIREN-5 이전을 검사했다. GrowthTests는 승급과 99레벨 상한, 장비 효과·소유를 확인한다. SquadTests는 광역 피해, 대상별 시간 정지, 적별 행동과 속성·흡혈을 확인한다. 필드 표시 보정 후 RegionTests, JourneyTests, CoastTests를 다시 통과했다. 두 Windows판 빌드와 Unity -miren-check 성공. 장비와 레벨업 캡처는 검사 전용 진행 상태로 생성했다. 전체 드롭 확률과 고레벨 난이도는 장기 플레이로 검증하지 않았다.
