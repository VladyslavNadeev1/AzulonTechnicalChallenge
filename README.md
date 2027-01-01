# The Azure Light

A small collection and inventory game made in Unity for the Azulon technical challenge.

![The lantern on the seventh night](Docs/screenshot.jpg)

For three hundred years the lighthouse guided every ship along the coast. Then came the Long Night, and the sea swallowed everything the light had touched. You are the last Keeper. Each tide brings relics ashore, and every one still holds a little of the old light.

## Run it

1. Open the project in Unity **6000.3.29f1**.
2. Open `Assets/AzureLight/Scenes/Game.unity`.
3. Press Play.

The project uses packages from Unity only: uGUI, TextMesh Pro, Input System and Test Framework.

## Play it

- **Collect.** The Shore lists every relic with its name, icon, description, affinity, glow and effect. Spend embers to salvage one.
- **Keep.** Salvaged relics go to your Satchel. Point at a relic to inspect it.
- **Arrange.** Click a relic to place it in the lantern, or drag it to a socket of your choice. Click it again or drag it out to remove it.
- **Light the beam.** This ends the night. You earn embers equal to the radiance of the beam.
- **Start over.** The round arrow in the top right corner begins a new run at once. The button next to it mutes the sound.

Reach 100 radiance to bring back the dawn. A full run takes around ten nights.

## Why collecting matters

| Mechanic | What it does |
| --- | --- |
| Resonance | Relics change each other's glow. Neighbours in the ring matter, and so do affinities, empty sockets and the size of the collection. |
| Horizon | A brighter beam reveals new waters with rarer relics. Hidden relics show up as silhouettes. |
| Ships | Each night a ship asks for an affinity. Guide it home for extra embers, or ignore it for a brighter beam. |
| Dawn and rank | Fewer nights give a better Keeper rank. |

## How it is built

```
Assets/AzureLight
├── Art, Audio, UI        sprites, sounds, fonts and prefabs
├── Content               relics, affinities, waters, ships, balance
├── Scenes                Game.unity
├── Scripts
│   ├── Core              rules in plain C#, no engine reference
│   ├── Content           ScriptableObject definitions and relic effects
│   ├── Presentation      views, presenter and bootstrap
│   └── Editor            relic inspector and catalog sync
└── Tests/EditMode        tests for rules, effects and content
```

Each script folder is its own assembly, so the compiler guards the direction of dependencies:

```
Presentation ──> Content ──> Core
```

- **Core** holds the state and every rule. `GameSession` owns the purse, the satchel, the shore, the lantern, the beam and the horizon. It raises `Changed` when something moves. It does not know that Unity exists.
- **Content** describes the game. Definitions implement Core interfaces such as `IRelic`, so the rules never depend on ScriptableObjects.
- **Presentation** shows the state and passes input on. `GamePresenter` listens to the session and refreshes the views. Views are prefabs with serialized references and hold no rules.
- `GameBootstrap` is the only entry point. It creates the session, the screen and the presenter. A restart releases all three and creates them again, so nothing leaks from one run into the next. There are no singletons and no static state.

The interface redraws on events. No script has an `Update` method.

## Add a relic without code

1. Duplicate any asset in `Assets/AzureLight/Content/Relics`, or use **Create > Azure Light > Relic**.
2. Fill in the name, description, icon, affinity, water, glow and price.
3. Press **Add effect** and choose a behaviour.
4. Press Play. The catalog collects relics on its own.

An incomplete relic stays out of the game. Its inspector says what is missing, and so does an error in the Console when you press Play. Affinities, waters and ships work the same way: create an asset and it is in the game.

## Add a behaviour with one class

```csharp
using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class FullLanternBeamBoost : IRelicEffect
    {
        [SerializeField, Min(1)] private int _percent = 20;

        public string Description => $"+{_percent}% beam when every socket is filled";

        public void Apply(BeamContext context)
        {
            if (context.CountEmptySockets() == 0)
            {
                context.AddBoost(_percent);
            }
        }
    }
}
```

Save it as `FullLanternBeamBoost.cs` in `Scripts/Content/Effects`. It appears in the **Add effect** menu, and the interface shows its description. No other file changes.

If an effect needs a reference, such as an affinity, implement `IConfigurableEffect` instead. A relic with an effect that is not configured counts as incomplete and stays out of the game.

Effects only add glow, boost or embers, so their order never changes the result.

## Tests

Open **Window > General > Test Runner > EditMode** and press **Run All**.

Besides the rules and the effects, the tests check the content: every relic is complete, every ship request can be met, and a simple strategy reaches dawn in 7 to 14 nights. If a new number breaks the balance, a test fails.

## Scope

- A run fits in one sitting, so there is no save system. The state lives in `GameSession`, which is where saving would start.
- Each relic is unique. The challenge is about choosing and arranging, so the satchel has no stacks.

## Credits

Art, sound and lore were made for this project. Text uses [Inter](https://rsms.me/inter/) under the SIL Open Font License.
