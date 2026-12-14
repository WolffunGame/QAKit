# Hướng dẫn tích hợp QAKit cho dev game

Tài liệu cho dev Unity muốn đưa QAKit vào game. Đọc từ trên xuống, làm theo từng bước, khoảng 15–30 phút.
Bản hiện tại: **1.1.2**. Yêu cầu: Unity **2021.3+**, có `git` trong PATH.

## QAKit là gì, game được gì

Bộ package chỉ dùng cho bản QA/staging. QA dùng nó cùng **Testing Tools Box** (tool trên PC) để đo và bắt lỗi trên
máy thật. Bản store không chứa kit nào (xem [Bước 2](#bước-2-chặn-kit-khỏi-bản-store-bắt-buộc)).

| Package | Dùng để | Dev phải làm gì |
|---|---|---|
| `com.qa.exceptionkit` | Bắt exception, ghi ra log riêng (tag `ExceptionKit`) | Không gì cả |
| `com.qa.loadtimekit` | Đo thời gian load từ lúc mở app tới khi người chơi bấm được | Viết 1 adapter nhỏ báo "Ready" ([Bước 3](#bước-3-loadtimekit-báo-ready)) |
| `com.qa.perfkit` | Ghi lại khung hình bị giật kèm scene, CPU/GPU, RAM | Bật **Frame Timing Stats**; tùy chọn gắn context ([Bước 4](#bước-4-perfkit)) |
| `com.qa.firebasedebugkit` | iOS: bật Firebase debug mode trong bản QA để tool đọc được event Analytics | Không gì cả ([Bước 5](#bước-5-firebasedebugkit-ios)) |

Tất cả kit **tự chạy**: không cần kéo prefab, không cần gọi hàm init. Kit nào không có lệnh bật thì nằm im, gần như
không tốn gì.

## Bước 1: Thêm package

Mở `Packages/manifest.json`, thêm vào `"dependencies"` những kit cần dùng:

```json
"com.qa.exceptionkit": "https://github.com/WolffunGame/QAKit.git?path=/ExceptionKit#1.1.2",
"com.qa.loadtimekit": "https://github.com/WolffunGame/QAKit.git?path=/LoadTimeKit#1.1.2",
"com.qa.perfkit": "https://github.com/WolffunGame/QAKit.git?path=/PerfKit#1.1.2",
"com.qa.firebasedebugkit": "https://github.com/WolffunGame/QAKit.git?path=/FirebaseDebugKit#1.1.2"
```

Quy tắc:
- **Dùng URL `https://`**, không dùng `git@github.com:`. Repo public nên https không cần quyền gì. URL `git@` cần SSH
  key GitHub trên từng máy (cả máy build), thiếu là lỗi `Permission denied (publickey)`.
- **Luôn ghi tag** (`#1.1.2`). Không ghi tag = lấy `main`, mỗi máy có thể nhận một bản khác nhau.
- Mọi kit dùng **cùng một tag**. Nâng cấp = đổi số tag ở cả 4 dòng.

**Game đang có bản copy trong `Assets/QAKit/<Kit>`** (cách cũ bằng `sync-kit.ps1`): xóa thư mục kit đó trong
`Assets/QAKit/` trước khi thêm package. Để cả hai sẽ lỗi trùng assembly
(`Assembly with name 'PerfKit.Runtime' already exists`). Adapter của game (ví dụ `Assets/QAKit/LoadTimeAdapter`) thì
giữ lại.

## Bước 2: Chặn kit khỏi bản store (bắt buộc)

Kit tự loại khỏi build khi có một trong hai scripting define: **`PRODUCTION`** hoặc **`QAKIT_DISABLED`**.

- Bản store của game đã define `PRODUCTION`: không cần làm gì.
- Bản store dùng tên khác (ví dụ `PROD`) hoặc không có define nào: thêm `QAKIT_DISABLED` vào
  **Player Settings > Other Settings > Scripting Define Symbols** của cấu hình build store (hoặc vào script build CI).

Kiểm tra trên bản store (Android): mở game, chạy `adb logcat -s LoadTimeKit`. **Phải không có dòng nào.**
LoadTimeKit luôn ghi log ở bản có kit, nên thấy dòng `RESULT ...` nghĩa là kit đã lọt vào bản store.

## Bước 3: LoadTimeKit báo "Ready"

Kit tự ghi mốc thời gian (process start, splash, từng scene...). Chỉ game mới biết lúc nào **người chơi bấm được màn
hình đầu tiên** (loading đã tắt hẳn), nên game phải báo mốc đó. Không báo thì mỗi lần mở app kết thúc bằng
`status=timeout` sau 180 giây.

Kit không tự được Assembly-CSharp thấy (`autoReferenced: false`), nên adapter nằm trong **asmdef riêng**.

**3.1. Tạo thư mục** `Assets/QA/LoadTimeAdapter/` và file `Game.QA.LoadTime.asmdef`:

```json
{
    "name": "Game.QA.LoadTime",
    "references": [
        "LoadTimeKit.Runtime",
        "<asmdef của game chứa class cần dùng, ví dụ Game.Home>"
    ],
    "autoReferenced": false,
    "defineConstraints": [
        "!PRODUCTION",
        "!QAKIT_DISABLED"
    ]
}
```

`defineConstraints` giống kit, để bản store không compile adapter. Game dùng define store khác thì thêm luôn
(ví dụ `"!PROD"`).

**3.2. Viết adapter.** Gọi `LoadTimeKit.MarkReady(...)` đúng một lần, khi loading screen đã ẩn và người chơi tương tác
được. Ví dụ game có event `HomeScreen.Ready` (giống Piggy):

```csharp
using QA.LoadTimeKit;
using UnityEngine;

namespace Game.QA
{
    internal static class GameLoadTimeAdapter
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Hook()
        {
            HomeScreen.Ready -= OnHomeReady;
            HomeScreen.Ready += OnHomeReady;
            LoadTimeKit.Finished -= Unhook;
            LoadTimeKit.Finished += Unhook;
        }

        private static void OnHomeReady() => LoadTimeKit.MarkReady("Home");

        private static void Unhook()
        {
            HomeScreen.Ready -= OnHomeReady;
            LoadTimeKit.Finished -= Unhook;
        }
    }
}
```

- Mốc phụ (tùy chọn): `LoadTimeKit.Mark("login_done")`, `LoadTimeKit.Mark("remote_config_loaded")`... Hiện trong
  timeline, giúp biết chậm ở đâu.
- Chọn Ready theo **điều kiện game tự dùng** để coi là load xong (loading ẩn, fade xong), không phải "scene đã load".
- **Game không có asmdef** (toàn bộ code trong Assembly-CSharp): asmdef của adapter không tham chiếu được class của
  game. Khi đó adapter dựa vào thứ không cần type của game, ví dụ trong `Update` kiểm tra
  `SceneManager.GetActiveScene().name == "Home"` và `GameObject.Find("LoadingCanvas") == null`, rồi gọi `MarkReady`.

Ví dụ thật: `Assets/QAKit/LoadTimeAdapter/TjLoadTimeAdapter.cs` trong Tile-Journey (theo EventBus),
`Assets/_Piggy/Scripts/QA/PiggyLoadTimeAdapter.cs` trong Piggy (theo event tĩnh).

**3.3. Kiểm tra** (Android, bản dev/staging):

```bash
adb shell am force-stop <package>
adb shell monkey -p <package> -c android.intent.category.LAUNCHER 1
adb logcat -s LoadTimeKit | grep RESULT
```

Đạt khi thấy `RESULT ready=<số>ms status=ok reached=Home ...`. Nếu `status=timeout`: adapter chưa gọi `MarkReady`.

## Bước 4: PerfKit

**Bắt buộc:** bật **Player Settings > Other Settings > Frame Timing Stats**. Tắt thì `cpu`, `rend`, `gpu` luôn là
`-1`, QA không biết khung giật do CPU hay GPU.

**Tùy chọn, nên làm:** gắn context để QA biết khung giật xảy ra ở đâu. Code gọi PerfKit cũng cần asmdef riêng tham chiếu
`PerfKit.Runtime` với cùng `defineConstraints` như Bước 3.1 (có thể dùng chung asmdef với adapter LoadTimeKit).

```csharp
using QA.PerfKit;

PerfKit.Set("screen", "Shop");   // gọi khi giá trị đổi, không gọi mỗi frame
PerfKit.Set("level", 12);
PerfKit.Clear("level");
PerfKit.Mark("boss_spawned");    // một mốc sự kiện
```

Tối đa 8 key, mỗi giá trị tối đa 32 ký tự, chỉ gọi trên main thread. Lúc kit tắt vẫn gọi được, không tốn gì.

Build Android có bật **Minify (R8)**: thêm dòng sau vào file proguard của game, nếu không lệnh tạo khung giật thử
(`com.qa.perfkit.SPIKE`) sẽ không chạy:

```
-keep class com.qa.perfkit.PerfKitSpikeReceiver { *; }
```

## Bước 5: FirebaseDebugKit (iOS)

Không cần code. Kit tự bật Firebase debug mode trên iOS khi build là **Development Build**, hoặc có define
`QAKIT_FORCE_ON` (dùng cho bản QA qua TestFlight; **không bao giờ** dùng cho bản store). Android không cần kit này.

- Kiểm tra: log thiết bị có dòng `[FirebaseDebugKit] on reason=...`.
- Máy test đã cài bản QA thì **xóa app trước khi cài bản store**. Nếu không, Firebase debug mode vẫn bật trên máy đó.
- Kit này **chưa được kiểm trên iPhone thật**. Gửi log lần chạy đầu cho người phụ trách Testing Tools Box.

## Bật kit trên iOS

iOS không có adb, nên ExceptionKit và PerfKit không bật được từ PC. Với bản QA iOS, thêm define `QAKIT_FORCE_ON`
(không bao giờ thêm vào bản store). Log ra Unity log với tiền tố `[ExceptionKit]`, `[PerfKit]`, `[LoadTimeKit]`.

## Checklist trước khi giao bản build cho QA

- [ ] `manifest.json` dùng URL `https://...#1.1.2` cho mọi kit.
- [ ] Không còn bản copy kit trong `Assets/QAKit/<Kit>`.
- [ ] Bản store có `PRODUCTION` hoặc `QAKIT_DISABLED`, và `adb logcat -s LoadTimeKit` trên bản store trống.
- [ ] Adapter LoadTimeKit cho `status=ok` trên bản staging.
- [ ] **Frame Timing Stats** đã bật.
- [ ] Bản QA iOS (nếu có): Development Build hoặc `QAKIT_FORCE_ON`.

## Lỗi thường gặp

| Lỗi | Nguyên nhân | Cách sửa |
|---|---|---|
| `Permission denied (publickey)` khi Unity resolve package | URL dạng `git@github.com:` | Đổi sang `https://github.com/WolffunGame/QAKit.git?path=/<Kit>#1.1.2` |
| `No 'git' executable was found` | Máy (hoặc máy build CI) chưa cài git | Cài Git, mở lại Unity Hub |
| `Assembly with name '...Runtime' already exists` | Vừa có package, vừa có bản copy trong `Assets/QAKit/` | Xóa thư mục kit trong `Assets/QAKit/` |
| `The type or namespace 'QA' could not be found` | Gọi API kit từ Assembly-CSharp hoặc từ asmdef chưa tham chiếu kit | Đưa code vào asmdef riêng có `references` tới kit (Bước 3.1) |
| Bản IL2CPP không có log kit nào, build không báo lỗi | Code stripping Medium/High xóa kit, chỉ xảy ra với tag cũ hơn 1.1.1 | Nâng lên tag `1.1.2` |
| Đổi tag mà Unity vẫn dùng bản cũ | Unity giữ commit cũ trong `packages-lock.json` | Kiểm tra URL đã đổi đúng tag; nếu vẫn vậy, xóa mục kit trong `packages-lock.json` rồi mở lại Unity |
| `cpu=-1 gpu=-1` trong log PerfKit | Chưa bật Frame Timing Stats | Bước 4 |

## Tài liệu chi tiết

README của từng kit: [ExceptionKit](ExceptionKit/README.md), [LoadTimeKit](LoadTimeKit/README.md),
[PerfKit](PerfKit/README.md), [FirebaseDebugKit](FirebaseDebugKit/README.md). Thay đổi qua các bản: `CHANGELOG.md`
trong từng thư mục kit.
