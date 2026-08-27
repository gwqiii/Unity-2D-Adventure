# 2DAdventure

一个使用 Unity 和 C# 开发的 2D 横版动作冒险游戏 Demo，作为个人游戏客户端开发项目完成。

## 项目入口

- [观看游戏演示视频（Bilibili）](https://www.bilibili.com/video/BV1Rw4o6HEBc/)
- [下载 Windows 可运行包（GitHub Release）](https://github.com/gwqiii/Unity-2D-Adventure/releases/tag/v1.0.0)
- [查看 Unity 项目源码](https://github.com/gwqiii/Unity-2D-Adventure)

下载可运行包后，解压完整压缩包，再运行其中的 `2DAdventure.exe`。源码和可运行包分别用于查看实现和直接体验游戏。

## 项目简介

玩家可以在 Forest、Cave 等场景中探索，完成移动、跳跃、攻击、敌人战斗、物品交互、场景传送和本地存档等操作。项目从空 Unity 工程开始搭建，玩法整合、场景配置、系统扩展和调试由本人独立完成。

项目开发过程中参考了公开教程和 Unity 官方文档，相关技术方案经过理解后结合项目需求进行了调整和整合。

## 主要功能

- 玩家移动、跳跃、攻击、受伤、死亡和能量消耗
- 野猪巡逻与追击、蜗牛受击缩壳等敌人行为
- Forest、Cave 等场景探索与场景传送
- 宝箱、存档点、传送点和终点交互
- 血量与能量 UI、暂停面板、音频设置和淡入淡出效果
- 本地存档与读档，保存场景、位置、血量、能量和交互物状态
- 键盘、手柄及移动端输入支持
- Cinemachine 相机跟随、场景边界限制和相机震动效果

## 技术实现

- Unity 2022.3.62f3 / C#
- Unity Input System：使用 Gameplay 和 UI Action Map 管理输入
- Rigidbody2D、Physics2D、Animator 和 Tilemap
- ScriptableObject 事件通道：解耦场景加载、UI、音频和角色状态通信
- Addressables 与 Additive Scene：实现异步场景加载和场景切换
- `ISaveable + DataManager`：基于稳定 ID 的 JSON 本地存档
- Cinemachine：实现相机跟随、边界约束和相机效果

## 核心流程

```text
输入系统
    |
    v
PlayerController ----> Character ----> PlayerStateBar
    |                      |
    |                      +----------> ISaveable / DataManager
    v
Animator / Attack Hitbox

TeleportPoint --SceneLoadEventSO--> SceneLoader
                                      |
                                      +--> Addressables 异步加载场景
                                      +--> FadeCanvas 淡入淡出
                                      +--> CameraControl 更新相机边界
                                      +--> UIManager 更新界面

游戏系统 --ScriptableObject 事件通道--> AudioManager / UIManager
```

## 项目目录

- `Assets/Scenes`：初始化场景、菜单场景和游戏关卡
- `Assets/Scripts`：玩家、敌人、UI、音频、存档和场景管理代码
- `Assets/Prefabs`：玩家、敌人及交互物预制体
- `Assets/Data SO`：事件通道、场景数据和其他 ScriptableObject 数据
- `Packages`：Unity Package Manager 依赖
- `ProjectSettings`：Unity 项目设置

## 运行项目

1. 使用 Unity `2022.3.62f3` 打开本项目。
2. 打开 `Assets/Scenes/Initialization.unity`。
3. 点击 Play 运行，或者在 Unity 中重新构建 Windows Standalone 包。

也可以直接从 [GitHub Release](https://github.com/gwqiii/Unity-2D-Adventure/releases/tag/v1.0.0) 下载 Windows 可运行包，无需安装 Unity。

项目仓库没有上传 Unity 自动生成的 `Library`、`Temp`、`Logs`、`UserSettings` 和构建缓存；首次打开项目时，Unity 会根据 `Packages` 和项目设置重新生成这些文件。

## 操作方式

- 移动：A/D 或方向键
- 跳跃：Space 或 W
- 攻击：J
- 交互/确认：E
- 暂停：游戏界面中的设置按钮

## 第三方资源

项目使用了第三方像素素材、音频、DOTween 和 Unity Package 资源。对应资源目录中的原始授权或说明文件已保留。游戏玩法代码、系统整合、场景搭建和项目配置为本项目内容。

## 其他作品

我还参加过腾讯光子工作室群《VALORANT》AIGC 创作训练营，完成作品《当你拥有一个硬核奶妈》，并获得潜力奖。作品视频：[抖音](https://v.douyin.com/pX6WkPrrYMU/)。该作品与本 Unity 游戏项目相互独立。

## 后续改进方向

- 为场景切换和存档读写增加自动化 PlayMode 测试
- 使用 Unity Profiler 记录并分析目标设备上的性能数据
- 随项目规模增长，将运行时代码拆分为更清晰的程序集
