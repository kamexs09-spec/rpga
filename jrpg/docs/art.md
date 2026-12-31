# 그래픽 제작 기록

시연판 배경은 내장 image_gen 도구로 제작한 독자적인 세계다. Harbor를 직접 생성한 뒤 Morning, Highlands, Midnight, Origins, Arcana 제작에 참조했다. Atlas는 별도로 생성했다. 캐릭터와 적, 비행선은 Actors.cs와 EnemyArt.cs의 픽셀 데이터로 그린다. 기술 연출은 CombatView.cs에서 처리한다.

## Unity 플레이어 캡처

[시작 화면](title.png) · [전투](battle.png) · [4인 합격기](combo.png)

캡처용 전투는 합격기를 확인하려고 첫 전투에서 이미 초보자를 숙련한 상태를 사용한다. 일반 플레이에서는 초보자로 승리한 뒤 연계가 열린다.

## 배경 원본과 생성 프롬프트

### [Harbor.png](../Assets/Resources/Harbor.png)

Production-ready side-view turn-based JRPG battle environment asset for an original Korean fantasy time-travel game. Extra wide landscape 16:9 fullscreen 2048x1152 composition, no borders, no text, no characters, no UI. A gorgeous HD-2D pixel-art diorama of a half-drowned medieval harbor at luminous blue twilight. Viewed mostly side-on with just a little elevation. In the background on the left third a beautiful gothic astronomical clock tower rising from a flooded city, glowing luminous warm gold clock face and perfectly readable hands, small lit amber windows, teal domed roofs and spires, intricate stone buttresses, distant steep peaks and pastel coral evening horizon under voluminous cobalt blue clouds, a thin crescent moon on right. Glittering reflections on deep turquoise water, drowned rooftops. At mid-distance right a curved stone arch of a broken viaduct over the water. In the bottom 45% across the ENTIRE WIDTH a broad, EMPTY, horizontal damp cobblestone quay for sprites to stand on, deep cool slate and navy tones in the shadows, beautiful tiny cyan and amber reflections. The floor runs horizontally from left to right. Do NOT put scenery, props, fences or anything in the middle of the playable floor. A few dark out of focus silhouetted blades of grass, flowers and moss in the extreme bottom corners only. Very atmospheric, wistful sense of adventure and mystery. High-end modern 2.5D pixel art RPG screenshot look, tangible hand-placed pixel clusters, intricate chunky pixel textures, crystal high-contrast highlights, soft cinematic lighting and ambient occlusion, tilt shift depth of field on the mountains. Not a photograph or digital painting. No people, no player, no monster, no interface, no logo.

### [Morning.png](../Assets/Resources/Morning.png)

Make a second environment for the same original HD-2D pixel-art time travel RPG. Keep the exact 16:9 camera, clock tower, sea, mountains, cobblestone floor as the reference. This is the restored, happy version, 20 years earlier in time. The flood has completely receded, the town is intact and healthy below the clock tower, it is a sunny early spring morning, airy turquoise-blue sky with bright puffy clouds, orange light from the right, upper town has banners in scarlet, cream sails of 2 small boats in the bay and a few birds, the aqueduct fully repaired. The playable large stone floor in the bottom 42% must be horizontal and empty, navy in shadow with a few little warm sun patches. Flower beds in extreme far bottom corners. Rich pixel art, tilt-shift depth, beautiful amber shafts of light. ONLY the environment. No people, no characters, no UI, no text.

### [Highlands.png](../Assets/Resources/Highlands.png)

A new background environment asset for the same original modern HD-2D pixel-art time travel fantasy RPG. Match reference pixel art quality only. Widescreen 16:9. On a ruined mountain citadel, long abandoned, high above a world which has been almost completely submerged in a catastrophic flood. A huge rusty ship anchor tied to broken battlements covered with moss at left. A huge rusty chain leads into water. A half sunken distant castle spire and dead black trees are all which remain in a vast ocean with a few snow-capped mountain peaks and a few birds visible above the water and dramatic shafts of light through colossal dark storm clouds. Haunting melancholy beautiful vivid cool sea green water and silver sky. The entire bottom 42% is a broad EMPTY horizontal dark mossy ancient flagstone tiled floor, viewed slightly from above, flat empty from left to right. A few small orange wildflowers in foreground corners only. No people, no characters, no monsters, no clocktower, no text, no UI. Intricate hand drawn chunky pixel-art clusters and cinematic lighting tilt shift depth.

### [Midnight.png](../Assets/Resources/Midnight.png)

New final dungeon environment for the same original modern HD-2D pixel-art time travel RPG, different environment, same quality as reference. Widescreen 16:9. Final boss arena at the thirteenth hour. A breathtaking surreal apocalyptic fantasy cathedral at the end of time. A vast UPSIDE DOWN OCEAN and inverted white city hanging like stalactites in the sky. Giant suspended concentric luminous astrolabe rings around a black eclipse wreathed in blazing golden light dead center above a distant broken staircase to nowhere. Broken arches towering at sides and stone fragments floating in mid air. Swirling purple, crimson and indigo cosmos. In the bottom 42% across the entire width a broad perfectly EMPTY dark side-view black marble floor inlaid with fine luminous golden lines, reflecting vivid purple and orange. Player sprites will stand there later. Layered depth, intricate artisan pixel clusters, glorious modern HD-2D pixel-art game screenshot, tilt shift and god rays. Dramatic and unmistakably final. No clock tower, no moon, no characters, no people, no monsters, no text, no UI, no frames.

### [Atlas.png](../Assets/Resources/Atlas.png)

Production game environment asset. Wide 16:9 full bleed overhead bird's eye airship travel world map screen for an original high-end pixel art HD-2D Japanese RPG. No labels, nothing written, NO text, no HUD, no player or flying vehicles. A single lush beautiful varied fantasy island continent surrounded by turquoise ocean and sapphire deep water. Ornate bustling port with one clocktower on southwestern shore at x=23% y=68%. In northwest at x=28% y=30% high rugged snowy mountains and a fortress. A vast royal ivory castle capital with brass domes and red roofs just right of centre at x=58%, y=48%. In southeast on an isolated small green island a single tall golden bell tower at x=77% y=74%. At far northeast x=81% y=21% a pulsing violet magical black hole and shattered cliffs. Tiny snaking trails, rivers, bonsai pine trees and golden fields, white wave crests. Charming miniature 3D diorama and rich sharp pixel textures with clustered highlights like a deluxe modern pixel role playing game. Bright sunny spring day with rays from the upper right, small soft white foreground clouds in corners only. A gameplay backdrop. No border, no numbers, no characters, no airship, no typography, no UI.

### [Origins.png](../Assets/Resources/Origins.png)

Create a new gameplay background in the same detailed HD-2D pixel-art fantasy RPG as the reference, same widescreen 16:9 aspect. Travel far into the prehistoric era. An empty stone clearing on an ancient jungle valley cliff, the first river of the continent, an enormous waterfall and wild tree ferns rising over the valley at sunrise. A few giant long-neck dinosaurs grazing very far away and pterosaurs in the distant sunlit sky, primitive stone monoliths around a sparkling natural spring, some distant thatched huts, torchlight, giant tropical foliage, mossy rocks. Ancient people have carved a single small bird glyph into a standing stone. No advanced buildings or technology. A gorgeous vibrant palette of emerald green golden ochre and cool turquoise. The bottom 42% is a horizontal EMPTY playable weathered stone and moss clearing in shade directly in front of the vista from left to right covering the entire foreground, no foreground objects except at extreme corners. No people, no player sprites, no foreground enemies, no text, no UI. Ornate chunky detailed pixel textures with gorgeous volumetric sunrays and tiny glowing spores.

### [Arcana.png](../Assets/Resources/Arcana.png)

Production-ready new gameplay background in the same original HD-2D pixel-art time travel fantasy RPG as the reference image. Wide 16:9, same viewpoint. This is the Age of Magic. A breathtaking impossible royal academy and city of magicians with ornate ivory arches, teal roofs, hanging gardens of pink flowers, thin waterfalls pouring off floating islands in the sky, enormous floating turquoise faceted crystals held inside gold armillary rings, magic motes and warm window lights, peach and pink sherbet colored clouds and luminous lavender sunset, deep indigo and teal shadows. Dramatic layered perspective, magical mood, playable RPG screenshot look. The bottom 42% is a horizontal EMPTY playable dark indigo marble tiled terrace trimmed with intricate golden inlay from left to right, no obstructions at all, slightly elevated view. Highly detailed colorful pixel art with cinematic lighting, hand-placed pixel clusters, refined pixel textures, tilt-shift foreground corners and distant clouds. No clock tower, no people, no player, no monsters, no text, no logo, no UI.

## 2026-12-29 HD-2D 렌더링 1차

- 9명 캐릭터는 기존 동작과 표시 크기를 유지하고 내부 격자 각 축을 2배로 늘린다. 주변 도트에 따라 머리·피부·의상·무기에 8개 보조색을 배치한다.
- Unity에서 캐릭터와 보스의 사각형 묶음을 카메라 정면 평면으로 투영한다. 발 높이로 깊이를 추정하고 바닥에 현재 실루엣을 한 번 더 투영한다. 광원은 셰이더에서 주광과 보조광을 근사한다.
- 배경 한 패스에서 높이를 깊이로 근사해 틸트 시프트, 밉맵 기반 초점 흐림과 블룸, 플레어·비네트·안개·패럴랙스를 처리한다. Harbor와 Morning에만 수면 색상과 위치를 이용한 반사 근사를 적용한다. 기존 먼지 파티클과 UI는 별도 레이어다.
- 최저 품질 또는 셰이더 모델 3.5 미만이면 배경 패스와 투영 그림자를 생략한다. 발 위치가 화면 위쪽인 경우에도 투영 그림자를 생략한다. 지도는 원본 유지. 전체 3D 지형 및 물리 기반 반사는 후속 대상.
- 별도 Windows판에서는 배경을 처음 읽을 때 광량과 비네트를 구워 두고 천천히 이동시킨다. [시작](preview-title.png) · [전투](preview-battle.png) · [합격기](preview-combo.png)

## 2차 깊이와 메시

바닥과 원경을 원근 투영한 두 평면으로 분리하고 캐릭터와 깊이 버퍼를 공유한다. 발 위치에 따라 표시 크기를 ±5% 안에서 바꾼다. 동적 메시를 그림자와 본체가 공유한다. 반사 샘플을 수면 영역으로 제한한다. 건물별 입체 모델링, 물리 반사 및 실시간 그림자 맵은 남아 있다.

[전투](stage2-battle.png) · [특기](stage2-techniques.png) · [마법](stage2-magic.png) · [아이템](stage2-items.png) · [장비](stage2-gear.png) · [합격기](stage2-combo.png) · [낮은 품질](stage2-low.png) · [1080p](hd-battle.png)

## 미렌항 4차 Unity 화면

[부두](stage4-harbor.png) · [마을 거리](stage4-street.png) · [여관](stage4-inn.png) · [잡화점](stage4-shop.png) · [민가](stage4-house.png) · [수문](stage4-gate.png) · [시계탑](stage4-tower.png) · [주민 의뢰](stage4-dialog.png) · [거래](stage4-market.png)

## 5차 시연 · 추적 카메라와 건물 가림

거리의 세 건물은 3차원 좌표로 지붕·측벽과 그림자 모서리를 계산해 기존 ArtCanvas에 투영한다. 카메라 이동량에 따라 드러나는 측벽과 원경의 이동 속도가 달라진다. 거리의 충돌 범위와 앞뒤 그리기 순서는 발 좌표로 결정한다. Unity와 별도 Windows판이 같은 계산을 사용한다. 건물은 별도 Unity MeshRenderer 오브젝트로 제작하지 않았다.

[거리](stage5-street.png) · [측벽](stage5-alley.png) · [가림](stage5-occlusion.png) · [해안길](stage5-coast.png) · [안개해파리](stage5-mist.png) · [파도게 전투](stage5-crab.png) · [승리](stage5-loot.png)

## 6차 Unity 화면

[지역 필드](stage6-region.png) · [3마리 전투](stage6-squad.png) · [레벨업](stage6-levelup.png) · [희귀 장비](stage6-growth.png) · [상점](stage6-market.png)
