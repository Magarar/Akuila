---
name: sts2-core-ref
description: >-
  该 Skill 提供杀戮尖塔2 (Slay the Spire 2) 反编译源码 (Core 模块) 的导航与参考能力。
  当编写 STS2 Mod 时需要查阅游戏底层 API、基类定义、Hook 回调、枚举值、
  资源路径约定或已有游戏内容的实现方式时，使用此 Skill。
---

# STS2 Core 源码参考

## 1. 概述

杀戮尖塔2 游戏引擎反编译源码，基于 Godot + C# 开发。命名空间 `MegaCrit.Sts2.Core`。

**源码根目录**: `{{STS2_SOURCE_ROOT}}`

> ⚠️ **注意**：`{{STS2_GAME_ROOT}}` 下的 `.cs` 是 1B 空占位，不要使用。
> **只有** `{{STS2_SOURCE_ROOT}}` 下的文件才是真实的反编译源码。

### 🚫 重要规则：禁止使用终端命令搜索源码

查阅 STS2 源码时，**绝对禁止**使用 `execute_command` 工具执行 `grep`、`findstr`、`dir`、`powershell` 等终端命令去搜索/匹配代码。

**允许的搜索方式**（只使用以下工具）：
- `read_file` — 直接读取已知路径的源文件
- `search_content` — 在工作区内搜索代码模式（目录参数使用上面的真实源码根目录）
- `search_file` — 按文件名模式查找文件
- `list_files` — 查看目录结构

**参考文档**：
- `references/base-classes.md` — 所有模型基类及其可 override 成员
- `references/hooks-reference.md` — 完整 Hook 回调列表
- `references/key-systems.md` — 关键系统概览与枚举速查
3. **Rider/ReSharper 反编译缓存** — 编写代码时 IDE 会自动从 DLL 反编译显示 API 签名

查阅详细的参考文件以获取完整的 API 信息：
- `references/base-classes.md` — 所有模型基类及其可 override 成员
- `references/hooks-reference.md` — 完整 Hook 回调列表
- `references/key-systems.md` — 关键系统概览与枚举速查

## 2. 代码目录导航

需要查找特定功能时，根据以下映射定位源文件：

### 2.1 Models/ — 游戏数据定义

所有游戏内容继承自 `AbstractModel`。通过类名搜索即可定位文件。

| 要查找 | 目录 | 基类 | 数量 |
|--------|------|------|------|
| 卡牌实现 | `Models/Cards/` | `CardModel` | 500 |
| 能力实现 | `Models/Powers/` | `PowerModel` | 260 |
| 遗物实现 | `Models/Relics/` | `RelicModel` | 298 |
| 怪物实现 | `Models/Monsters/` | `MonsterModel` | 121 |
| 事件实现 | `Models/Events/` | `EventModel` | 68 |
| 药水实现 | `Models/Potions/` | `PotionModel` | 64 |
| 角色实现 | `Models/Characters/` | `CharacterModel` | 9 |
| 遭遇配置 | `Models/Encounters/` | `EncounterModel` | ~90 |
| 附魔效果 | `Models/Enchantments/` | `EnchantmentModel` | ~30 |
| 痛苦效果 | `Models/Afflictions/` | `AfflictionModel` | 7 |
| 跑酷修饰器 | `Models/Modifiers/` | `ModifierModel` | 16 |
| 灵魂球 | `Models/Orbs/` | `OrbModel` | 5 |
| 徽章 | `Models/Badges/` | `BadgeModel` | ~35 |
| 卡池 | `Models/CardPools/` | - | 13 |

**基类文件** (均在 `Models/` 根目录):
- `AbstractModel.cs` (42.57 KB) — 根基类
- `CardModel.cs` (74.65 KB) — 卡牌基类
- `PowerModel.cs` (23.94 KB) — 能力基类
- `RelicModel.cs` (24.86 KB) — 遗物基类
- `MonsterModel.cs` (21.2 KB) — 怪物基类
- `ModelDb.cs` (27.05 KB) — 模型数据库

### 2.2 Entities/ — 运行时实体

| 目录 | 说明 |
|------|------|
| `Entities/Players/Player.cs` | 玩家实例 (38.55 KB) |
| `Entities/Creatures/Creature.cs` | 生物基类 (30.92 KB) |
| `Entities/Cards/` | 运行时卡牌状态 |

### 2.3 系统/逻辑

| 目录 | 说明 |
|------|------|
| `Hooks/Hook.cs` | Hook 回调系统 (94 KB) |
| `Combat/` | 战斗核心循环 |
| `GameActions/` | 玩家动作 |
| `Commands/` | 战斗动画/效果命令 |
| `Runs/` | 跑酷流程管理 |
| `Rooms/` | 房间类型 |
| `Map/` | 地图生成 |
| `Rewards/` | 奖励系统 |
| `MonsterMoves/` | 怪物 AI/意图 |
| `Localization/` | 本地化 |
| `Modding/` | Mod 系统 |
| `Modding/ModInitializerAttribute.cs` | Mod 入口属性 |
| `Saves/` | 存档系统 |
| `Timeline/` | 时间线/解锁系统 |
| `Random/` | 随机数系统（Rng 类） |

## 3. 使用流程

编写 Mod 时遇到以下场景，按步骤操作：

### 3.1 查看已有实现作为参考

需要创建卡牌/能力/遗物时：

1. 在 `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Cards\` 中搜索类似功能的已有卡牌
2. 在 `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Powers\` 中搜索类似能力
3. 在 `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Extensions\` 中查看各个 Tracker 的实现模式
4. 阅读其 override 的方法和属性，模仿其模式

### 3.2 查找可用 API

1. 需要知道卡牌能 override 什么 → 阅读 `references/base-classes.md` 中 CardModel 部分
2. 需要知道遗物能响应什么事件 → 阅读 `references/base-classes.md` 中 RelicModel 部分
3. 需要知道能力能修改什么数值 → 阅读 `references/base-classes.md` 中 PowerModel 部分
4. 需要监听特定游戏事件 → 阅读 `references/hooks-reference.md`
5. 需要查看枚举值 → 阅读 `references/key-systems.md` 中枚举速查
6. 需要 Mod 项目中的模式参考 → 查看 `PersonalMod` 项目的 Extensions/ 目录

### 3.3 查看资源路径约定

需要为 Mod 资源命名时，参考已有游戏内容的路径格式：

- 卡牌肖像: `atlases/card_atlas.sprites/{pool_title}/{entry}.tres`
- 能力图标: `atlases/power_atlas.sprites/{entry}.tres`
- 遗物图标: `atlases/relic_atlas.sprites/{iconbasename}.tres`
- 本地化键: `{category}/{entry}.{field}`

### 3.4 查找系统交互

需要与特定系统交互时：

- 战斗中修改伤害 → 搜索 `ModifyDamage` 在 `Hook.cs` 和 `PowerModel.cs`
- 战斗中修改格挡 → 搜索 `ModifyBlock` 在 `Hook.cs` 和 `PowerModel.cs`
- 卡牌打出效果 → override `CardModel.OnPlay()`
- 战斗结束触发 → override `RelicModel.AfterCombatVictory()` 或 Hook
- 抽牌/弃牌时触发 → 查阅 `references/hooks-reference.md` 中卡牌相关 Hook
- 随机数生成 → 使用 `MegaCrit.Sts2.Core.Random.Rng` 类的静态实例

## 4. 关键 API 速查

### 4.1 常用命名空间

| 命名空间 | 说明 | 用途 |
|----------|------|------|
| `MegaCrit.Sts2.Core.Models` | 模型定义（CardModel, PowerModel 等） | 继承基类 |
| `MegaCrit.Sts2.Core.Entities.Cards` | 运行时卡牌类型（CardType 枚举） | 判断卡牌类型 |
| `MegaCrit.Sts2.Core.Entities.Creatures` | 生物实体（Creature） | 获取怪物/玩家引用 |
| `MegaCrit.Sts2.Core.Entities.Players` | 玩家实体（Player, PileType） | 操作牌堆 |
| `MegaCrit.Sts2.Core.Combat` | 战斗事件（CardPlayedEvent 等） | 订阅生命周期 |
| `MegaCrit.Sts2.Core.Commands` | 命令链（DamageCmd, PowerCmd 等） | 执行战斗效果 |
| `MegaCrit.Sts2.Core.GameActions.Multiplayer` | 游戏动作（PlayerChoiceContext） | 卡牌/动作逻辑 |
| `MegaCrit.Sts2.Core.Localization.DynamicVars` | 动态变量（DynamicVar, DamageVar） | 卡牌数值 |
| `MegaCrit.Sts2.Core.ValueProps` | 数值属性（ValueProp） | 区分伤害来源类型 |
| `MegaCrit.Sts2.Core.Modding` | Mod 注册（ModelDb, ModTypeDiscoveryHub） | 注册 Mod 内容 |
| `MegaCrit.Sts2.Core.Random` | 随机数系统（Rng 类） | 获取随机数 |
| `STS2RitsuLib` | RitsuLib 框架（RitsuLibFramework） | 订阅生命周期事件、自动注册 |

### 4.2 Rng 随机数 API（已从真实源码 `Rng.cs` 确认）

**命名空间**: `MegaCrit.Sts2.Core.Random`
**类**: `Rng`
**源码根目录**: `{{STS2_SOURCE_ROOT}}`

**静态实例**:

| 实例 | 说明 |
|------|------|
| `Rng.Chaotic` | 混乱随机，基于 Unix 时间戳种子，不可预测 |

**构造**:
```csharp
public Rng(uint seed = 0U, int counter = 0)
public Rng(uint seed, string name)  // seed + name 哈希组合
```

**完整方法签名**:

| 方法 | 返回 | 说明 |
|------|------|------|
| `NextInt(int maxExclusive = int.MaxValue)` | `int` | `[0, maxExclusive)` |
| `NextInt(int minInclusive, int maxExclusive)` | `int` | `[minInclusive, maxExclusive)` |
| `NextFloat(float max = 1f)` | `float` | `[0, max)` |
| `NextFloat(float min, float max)` | `float` | `[min, max)` |
| `NextDouble()` | `double` | `[0, 1)` |
| `NextDouble(double min, double max)` | `double` | `[min, max)` |
| `NextBool()` | `bool` | true/false 各 50% |
| `NextUnsignedInt(uint maxExclusive = uint.MaxValue)` | `uint` | `[0, maxExclusive)` |
| `NextUnsignedInt(uint minInclusive, uint maxExclusive)` | `uint` | `[minInclusive, maxExclusive)` |
| `NextGaussianFloat(float mean=0, float stdDev=1, float min=0, float max=1)` | `float` | 高斯分布 |
| `NextGaussianDouble(double mean=0, double stdDev=1, double min=0, double max=1)` | `double` | 高斯分布 |
| `NextGaussianInt(int mean, int stdDev, int min, int max)` | `int` | 高斯分布整数 |
| `NextItem<T>(IEnumerable<T> items)` | `T` | 从集合中随机取一项 |
| `WeightedNextItem<T>(IEnumerable<T> items, Func<T, float> weightFetcher)` | `T` | 带权重的随机选取 |
| **`Shuffle<T>(IList<T> list)`** | `void` | **就地 Fisher-Yates 洗牌** |
| `FastForwardCounter(int targetCount)` | `void` | 快进计数器到指定值 |

**属性**: `int Counter { get; set; }`, `uint Seed { get; }`

**推荐用法（洗牌）**:
```csharp
using MegaCrit.Sts2.Core.Random;

var list = new List<CardModel> { ... };
Rng.Chaotic.Shuffle(list); // 直接就地洗牌，最简洁
```

### 4.3 生命周期事件速查

| 事件类型 | 触发时机 | 关键属性 |
|----------|----------|----------|
| `CombatStartingEvent` | 战斗开始时 | - |
| `SideTurnStartedEvent` | 回合开始时 | `Side` (CombatSide) |
| `CardPlayingEvent` | 卡牌打出前（早于 OnPlay） | `CardPlay?.Card` |
| `CardPlayedEvent` | 卡牌打出后（晚于 OnPlay） | `CardPlay`, `CombatState` |

### 4.4 Tracker 实现模式

所有 Tracker 遵循统一的 3 件套模式：

1. **接口（Interface）** — 定义卡牌需要实现的合约
2. **自定义 DynamicVar（可选）** — 继承 `DamageVar` 重写 `UpdateCardPreview`
3. **静态 Tracker 类** — 含 `_initialized` 标志，`Initialize()` 订阅事件

参考实现路径：`D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Extensions\`

## 5. 反编译代码阅读提示

源码为 ILSpy/反编译产出，有以下特征：

- `// Token: 0x...` 注释是 IL 元数据标记，可忽略
- `[Nullable]`, `[NullableContext]` 属性是反编译器添加的可空注解
- `<>z__ReadOnlySingleElementList` 是编译器生成的只读列表类型
- async 方法的 state machine 结构 (`<MethodName>d__N`) 是编译器生成
- `DefaultInterpolatedStringHandler` 是字符串插值的编译结果
- 部分泛型参数名丢失 (显示为 `T` 而非原始名)

**阅读技巧**: 关注业务逻辑而非编译器生成代码。重点看方法签名、override 的属性、构造函数参数和 DynamicVars 定义。
