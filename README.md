# Isolation Lock / 隔离锁

适用于《缺氧》U59（build 744825）的 1×1 复制人禁入覆盖建筑。隔离锁零成本、放置即完成、拆除即消失，不占用砖块、门、背景墙、电线、管道、自动化线或运输轨道所在层。

A 1×1 Duplicant exclusion overlay for Oxygen Not Included U59 (build 744825). It is free, completes instantly, disappears instantly, and does not occupy the tile, building, backwall, wire, conduit, automation or rail layers.

## 功能 / Features

- 普通和仿生复制人不能从外部进入锁定格；已经位于格内的复制人可以离开，并会尝试前往最近的可达未锁格。没有出口时不会瞬移，而是在原地定期重试。
- 复制人不能建造、挖掘、拆除、修理、操作、清扫或搬运锁定格内的目标；多格建筑只要任一占地格被锁定，整个建筑都不可操作。
- 玩家已有命令和设置不会被取消；隔离锁移除后，对应工作可再次接取。
- 小动物、扫地机器人、其他机器人、自动清扫器、运输轨道、自动化以及气液热光模拟不受影响。
- 位于“基地”菜单的梯子子分类，无研究要求，支持拖拽建造。拆除工具中提供独立的“隔离锁”筛选。
- 隔离锁本身不响应普通点选，不会遮挡同格建筑和掉落物；请用拆除工具的“隔离锁”筛选移除。
- 使用原创的半透明红黑禁入边框 KAnim；与采用同一 `FillPlacer` 层的 Scaffolds 不能同格。

## 项目结构 / Project layout

- `src/IsolationLock.Core`：不依赖游戏程序集的线程安全核心规则。
- `src/IsolationLock`：ONI U59/Harmony 集成，不依赖 PLib。
- `tests/IsolationLock.Tests`：可直接运行的核心行为测试。
- `assets/source`：原创精灵和 SCML 源文件。
- `assets/generated`：由源文件生成的 KAnim 二进制和纹理。
- `mod`：元数据与英/简中翻译。
- `tools/Build-Package.ps1`：测试、Release 编译、打包和 Dev 安装脚本。
- `docs/plans/2026-08-01-isolation-lock.md`：已接受的实施规格。
- `docs/SMOKE_TEST_2026-08-01.md`：自动测试、真实游戏加载与待人工验收项记录。

## 构建与测试 / Build and test

前提：本机安装 .NET SDK，并已安装 build 744825 或兼容版本的《缺氧》。默认游戏程序集目录是：

```text
E:\steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed
```

运行测试：

```powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
```

编译 DLL：

```powershell
dotnet build .\src\IsolationLock\IsolationLock.csproj -c Release
```

构建创意工坊就绪压缩包：

```powershell
.\tools\Build-Package.ps1
```

若游戏安装在其他目录，可传入 `-OniManagedDir`。项目只引用本机游戏程序集，生成目录和压缩包不会复制或捆绑这些程序集。

## 安装与测试 / Install and verify

自动编译、打包并安装到默认 Dev 目录：

```powershell
.\tools\Build-Package.ps1 -Install
```

默认安装位置：

```text
%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock
```

在游戏 Mod 列表启用 `Isolation Lock / 隔离锁` 并重启。建议在沙盒存档检查：

1. 基地菜单可见且无研究要求；空库存仍能拖拽并即时放置。
2. 能与砖块、门、自然实心格、背景墙、普通建筑和全部线路重叠，不能与 Scaffolds 同格。
3. 复制人不会进入；格内复制人中止工作并步行撤离；无出口时不瞬移。
4. 相邻站位也不能操作锁定格内目标，多格建筑任一格被锁后整体不可操作。
5. 自动清扫器、Sweepy、其他机器人和小动物照常运行；环境模拟数据不改变。
6. 拆除工具的“隔离锁”筛选可即时移除，存档重载后行为仍正常。
7. 同格建筑和掉落物仍可被玩家正常选择。

日志位置通常为：

```text
%USERPROFILE%\AppData\LocalLow\Klei\Oxygen Not Included\Player.log
```

搜索 `IsolationLock`、`Harmony`、`KAnim`、`ERROR` 和 `Exception` 可排查加载问题。

## 发布 / Publishing

`dist/IsolationLock.zip` 可作为 Steam 创意工坊上传内容。建议标题使用 `Isolation Lock / 隔离锁`，版本填写 `0.1.0`，最低支持 build 为 `744825`，并在更新说明中列出上面的功能与兼容性范围。本项目不会自动执行公开发布。

交互设计参考了 MIT 许可的 [Scaffolds](https://github.com/nathantalewis/oni-scaffolds)。完整说明见 `THIRD_PARTY_NOTICES.md`。本项目自身以 MIT 许可证发布。
