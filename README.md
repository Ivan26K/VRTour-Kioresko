# VR Tour Kioresko — «Гірська хатина»

Фінальний VR-проєкт (ЛР №1, 6–11). Віртуальний тур затишною гірською хатиною в Карпатах для Meta Quest 2 / 3 / 3S.

## Опис

Після запуску перед користувачем головне меню «Віртуальний тур». Кнопка «Почати» ховає меню і вмикає рух.
Тур охоплює три зони, з'єднані дверним прорізом і дверима:

- **Головна кімната** (8 × 6 м, стеля 3 м): кам'яний камін, стіл біля панорамного вікна, ліжко, крісло, полиці зі спорядженням.
- **Комора спорядження** (4 × 3.5 м, стеля 2.6 м): верстак, лижі, дрова, бочка з водою, годинник. Тут свідомо темніше.
- **Тераса** (3 × 5 м) з краєвидом на гори.

Що можна робити:

- **Брати й кидати предмети** (5 шт.): гасову лампу, кружку, карту, термос, сокиру. Компоненти: XR Grab Interactable, Rigidbody, Collider, режим руху Kinematic.
- **Повісити гасову лампу на гачок** біля дверей. Це XR Socket Interactor із фільтром `SocketItemFilter`: інші предмети на гачок не вішаються.
- **Активувати об'єкти променем**:
  - вогонь у каміні: світло, частинки, звук;
  - підвісна лампа: світло та емісія;
  - двері на терасу: анімація;
  - радіо: звук;
  - кнопки кута Snap Turn: 30°, 45° або 90°.
- **Відкривати інформаційні панелі**: кнопка «i» є в кожній зоні і відкриває панель із заголовком, описом і кнопкою «Закрити».
- **Слухати звуки**:
  - амбієнт: вітер у горах;
  - 3D-джерела: потріскування каміна, годинник у коморі, струмок біля тераси, радіо;
  - звуки захоплення й падіння предметів, клік кнопок UI.

## Керування (контролери Quest)

| Дія | Кнопка |
|---|---|
| Плавний рух | лівий стік (2 м/с) |
| Телепортація | правий стік вперед → прицілитися → відпустити |
| Поворот (Snap Turn 45°) | правий стік вліво/вправо |
| Взяти / кинути предмет | Grip (утримувати / відпустити) |
| Натиснути кнопку UI, активувати об'єкт променем | Trigger |

Комфорт: під час руху та повороту працює віньєтка (Tunneling Vignette). Крізь стіни й меблі не пройти, бо рух іде через Character Controller.

Швидкість плавного руху 2 м/с: це трохи швидше за звичайну ходьбу (≈1.4 м/с), щоб швидко переходити між кімнатами, але ще без закачування.

## Як уникнуто конфліктів

- Поки відкрите головне меню, провайдери руху вимкнені (`MenuController.locomotionProviders`).
- Телепортація винесена на окремий Interaction Layer «Teleport» (31). Промінь телепорту бачить тільки цей шар і не взаємодіє з UI (`enableUIInteraction = false`). Звичайні промені й руки цей шар не бачать.
- Предмет у руці має режим Kinematic і тому не штовхає гравця.
- У сцені один Audio Listener: на камері XR Origin.
- Предмети, які можна брати, не позначені Static. Їх освітлюють Light Probes: у кожній зоні своя група, плюс група в дверному прорізі.
- Інформаційні панелі прикріплені над своєю кнопкою на стіні.

## Освітлення

- Directional Light у режимі Mixed (Shadowmask); Environment Lighting типу Trilight.
- Point Light: 4 запечені (2 бра, ліхтар на терасі, лампочка в коморі) і 3 Realtime (вогонь, підвісна лампа, гасова лампа).
- Spot Light: 4 запечені (акценти на камін, стіл, полиці, верстак).
- Статична геометрія позначена Static, lightmaps запечені (Progressive GPU, 10 texels/unit, максимум 1024).

## Структура

```
Assets/
  Scenes/      MountainCabin.unity, lightmaps, Quest_BakedLighting.lighting
  Scripts/     ToggleOnSelect, DoorSwing, HoverHighlight, SnapAngleButton, TeleportZoneIndicator,
               Flicker, MenuController, InfoBoardController, ButtonFeedback, SocketItemFilter, GrabSounds
  Prefabs/     Chair, PineTree, TeleportZone, Interactables/*
  Models/      меблі та оточення (Fireplace, Bed, Workbench, SkiRack, …)
  Materials/   матеріали + Textures/ (процедурні текстури та Normal Maps)
  Audio/       звуки (Force To Mono, Vorbis, Load Type залежно від тривалості)
  UI/          інформаційні панелі приміщень
```

Матеріали з різними властивостями:

- матові: тканина, камінь;
- глянцеві: скло, емаль кружки;
- металеві: метал, латунь;
- з Normal Map: дерево, підлога, камінь, тканина;
- з Emission: вогонь, лампи.

## Версії

- Unity **6000.6.10f1** (Built-in Render Pipeline)
- XR Interaction Toolkit 3.6.1 (Starter Assets, XR Device Simulator)
- OpenXR 1.18.0 + Meta Quest Support, Oculus Touch Controller Profile
- XR Plugin Management 4.7.0, Input System 1.20.1

## Збірка

- Платформа: Android, OpenXR (Meta Quest Support).
- Package `com.chnu.vrtour.kioresko`, Product Name «VR Tour Kioresko», версія 1.0.0 (Bundle Code 1).
- Min API 29, IL2CPP, ARM64, Vulkan / OpenGLES3, Linear, ASTC.
- Development Build вимкнено.
- APK: `Builds/VRTour_Kioresko_v1.apk`.

Встановлення на шолом:

```
adb install -r Builds/VRTour_Kioresko_v1.apk
```

## Джерела моделей, текстур і звуків

Усі моделі зібрано в Unity з примітивів (Cube, Cylinder, Sphere). Текстури (шум Перліна, деревні волокна) і Normal Maps згенеровані процедурно. Звуки (вітер, вогонь, струмок, годинник, клік, захоплення, удар) синтезовані процедурно у WAV. Сторонніх ассетів немає.

Prefabs, контролери й віньєтка взяті з XR Interaction Toolkit Starter Assets (Unity Technologies).
