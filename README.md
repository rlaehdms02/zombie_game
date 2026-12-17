# Zombie Game (Unity 3D FPS) ? 포트폴리오 요약

- **Repository:** https://github.com/rlaehdms02/zombie_game
- **Engine / Stack:** Unity, C#
- **담당 역할:** 맵(레벨/에셋 구성) 및 카드 디자인을 제외한 핵심 게임 시스템·전투·적 AI·성장/아이템·UI 구현 전반

---

## 1. 프로젝트 개요
3D 환경에서 몰려오는 좀비 웨이브와 특수 적을 상대하며 생존하고, 전투 중 획득하는 카드·아이템·재화를 활용해 플레이어를 성장시키는 1인칭 슈팅(FPS) 게임 프로젝트입니다.

---

## 2. 담당 구현 영역 (맵·카드 디자인 제외)

### ① 플레이어 제어 및 전투 시스템
- **입력 및 이동/카메라:** `PlayerInput`, `PlayerMovement`, `PlayerController`, `LateUpdateFollow`, `FaceCamera`를 통한 조작 입력 처리, 이동 및 시점/카메라 추종 구현
- **사격 및 무기 시스템:** `PlayerShooter`, `Gun`을 기반으로 한 사격·탄약/재장전 로직 및 총구 화염(`MuzzleFlash`), 탄피 배출(`ShellEjectEffect`) 등 프리팹·이펙트 연동
- **생존 및 데미지 처리:** `IDamageable`, `LivingEntity`, `PlayerHealth`를 활용한 체력·피격·사망 처리 구조 설계

### ② 적(좀비) AI 및 스폰 시스템
- **적 유형 세분화:** 기본 좀비(`Enemy`, `Zombie`) 외에 기동성이 강조된 `FastEnemy`, 내구도가 높은 `TankEnemy`(`Tankzombie`) 등 역할군별 적 구현
- **웨이브/스폰 관리:** `EnemySpawner` 및 `Spawner` 프리팹을 통한 적 생성 및 전투 흐름 제어
- **내비게이션/환경 연동:** `NavMesh` 데이터(`NavMesh-Level Art.asset`) 기반 이동 및 맵 환경(`Main`, `Final` 씬)과 결합

### ③ 스탯 성장, 카드 효과 로직 및 아이템/경제 시스템
- **스탯 및 카드 효과 적용:** 카드 시각 디자인을 제외한 능력치 반영 및 강화 로직을 `PlayerStats`와 `AttackCard`, `DefenseCard`, `ReloadCard`, `SpeedCard`로 구현
- **아이템 드롭 및 획득:** `ItemSpawner`, `IItem`, `HealthPack`, `AmmoPack`, `Coin` 및 `Rotator`를 통한 회복·탄약·코인 아이템 스폰 및 획득 처리

### ④ UI 및 게임 루프 관리
- **게임 상태 제어:** `GameManager`를 중심으로 플레이 상태, 진행 흐름 및 전체 시스템 조율
- **UI 피드백:** `UIManager`, `Crosshair`, `DamageMessage`, `BlinkLight`, `EffectManager`, `Utility`를 통한 조준선, 대미지 표시, 이펙트 및 시각적 피드백 구성

*(참고: 거리/맵 환경 에셋 및 카드 UI 그래픽 디자인 영역은 별도/기존 에셋 및 디자인 파트가 담당)*

---

## 3. 주요 코드 및 에셋 구조
- `Assets/Scripts/`: `GameManager`, `PlayerController`, `PlayerMovement`, `PlayerShooter`, `PlayerHealth`, `PlayerStats`, `Gun`, `LivingEntity`, `IDamageable`, `Enemy`, `FastEnemy`, `TankEnemy`, `EnemySpawner`, `ItemSpawner`, `IItem`, `HealthPack`, `AmmoPack`, `Coin`, `AttackCard`, `DefenseCard`, `ReloadCard`, `SpeedCard`, `UIManager`, `Crosshair`, `DamageMessage`, `EffectManager`, `Utility` 등
- `Assets/Prefabs/`: `Player Character`, `Zombie`, `Tankzombie`, `Spawner`, `MuzzleFlash`, `ShellEjectEffect`, `SpeedCard`, `ReloadCard` 등
- `Assets/Scenes/`: `Main`, `Final` 씬 및 라이트맵·`NavMesh` 데이터

---

## 4. 포트폴리오 어필 포인트
- **인터페이스·상속 기반 구조화:** `IDamageable`, `LivingEntity`, `IItem` 등으로 플레이어·적·아이템 간 결합도를 낮추고, `FastEnemy`/`TankEnemy` 및 4종 강화 카드(`Attack`, `Defense`, `Reload`, `Speed`)로 확장 가능한 구조를 구현했습니다.
- **협업 및 형상관리 경험:** 맵 및 카드 디자인 영역과 역할을 분리해 작업한 Unity 프로젝트를 `.gitignore`로 캐시/빌드 산출물을 정리한 뒤 GitHub(`zombie_game`)로 버전 관리 및 업로드했습니다.
