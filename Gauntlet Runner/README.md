# Gauntlet Runner

Game chạy vượt chướng ngại vật 3D (3D Gauntlet Runner) được xây dựng bằng **Unity**. Người chơi điều khiển nhân vật di chuyển sang trái/phải, sử dụng kỹ năng **Phase** (xuyên vật thể) để né tránh chướng ngại vật, thu thập vật phẩm tăng thời gian và duy trì thời gian sống sót lâu nhất có thể.

## Thông tin kỹ thuật

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.6.0`)
- **Packages chính:**
  - `com.unity.inputsystem` (`1.20.0`)
  - `com.unity.ai.navigation` (`2.0.14`)
  - `com.unity.timeline` (`6.6.0`)
  - `com.unity.ugui` (`2.6.0`)
  - `com.unity.visualscripting` (`1.9.12`)

## Gameplay & Điều khiển

| Hành động | Phím điều khiển | Mô tả |
| --- | --- | --- |
| Di chuyển trái / phải | `A` / `D` hoặc phím mũi tên Trái / Phải (`Horizontal`) | Di chuyển ngang trong phạm vi đường chạy (`bounds = 3`, `strafeSpeed = 4`) |
| Phase (xuyên vật thể) | `Space` (`Jump`) | Chuyển sang trạng thái `PhasedOut` và tắt va chạm trong `phaseCooldown = 2s` để xuyên qua chướng ngại vật |

### Cơ chế chính
- **Đếm ngược & Trạng thái Game (`GameManager.cs`):** Thời gian khởi đầu `gameTime = 10s`, liên tục đếm ngược và ghi nhận tổng thời gian sống sót (`totalTimeElapsed`). Giao diện `OnGUI()` hiển thị `Time Remaining` và màn hình `Game Over` kèm `Total Time` (tạm dừng game với `Time.timeScale = 0`).
- **Sinh chướng ngại vật & Vật phẩm (`Spawner.cs` & `Collidable.cs`):** Xen kẽ sinh `Powerup` và `Obstacle` mỗi `spawnCycle = 0.5s` tại vị trí X ngẫu nhiên trong khoảng `[-3, 3]`, lao về phía người chơi với tốc độ `moveSpeed = 20`:
  - `Powerup`: cộng thêm thời gian (`timeAmount = +1.5s`).
  - `Obstacle`: trừ thời gian (`timeAmount = -0.5s`) và làm chậm thế giới (`Time.timeScale = 0.5f`) trong `1s`.
- **Cuộn mặt đất (`TextureScroller.cs`):** Cuộn liên tục `mainTextureOffset` của vật liệu mặt đất (`speed = 0.5`) tạo hiệu ứng chạy tiến về phía trước.
- **Dọn đối tượng (`TriggerZone.cs`):** Hủy các đối tượng đi qua vùng kích hoạt phía sau để tối ưu hiệu năng.

## Cấu trúc thư mục

```text
Gauntlet Runner/
├── Assets/
│   ├── Animations/      # Animation chạy & Animator Controller (Player.controller, Runs.fbx)
│   ├── Materials/       # Vật liệu bầu trời, mặt đất, tường, chướng ngại vật, powerup
│   ├── Models/          # Mô hình nhân vật 3D (Player.fbx), shader Hologram và material PhasedOut
│   ├── Prefabs/         # Prefab Obstacle và Powerup
│   ├── Scenes/          # Scene chính (Main.unity) và SampleScene.unity
│   ├── Scripts/         # Mã nguồn C# (GameManager, Player, Spawner, Collidable, TextureScroller, TriggerZone)
│   ├── Settings/        # Cấu hình URP (PC/Mobile Renderer & RPAsset) và Volume Profile
│   └── Textures/        # Texture mặt đất và cổng laser
├── Packages/
└── ProjectSettings/
```

## Hướng dẫn chạy project

1. Mở **Unity Hub** và cài đặt đúng phiên bản **Unity `6000.6.4f1`**.
2. Chọn **Add → Add project from disk** và trỏ tới thư mục `Gauntlet Runner/`.
3. Mở scene `Assets/Scenes/Main.unity` và nhấn **Play** để trải nghiệm.
