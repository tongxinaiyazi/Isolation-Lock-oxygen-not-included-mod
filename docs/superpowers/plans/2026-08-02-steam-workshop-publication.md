# Isolation Lock Steam Workshop Publication Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Publish the verified Isolation Lock 0.1.0 package as a public Oxygen Not Included Steam Workshop item through the official ONI uploader.

**Architecture:** Build and audit one immutable upload directory from repository sources, then use Steam's official Oxygen Not Included Uploader to create the item with approved bilingual metadata and preview. Separate local preparation from the irreversible public submission, require action-time confirmation immediately before `Publish`, and record the exact source commit and returned Workshop item ID afterward.

**Tech Stack:** C# 10, .NET Standard 2.1, PowerShell, Steam client, Oxygen Not Included Uploader (Steam App 636750), Steam Workshop for ONI App 457140.

## Global Constraints

- Project root is `D:\SOFTWARE\项目\缺氧mod\IsolationLock` on branch `main`.
- Keep Mod version `0.1.0`, `minimumSupportedBuild: 744825`, and `APIVersion: 2`.
- Use only the official `Oxygen Not Included Uploader`; do not use SteamCMD or third-party uploaders.
- Install the uploader only in the existing `E:\steam` library. The expected program directory is `E:\steam\steamapps\common\Oxygen Not Included Uploader`; stop if Steam proposes C: or another library.
- Upload `build\package\IsolationLock`, not the ZIP, source tree, Dev-install directory, or game files.
- Use title `Isolation Lock / 隔离锁`, version `0.1.0`, public visibility, preview `assets\preview.png`, and change note `Initial public release / 首次公开发布`.
- Use tags `New Features`, `Base Game`, `Spaced Out!`, and `The Bionic Booster Pack`; do not select `The Frosty Planet Pack`.
- Never enter or request the user's Steam password, Steam Guard code, CAPTCHA answer, or legal-agreement acceptance. Stop for user takeover when any appears.
- Immediately before the final public `Publish` action, show the completed form and obtain explicit action-time confirmation.
- Do not delete or overwrite the existing Dev Mod while verifying the Workshop upload.

---

### Task 1: Prepare an immutable public listing and upload directory

**Files:**
- Create: `docs/WORKSHOP_PAGE_0.1.0.md`
- Regenerate: `build/package/IsolationLock/**`
- Regenerate: `dist/IsolationLock.zip`

**Interfaces:**
- Consumes: `docs/RELEASE_NOTES_0.1.0.md`, `README.md`, `assets/preview.png`, and `tools/Build-Package.ps1`.
- Produces: an approved bilingual description and a clean `build/package/IsolationLock` directory ready for the ONI uploader.

- [ ] **Step 1: Create the exact Workshop page draft.**

```markdown
# Isolation Lock / 隔离锁

[h1]隔离锁[/h1]

立即放置一个免费、无需复制人施工的 1×1 禁入区域。隔离锁不占用砖块、背景墙、建筑、电线、管道、自动化线或运输轨道所在层。

[h2]主要功能[/h2]
[list]
[*]零材料、支持拖拽、放置即完成，并可通过独立拆除筛选即时移除。
[*]阻止普通及仿生复制人进入锁定格，但允许已经在格内的复制人步行离开。
[*]阻止复制人从相邻格操作、搬运、清扫或获取锁定格中的物品。
[*]多格建筑任一占地格被锁定时，复制人不能操作整个建筑。
[*]不影响小动物、扫地机器人、其他机器人、自动清扫器、运输、自动化或环境模拟。
[*]提供简体中文和英文文本。
[/list]

[h2]兼容性[/h2]
支持本体、眼冒金星（Spaced Out!）和仿生复制人内容。最低支持游戏 build：744825。

[h1]Isolation Lock[/h1]

Instantly place a free, Duplicant-free 1×1 exclusion zone. Isolation Locks do not consume the layer used by tiles, backwalls, buildings, wires, conduits, automation wires, or conveyor rails.

[h2]Features[/h2]
[list]
[*]Zero material cost, draggable instant placement, and instant removal through a dedicated deconstruction filter.
[*]Prevents normal and Bionic Duplicants from entering locked cells while allowing Duplicants already inside to walk out.
[*]Prevents adjacent operation, delivery, sweeping, and food pickup from locked cells.
[*]A multi-cell building becomes unavailable to Duplicants when any footprint cell is locked.
[*]Critters, Sweepy, other robots, auto-sweepers, transport, automation, and environmental simulation remain unaffected.
[*]Includes Simplified Chinese and English text.
[/list]

[h2]Compatibility[/h2]
Supports the base game, Spaced Out!, and Bionic Duplicant content. Minimum supported game build: 744825.

[h2]Credits and License / 致谢与许可[/h2]
Interaction design references the Scaffolds mod. Isolation Lock code and visual assets are original and released under the MIT License.
交互设计参考 Scaffolds 模组；隔离锁的代码与视觉资源均为原创，并采用 MIT 许可证。
```

- [ ] **Step 2: Check the draft for unverified claims and required bilingual sections.**

```powershell
rg -n '隔离锁|Isolation Lock|744825|Scaffolds|MIT License|Spaced Out|Bionic' .\docs\WORKSHOP_PAGE_0.1.0.md
```

Expected: every required term appears; the draft contains no Frosty Planet Pack compatibility claim or external account information.

- [ ] **Step 3: Commit the immutable listing copy before rebuilding.**

```powershell
git add -- docs/WORKSHOP_PAGE_0.1.0.md
git commit -m "docs: prepare Steam Workshop listing"
```

- [ ] **Step 4: Rebuild, package, and reinstall from the listing commit.**

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\Build-Package.ps1 -Install
```

Expected: all 18 tests pass; Release build reports 0 warnings and 0 errors; no game/runtime assembly is bundled; the Dev install and ZIP are refreshed.

- [ ] **Step 5: Audit the exact upload directory.**

```powershell
$uploadRoot = (Resolve-Path -LiteralPath '.\build\package\IsolationLock').Path
$required = @(
  'IsolationLock.dll', 'mod.yaml', 'mod_info.yaml', 'preview.png',
  'translations\en.po', 'translations\zh.po', 'translations\zh_klei.po',
  'anim\assets\isolockx\isolockx_anim.bytes',
  'anim\assets\isolockx\isolockx_build.bytes',
  'anim\assets\isolockx\isolockx.png'
)
foreach ($relativePath in $required) {
  if (-not (Test-Path -LiteralPath (Join-Path $uploadRoot $relativePath))) {
    throw "Missing upload file: $relativePath"
  }
}
$forbidden = @(Get-ChildItem -LiteralPath $uploadRoot -Recurse -File | Where-Object {
  $_.Name -match '^(0Harmony|Assembly-CSharp|UnityEngine.*)\.dll$' -or
  $_.Extension -in @('.pdb', '.cs', '.csproj', '.slnx', '.tmp')
})
if ($forbidden.Count -gt 0) { throw "Forbidden upload files: $($forbidden.FullName -join ', ')" }
$localPaths = @(rg -n 'D:\\SOFTWARE|C:\\Users\\ASUS|AppData\\Local\\Temp' $uploadRoot)
if ($LASTEXITCODE -notin @(0, 1)) { throw 'Upload path scan failed.' }
if ($localPaths.Count -gt 0) { throw "Local paths found: $($localPaths -join '; ')" }
```

Expected: all required files exist; no forbidden file or local developer path is found.

- [ ] **Step 6: Record the immutable source commit and upload DLL hash for later publication evidence.**

```powershell
Write-Output "UPLOAD_SOURCE_COMMIT=$(git rev-parse HEAD)"
Write-Output "UPLOAD_DLL_SHA256=$((Get-FileHash -LiteralPath '.\build\package\IsolationLock\IsolationLock.dll' -Algorithm SHA256).Hash)"
```

Expected: the execution transcript contains one labeled full Git commit SHA and one labeled SHA-256 value captured before launching the uploader.

---

### Task 2: Install the official uploader on E:

**Files:**
- Install only: `E:\steam\steamapps\common\Oxygen Not Included Uploader\**`
- Steam manifest: `E:\steam\steamapps\appmanifest_636750.acf`

**Interfaces:**
- Consumes: the existing logged-in Steam client and Steam App 636750.
- Produces: an installed, launchable official ONI uploader without placing the program on C:.

- [ ] **Step 1: Ask for explicit action-time permission to install `Oxygen Not Included Uploader` through Steam on E:.**

Expected: do not start installation until the user explicitly approves it.

- [ ] **Step 2: Open the uploader's Steam installation flow and inspect the selected library before confirming.**

Expected: Steam shows the `E:\steam` library. If it shows C: or another library, cancel the dialog and report the mismatch.

- [ ] **Step 3: Confirm installation only when the target is E:, then wait for Steam to complete.**

Expected program directory:

```text
E:\steam\steamapps\common\Oxygen Not Included Uploader
```

- [ ] **Step 4: Verify the manifest and executable location without exposing account data.**

```powershell
Get-Content -LiteralPath 'E:\steam\steamapps\appmanifest_636750.acf'
Get-ChildItem -LiteralPath 'E:\steam\steamapps\common\Oxygen Not Included Uploader' -File -Recurse
```

Expected: the manifest and uploader program files are located on E:; no uploader program directory was created on C:.

---

### Task 3: Fill and review the public Workshop submission

**Files transmitted to Steam:**
- Content folder: `D:\SOFTWARE\项目\缺氧mod\IsolationLock\build\package\IsolationLock`
- Preview image: `D:\SOFTWARE\项目\缺氧mod\IsolationLock\assets\preview.png`
- Description text: `D:\SOFTWARE\项目\缺氧mod\IsolationLock\docs\WORKSHOP_PAGE_0.1.0.md` excluding its Markdown `#` document-title line

**Interfaces:**
- Consumes: the installed uploader and all approved Workshop fields.
- Produces: a fully populated, not-yet-submitted public Workshop form.

- [ ] **Step 1: Launch `Oxygen Not Included Uploader`; stop for user takeover if Steam login, Steam Guard, CAPTCHA, or a legal agreement appears.**

- [ ] **Step 2: Choose `Add` or the uploader's equivalent new-Mod action.**

- [ ] **Step 3: Fill the exact text fields.**

```text
Title: Isolation Lock / 隔离锁
Version: 0.1.0
Change note: Initial public release / 首次公开发布
Content folder: D:\SOFTWARE\项目\缺氧mod\IsolationLock\build\package\IsolationLock
Preview image: D:\SOFTWARE\项目\缺氧mod\IsolationLock\assets\preview.png
```

Paste the approved body from `docs/WORKSHOP_PAGE_0.1.0.md` into the description field without the first Markdown document-title line.

- [ ] **Step 4: Select exactly the approved tags and visibility.**

```text
Visibility: Public
Tags: New Features; Base Game; Spaced Out!; The Bionic Booster Pack
Not selected: The Frosty Planet Pack
```

- [ ] **Step 5: Capture the completed form and compare every field against Tasks 1 and 3.**

Expected: no source folder, ZIP path, C: uploader path, unapproved tag, private visibility, password, or personal data is present.

- [ ] **Step 6: Stop immediately before the final `Publish` button and request explicit action-time confirmation.**

Expected: no files or public page are submitted until the user confirms the exact completed form.

---

### Task 4: Submit, handle Steam requirements, and verify the public item

**Files:**
- Create after success: `docs/WORKSHOP_PUBLICATION_0.1.0.md`

**Interfaces:**
- Consumes: the user-confirmed completed form.
- Produces: a public ONI Workshop item, item ID, page URL, and publication evidence.

- [ ] **Step 1: Click `Publish` once and wait for the uploader's completion result; do not retry while the first submission is pending.**

- [ ] **Step 2: If Steam requires the Workshop Legal Agreement, stop and hand control to the user.**

Expected: the user personally reads and accepts the agreement. Resume only after the user states it is complete.

- [ ] **Step 3: Copy the numeric item ID returned by Steam, append it to `https://steamcommunity.com/sharedfiles/filedetails/?id=`, and open that exact item page.**

The numeric ID must come from Steam; never invent, derive, or substitute it.

- [ ] **Step 4: Verify the public page.**

Confirm the page is public and shows the approved title, preview, bilingual description, version/change note where exposed, and four approved tags. If first-upload agreement handling left it hidden, do not claim public success until the page visibly reports public access.

- [ ] **Step 5: Verify the uploaded item content without deleting the Dev copy.**

Use Steam's returned item details or downloaded Workshop content to confirm the item contains the same required file set as Task 1. If subscribing would create a duplicate `staticID`, report it instead of removing the Dev Mod.

- [ ] **Step 6: Read the labeled commit and DLL hash from the Task 1 execution transcript, then use `apply_patch` to create the publication evidence file with the literal observed values.**

The file must contain the heading `Isolation Lock 0.1.0 Steam Workshop publication` and these exact fields: publication date `2026-08-02`; visibility `Public`; the literal numeric item ID copied in Step 3; the exact Steam item URL opened in Step 3; the `UPLOAD_SOURCE_COMMIT` and `UPLOAD_DLL_SHA256` values captured in the Task 1 execution transcript; title `Isolation Lock / 隔离锁`; the four approved tags; uploader path `E:\steam\steamapps\common\Oxygen Not Included Uploader`; and a verification statement that the public page fields and uploaded content were checked after submission. Do not put symbolic values, guessed IDs, or unverified claims in the committed file.

- [ ] **Step 7: Commit publication evidence without rebuilding or silently changing the already-uploaded binary.**

```powershell
git add -- docs/WORKSHOP_PUBLICATION_0.1.0.md
git commit -m "docs: record Steam Workshop publication"
git status --short --branch
```

Expected: evidence is committed on `main` and the working tree is clean. The evidence file identifies the earlier upload-source commit rather than implying the uploaded DLL was built from the evidence commit.
