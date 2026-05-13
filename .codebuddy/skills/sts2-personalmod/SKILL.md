---
name: sts2-personalmod
description: >-
  自用前置 MOD「Debu999PersonalMod」参考 Skill。
  提供 8 大自定义游戏系统（连携/连击/魔力增幅/爆能强化/激奏/结晶/吟唱/谢幕曲）、
  12 张示例卡牌、3 个能力、及对应的接口/Tracker/DynamicVar 速查。
  可在 PersonalMod 工程中搜索 C# 脚本和资源文件。
auto_trigger: false
trigger_priority: 50
---

# Debu999PersonalMod — 自用前置 MOD 参考

## 概述

**Mod ID**: `Debu999PersonalMod`  
**作者**: Debu  
**依赖**: `STS2-RitsuLib`  
**项目路径**: `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\`  
**C# 代码**: `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\`  
**Godot 资源**: `D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalMod\`

> 本 Mod 设计为"自用前置库"，提供可复用的卡牌属性系统和机制模板。
> Akuila123 等其它 Mod 通过添加项目引用 (`Debu999PersonalMod.dll`) 来使用这些系统。

---

## 一、提供的 8 大自定义游戏系统

每个系统 = 一个接口 + 一个静态 Tracker 类 + 可选的自定义 DynamicVar。

### 速查表

| 系统 | 接口 | Tracker 类名 (文件) |
|------|------|--------------------|
| 连携 (Combo) | `IComboCard` | `ComboTracker` (`Extensions/ComboTracker.cs`) |
| 连击 (Rapid) | `IRapidCard` | `RapidTracker` (`Extensions/RapidTracker.cs`) |
| 魔力增幅 (Amplify) | `IAmplifyCard` | `AmplifyTracker` (`Extensions/AmplifyTracker.cs`) |
| 爆能强化 (Overcharge) | `IOverchargeCard` | `OverchargeTracker` (`Extensions/OverchargeTracker.cs`) |
| 激奏 (Accelerate) | `IAccelerateCard` | `AccelerateTracker` (`Extensions/AccelerateTracker.cs`) |
| 结晶 (Crystallize) | `ICrystallizeCard` | `CrystallizeTracker` (`Extensions/CrystallizeTracker.cs`) |
| 谢幕曲 (CurtainCall) | `IRemovablePower` | `CurtainCallTracker` (`Extensions/CurtainCallTracker.cs`) |
| 吟唱 (Chant) | — (抽象基类) | `ChantPower` (`Powers/ChantPower.cs`) |

> **所有 Tracker 在 `MainFile.Initialize()` 中被集中初始化。**

---

### 1.1 连携 — Combo

**接口**: `IComboCard`  
**文件**: `Extensions/ComboTracker.cs`  
**逻辑**: 整个战斗中累计出牌数，达到阈值后触发额外效果（每张新卡每次战斗只触发一次）。

```csharp
public interface IComboCard
{
    int ComboThreshold { get; }   // 连携阈值（如 7）
    void OnComboTriggered();      // 达到阈值时的回调
}
```

**自定义 DynamicVar**: `ComboDamageVar` — 在预览中自动累加连携奖励伤害。

---

### 1.2 连击 — Rapid

**接口**: `IRapidCard`  
**文件**: `Extensions/RapidTracker.cs`  
**逻辑**: 本回合出牌数累加，每回合重置。

```csharp
public interface IRapidCard
{
    int RapidProgress { get; }    // 本回合已出牌数（通过 Tracker 获取）
}
```

**自定义 DynamicVar**: `RapidDamageVar` — 预览时自动加上 `RapidProgress` 点伤害。

---

### 1.3 魔力增幅 — Amplify

**接口**: `IAmplifyCard`  
**文件**: `Extensions/AmplifyTracker.cs`  
**逻辑**: 打出技能牌时自动累积层数。`IAmplifyCard` 打出时消耗当前层数，每层加固定伤害。

```csharp
public interface IAmplifyCard
{
    int AmplifyDamagePerStack { get; }  // 每层增幅加的伤害（如 6）
}
```

**自定义 DynamicVar**: `AmplifyDamageVar` — 预览时显示 `当前层数 × 每层伤害`。

---

### 1.4 爆能强化 — Overcharge

**接口**: `IOverchargeCard`  
**文件**: `Extensions/OverchargeTracker.cs`  
**逻辑**: 当前能量 ≥ 指定值时，自动切换为强化版（更高伤害）。

```csharp
public interface IOverchargeCard
{
    int OverchargeCost { get; }          // 爆能需求费用
    int OverchargeDamage { get; }        // 爆能后的伤害值
    DamageVar OverchargeDamageVar { get; } // 爆能后的 DynamicVar
}
```

**自定义 DynamicVar**: `OverchargeDamageVar` — 预览时根据当前能量自动切换显示伤害。

---

### 1.5 激奏 — Accelerate

**接口**: `IAccelerateCard`  
**文件**: `Extensions/AccelerateTracker.cs`  
**逻辑**: 当前能量 < 基础费用时，自动变为低费技能牌（切换效果）。

```csharp
public interface IAccelerateCard
{
    int AccelerateCost { get; }          // 激奏后的费用
    int AccelerateBlock { get; }         // 激奏后的格挡值
    // 打牌时需调用 AccelerateTracker.OnAcceleratePlay() 处理逻辑
}
```

---

### 1.6 结晶 — Crystallize

**接口**: `ICrystallizeCard`  
**文件**: `Extensions/CrystallizeTracker.cs`  
**逻辑**: 当前能量 < 基础费用时，自动变为低费能力牌（切换效果）。

```csharp
public interface ICrystallizeCard
{
    int CrystallizeCost { get; }              // 结晶后的费用
    int CrystallizeStrength { get; }          // 结晶获得的力量值
    // 打牌时需调用 CrystallizeTracker.OnCrystallizePlay() 处理逻辑
}
```

---

### 1.7 谢幕曲 — CurtainCall

**接口**: `IRemovablePower`  
**文件**: `Extensions/CurtainCallTracker.cs`  
**逻辑**: 能力（Power）被移除时统一触发回调。

```csharp
public interface IRemovablePower
{
    void OnPowerRemoved();  // 能力被移除时的回调
}
```
> 在 `PowerModel` 的 `OnRemoved` 方法中调用 `CurtainCallTracker.OnPowerRemoved(this)` 来触发。

---

### 1.8 吟唱 — Chant

**抽象基类**: `ChantPower`  
**文件**: `Powers/ChantPower.cs`  
**逻辑**: 倒计时型能力。每回合开始递减计数，归零时触发效果并自动移除。

```csharp
public abstract partial class ChantPower : ModPowerTemplate
{
    // Type = PowerType.Buff
    // StackType = PowerStackType.Counter
    // InstanceType = PowerInstanceType.Instanced

    protected abstract void OnChantTrigger();      // 计数归零时触发
    protected virtual void OnChantRemoved() { }    // 移除时回调（可选）

    public override void AfterPlayerTurnStart();    // 递减计数的主逻辑
}
```

**子类**:
- `ChantDamagePower` — 吟唱结束时对**所有敌人**造成伤害
- `ChantExplosionPower` — 能力被移除时（谢幕曲）对**所有敌人**造成伤害

---

## 二、8 个自定义关键词

**文件**: `CardKeywords/MyKeyword.cs`  
**注册方式**: 使用 `[RegisterOwnedCardKeyword]` 属性

| 关键词 | 变量名 | 中文名 | 说明 |
|--------|--------|--------|------|
| `Combo` | `Combo` | 连携 | 本场战斗出牌数 |
| `Rapid` | `Rapid` | 连击 | 本回合出牌数 |
| `BURST` | `BURST` | 魔力增幅 | 打出技能牌或通过其他方式触发 |
| `Overcharge` | `Overcharge` | 爆能强化 | 当费用大于指定费用时强化 |
| `Accelerate` | `Accelerate` | 激奏 | 当费用不足时，变为技能牌打出 |
| `Crystallize` | `Crystallize` | 结晶 | 当费用不足时，变为能力牌打出 |
| `Chant` | `Chant` | 吟唱 | 回合开始计数-1，触发效果 |
| `CurtainCall` | `CurtainCall` | 谢幕曲 | 能力被移除时触发 |

> 关键词变量为 `static readonly string` 类型，可在卡牌描述中用 `{keywordName}` 引用。

---

## 三、12 张示例卡牌

所有卡牌均继承 `ModCardTemplate`，注册到 `ColorlessCardPool`。

| 文件名 | 类名 | 费用 | 类型 | 稀有度 | 演示系统 |
|--------|------|------|------|--------|---------|
| `TestCard.cs` | `TestCard` | 0 | Skill | Common | 基础: 抽1+伤害1+格挡1 |
| `ChaosOrb.cs` | `ChaosOrb` | 0 | Skill | Uncommon | 随机化充能球 |
| `EmergencyAvoidance.cs` | `EmergencyAvoidance` | 1 | Skill | Uncommon | 获得格挡，怪物攻击回手 |
| `ChantOfDamage.cs` | `ChantOfDamage` | 1 | Power | Common | 吟唱 + 延迟AOE |
| `ChantOfExplosion.cs` | `ChantOfExplosion` | 1 | Power | Common | 吟唱 + 谢幕曲AOE |
| `TestComboCard.cs` | `TestComboCard` | 1 | Attack | Uncommon | **连携**7: 额外10伤害 |
| `TestRapidCard.cs` | `TestRapidCard` | 1 | Attack | Common | **连击**: 本回合每牌+1伤 |
| `TestAmplifyCard.cs` | `TestAmplifyCard` | 1 | Attack | Uncommon | **魔力增幅**: 每层+6伤 |
| `TestAmplifyTrigger.cs` | `TestAmplifyTrigger` | 1 | Skill | Common | 触发手牌中所有增幅卡3次 |
| `TestOverchargeCard.cs` | `TestOverchargeCard` | 1 | Attack | Uncommon | **爆能强化**2: 改21伤 |
| `TestAccelerateCard.cs` | `TestAccelerateCard` | 2 | Attack | Uncommon | **激奏**1: 改9格挡(技能) |
| `TestCrystallizeCard.cs` | `TestCrystallizeCard` | 1 | Attack | Uncommon | **结晶**0: 改3力量(能力) |

---

## 四、3 个 Powers

| 文件 | 类名 | 继承自 | 说明 |
|------|------|--------|------|
| `ChantPower.cs` | `ChantPower` (abstract) | `ModPowerTemplate` | 吟唱基类 |
| `ChantDamagePower.cs` | `ChantDamagePower` | `ChantPower` | 吟唱结束AOE伤害 |
| `ChantExplosionPower.cs` | `ChantExplosionPower` | `ChantPower` + `IRemovablePower` | 谢幕曲AOE伤害 |

> `ChantPower` 使用 `PowerType.Buff` + `PowerStackType.Counter` + `PowerInstanceType.Instanced`。

---

## 五、自定义 DynamicVar 速查

| DynamicVar 类 | 对应系统 | 作用 |
|---------------|---------|------|
| `ComboDamageVar` | Combo | 预览时自动加连携奖励伤害 |
| `RapidDamageVar` | Rapid | 预览时自动加连击奖励伤害 |
| `AmplifyDamageVar` | Amplify | 预览时自动加增幅层数×每层伤害 |
| `OverchargeDamageVar` | Overcharge | 预览时根据能量切换伤害显示 |

---

## 六、如何在自己的卡牌中使用这些系统

### 6.1 在 `.csproj` 中添加引用

```xml
<Reference Include="Debu999PersonalMod">
  <HintPath>$(Sts2Dir)\mods\Debu999PersonalMod\Debu999PersonalMod.dll</HintPath>
</Reference>
```

### 6.2 在 `Akuila123.json` 中声明依赖

```json
"dependencies": ["STS2-RitsuLib","Debu999PersonalMod"]
```

### 6.3 实现接口示例

```csharp
// 连携卡牌
[RegisterCard]
public partial class MyComboCard : ModCardTemplate, IComboCard
{
    public int ComboThreshold => 7;
    public void OnComboTriggered() { /* 额外效果 */ }
    
    protected override IEnumerable<CanonicalVariable> CanonicalVars => [
        new ComboDamageVar(12, ValueProp.Move),  // 基础12伤害+连携奖励
        // ...
    ];
}
```

---

## 七、文件搜索指引

本 Skill 可以在 PersonalMod 工程中搜索文件。常用搜索：

| 搜索意图 | 命令 |
|---------|------|
| 查找所有 C# 文件 | `search_file "*.cs" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\" true true` |
| 查找所有卡牌 | `search_file "*Card*.cs" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Cards\" true true` |
| 查找所有 Powers | `search_file "*Power*.cs" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Powers\" true true` |
| 查找 Tracker 类 | `search_file "*Tracker*.cs" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Extensions\" true true` |
| 搜索特定接口 | `search_content "interface I" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\"` |
| 搜索扩展方法 | `search_content "static.*class" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalModCode\Extensions\"` |
| 搜索本地化键 | `search_content "TEST_CARD" "D:\杀戮尖塔2Mod\PersonalMod\PersonalMod\Debu999PersonalMod\localization\"` |

---

## 八、卡牌实现代码模式参考

### 8.1 Combo 卡牌模式

```csharp
// 参照 TestComboCard.cs
[RegisterCard]
public partial class MyComboCard : ModCardTemplate, IComboCard
{
    public int ComboThreshold => 7;
    public void OnComboTriggered() { /* 额外效果 */ }

    // CanonicalVars 中使用 ComboDamageVar
    protected override IEnumerable<CanonicalVariable> CanonicalVars => [
        new ComboDamageVar(baseDamage, ValueProp.Move),
    ];

    protected override void OnPlay(ICommandPlatform platform, ICreatureCtrl source, ICreatureCtrl target)
    {
        // 1. 造成伤害
        // 2. 检查并触发连携
        ComboTracker.OnCardPlayed(this, source);
    }
}
```

### 8.2 Rapid 卡牌模式

```csharp
// 参照 TestRapidCard.cs
[RegisterCard]
public partial class MyRapidCard : ModCardTemplate, IRapidCard
{
    public int RapidProgress => RapidTracker.GetRapidProgress();

    protected override IEnumerable<CanonicalVariable> CanonicalVars => [
        new RapidDamageVar(0, ValueProp.Move),  // 基础0伤害，每张牌+1
    ];

    protected override void OnPlay(...)
    {
        RapidTracker.OnCardPlayed(this, source, target);
    }
}
```

### 8.3 Chant 能力模式

```csharp
// 参照 ChantDamagePower.cs
[RegisterPower]
public partial class MyChantPower : ChantPower
{
    protected override void OnChantTrigger()
    {
        // 对目标造成伤害
    }
}
```

---

## 九、本地化结构

| 文件 | 路径 | 内容 |
|------|------|------|
| `cards.json` | `Debu999PersonalMod/localization/{lang}/cards.json` | 12 张卡牌的 title + description |
| `powers.json` | `Debu999PersonalMod/localization/{lang}/powers.json` | 2 个能力的 title + description |
| `card_keywords.json` | `Debu999PersonalMod/localization/{lang}/card_keywords.json` | 8 个关键词说明 |

已有完整英文 (`eng/`) 和简体中文 (`zhs/`) 本地化。

---

## 十、图片资源路径

| 类型 | 位置 | 说明 |
|------|------|------|
| 卡牌肖像 | `Debu999PersonalMod/images/card_portraits/<card_id>.png` | 普通 + `big/` 高清 |
| 能力图标 | `Debu999PersonalMod/images/powers/<power_id>.png` | 普通 + `big/` 高清 |
| 遗物图标 | `Debu999PersonalMod/images/relics/<relic_id>.png` | 含 `_outline` 和 `big/` |

> 注意：`ChantDamagePower` / `ChantExplosionPower` 代码中引用 `chant_damage.png` / `chant_explosion.png`，但实际资源目录中仅存在通用占位图 `power.png`。

---

## 十一、Mod 入口初始化

**文件**: `MainFile.cs`  
**命名空间**: `PersonalMod.PersonalModCode`  

```csharp
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Debu999PersonalMod";
    public static Logger Logger = new(ModId, ...);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);
        ComboTracker.Initialize();
        RapidTracker.Initialize();
        AmplifyTracker.Initialize();
        OverchargeTracker.Initialize();
        AccelerateTracker.Initialize();
        CrystallizeTracker.Initialize();
        CurtainCallTracker.Initialize();
    }
}
```

---

*最后更新：2026-05-13*
