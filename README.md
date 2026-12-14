# Prism · 구름 위의 수정 정원 · Nocturne / Starlight

A first-person walk through floating crystal gardens, built with Unity 6000.7.0f1 and URP. Open the repository root in Unity Hub, let the packages resolve, open `Assets/Scenes/Prism.unity` and press Play. Click to capture the mouse. Use WASD to walk, 6 to visit the meadow and M to summon meteors.

![별빛 꽃밭에서 올려다본 오로라와 별똥별](docs/night.png)

## 웹에서 플레이하기 · Play in your browser

[**Prism Starlight 열기 ↗**](https://solus9403.github.io/Prism-Starlight/)

WebGL 2와 하드웨어 가속을 지원하는 데스크톱 브라우저에서 **정원 들어가기**를 선택하세요. 로딩 후 화면을 클릭하면 시점을 돌릴 수 있습니다. 조작에는 마우스와 키보드가 필요합니다. Esc로 마우스 잠금을 풀면 조작법과 전체 화면 버튼을 사용할 수 있습니다.

### 로컬에서 웹 버전 실행하기

저장소 루트에서 아래 명령을 실행하고 [로컬 플레이어](http://127.0.0.1:8319/)를 여세요. 브라우저의 파일 접근 제한 때문에 HTML 파일을 직접 여는 방식은 지원하지 않습니다.

```sh
python3 -m http.server 8319 --bind 127.0.0.1 --directory docs
```

### 웹 빌드 다시 만들기

1. Unity Hub에서 6000.7.0f1의 Web Build Support 모듈을 설치합니다.
2. Unity의 File → Build Profiles에서 Web으로 전환한 다음 Prism → Build for GitHub Pages를 선택합니다.
3. 빌드 스크립트는 `Builds/Starlight`에서 빌드한 후 파일을 `docs/Build`로 복사합니다. 웹 화면의 소스는 `docs/index.html`과 `docs/player.js`입니다.
4. `python3 Tools/check_web.py`로 압축 파일과 WebAssembly 헤더를 검사한 후 로컬 브라우저에서 실행합니다.
5. 확인 후 변경 사항을 main에 커밋합니다. 이 저장소는 `docs` 내용을 `gh-pages` 브랜치 루트에 게시합니다. 원격 저장소에 쓰기 권한이 있는 관리자는 `git subtree push --prefix docs origin gh-pages`로 반영할 수 있습니다.

## Unity에서 실행하기

이 저장소를 복제하거나 Code → Download ZIP으로 내려받아 압축을 풀어 주세요. Unity 6000.7.0f1에서 제작하고 macOS에서 테스트했습니다.

Unity Hub에서 이 폴더를 열고 `Assets/Scenes/Prism.unity`를 선택한 뒤 Play를 누르세요. 첫 화면은 1인칭입니다. Game 화면을 클릭하면 마우스가 고정됩니다. Mac 앱은 별도 빌드가 필요합니다.

| 조작 | 기능 |
|---|---|
| W A S D 또는 방향키 | 이동 |
| 마우스 | 둘러보기 |
| 왼쪽 Shift | 달리기 |
| Space | 점프 |
| H | 걷기 흔들림과 달리기 화각 변화 켜기 또는 끄기 |
| F | 맥 앱에서 자동 렌더링 해상도와 원본 해상도 전환 |
| V | 전체 전망과 현재 위치 전환 |
| R | 처음 섬으로 복귀 |
| 1 ~ 7 | 출발섬, 정자, 회랑, 자수정 동굴, 협곡 중간섬, 별빛 꽃밭, 천구의 전망대로 이동 |
| M | 바라보는 방향에 유성우 추가 |
| Esc | 마우스 해제 |

앞쪽 발판을 따라 계단을 오르면 정자입니다. 정자를 지나 오른쪽 뒤의 넓은 계단을 오르면 회랑에 닿습니다. 정자에서 왼쪽 난간이 열린 곳으로 가면 수정섬으로 건너갈 수 있습니다. 떨어지면 마지막으로 기록된 지점에서 다시 시작합니다.

## 밤의 탐방로

회랑 뒤로 나가 떠 있는 발판을 따라가세요. 자수정 동굴을 통과하고 수정 절벽 사이로 난 협곡을 건너면 별빛 꽃밭이 펼쳐집니다. 꽃밭 오른쪽 길 끝에는 천구의가 회전하는 원형 전망대가 있습니다. 기존 발판 14개에 새 구간 21개가 더해졌습니다.

시간대는 밤으로 고정했습니다. 오로라와 별빛은 천천히 움직이며, 은하수 주변에는 별이 더 빽빽하게 보입니다. 별똥별은 45~90초 사이의 무작위 간격으로 한 번에 하나씩 지나갑니다. 수동 유성우를 실행하면 다음 별똥별까지의 대기 시간이 다시 시작됩니다. **6**으로 꽃밭에 간 다음 **M**을 누르면 바로 앞 하늘에 별똥별이 쏟아집니다. 지형 생성은 `Assets/Art/Editor/Beyond.cs`, 유성우의 모양과 재생은 `Assets/Art/Meteors.shader`와 `Assets/Art/Nightfall.cs`에서 수정할 수 있습니다.

## 수정 정원의 세부 표현

1. 입구와 서쪽 다리에는 각각 일곱 개의 발판이 있습니다. 가운데에 멈춰 옆을 보면 옆 발판과의 높이 차가 바뀝니다. 장식과 충돌체가 발판에 함께 묶여 있습니다. Tide가 발판 위 캐릭터의 위치도 옮깁니다. 입구 쪽은 최대 약 10cm, 서쪽은 약 15cm씩 위아래로 움직입니다.
2. 회랑 앞에서 기둥 옆으로 돌아보세요. 대리석의 광물 무늬, 잔결, 광택과 금속 테두리가 다른 각도에서 드러납니다. Alabaster는 2048×2048 선형 텍스처입니다. 빨강은 석재 무늬, 초록은 거칠기, 파랑과 알파는 표면 기울기입니다. Stonework.cs에서 생성하며 기존 자산을 재사용합니다.
3. 정자와 회랑에는 각 공간에서 촬영한 큐브맵 Rotunda와 Arcade를 씁니다. 반사 방향과 반짝임은 시선과 광원에 따라 실시간으로 달라집니다. 큐브맵은 장면을 생성할 때 촬영하므로 움직이는 사물의 위치와 시차까지 실시간으로 따라가지는 않습니다.
4. Visitor의 Skylight에서 주광 방향과 변동 폭을 조절할 수 있습니다. Arc를 0으로 두면 빛 방향이 고정됩니다. 섬 아래 구름은 하늘 셰이더의 운해와 낮은 고도의 구름 덩어리를 조합했습니다.

## 공간과 반응 살펴보기

- 첫 섬의 양쪽 등불 사이를 지나 징검다리로 가세요. 발밑의 수정 발판이 가까워지면 밝은 파동이 생깁니다.
- 꽃 가까이 걸어가면 잎이 옆으로 눕고 빛 입자가 흩어집니다. 정자 안과 회랑에서 매달린 등불은 바람과 지나가는 사람의 속도에 반응합니다.
- 서쪽 수정섬으로 건너가며 옆을 바라보면 가까운 구름과 먼 섬의 상대 위치 변화를 볼 수 있습니다. 먼 하늘은 높이가 다른 두 층으로, 섬 주변의 구름은 22개의 독립적인 공간 안에서 밀도를 계산해 그립니다.
- 바닥의 건축물 그림자는 생성 시 계산한 고정 조명 지도입니다. 구름 그림자와 발밑의 음영은 실시간으로 움직입니다. 등불의 진동에 따른 그림자 변화까지 계산하지는 않습니다.

## 시점과 그래픽 조정

Visitor의 Stroll 컴포넌트에서 눈높이(1.64m), 보행 속도(1.85m/s), 달리기 속도(4.35m/s), 흔들림 강도와 마우스 감도를 조절합니다. H를 눌러도 계단 높이 보정은 유지됩니다.

Dusk Volume Profile에서 Bloom과 색 대비를 조정할 수 있습니다. Moonstone은 URP Opaque Texture를 이용해 불투명 배경을 굴절하므로 투명체끼리의 다중 굴절은 표현하지 않습니다. 등불의 빛 번짐과 바닥 반사는 셰이더로 연출했습니다. 프로젝트에서 생성 코드를 수정한다면 먼저 장면을 복제하고 저장하세요.

## 다음 이미지로 작업할 때

1 Unity 단위를 약 1m로 두었습니다. 정자 중심이 원점이며 회랑은 +Z, 수정섬은 -X 쪽입니다. 원본에 보이지 않는 방향과 높이는 추정했습니다. 먼 배경의 섬에는 보행용 바닥이 없습니다.

- `Assets/Art/Editor/Garden.cs`의 World, Pavilion, Hall에서 배치와 형태를 변경합니다.
- `Assets/Art/Prism.shader`에서 하늘, 유리, 바닥과 비눗방울을 조정합니다.
- `Assets/Art/Stroll.cs`에서 카메라와 이동 속도를 변경합니다.
- `Assets/Isles`에는 생성된 메시와 머티리얼이 있습니다. 같은 구역의 장식은 하나의 메시로 묶었습니다.
- Unity 메뉴의 Prism → Rebuild Garden은 생성된 장면과 메시를 덮어씁니다. 수동 편집본은 별도 이름으로 저장한 뒤 사용하세요.


## 이전 Nocturne 버전의 렌더링 측정

Unity 6000.7.0f1, Metal, Radeon Pro 560X. 1280×720 에디터 배치 모드에서 경로별 20회 준비 렌더링 후 120개 지점의 카메라 렌더링과 동기식 1픽셀 읽기 시간을 측정했습니다. 전체 삼각형 수는 385,240개입니다.

| 경로 | 중앙값(ms) | 95백분위(ms) |
|---|---:|---:|
| 기존 구역 | 14.97 | 17.82 |
| 확장 구역 | 9.28 | 17.28 |

전체 삼각형 수는 배치된 MeshFilter에 연결된 메시를 모두 합산한 값입니다. 측정 결과는 이 컴퓨터의 에디터 렌더링 비용이며 실제 플레이 중 FPS와 다릅니다. 시스템 부하와 측정 시점에 따라 편차가 있습니다. 측정 코드는 Assets/Art/Editor/Measure.cs에 있습니다.

맥 앱에서는 수직 동기화와 자동 해상도 조정이 기본입니다. 화면 부하에 맞춰 렌더링 배율을 58~100% 범위에서 조정합니다. F로 자동 조정을 끄면 더 선명하게 볼 수 있지만 프레임이 느려질 수 있습니다.


## License

The original project code and shaders in `Assets/Art`, the procedurally generated artwork in `Assets/Isles`, the original scene content, and the web page source (index.html and player.js), build tools, documentation and preview are available under the [MIT License](LICENSE). Unity runtime components bundled in the web build, template content and third-party packages retain their own licenses. See `Packages/manifest.json` for dependencies.

직접 제작한 코드, 셰이더, 절차적으로 생성한 리소스, 창작 장면과 문서에는 MIT 라이선스를 적용합니다. Unity 엔진과 템플릿, 외부 패키지에는 각각의 라이선스가 적용됩니다.
