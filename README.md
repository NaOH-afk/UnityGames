# UnityGames

个人 Unity 游戏合集仓库，包含 4 个使用 **Unity 2020.3.49f1c1** 开发的小游戏项目。

> 本仓库不包含 `JumpingGuy` 项目。

## 项目列表

| 项目 | 类型 | 简介 |
|------|------|------|
| [AmazingRacer](./AmazingRacer/) | 第一人称 3D 计时竞速 | 在起伏地形中跑向终点，挑战最短通关时间；可收集场景中的动物，落水或坠落会自动复活 |
| [Captain Blaster](./Captain%20Blaster/) | 2D 垂直卷轴太空射击 | 操控战机躲避并击毁下落的流星，三向散射、三条生命、难度递增 |
| [ChaosBall](./ChaosBall/) | 3D 物理弹球解谜 | 将各色球体送入对应球门，利用地形、弹板与高弹性物理完成全部目标 |
| [Gauntlet Runner](./Gauntlet%20Runner/) | 3D 无尽跑酷 | 控制 Robot Kyle 左右闪避、跳跃，收集道具延长时间，避开自动生成的障碍 |

## 环境要求

- **Unity 版本：** 2020.3.49f1c1（或兼容的 2020.3 LTS 版本）
- **平台：** Windows（项目主要在 Windows 下开发与测试）

## 如何运行

1. 克隆本仓库：
   ```bash
   git clone https://github.com/NaOH-afk/UnityGames.git
   ```
2. 使用 Unity Hub 打开对应项目文件夹（例如 `AmazingRacer`）。
3. 首次打开时 Unity 会自动重新生成 `Library` 等缓存目录，请耐心等待。
4. 打开主场景 `Assets/Scenes/Main.unity`，点击 Play 运行。

## 各项目说明

### AmazingRacer

第一人称 3D 计时竞速游戏。从出生点出发，穿越起伏地形抵达终点，系统会记录通关用时。场景中散布可收集的动物模型；掉入水中或从过高处坠落时会自动复活。

**主要脚本：** `GameControlScript`、`FinishScript`、`CollectManager3D`、`HeightRespawn`、`WaterRespawn`

### Captain Blaster

2D 垂直卷轴太空射击游戏。使用 WASD / 方向键移动，空格键发射三向散射子弹。流星会随机生成且频率随时间递增，共有 3 条生命，击毁流星获得分数。

**主要脚本：** `PlayerScript`、`MeteorSpawnScript`、`BulletScript`、`MeteorScript`、`BackgroundScript`

### ChaosBall

3D 物理弹球解谜游戏。将红、蓝、橙、绿及 Chaos 各色弹球送入对应颜色的球门，全部完成即通关。球体具有高弹性物理特性，场景中有弹板（Bumper）辅助弹射。

**主要脚本：** `GameControlScript`、`GoalScript`、`GameManager`、`VelocityScript`

### Gauntlet Runner

3D 无尽跑酷游戏。跑道自动向前滚动，玩家控制 Robot Kyle 左右移动（A/D）与跳跃（空格）。初始倒计时 10 秒，收集道具可延长 1.5 秒；未跳跃状态下撞上障碍会短暂减速。

**主要脚本：** `PlayerScript`、`GameControlScript`、`SpawnScript`、`ObstacleScript`、`PowerupScript`

## 仓库说明

- 已排除 `Library/`、`Temp/`、`Logs/` 等 Unity 自动生成的缓存目录，减小仓库体积。
- 首次用 Unity 打开项目时会自动重建本地缓存，属正常现象。
- 各项目主场景均为 `Assets/Scenes/Main.unity`。

## License

本项目仅供学习与展示用途。第三方资源包（如 Standard Assets、Nature Pack 等）版权归原作者所有，请遵循相应许可协议。
