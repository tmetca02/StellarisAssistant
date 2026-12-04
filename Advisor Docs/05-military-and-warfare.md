# Military & Warfare (Stellaris 4.5.2)

Sources: wiki Ship, Space warfare, Land warfare, Warfare, Starbase (4.5), Military policies (4.5), Ship designer/components, Deep space citadel, plus patch notes (4.3 fleet rebalance, 4.5 doctrines, 4.5.2 armor upkeep). **4.3 multiplied all naval-capacity numbers by ~5** — use the new numbers below.

---

## 1. Ship classes & naval capacity (4.3+)
| Mechanical | Naval cap | Biological (BioGenesis) | Naval cap by stage |
|---|---|---|---|
| Corvette | 5 | Mauler | 4 / 6 / 8 |
| Frigate (torpedo boat; destroyer speed since 4.3) | 8 | Weaver (support/debuffer) | 8 / 12 / 16 |
| Destroyer | 10 | Harbinger (carrier/artillery) | 16 / 24 / 32 |
| Cruiser | 20 | Stinger (gunship/artillery) | 32 / 48 / 64 |
| Battleship | 40 | Bio-Titan | 80 |
| Titan | 80 | — | — |
| Juggernaut / Colossus | 100 | | |
- **Base naval capacity 50 (4.3 patch note; some wiki tables still say 20).** Each **Soldier / Warrior Drone / Battle Thrall job (per 100) = 4 naval capacity** for 1 alloy upkeep. **Anchorage** starbase module: +5 naval cap (+3 more with Naval Logistics Office) but **trade upkeep equal to the cap provided**. Other sources: Supremacy tree (+20 flat, Fleet Logistics Corps +20%), Galactic Force Projection (+150), A Grand Fleet decree (+20%), Citizen Service / Naval Contractors / Subspace Ephapse (+15%), genocidal civics (+33%), repeatable tech. Exceeding cap raises **all** ship upkeep proportionally. Hard cap 9999; galaxy setup sliders ×0.5–×5 for naval cap and command limit.
- **Titan capacity:** starts at 80 (1 titan) and +1/10 of naval capacity. Titans need a Citadel with **Capital Assembly Yards** (merged building since 4.4: 1250 alloys, +2 shipyard capacity) or a Mega Shipyard.
- **Command limit** (max fleet size): base 50 (raised in 4.0.22); Galactic Force Projection, War Games, Distinguished Admiralty and Behemoth perks are % multipliers since 4.3; Doctrine: Space Combat and similar techs add flat.
- **Ship upkeep:** energy + alloys; **logistic upkeep in trade** when not docked: free docked, reduced in friendly space, normal in neutral, expensive in hostile. Juggernauts reduce logistic upkeep in their system by 75%. **Bioships: food upkeep and affected by food deficits (4.5), not energy.**
- **Power projection:** naval coverage (2 × naval cap used) ≥ empire size → +2 influence/month (+3 Imperial).

## 2. Combat mechanics
- Damage layers: **Shields → Armor → Hull**. Kinetic: good vs shields, poor vs armor. Energy (lasers/plasma/lances): good vs armor and hull, poor vs shields. **Missiles/torpedoes bypass shields** (countered by point defense & flak). **Strike craft** bypass shields/armor partly (countered by flak & interceptors). **Disruptors** hit hull directly (4.3: 50% → 80% shield & armor bypass, +25% vs shields; 4.3.4: also reduce enemy regeneration for 10 days). Hardening counters penetration; higher armor/shield tiers give (tier−1)% hardening (4.3).
- **Hit chance** = min(100, accuracy + bonuses) − max(0, evasion − tracking). Evasion caps at 90. Battleships/Stingers/Titans/Juggernauts/Ion Cannons avoid targeting ships with >70 evasion while others are available. Small weapons = high tracking, low damage; large = high damage, low tracking.
- Ships lose fire rate equal to half the % of hull lost. Ships at <50% hull may **disengage** (only with disengagement opportunities: commander level 5+, Hit and Run, hyperdrives etc.). **No Retreat** doctrine: never disengage, +33% fire rate.
- **Force disparity:** the smaller side gets up to +100% fire rate (when the enemy is twice its size).
- **Emergency retreat:** after 14 days in combat; each ship 25% chance of up to 75% hull damage, 5% chance destroyed; fleet goes MIA (max 10 years since 4.3.4).
- **Military power** ≈ (effective health × damage/day)^0.65 — only a rough guide; composition vs enemy defenses matters more.
- **Titan weapons deal area (collateral) damage** (4.3); Ion Cannons and Starfire Cannons too.
- **Siege Combat Computers** (renamed torpedo computers, 4.3): +50/65/80/100% damage vs starbases and bombardment.
- Combat computers: Swarm (charge, min range), Picket, Line (median range), Artillery/Carrier (max range), Torpedo (charge to 10), Platform. Match weapons to the computer's range logic.
- Repairs: dock at upgraded starbase (fastest); self-repair 2%/day with components/traits.
- **4.5.2: armor energy/alloy upkeep now equals same-tier shields** (was double). Crystal plating also gives flat damage reduction (−1/−2/−3 infused; −2/−3/−4 forged by size).

## 3. Designing ships & the 4.5 doctrine policies
- **Fleet Doctrine policy** (6 doctrines) sets the roles auto-designs use per hull:
  - *Spearhead:* brawler/gunship corvettes & destroyers, torpedo frigates, gunship cruisers/battleships.
  - *Battle Line:* gunships with screens — balanced default.
  - *Barrage:* artillery everywhere, screen destroyers, torpedo/energy-torpedo frigates.
  - *Strike Wing:* screens + carrier cruisers/battleships.
  - *Ambush:* brawler corvettes, artillery destroyers/battleships, energy-torpedo cruisers.
  - *Phalanx:* screen-heavy, gunship/artillery cruisers.
- **Weapon Preferences** (Fleets / Starbases / Defense Platforms / Arkships): Energy, Kinetic, Explosive, Strike Craft — also steer **auto-research**. **Defense Preferences:** Shield Priority (25/75), Balanced (50/50), Armor Priority (75/25); pulsar systems force armor on stations.
- Auto-designs regenerate the day after a new tech (AI and player auto-designs).
- **Counter-building rules of thumb:** vs shield-heavy enemies → kinetics/missiles/disruptors; vs armor-heavy → energy weapons; vs swarms of corvettes → small/medium high-tracking weapons, flak/PD for missiles & strike craft; vs crisis fleets → see `06-galaxy-actors-and-crises`. Watch enemy designs via intel and the combat report.
- **Defense Platform Protocols:** Standard / Synchronized Shielding (+60% Stellar Cannon damage reduction) / Reinforced Plating (+15% damage reduction) / Provocation Arrays (enemies target platforms) / Resilient Frames (platforms disabled not destroyed); each raises platform upkeep.
- **War Doctrines** (Supremacy finisher): Defense in Depth (+10% home fire rate), Hit and Run, Rapid Deployment (+25% sublight, +10% range), No Retreat (militarist/gestalt/purifier), Eater-of-Worlds and Defender variants.

## 4. Starbases & stations
- Outpost: 100 alloys (bio: 50 alloys + 175 food) + influence 75 × hyperlane jumps from nearest owned system (Slingshot −75% distance multiplier; Fanatic Xenophobe −40%, Interstellar Dominion −20%, Reach for the Stars −10%).
- Upgrades (tech-gated, sequential): Outpost → Starport → Starhold → Star Fortress → Citadel. **Starbase capacity** base 3 (+1 per 10 systems); each upgraded starbase over cap: +25% upkeep to all starbases. Raise with Strategic Coordination Center techs, Grasp the Void (+5), Trading Posts (+4), Fortification (+2/+2), Fortify the Border edict.
- Starbases fire with +50% fire rate & +20% range; **FTL inhibitor** (after FTL Inhibition tech) on Starport+; disabled at 0 hull (30 days) then captured. 4.5: station weapon modules are weapon-type-specific and auto-upgrade; short-range weapons can't be mounted.
- Key modules/buildings: Shipyard, Anchorage, Trade Hub, Hangar/Gun/Missile batteries, Naval Logistics Office, Transit Hub (+20 migration/mo), Capital Assembly Yards, Resource Silo, Stellar Observatory (any star; output by star type, 4.4).
- **Deep Space Citadel** (BioGenesis megastructure): defensive station anywhere; 6 utility slots per tier (4.3), starbase-equivalent hull/armor + innate shields; Starlit Citadel origin gets it early.
- **Orbital Ring** (Overlord): planet-orbit starbase-like structure with shipyards/defenses/buildings; can be dismantled (4.4).

## 5. Wars, casus belli, war exhaustion
- Make **claims** (influence) on systems before conquest wars. Wargoals include Conquer, Humiliate, Subjugate, Impose Ideology, Independence, Hegemony, Purification (genocidal), Hunger, Sublimation, Existential Expulsion (Existential Campaigns tech / Nemesis), Total War (crises, Colossus), Fired the Dyson Gun (Stellar Cannon victims).
- **War exhaustion** 0–100% per side from losses + passive attrition; at 100% you can be forced to status quo after 24 months. Reducers: Never Surrender (−25%), Gestalt (−20%), Nationalistic Zeal (−20%), Supremacist stance (−20%), Colossus Project (−15%), Interstellar/Galactic Campaigns techs (−10% each). **4.4:** fully occupied empires get stacking Hopeless War (+5% exhaustion/month, +1% attrition/month).
- **4.4 Join/leave wars** via trade negotiation; leaving creates a truce and an opinion penalty. **4.5:** AI much less willing to join wars; bribes cost more; crisis coalitions unaffected.
- **Proxy Wars** (Shadows of the Shroud; Secret Societies civic or Subterfuge finisher with Nemesis).

## 6. Land warfare
- Invade only after occupying the system's starbase. Frontline width = 5 + 20% of planet size; armies take 10 days to land; damaged armies (<50%) can disengage; morale <50% → −25% damage.
- **Orbital bombardment stances:** Selective (50% planet dmg; won't kill last 2100 pops), Indiscriminate (100%; not pacifists), Armageddon (genocidal; can make Tomb Worlds), Firestorm/Seismic (Scorched World Heralds/Pyromanic), Raiding (abducts pops; Barbaric Despoilers/Nihilistic Acquisition), Plundering (Void Reavers nomads), Seed Bombing, Javorian Pox, Brood Bombing. Bombardment weakens defense armies first; 4.3 slightly increased bombardment damage. Planets may surrender when armies are destroyed (Allowed surrender policy; gestalt worlds never surrender).
- 4.3 cut defensive army counts; weapon/armor techs also buff armies. Clone armies, psionic armies, xenomorph/titanic beasts, robotic armies, Imperial Legion (unlimited since 4.3) are the strong late assault armies.

## 7. FTL & mobility
- Hyperlanes only for regular FTL; **Jump Drive** (late tech) and **Psi Jump Drive** allow jumps with cooldown; Hyperlane Breach Points / Hyperspace Slipstreams speed travel; **Gateways**, **L-Gates**, **Quantum Catapult**, wormholes. Hyperlane Registrar starbase building: −40% hyperlane & jump drive cooldown aura (4.3). Bubbles/FTL inhibitors at chokepoints force enemies to fight starbases.

## 8. Advisor checklist before a war
1. Naval cap used vs available (×5 scale!) and alloy income for reinforcement.
2. Enemy shields vs armor ratio → pick kinetic vs energy; enemy missiles/strike craft → add PD/flak.
3. Commander assigned (Admiral subclass +5% damage/fire rate), fleet within command limit, doctrine set.
4. Claims made; war goal chosen to keep war exhaustion favorable; defensive pacts of target checked (4.5 AI joins wars less).
5. Starbases at chokepoints upgraded with FTL inhibitors; platforms with matching weapons.
6. Assault armies (≥ frontline width) and transports ready; bombard first.
7. Trade income sufficient for logistic upkeep in hostile space.
