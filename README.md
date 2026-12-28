# No Neow Reroll（禁用先古遗物重骰）

《杀戮尖塔 2》模组：关掉 YUICore 给先古之民（Neow）遗物选项挂上的「重骰」箭头。

- id：`NoYuiReroll` · 版本 1.0.0 · 作者 Coll-ed
- 适用游戏版本：0.115.0 起 · 无依赖
- 做法：Harmony 运行期把 `YuiExtra.Patches.NeowReroll.Available` 恒定改为 false，不改 YUICore 的任何文件；YUI 系列扩展内容照常可用。

## 结构

```
mod/NoYuiReroll.json    模组清单
src/ModEntry.cs         入口与补丁
NoYuiReroll.csproj      工程文件
```

## 构建

用 .NET 9 SDK 构建后把 `dist/NoYuiReroll/` 下的 dll/pdb 与 `mod/NoYuiReroll.json` 一起放进游戏的 `mods/NoYuiReroll/`。
