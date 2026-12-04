# Progression: Technology, Traditions, Ascension Perks & Paths, Ambitions, Leaders, Council, Edicts (Stellaris 4.5.2)

Sources: wiki Technology, Traditions, Ascension perks (4.5), Ambition, Leaders, Council, Edicts, Empire (focus), patch notes. Tech costs were **halved in 4.3** while job research was reduced.

---

## 1. Technology
- 3 areas → 13 subcategories. **Physics:** Computing, Field Manipulation, Particles. **Society:** Biology, Military Theory, New Worlds, Statecraft, Psionics, Archaeostudies. **Engineering:** Industry, Materials, Propulsion, Voidcraft.
- **Card system:** each finished tech draws a hand of (default) **3 options**; options that appeared last draw have their weight halved; tiers T0–T5 need 6 techs of the previous tier in the same area. Rare techs (purple) have ~⅛ weight unless you have matching expertise.
- **Research alternatives +1** from: Technocracy, Static Research Analysis, Natural Neural Network, Science Division tradition, Self-Evolving Logic tech, Scientific Revolution decree, Inquisitive councilor, Research Cooperative L2 president. Fear of the Dark −1.
- **Draw weight boosts:** scientist **Expertise** traits (×1.25/1.35/1.75 by tier; psionics ×1.5/2/3), Technological Ascendancy (+50% rare techs; unlocks Research Focus policies since 4.0.22), Subterfuge tradition (×5 cloaking), Expansion tradition (×1.25 terraforming), Grasp the Void (FTL). **Research Restriction policies** (4.0.22) let you suppress dangerous techs (e.g. to avoid AI-rebellion/Fallen Empire anger). 4.5: **Weapon/Defense Preference policies** also steer tech draws.
- **Empire size** above 100: +0.2% tech cost per point. Partial progress is stored as absolute points, so it shrinks in % as costs rise.
- **Debris** from destroyed enemy ships: 10% progress on component techs above your level (Scavenge policy gives 10% build cost in resources instead). Salvager scientists / Scavengers civic can salvage whole ships.
- **Research output:** base 10 of each, plus jobs and **research stations** on deposits (relatively strong after 4.3). Monthly progress = production × speed modifiers + min(stored, production).
- **Empire Focus** (Exploration / Conquest / Development): 5 simultaneous tasks; progress unlocks guaranteed research options at thresholds (40/100/180/280/…/1200). Examples: Exploration T1 Automated Exploration Protocols … T4 Hyperlane Breach Points … T10 Jump Drive; Conquest T4 Destroyers, T7 Cruisers, T9 Battleships; Development T1 Societal Unification, T4 Starhold, T7 Star Fortress, T9 Citadel, T10 Mega-Engineering. Change focus: 50 unity, once a year; replace a task: 100 unity once a year.

**Key early techs to prioritize (advisor heuristics):** Planetary Government (tier II capital) / Colonial Centralization / Galactic Administration (capital tiers + 3rd civic + leader cap), district-specialization gateway techs (Global Energy Management, Mineral Purification, Food Processing, Zero-G Labs), Habitat/terraforming techs if your origin needs them, Robotic Workers, Destroyers/Cruisers and weapon/armor tiers when threatened, Mega-Engineering mid-game.

## 2. Traditions (unity)
- **Cost** = [300 + (8 × traditions taken)^1.8] × [1 + 0.002 × max(empire size − 100, 0) × (1 − size-effect reduction)] × galaxy setting. Adopting a tree and finishing it each count as one tradition.
- Up to **7 trees**; each finished tree = **1 ascension perk slot** (also from Ascension Theory tech; max 8 perks).
- **Trees (individualist / gestalt variants):**
  - *Adaptability / Versatility (MI):* housing −10%; Environmental Diversification +10% habitability; Adaptive Ecology +1 max district on non-artificial planets; Appropriation −50% resettlement cost, +25% auto-resettlement. Finisher boosts designations (+5% job eff. on capital, more on others). Nomads: required to Settle/Embark.
  - *Harmony / Synchronicity:* −10% pop upkeep; Mind and Body (+10y lifespan, −1 max negative leader traits); Kinship −5% size from pops; The Greater Good +25% governing-ethics attraction, −10 crime; Utopian Dream +3 stability, −10% ascension cost; Harmonious Directives +50 edict fund. **Finisher: +25% planetary ascension effect.**
  - *Commerce / Logistics (renamed from Mercantile in 4.3):* trader upkeep −20%; Commercial Enterprise (+200 amenities per 100 traders, +trader jobs); Adaptive Economic Policies (Consumer Benefits / Marketplace of Ideas trade policies); +10% trade from jobs; finisher +10% monthly trade, Trade League federations.
  - *Diplomacy:* −25% diplomatic influence cost, −50% pact upkeep; The Federation (+1 envoy, cohesion, Federation Code tech); Direct Diplomacy (+50 trust cap); finisher +10% diplomatic weight, +1 official cap.
  - *Discovery:* +20% anomaly speed; To Boldly Go +35% survey speed; **Science Division** (+1 research alternative, +1 scientist cap & level); Database Uplinks +20% research stations; Entertainment Labs; finisher **+10% research speed**, Research Cooperative federations.
  - *Domination:* +5% worker output; Colonial Viceroys (+0.5 influence, +1 official cap); Imperious Architecture (capital housing & politician jobs); Judgment Corps (unity from enforcers; Enhanced Surveillance edict); Workplace Motivators; Privy Council. Finisher −5% size from pops, Hegemony federations.
  - *Enmity:* bonuses from rivals; finisher +1 envoy, Antagonistic stance.
  - *Expansion:* **+25% colony development speed**, terraforming tech chance; Courier Network −15% size from systems & planets; Colonization Fever (+1 urban district on new colonies); A New Life +10% growth; finisher +1 max district. Nomad variant focuses waystations/arkships.
  - *Prosperity:* +20% mining station output; Standard Construction Templates (−10% infrastructure cost, +25% build speed); Pursuit of Profit +5% resources from jobs; Interstellar Franchising −5% job upkeep; Public Works Division (+housing per urban district); finisher +25% orbital station output.
  - *Supremacy:* +20 naval cap, +20% army damage; Master Shipwrights +25% build speed; Fleet Logistics Corps −10% ship upkeep, +20% naval cap; Overwhelming Force +10% fire rate; War Games +10% command limit; finisher War Doctrine policies & Supremacist stance.
  - *Fortification (renamed from Unyielding):* +2 station capacity; Defensive Zeal +33% starbase/platform stats; Never Surrender −25% war exhaustion; finisher unlocks **Eternal Vigilance** AP early, +50% defense platform cap.
  - *Politics (needs Galactic Community, Federations):* envoys, resolution costs, diplomatic weight.
  - *Subterfuge (Nemesis):* codebreaking/encryption, infiltration, Proxy War action.
  - *Aptitude (Galactic Paragons, reworked 4.3):* +1 leader trait option; The Empire Needs You (−25% leader cost, +1 recruitable per class); Psychological Profiling (−1 max negative traits, +1 leader cap each class); Healthcare Program (+10% lifespan, −25% upkeep); Specialist Training (+2% specialist eff. per planetary governor level); Champions of the Empire (+1 effective leader skill); finisher +1 starting traits & +1 leader cap.
  - Plus *ascension trees* unlocked by ascension perks (Psionics, Synthetics, Cybernetics, Genetics → Cloning/Purity/Mutation, Modularity/Nanotech/Virtuality for machines), and species-flavor trees (e.g. Archivism/Grand Archive, Domestication/Primal Calling) where applicable.
- **Typical openings:** Discovery or Expansion first (survey + colonize fast), then Prosperity/Adaptability (economy), Harmony/Domination (stability/admin), Supremacy when war looms. Militarists often go Supremacy early; tall research builds go Discovery → Prosperity → Harmony.

## 3. Ascension Perks (tiered)
| Tier | Perk | Effect (summary) |
|---|---|---|
| 0 | **Technological Ascendancy** | Research Focus policies, +50% rare tech chance |
| 0 | **Transcendent Learning** | +2 scientist cap, +25% leader XP, −15% leader upkeep |
| 0 | **Executive Vigor** | +100 edict fund, +15% agenda speed |
| 0 | **Interstellar Dominion** | −20% starbase & claim influence cost, −25% size from systems |
| 0 | **Imperial Prerogative** | +2 official cap, −25% size from planets (not Corporate) |
| 0 | **One Vision** | +10% unity, +50% governing ethics attraction (not MI) |
| 0 | **Shared Destiny** | +2 envoys, subject bonuses |
| 0 | **Consecrated Worlds** | Consecrate World decision (Spiritualist; 4.5: +10/20/40% unity, amenities, spiritualist attraction at 1/2/3 worlds) |
| 0 | **Eternal Vigilance** | +25% starbase dmg/hull, platform bonuses, +1 commander cap; (4.3) +20% home-territory fire rate; needs Star Fortress or Fortification |
| 0 | **Voidborne** | habitat cost −20%, +2 habitat districts, +50% habitat jobs |
| 0 | **Galactic Wonders** | Ring World / Dyson Sphere / Matter Decompressor; needs Mega-Engineering + a built/repaired multi-stage megastructure |
| 0 | Mastery of Nature, Universal Transactions (Corp.), Nihilistic Acquisition, Lord of War, Mechromancy (MI), Archaeo-Engineers, Xeno-Compatibility, Hydrocentric, Detox | situational |
| 1 | **World Shaper** | −25% terraforming cost, Gaia terraforming |
| 1 | **Grasp the Void** | +5 station capacity, FTL tech chance |
| 1 | Enigmatic Engineering, Galactic Weather Control | situational |
| 2 | **Galactic Force Projection** | +1 commander cap, +20% command limit, +150 naval cap |
| 2 | **Master Builders** | +50% megastructure speed, +1 megastructure build capacity |
| 2 | **Hive Worlds / Machine Worlds** | ecumenopolis-like worlds for gestalts (jobs ×3 on specializations) |
| 2 | **Arcology Project** | Ecumenopolis conversion (cost alloys since 4.3) |
| 3 | **Colossus Project** | Colossus world-killer, −5% ship upkeep, −15% war exhaustion |
| 3 | **Galactic Contender** | +33% damage vs Fallen/Awakened Empires, +20% diplomatic weight |
| 3 | **Defender of the Galaxy** | +50% damage vs crises (with Nomads this becomes an Ambition) |

**Ascension paths** (one per empire; need 2 prior perks and a free tradition slot): **Mind Over Matter** (Psionic; machines use *Interdimensional Processing*, needs 3 perks), **Synthetic Evolution** / **Synthetic Age** (machines), **The Flesh is Weak** (Cybernetic; gestalt: Organo-Machine Interfacing), **Biomorphosis** (genetic; BioGenesis turns it into a situation → Cloning / Purity / Mutation trees and advanced authorities; **4.5 halved its duration**). Origins can substitute (Teachers of the Shroud/Endbringers → Psionics; Synthetic Fertility → Synthetics; Cybernetic Creed → Cybernetics). Each path ends in a situation and unlocks advanced authorities. Psionic (Shadows of the Shroud) adds Shroud attunement, Patrons, Covenants, Delves; a **Zro deficit is crippling** (4.3).

**Common perk orders (heuristics):** Technological Ascendancy or Transcendent Learning → (Interstellar Dominion / Imperial Prerogative for wide) → ascension path at perk 3 → Galactic Force Projection / Master Builders / Arcology or Hive/Machine Worlds → Galactic Wonders → Colossus or Defender as needed. Planetary ascension tiers unlock with your 3rd perk slot onward.

## 4. Ambitions (crisis paths; need 3 perks; one per empire)
- **Galactic Nemesis** (Nemesis DLC): gain Menace via destruction/conquest/vassals; 5 levels (1000/2000/5000/10000 Menace + special projects). Level 5 = Existential Threat: total war, Star-Eaters, Aetherophasic Engine destroys the galaxy for the win.
- **Cosmogenesis** (Machine Age): Advanced Logic from research, Science Nexuses, Synaptic Lathe neural chips; Fallen Empire tech & ships; since 4.3 Fallen Empires actively oppose you (Total War at stage 5; Materialist FE gives warnings and a safer path). Available to nomads in 4.5.
- **Behemoth Fury** (BioGenesis, biological shipset): grow a world-eating Behemoth.
- **Galactic Hyperthermia** (Infernals): Crystallized Entropy, Entropy Conduits, volcanic worlds.
- **Defender of the Galaxy** (Nomads, 4.4): cooperative; Galactic Custodianship, Galactic Defense Force, Paladin hero ships; **win: defeat two end-game crises and abdicate.** Not available to Fanatic Xenophobes, Inward Perfection, Barbaric Despoilers or genocidal empires.
- Any ambition except Defender makes you a **crisis empire** (opinion penalties, AI coalitions).
- **Wanderlust** (nomad-only perk): +districts on artificial colonies, leader upkeep and tradition cost reductions as you visit system categories.

## 5. Leaders
- Classes: **Official, Scientist, Commander**; veteran subclass at level 4 (Galactic Paragons): Official → Industrialist / Delegate / Advisor / Ambassador; Scientist → Analyst (+10% research from jobs as governor) / Explorer / Scholar / Statistician (+5% research speed on council); Commander → Commissioner / Admiral (+5% damage & fire rate) / General / Strategist.
- Governor per level: −2% empire size from pops on the planet (−1% sector), class bonuses (official: +2% basic & advanced resources; scientist: +2% researcher eff.; commander: worker/soldier/stability bonuses — "Martial Law").
- **Recruit** from the pool (refreshes every 5 years) for 100 / 170 / 350 / 625 / 1000 … unity by level. **Upkeep 2 unity per level per month.** Leaders need Full Citizenship species.
- **Leader capacity** default 3 per class; over-cap → upkeep ×(count/cap) and XP ×0.85^over. Raise with Colonial Centralization tech, The Collective Self, Aptitude finisher, Transcendent Learning (+2 scientists), Imperial Prerogative (+2 officials), Colonial Viceroys, Science Division, War Games, Galactic Force Projection, Eternal Vigilance, civics (Precision Cogs, Pooled Knowledge, Factory Overclocking, Heroic Past).
- XP to next level = 150n² + 250n (400, 1100, 2100, 3400, 5000…). Governors gain 10 XP per construction (4.1).
- Traits every level (2 picks; 4.0 reverted the even-level change). Destiny/Luminary/Paragon traits are powerful; paragons come from events and Galactic Paragons content.

## 6. Council
- Ruler + up to 5 councilors. Ruler: +5 edict fund per level plus authority effect.
- Starting ministers (penalty if empty!): **Minister of Defense** (commander; −2% ship/army/starbase upkeep per level; empty = −25% naval capacity), **Head of Research** (scientist; +2% research speed/level; empty = −25% research speed), **Minister of State** (official; envoy & first-contact speed; empty = −25% diplomatic weight).
- Each civic adds a council position (expand council via *Expand the Council* agenda; second time after Galactic Administration). Gestalts use 4 nodes (Regulatory −3 deviancy/level, Cognitive +2% research, Growth +3% assembly, Legion +0.1 influence).
- **Agendas** (council, Galactic Paragons): launched with progress; e.g. Inner Stability (+5 stability), Superior Colonies (+25% colony development), Conquer Nature, Leadership Conditioning, Military Buildup, Expand the Council, Reorganize Council.

## 7. Edicts, decrees & policies
- Edicts cost **unity** and **edict fund** capacity; resource edicts like **Capacity / Mining / Farming Subsidies** (+20% job eff., +trade upkeep), **Forge / Industrial Subsidies** (+10%), **Research Subsidies** (+10% researcher eff.), Map the Stars (+25% survey), Fortify the Border, Nutritional Plenitude (+10% growth), Evacuation Protocols (+100% colony development, −50% resettlement cost), Greater Than Ourselves (+200% auto-resettlement), Enhanced Surveillance (+5 stability, −10% happiness), Information Quarantine (+5 stability, +25% governing attraction), Peace Festivals, Veneration of Saints, Land of Opportunity, Encourage Political Thought.
- **Decrees** (one-of): A Grand Fleet (+20% naval cap), Scientific Revolution (+1 research alternative, +10% researcher eff.), Will to Power (+5 influence), Hearts and Minds, Omnifarious Acquisition, Desperate Measures, Fortress Proclamation, Architectural Renaissance (+50% megastructure speed, +1 build capacity; needs Mega-Engineering).
- **Policies** (10-year lock after change): Economic Policy (Civilian/Mixed/Militarized), Trade Policy, War Philosophy, Orbital Bombardment, First Contact Protocol, Refugees, Resettlement, Robotic Workers / AI rights, Leader Enhancement, Research Focus/Restrictions, **(4.5) Fleet Doctrine and Weapon/Defense Preferences** for fleets, starbases, defense platforms, arkships, waystations. 4.5 groups policies into collapsible categories; military policies can be changed from the Fleet Manager.
