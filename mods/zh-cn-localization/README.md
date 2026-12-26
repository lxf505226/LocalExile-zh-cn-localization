# 简体中文

可选简体中文客户端本地化。启用游戏自带的独立 `zh-CN` 槽位并复用其现有国旗，不占用其他语言槽位；内嵌 173 张以官方英文表为底预先生成的静态简体文本表，只在 LECE 报告简体中文时注册到该槽位使用的数据目录，并同步注册部分客户端直接读取根路径的表。简体中文界面使用腾讯官方简体字体配置：华康圆体 W7（`DFPYuanW7-GB`）为主字体，提取自腾讯客户端的 Microsoft YaHei（`msyh.ttf`）为回退。

- 翻译词缀来源：台湾流亡黯道官网。
- 不改服务端、不改游戏索引、不占用法语或其他既有语言槽位。
- 简体表以英文表为底回填简体译文；缺译部分参照同版本官方繁体资料后按简体术语规范重写或人工重译，不复制繁体文件，也不在运行时依赖繁体资源。
- 只替换白名单表中的本地化字符串，数值、结构、内部键与原版一致。
- 没有逐帧钩子；加载时注册，卸载时释放。
- 英文或其他语言保持原版。
- 未覆盖的文本保留英文回退；台湾繁体资源与简体包完全隔离。新增覆盖 Words（稀有装备随机名）、Tags（装备词缀标签）、GemTags（技能石标签）、LeagueInfo（赛季说明）、CurrencyItems（通货效果说明）以及 NPCs.ShortName（小地图 NPC 短名）。

## v0.5.0（2026-12-23）

- 根路径 `Words` 保留原版英文：中文词表只注册到 `Data/Simplified Chinese/words.datc64`，修复稀有装备名括号内显示中文的问题；括号内原始英文名称由原版根表提供。
- `CurrencyItems` 补全通货效果描述与使用说明，改由根路径覆盖生效（含官方简体源按物品 Id 对齐的全部可回填行，以及旧版碎片/圣甲虫/瓦尔碎片的手工简体补齐）；保留模组自定义通货行。
- 新增 `CraftingBenchOptions`（工艺台选项名称/说明）、`HeistObjectives`、`HeistObjectiveValueDescriptions`、`HeistQuestContracts`（契约目标与奖励说明）、`HeistObjectives` 对应客户端目标名。
- 新增 `BattlePassRewards`（奇拉克宝库/通行证界面奖励标题与描述），用简体术语库补齐旧奖励宝箱名称。
- 新增 `Acts`（世界地图“异界图鉴”页签标题）；当时同时注册了 `WorldAreas` 等根路径，v0.5.2 已订正为仅在语言目录保留中文，根路径回退原版英文。
- 纯简体包共 172 张表；原版根路径 `Words` 不覆盖，根路径中文覆盖仅用于客户端直读的文本表。

## v0.5.1（2026-12-23）

- 新增 `AtlasVoidstoneSlots`：补齐异界图鉴四颗虚空石槽位的英文条件句（击败贤主、击败裂界者与塑界者、击败灭界者与焚界者、击败惊怖化形），并同时注册语言目录与根路径覆盖。
- 纯简体包增至 173 张表。

## v0.5.2（2026-12-23）

- 修复异界图鉴地图节点按住 Alt 时括号原文重复中文：`WorldAreas` 根路径不再放中文覆盖（`MapSeries`、`Quest` 同样保持根路径英文），中文只保留在语言目录；`Acts` 根路径保留中文以维持“异界图鉴”页签标题。
- 修复异界图鉴按住 Alt 弹出的命运卡卡片标题为英文：模组 Load 时读取玩家当前的根 `BaseItemTypes.datc64`，把 `AtlasNode.DivCards` 与 `AtlasNode.DivCardsHardmode` 引用的 345 张卡片名称改成“中文名（原始英文名）”，只注册到本次简体中文会话的虚拟文件覆盖；不改盘上文件、不改行数、不内嵌写死的合并表，也不影响英文或其他语言。其余卡片（含 `Stacked Deck`）保留原版英文，避免内置默认过滤器精确查名失败。
- 纯简体包仍为 173 张表；语言目录下的 `BaseItemTypes` 普通中文名保持不变。

## v0.5.3（2026-12-23）

- 字体来源：腾讯官方客户端 `Art/2DArt/Fonts/msyh.ttf`（Microsoft YaHei，21,767,952 B，SHA256 `1547ada4f8a1d8f12f154d221009b90e9389ea77f3911c8fab6494e533cf0ef2`）；主字体 `Art/2DArt/Fonts/hkyt.ttf`（华康圆体 W7 / `DFPYuanW7-GB`）为原版客户端已有文件，无需替换。
- 新增语言专属 `Metadata/UI/UISettings.Simplified Chinese.xml`（UTF-16LE BOM + CRLF，10,002 B），以腾讯官方 `Metadata/UI/UISettings.tencent.xml` 的字体段为准：`DFPYuanW7-GB` 为主字体，`Microsoft YaHei` 为 CJK 回退；回退字体文件路径使用 LECE 规范的命名空间 `Art/2DArt/Fonts/Mods/zh-cn-localization/msyh.ttf`。
- 仅当活动语言为简体中文（`Simplified Chinese`）时加载该 `UISettings`；默认 `Metadata/UI/UISettings.xml`、英文及其他语言字体配置不变。字体与配置都随 `client-assets` 载荷自动覆盖，不改盘上原版文件。
- 实机确认：登录界面、角色选择与藏身处 UI 从默认 Noto 字体切换为腾讯圆体；173 张表、简体文本和过滤器均正常。
- 说明：第三方字体 `msyh.ttf` 属于商业字体，本公开源码仓库不包含该字体，也不随仓库分发；如用户已获合法授权，请自行在本机放置。
