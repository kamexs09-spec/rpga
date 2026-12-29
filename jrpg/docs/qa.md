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
foreach ($name in 'Balance','BattleTests','JourneyTests') {
    $output = Join-Path $env:TEMP "Miren$name.exe"
    & $csc /nologo /codepage:65001 /langversion:7.3 /target:exe "/out:$output" @scripts "Tests\$name.cs"
    if ($LASTEXITCODE -ne 0) { throw "Compile failed $name" }
    & $output
    if ($LASTEXITCODE -ne 0) { throw "Test failed $name" }
}
```

시연판의 정해진 조합을 자동으로 검증한 결과다. 12장 전체를 완성한 뒤 초회 플레이 시간을 측정하고 구간별 재도전 비율을 따로 비교해야 한다.
