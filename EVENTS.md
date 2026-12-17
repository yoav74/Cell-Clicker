# EVENTS.md — the event plan

Custom events Cell Clicker sends to UGS Analytics (environment **`development`**). Every event is defined and enabled in **Event Manager** with exactly these names and types. In code they're sent only through `Services.Analytics` (`IAnalyticsService`); the event classes live in `Assets/Game/Scripts/Services/Analytics/Events/`.

Unity also sends its standard events for us (`newPlayer`, `gameStarted`, `gameRunning`, `gameEnded`…), which give DAU, retention and session length.

## Custom events

| Event | When it's sent | Parameters (type) | Question it answers |
|---|---|---|---|
| `play_pressed` | The player presses **Play** on the Home screen | `dna_per_sec` (Float) — DNA/sec in the save, 0 for a new player | How many players who open the app go on to play? Do returning players come back to tap, or only to collect? |
| `shop_opened` | A shop popup opens | `shop` (String) — `"organisms"` or `"upgrades"` | Do players find the shops? Is the Upgrades button noticed at all? |
| `tap_power_bought` | A Tap Power level is bought | `tap_power_level` (Integer) — level after buying, `price` (Float) — DNA spent | Is Tap Power really the first purchase, and how many levels do players buy before moving to Organisms? |
| `organism_level_up` | An Organism is recruited or levelled up | `Organism_name` (String) — `Bacterium`, `Amoeba`, `Paramecium`, `Euglena`, `Volvox`, `Organism_level` (Integer) — level after buying (1 = recruited) | Does each new Organism unlock when the economy sheet says (~0.6, 5, 16, 30 min)? Where do players stall? |
| `upgrade_bought` | An Upgrade level is bought | `upgrade_id` (String) — `richerDna`, `strongerTaps` or `cheaperOrganisms` (the Upgrade's save id), `upgrade_level` (Integer), `price` (Float) | Does anyone use the Upgrades shop, and which Upgrade do they buy first? |
| `offline_earnings_collected` | The Level pays Offline Earnings (on load or resume) | `dna` (Float) — DNA paid, `minutes_away` (Integer) — paid time, max 120 | How long are players away? Do many hit the 2-hour cap (a reason to raise it)? |
| `config_assigned` | Remote Config was fetched in Bootstrap | `assignment_id` (String) — the Game Override group, empty for none, `tap_base_power` (Float) — the value this player got | Which Game Override group is the player in, so every other event can be split by group? |

Rules we follow: names are past tense, `snake_case`, one name per event in one class; details go in parameters (`Organism_name = "Amoeba"`, not an `amoeba_bought` event); nothing is sent per frame or per tap (taps are covered by the purchases they pay for); no personal data (the `userID` is added by Unity).

## Funnel: from opening the game to the big sink

```
gameStarted (standard)
  → play_pressed
  → tap_power_bought                 (the first purchase, 10 DNA)
  → organism_level_up  Organism_name = "Bacterium"   (first DNA/sec, ~0.6 min)
  → organism_level_up  Organism_name = "Amoeba"      (~5 min)
  → upgrade_bought                   (first Upgrade, 1,000+ DNA)
```

Question: where do new players stop between opening the game and buying their first Upgrade? The biggest drop is the next thing to tune (with Remote Config, then a Game Override).
