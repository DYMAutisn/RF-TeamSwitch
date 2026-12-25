# TeamSwitch 0.5.0 beta | Ravenfield (Windows/Mono)

退出游戏。先安装 BepInEx 5，再将压缩包中的 BepInEx 文件夹合并到 ravenfield.exe 同级目录。同一插件只保留一份 DLL。不放入 mods，不需要 Mutator、RFGT 或开发工具。卸载：退出游戏后删除 BepInEx/plugins/TeamSwitch/TeamSwitch.dll。回退：退出后替换为备份版本。

首次部署或阵亡后，在主武器上方的 TEAM 区域点击另一方队名。重新选点，再用原生部署按钮。已排入重生队列、观战、存活、非标准计分板或数据不一致时可能无法切换。仅针对双阵营普通单人对局。未验证战役、脚本模式、阵营限定武器和第三方部署界面；请先用普通遭遇战测试。首次用地图测试，勿用于重要战役存档。

Requires BepInEx 5 (Mono). Exit the game, merge BepInEx into the game folder, keep only one copy of the DLL. Click the other team while dead on the deployment screen, select a spawn point and deploy. Remove the DLL to uninstall. Experimental: standard two-team single-player matches only.

0.5.0: Unity UI, optional RFGT font/size, reuse scoreboard row, update rosters and AI indices, clear previous spawn. No direct network calls, updater or bundled fonts. The plugin runs with game permissions. Uses private game fields and optional RFGT getter; updates may break compatibility. AI-assisted development.

验证：本机游戏引用 + .NET SDK 8.0.428 编译，模拟测试不代表实机通过。源码包中运行 .\test.ps1 和 .\build.ps1；可传 -Dotnet 指向 dotnet.exe，构建可传 -Game 游戏目录。Get-FileHash 核对 DLL。未测 FPS。反馈请提供游戏版本、模式、复现步骤及去除私人信息后的相关 BepInEx 日志。

实机验收：首部署及死亡、选旧据点后双向切换、重新选点、武器与战术页隐藏、重复换队后 TAB 仅一条且分数保留、AI 敌我、切图。对照启用与禁用时相同地图、人数和画质的帧时间。

