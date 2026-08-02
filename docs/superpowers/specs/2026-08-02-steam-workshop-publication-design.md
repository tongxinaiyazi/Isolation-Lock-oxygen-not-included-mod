# Isolation Lock Steam 创意工坊公开发布设计

## 目标

使用 Steam 库中的官方 `Oxygen Not Included Uploader`，把已经通过测试和发布包审计的 Isolation Lock 0.1.0 创建为 Oxygen Not Included 的公开创意工坊条目。发布操作只上传游戏运行所需文件和页面素材，不上传源码、测试、构建工具或游戏程序集。

## 发布方式

采用 ONI 官方上传器，不使用 SteamCMD 或第三方上传器。官方上传器当前尚未安装，因此在实际安装前必须再次取得用户确认。Steam 客户端必须保持登录；任何密码、Steam Guard、验证码或创意工坊法律协议均由用户本人处理，代理不得代填或代为接受。

上传器的内容目录使用重新构建后的 `build/package/IsolationLock`，而不是 `dist/IsolationLock.zip` 或项目根目录。上传前重新运行 `tools/Build-Package.ps1 -Install`，要求 18 项测试全部通过、Release 构建零警告零错误，并重新审计上传目录不含源码、调试符号、测试产物、本机绝对路径及 ONI、Harmony、Unity 程序集。

## 创意工坊字段

- 标题：`Isolation Lock / 隔离锁`
- 版本：`0.1.0`
- 可见性：公开
- 预览图：`assets/preview.png`，当前为 512×512 原创红黑隔离锁图标
- 更新说明：`Initial public release / 首次公开发布`
- 分类标签：`New Features`
- 兼容性标签：`Base Game`、`Spaced Out!`、`The Bionic Booster Pack`
- 不添加 `The Frosty Planet Pack`，因为当前没有该内容包的专项验证证据

页面说明使用简体中文和英文双语，内容来自 `docs/RELEASE_NOTES_0.1.0.md` 和 README 的已验证描述。说明涵盖零成本即时放置、单格复制人禁入、相邻工作与锁定格食物访问阻止、多格建筑占地判断、复制人撤离、机器人和环境模拟不受影响、支持范围、最低 build 744825、MIT 许可，以及交互设计参考 Scaffolds。不得加入未经验证的兼容性、性能或行为承诺。

## 发布流程与外部操作边界

在 Steam 中安装并启动 `Oxygen Not Included Uploader`，创建新 Mod，填写上述字段，选择发布内容目录和预览图。点击最终 `Publish` 会向 Steam 上传文件并代表用户创建公开页面，属于不可在上传过程中取消的外部提交；必须在点击前展示最终表单并再次取得用户确认。

如果 Steam 因首次贡献要求接受创意工坊协议，上传条目可能暂时保持隐藏。此时停止自动操作，由用户本人阅读并接受协议；完成后再核对或切换公开可见性。不得代表用户接受法律协议、输入密码、Steam Guard 代码或处理验证码。

## 发布后验证

- 记录 Steam 返回的创意工坊条目 ID 和页面链接。
- 打开条目页面，确认标题、预览图、双语说明、四个标签和公开状态正确。
- 确认上传内容能够由 Steam 下载，且包含 `IsolationLock.dll`、元数据、三份翻译和 KAnim 资源，不包含禁带文件。
- 不删除现有 Dev 安装；若订阅测试导致相同 `staticID` 的重复副本，先报告冲突并请求用户决定如何隔离测试，不擅自删除本地 Mod。
- 把条目 ID、链接、首次发布日期和发布结果记录到项目发布文档；如果上传失败，不重复盲目提交，先读取上传器或 Steam 日志确定原因。
