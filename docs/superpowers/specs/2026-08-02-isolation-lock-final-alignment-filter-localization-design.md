# 隔离锁最终对齐与拆除筛选本地化修复设计

## 背景与根因

当前隔离锁的世界贴图已经进入正确逻辑格，但截图中的水平网格间距约为 91 像素，贴图中心仍比目标格中心低约 24 至 25 像素。资源源文件把 `off`、`on` 和 `place` 的 SCML Y 坐标设为 `25`，生成后的 KAnim 变换为 `Y=-50`，因此还需要将这三个世界动画上移约四分之一格。

拆除工具显示 `MISSING.STRINGS.UI.TOOLS.FILTERLAYERS...` 的根因是字符串键结构不符合 ONI 的 `ToolParameterMenu` 约定。游戏不会读取当前注册的父键 `STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK`，而是分别读取带 `.NAME` 和 `.TOOLTIP` 后缀的两个键。

## 修复设计

### 世界贴图对齐

将 SCML 中 `off`、`on` 和 `place` 的 Y 坐标从 `25` 改为 `37.5`，使生成后的 KAnim Y 变换从 `-50` 改为 `-75`。这只改变世界显示和放置预览，建筑逻辑格、阻挡规则、选择框和碰撞范围保持不变。`ui` 动画继续保持 Y 坐标 `0`，建造菜单图标不移动。

不采用运行时修改 `KBatchedAnimController` 位置的方案，因为它会让贴图位置与放置预览使用两套偏移来源，增加再次错位的风险。

### 拆除筛选自动本地化

保留独立的“隔离锁”拆除筛选，不像脚手架那样复用原版“建筑”筛选。注册 ONI 实际读取的两个全局键：

- `STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.NAME`
- `STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.TOOLTIP`

`.NAME` 使用现有 `FilterName`，新增 `FilterTooltip` 作为筛选提示。简体中文 PO 文件提供“隔离锁”和“仅拆除隔离锁”；英文 PO 文件提供“Isolation Lock”和“Deconstruct Isolation Locks only”。语言选择继续由 ONI 的 `Localization.OverloadStrings` 完成，不在代码中硬编码判断中文或英文。

不复用 `FILTERLAYERS.BUILDINGS`，因为那会失去独立筛选；不直接给界面控件赋中文或英文文本，因为该方式绕过游戏本地化系统。

## 测试与验收

- 先修改资源合同测试，要求三个世界动画的 SCML Y 坐标为 `37.5`，并观察测试因当前值 `25` 而失败。
- 先添加本地化合同测试，要求 `.NAME`、`.TOOLTIP` 两个精确全局键和中英文 `FilterTooltip` 翻译，观察测试因当前实现缺失而失败。
- 修改源资源并重新生成 KAnim；验证 `off`、`on` 和 `place` 的变换均为 `Y=-75`，`ui` 仍为 `Y=0`。
- 运行全部自动测试和 Release 构建，确认零失败、零警告，并确认 DLL 不包含游戏程序集。
- 重新打包并安装到开发版模组目录，启动游戏检查加载日志没有 Harmony、动画、资源或本地化错误。
- 游戏内人工验收：隔离锁贴图边缘与逻辑格网格线对齐；中文环境显示“隔离锁”及中文提示，英文环境显示对应英文；独立拆除筛选仍能即时移除隔离锁。

## 发布包约束

本次修复必须同时更新源码、生成后的动画资源、开发版安装目录和 `dist/IsolationLock.zip`，不能只修改本机已安装副本。继续使用尚未公开发布的版本号 `0.1.0`、`minimumSupportedBuild: 744825` 和 `APIVersion: 2`。

发布前验证 ZIP 解压后的顶层目录和文件布局能被 ONI 直接识别；中英文 PO 文件、`mod.yaml`、`mod_info.yaml`、DLL、动画资源、README、许可证和发布说明均来自当前提交。发布包不得包含游戏程序集、测试产物、调试符号、临时文件、本机绝对路径或开发工具。对 Release DLL、开发版安装 DLL 和 ZIP 内 DLL 计算哈希并要求完全一致，使最终人工验证对应的就是待发布二进制。
