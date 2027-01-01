# OSK.Petra.Engagements

Provides a reusable combat calculator. You describe who is fighting, what they strike with, and what protects them, and the engagement system
resolves the fight strike by strike. It can run a scenario once for a detailed report, or many times for a prediction of who is favored.
It works for one-on-one duels, team battles, RPG encounters, or any other combat that can be described as attackers and defenders.

## Packages

| Package | What it contains |
|---|---|
| `OSK.Petra.Engagements` | The engine-agnostic engagement system |
| `OSK.Petra.Godot.Engagements` | A damage evaluator for Godot, with resources to configure it |

## Concepts

The library is built around these concepts:

- `IEngagementSystem`: The entry point. `AssessEngagement` runs a scenario once and reports every strike. `PredictEngagement` runs it several times and averages the results into an `EngagementPrediction`.
- `IEngagementParticipant`: A combatant, such as a unit or character. It has an owner, an optional team, and a composition of damage sources, mitigators, and modifiers. `EngagementParticipant` is a ready-made implementation.
- `IDamageSource`: Something that deals damage, such as a weapon. Its `DamageSourceComposition` sets its strike range, damage range, and critical chance and multiplier.
- `IDamageMitigator`: Something that absorbs damage, such as armor. Its `MitigatorComposition` sets how much protection it rolls on each strike.
- `IDamageEvaluator`: Decides how effective a damage source is against a mitigator, such as piercing against plate. **You must provide one** for the standard analyzer.
- `EngagementMatchup`: One initiator attacking one target at a distance. A scenario is a set of matchups.
- `IEngagementScenarioCreator`: Builds a scenario from matchups, scenario-wide modifiers, and custom properties.
- `IEngagementMatchupAnalyzer`: Resolves a matchup into strikes. `StandardMatchupAnalyzer` is provided, and you can derive from `EngagementMatchupAnalyzerBase` to write your own.
- `IEngagementModifier`: An effect that may activate during a fight, such as a buff or special ability. Modifiers set when they roll, how often, who they affect, and how long they last.

## Getting started

Register the system and your damage evaluator with dependency injection:

```csharp
services.AddSingleton<IDamageEvaluator, MyDamageEvaluator>();
services.AddEngagementSystem();
```

Describe your damage sources and mitigators:

```csharp
public class Sword : IDamageSource
{
    public string TypeId => "slashing";

    public DamageSourceComposition GetComposition() => new()
    {
        StrikeRange = new MinMax<float>(0f, 2f),
        DamageRange = new MinMax<float>(8f, 12f),
        CriticalChance = 0.1f,
        CriticalMultiplier = new MinMax<float>(1.5f, 2f)
    };
}

public class PlateArmor : IDamageMitigator
{
    public string TypeId => "plate";

    public MitigatorComposition GetComposition() => new()
    {
        ProtectionRange = new MinMax<float>(3f, 5f)
    };
}
```

Then run a scenario. By default, each matchup runs once, in the order it was added. To control the order yourself, pass your own `IEngagementMatchupEnumerator` factory to `WithEnumerator`.

```csharp
var report = engagementSystem.AssessEngagement(scenario => scenario
    .WithMatchup(new Sword(), new PlateArmor(), distance: 1f));

report.ForEachStrike(strike => Console.WriteLine($"{strike.TrueDamage} damage ({strike.Classification})"));
```

To estimate who is favored, predict over several samples:

```csharp
var knight = new EngagementParticipant(ownerId: 1, damageSources: [new Sword()], mitigators: [new PlateArmor()]);
var archer = new EngagementParticipant(ownerId: 2, damageSources: [new Longbow()], mitigators: [new LeatherArmor()]);

var prediction = engagementSystem.PredictEngagement(
    scenario => scenario
        .WithMatchup(archer, knight, distance: 10f),
    new ScenarioPredictionOptions { SampleAmount = 100 });

Console.WriteLine(prediction.Favor.Probability); // For example, LeansInitiator
```

`ScenarioPredictionOptions.SampleAmount` defaults to 1.

## How a strike is resolved

The `StandardMatchupAnalyzer` resolves each strike like this:

1. Base damage is rolled from the source's `DamageRange`.
2. A critical is rolled against `CriticalChance`. On success, the damage is multiplied by a roll from `CriticalMultiplier`.
3. The damage passes through each of the target's mitigators in order. At each one, it's multiplied by the `IDamageEvaluator` effectiveness, and then the mitigator's protection roll is subtracted.
4. What's left is the strike's `TrueDamage`. Its share of the base damage sets the `StrikeClassification`, from `Mitigated` (nothing got through) to `OverMatch` (all of it, or more after a critical).

A participant strikes once with each of its damage sources whose `StrikeRange` contains the matchup distance. Sources out of range are skipped, and a matchup where none of the initiator's sources are in range is reported as `OutOfRange`.

## Matchup options

Pass `ScenarioMatchupOptions` through the `MatchupOptions` property of the assessment or prediction options to control:

- **Randomness**: `ProbabilityProvider` sets where rolls come from. `ProbabilityProvider.MostLikely` always rolls the middle of each range, which is useful for repeatable "expected" results. `FromFactory` can give each prediction sample its own seeded generator. With no provider, a new randomly seeded generator is used.
- **Friendly fire**: `FriendlyFireMode` decides whether participants with the same owner or team can strike each other. Allied matchups are blocked by default.
- **Counter strikes**: `CounterStrikeOptions` lets a struck participant strike back, rolled against its `CounterStrikeChance`. `TargetOnly` allows a single counter, and `Chained` lets each counter be answered, up to `MaxCounterStrikeDepth`. The depth defaults to 0, which turns counter strikes off.
- **Analyzer**: `WithAnalyzer<TAnalyzer>()` sets the analyzer for the run.

An analyzer is chosen in this order: the matchup's own (`EngagementMatchup.WithAnalyzer`), the scenario options, the system options (`AddEngagementSystem(o => o.WithDefaultAnalyzer<T>())`), and finally `StandardMatchupAnalyzer`.
Analyzers are created through the service provider, so register anything their constructors need.

## Modifiers

Modifiers are attached to a participant, damage source, or mitigator through its composition's `Modifiers`, or to the whole scenario with `WithGlobalModifier`.
Each modifier sets:

- `Phase`: when it rolls. `Start` and `End` happen once per matchup, and `PreStrike`, `Strike`, and `PostStrike` happen on every strike.
- `Condition`: the event that must happen, such as `OnCritical` or `OnDamageIncurred`. Events are only checked during the `Strike` phase. Use `Always` for other phases.
- `RollFrequency`: how often it gets a fresh roll: every strike, every matchup, or once per engagement.
- `Persistence`: how long it stays active after activating.
- `Scope`: who it affects, from the entity holding it up to every participant in the scenario.
- `GetSpecification()`: its chance to activate and its usage limits.

The library tracks when each modifier activates and reports it on the assessment. To change the fight when a modifier activates, implement `IEngagementMatchupModifier`, whose `Modify` method is called with the matchup context.

## Godot

The Godot package provides an `IDamageEvaluator` as a node, along with resources to configure how effective damage sources are against
mitigators.

1. Register the system with `AddGodotEngagementSystem`. It adds the dependencies for both the Godot integration and the core logic. To use a
   dependency container in Godot, see [OSK.Petra.Modules](https://github.com/OpenSourceKingdom/OSK.Petra.Modules).
2. Add the [DamageEvaluator](https://github.com/OpenSourceKingdom/OSK.Petra.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Scripts/DamageEvaluator.cs) to your scene.
3. Configure the default effectiveness values.
4. If damage sources and mitigators need their own values:
   - Create your own resources that extend [DamageSourceEffectivenessEntry](https://github.com/OpenSourceKingdom/OSK.Petra.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Data/DamageSourceEffectivenessEntry.cs)
     and [DamageMitigatorEffectiveness](https://github.com/OpenSourceKingdom/OSK.Petra.Engagements/blob/main/src/OSK.Petra.Godot.Engagements/Data/DamageMitigatorEffectiveness.cs). They return the type ids that the evaluator matches
     on, so you can configure those ids however your application prefers.
   - Add your resources to the configuration of the `DamageEvaluator` in the inspector.

# Documentation
A [Docs Page](https://opensourcekingdom.github.io/OSK.Petra.Engagements/index.html) is available to help with code search

# Contributions and Issues
Any and all contributions are appreciated! Please be sure to follow the branch naming convention OSK-{issue number}-{deliminated}-{branch}-{name} as current workflows rely on it for automatic issue closure. Please submit issues for discussion and tracking using the github issue tracker.
