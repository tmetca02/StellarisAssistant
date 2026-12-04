# Stellaris 4.5.3 — What Changed (4.0 → 4.5.3)

**Purpose:** The advisor's correction layer. Most wiki-derived reference docs in this set were last verified on 4.3 or 4.4. When anything below conflicts with another doc, **this doc wins** (it is built from the official patch notes). Game version targeted: **4.5.3 "Cygnus"** (released 2026-11-04, checksum 4e91). The file name still says 4.5.2 so existing links keep working.

Release timeline:
| Patch | Codename | Date | Bundled DLC |
|---|---|---|---|
| 4.0 | Phoenix | 2025-05-05 | BioGenesis |
| 4.1 | Lyra | 2025-09-22 | Shadows of the Shroud |
| 4.2 | Corvus | 2025-11-25 | Infernals species pack |
| 4.3 | Cetus | 2026-03-17 | (free; huge rebalance) |
| 4.3.6 | — | 2026-05-11 | **Utopia, Synthetic Dawn, Humanoids folded into base game** |
| 4.4 | Pegasus | 2026-06-15 | Nomads |
| 4.5 | Cygnus | 2026-09-22 | (free; pop-group/faction rework, fleet doctrine policies) |
| 4.5.2 | — | 2026-10-06 | balance + fixes |
| 4.5.3 | — | 2026-11-04 | current (habitability fixes, one-per-planet strategic specializations; see §6b) |

Saves from before 4.3 and before 4.5 are **not compatible** with the current version.

---

## 1. The 4.0 "Phoenix" economy (foundation of everything since)

If a player remembers 3.x Stellaris, these are the big mental-model changes:

- **Pops ×100.** Pop counts are 100× larger (a "pop" in 3.x ≈ 100 pops now). Modifiers are written "per 100 pops / per 100 workforce". Housing, amenities and jobs use the same scale (e.g. a housing building giving 1,500 housing).
- **Pop groups & workforce.** Pops are grouped by species + stratum (since 4.5: no longer split by ethic/faction — see §6). Pops produce **workforce**, which fills **jobs**. Job output scales with **job efficiency** (traits, habitability, designation, stability etc.).
- **Districts provide jobs; buildings mostly modify jobs.** **District specializations (zones)** decide which job types a district provides and which buildings can be built in it. The ruler stratum was renamed **Elite**.
- **Civilian stratum.** Pops without a job become Civilians (gestalt: Maintenance Drones). Since 4.3/4.4, **unemployment is gone**: jobless pops immediately fall to the stratum fallback (Civilian/Maintenance Drone). Civilians produce small amounts depending on ethics; they are not "wasted" but are far less productive than jobs.
- **Growth.** All pop groups on a planet grow monthly by logistic growth. No more minimum growth on tiny colonies — **new colonies depend on auto-migration from your developed worlds**. Pops auto-migrate to planets with ≥20% habitability. A colony "completes" when 100 colonists arrive/grow.
- **Habitability now affects job efficiency**, not raw output.
- **Trade is a normal resource** (no trade routes). Trade is used for the market, ship logistic upkeep (free when docked, cheap in friendly space, expensive in hostile space), planetary deficit logistics, and is converted by **Trade Policy** (see §5). Gestalts get trade via **Logistics Drones**.
- **Empire Focus** (Conquest / Exploration / Development): short tasks that give progress towards guaranteed key technologies. Discard tasks for a small unity cost.
- **Leaders** gain traits every level (the 4.0 even-level change was reverted in 4.0.4); 2 picks per level.
- **Branch offices** (MegaCorp) are planet-unique buildings; cost **trade** (since 4.3/4.4) plus influence (influence capped at 1000).
- **Automation buildings** automate a % of a job type with energy upkeep (4.3: job-specific; workers +4 energy/100 jobs, specialists +8, elites +12).

## 2. 4.1 "Lyra" + Shadows of the Shroud
- **Psionic Ascension overhauled** into an ascension *situation*; attunement to Shroud domains → Accords; Patrons offer **Covenants**. Hive Minds and Machines can now psionically ascend. Psionic Auras; Mindwarden Enclave Shroud Seals counter them.
- New origins: **Shroud-Forged, Mindwardens, Endbringers**. New civics: Entropy Drinkers, Secret Societies, Superstitious Beliefs, Experimental Sentencing, Tankbound, Chosen. Proxy Wars.
- Planet governors gain 10 XP whenever infrastructure is built on their planet.
- Slaver Guilds / Indentured Assets give job efficiency for slaves instead of enslaving a % of pops.
- Planetary Ascension cost reduction capped at 90%.
- Special designations (Resort, Thrall World…) take 180 days to create/abolish.

## 3. 4.2 "Corvus" + Infernals
- **Volcanic worlds** (new habitable class, rarer than others). Thermophile species traits; origins **Cosmic Dawn** and **Red Giant**; civics Scorched World Heralds, Planet Forgers, Fire Cult, Galvanic Symbiosis; new crisis path **Galactic Hyperthermia**.
- Ecumenopolises no longer give pop growth; **Gaia worlds give +15% pop growth**.
- Clone Army soldiers +25% food/mineral upkeep; Subterranean: all planets +2 max districts, cave-dweller growth penalty 10%.

## 4. 4.3 "Cetus" — the great rebalance (most important for numbers)
**Fleets / military**
- **Naval capacity usage ×~5**: Corvette 5, Frigate 8, Destroyer 10, Cruiser 20, Battleship 40, Titan/Bio-Titan 80, Juggernaut/Colossus 100. Bioships: Mauler 4/6/8, Weaver 8/12/16, Harbinger 16/24/32, Stinger 32/48/64 (by growth stage). Base naval capacity 50.
- **Anchorages: +5 naval cap (+3 more with Naval Logistics Office) and trade upkeep equal to the cap they give.** Soldiers are now Specialist jobs (1 alloy upkeep) giving 4 naval cap per job (Soldiers = Battle Thralls = Warrior Drones since 4.3.3).
- Titan weapons deal **area (collateral) damage**; Ion Cannons and Starfire Cannons too.
- Higher armor/shield tiers grant (tier−1)% hardening. Higher-tier ship parts cost more.
- Crystal plating also gives flat damage reduction.
- Frigates: destroyer speed, +1 utility/aux slot.
- **Torpedo computers → "Siege Combat Computers"** (+50–100% vs starbases & bombardment).
- **Disruptors**: 50% shield/armor bypass at T1 → 80% psionic, +25% vs shields; (4.3.4) also reduce enemy regeneration for 10 days.
- Crises & Awakened Empires nerfed by ~⅓ / ~½, **but player power fell more, so crises are relatively harder than pre-4.3.**
- Command limit raised; several sources (Galactic Force Projection, War Games, Distinguished Admiralty) are now % multipliers.
- Fewer defensive armies; many weapon/armor techs also buff armies.
- Eternal Vigilance AP no longer creates free platforms; gives +20% home-territory fire rate.
- Deep Space Citadels: utility slots 6/tier; hull/armor like Starhold/Fortress/Citadel + innate shields.
- Starbase weapon modules cost more and no longer raise platform cap.

**Economy**
- Base empire unity 10 (was 5) but many unity sources reduced. Bureaucrats/Politicians produce more unity.
- **Colony designations add job efficiency** to their jobs (raised again in 4.4: 10%→15%, 5%→10%). Planetary Ascension adds 10% designation effect per tier.
- **Empire size:** pops generate half as much; each colony generates **20**. Fewer "empire size from pops → 0" stacks.
- **Tech costs halved, job research reduced** → space research/mineral deposits relatively more valuable.
- **Stability bonuses cut to ⅓–½** — stability is harder to pin at 100 and +1/+2 matters.
- Most strategic resource production moved into **strategic-resource district specializations** (Rare Crystal Extraction on mining, Volatile Motes Harvesting on generator, Exotic Gas Capture on agriculture). Special deposits 4× more common. **Since 4.5.3 each of these is limited to one per planet** (§6b).
- **Fallen Empire buildings**: planet limit 1; automate 25–50% of specialist or 75–100% of worker jobs (only source of specialist automation).
- Capital Productivity techs +5%/tier (was 10%). Subsidy edicts +20%/10% efficiency with trade upkeep.
- Ethics: Authoritarian → Worker **job efficiency**; Egalitarian → Specialist job efficiency, faction output +15/30%; Pacifist empire size from pops −10/−20%.
- Technocracy: +1 scientist cap, −1 official cap; council seat gives cross-discipline research.
- Zro deficit is now very punishing (−75% psionic pop efficiency, shroud incursion chance).
- Arcology Project & ecumenopolis districts cost **alloys**.
- Species trait nerfs: Erudite +20% researcher eff; Fertile +20% growth; Vat-Grown +25%; strategic-resource traits cost more upkeep.
- Aptitude tradition reworked (see progression doc).
- Media Conglomerate: early factions, faction unity → trade. Parliamentary System +20% faction output.
- Gestation Worlds removed (Driven Assimilators use Augmentation Centers).
- Origins: Post-Apocalyptic, Lost Colony, Storm Chasers, Slingshot to the Stars buffed.

**4.3.x**: 5%-efficiency buildings (Slave Processing, Administrative Complex, Data-Driven Theorem Facility, etc.) now 10%. Vaults of Knowledge +1 leader trait pick. Galaxy setup sliders for Naval Capacity & Command Limit (×0.5–×5). **4.3.6: Utopia, Synthetic Dawn and Humanoids are now base game** (megastructures, habitats, ascension perks, hive minds, machine empires, Fanatic Purifiers, Clone Army, etc. — do not treat these as DLC).

## 5. 4.4 "Pegasus" + Nomads
- **Nomadic empires**: Arkships (mobile capital/colony/shipyard/warship; Military/Scientific/Civilian classes, 3 tiers), **Waystations & Waylines**, **Contracts** (settled empires issue tasks to nomads), Settling/Embarking, **Operational Reserves** (4.4.5: energy & minerals 1:1; cap 15,000 + 5k/7.5k/10k per tier I/II/III Arkship). Nomad origins: Voidfarers, Heirs of the Khan, The Sacred Path, Forever Cruise.
- **Ambition path "Defender of the Galaxy"** (5 levels; win condition: defeat two end-game crises and abdicate).
- **Stellar Cannon** megastructure (neutron star/pulsar; fires your energy stockpile; Tier 3 tech in 4.5 requiring Wormhole Stabilization + UV Lasers).
- **Champions Forge Live!** nomadic gladiator enclave (tournament every 20 years; spawns after the Galactic Community forms).
- **Join/leave ongoing wars** via trade negotiation terms.
- Fully occupied empires gain stacking Hopeless War (+5% war exhaustion/month, +1% attrition/month).
- **Job competition**: better-suited pops displace worse ones (slaves/robots take worker jobs; intelligent pops take research). Turnover: workers ~3 months, specialists ~7, elites ~13. Underpopulated planets fill capped jobs proportionally unless prioritized.
- Automated jobs have their own slider. Orbital Rings can be dismantled. **Abandon colony cost 50 influence** (was 200).
- Titan/Colossal Assembly Yards merged → **Capital Assembly Yards** (1250 alloys, +2 shipyard capacity).
- Black Hole Observatory → **Stellar Observatory** (any star; output by star type).
- Low Economic Intel shows deposits in that empire's space.
- **Resource Abundance slider** (4.4.5): Scarce→×5, default ×2 (×1 ≈ 4.3 abundance).
- Fallen Empire Strength slider (0.25×–5×).
- AI: much more likely to take ascension perks/paths; better colonization; better resettlement.

## 6. 4.5 "Cygnus" — current major patch
**Pops / factions / ethics (breaking change)**
- Pop groups are **no longer split by ethic or faction**; each group holds percentages of each ethic/faction. Ethics shift faster and more often (smaller steps); faction fill is slower by default but **ethic attraction drives faction growth** — so attraction modifiers (policies, buildings, Enforcers, suppression/promotion) matter more.
- Promoting/suppressing a faction changes its attraction. Factions sharing an ethic can be promoted/suppressed separately. Factions gain attraction in empires holding their secondary ethic. Progressive/Prosperity/Totalitarian attraction depends on citizenship rights. Other species can join Supremacists at reduced attraction.
- Limited Cybernetic trait removed; Limited Cyberization policy instead denies Cybernetic job efficiency to cybernetic spiritualist pops. **Cybernetic pops +10% job efficiency.**

**Military policies (new)**
- **Fleet Doctrine** (six doctrines defining each ship class's role for auto-designs).
- **Weapon Preferences / Defense Preferences** policies for Fleets, Starbases, Defense Platforms (4.5.2 split), Arkships, Waystations — steer auto-designer *and* tech research. Starting values randomized (weighted to empire defaults) in 4.5.2.
- Starbase/Orbital Ring/Waystation weapon modules are now **weapon-type-specific** and auto-upgrade. Short-range weapons (autocannons, disruptors) can't be fitted on starbases/rings/citadels.
- Strike craft/missile defensive modifiers now apply to station-launched craft.

**Diplomacy & economy**
- Federation laws can grant free automatic Commercial Pacts or Research Agreements; **Trade League federations give free Commercial Pacts (and Wayline Pacts) to all members**.
- Trade Policy now also converts trade from Commercial Pacts and Branch Offices.
- The Collective Self tech +1 Envoy; Federation Code tech −25% diplomacy influence upkeep.
- **Consecrate World** reworked: curated eligible worlds; empire-wide +10/20/40% Unity, Amenities and Spiritualist attraction at 1/2/3 consecrated worlds.
- Hedonists: unity + small consumer goods upkeep always; their pop growth needs free housing & amenities and stops during a CG deficit. Pleasure Seekers start with Civilian Industries.
- Dimensional Manipulator: fixed +5 districts.
- **Biomorphosis (genetic ascension) now ~half as long** — in line with other paths.
- **Biological ships are affected by food deficits, not energy deficits.**
- Offspring bioships use same naval cap as their source.
- Cradle of Souls max-intensity aura reworked (trust/favors/loyalty/cohesion; no free platforms).
- Synthetic Awareness luminary: +15% job efficiency for mechanical/machine pops.

**4.5.2 balance**
- **Armor upkeep now equals shield upkeep of same tier** (was double) — armor is economically on par again.
- Maulers slightly slower.
- Operational Reserves "Conserve": −50% specialist job efficiency.
- Franchising civic ignores opinion/trust/embassy requirements for proposing Subjugation.
- Pilot Project bonuses only for Cyborg pops (+15% elites, +7.5% specialists, +10% workers, +5% all).
- Fire Cult: job efficiency to Fire Dancers, scaling with each pop group's habitability.
- Experiment Engineers: 1 of each research (upkeep halved); crime raises their efficiency.
- Whisperers in the Void covenant Telepaths: 1 of each research per rank (was 1.5).

## 6b. 4.5.3 (2026-11-04, checksum 4e91) — current patch
Source: GameLeap's summary of the official notes (Steam news page has the original). Added 2026-11-07.

**Balance**
- **Betharian Processing, Exotic Gas Capture, Rare Crystal Extraction and Volatile Motes Harvesting specializations are limited to one per planet.** Plans that stack several strategic districts on one world no longer work; spread strategic production across planets.
- Virtual Bliss Plaza and Omni-Bliss Nexus automate Logistic Drone jobs for gestalts.
- Hedonists on Decadent Lifestyle use half as many amenities while there is no consumer goods deficit.
- Tankbound empires start with an extra Generator District instead of converting Agriculture/Mining Districts.
- **Pop and country ethics attraction are now summed instead of multiplied** (affects faction steering; recheck attraction advice).
- Cybernetic empires can take **Volcanic Climate Mods** (fourth Climate Mods trait).

**Habitability (fixes)**
- **Habitability is no longer capped at 125% for species that can reach 175% or 250%.** Planet summary, colonization view, terraforming panel, galaxy map and resettlement show the real value, with the correct high-habitability bonuses. *Confirmed by the player (2026-11-07): a Living Pride Concord homeworld shows 140% habitability with +10% job efficiency and −10% housing and amenities usage, i.e. about 0.25% job efficiency and 0.25% less housing/amenity use per point above 100%, uncapped.*
- **The Mutation authority grants a 125% ceiling** (its tooltip wrongly said 175%). Environmental Integration traditions raise the Adapted Habitability Ceiling and now show by how much.
- The Adapted Habitability Ceiling applies to uncolonized planets, so pre-colony habitability matches the colony.
- Dry Climate Mods no longer grant Adapted Habitability on Volcanic worlds (Volcanic Climate Mods do). A species losing a Climate Mods trait gains a random preference from that climate (Aquatic → Ocean). Mutagenic Habitability species can't take Hydrocentric without an Aquatic trait.
- Fractional housing usage and bonus workforce values are no longer rounded to whole percentages.

**Economy, subjects, pops**
- Occupied subject colonies no longer produce job resources for the overlord; overlord income from subject jobs scales with job workforce (including automated workforce).
- Exemplary Genetics correctly reduces advanced genetic trait costs.
- Waystation upkeep modifiers and the Station Upkeep modifier work.
- Fallen Empire buildings give job automation to Virtual Synthetic empires.
- Species modification and subspecies integration no longer reset auto-modding progress; pops changing strata keep auto-modded habitability progress.
- District specializations convert correctly when colonies change hands (e.g. Mixed/Civilian Industry → Heavy Industry; Administrative Hub ↔ Spiritual/Sanctuary Enclave).
- Civic and origin starting buildings are no longer lost when the capital is full (ethic buildings are dropped instead) and go into matching specializations.

**UI**
- New **Adapted Habitability** concept explains habitability above 100%. Habitability breakdown (hold ALT) groups Species Minimum and Adapted sources. Job tooltips show effective job workforce (ALT estimate per 100 workforce). Monthly Pop Summary includes unusual pop sources.

---

## 7. Practical advisor rules derived from these changes
1. **Colonies grow by migration** — keep a populous core and spread pops; don't expect isolated new colonies to grow fast. Gaia worlds +15% growth; ecumenopolises no growth bonus.
2. **Stability is scarcer** post-4.3; value small +stability sources (Enforcers/precinct buildings, governors, Martial Law commanders, amenities surplus).
3. **Specialize planets** and pick designations deliberately (designation = job efficiency bonus since 4.3/4.4).
4. **Navy math uses ×5 numbers** — a starting fleet is tens of naval-cap points; use Anchorages (watch their trade upkeep) and Soldier jobs.
5. **Trade matters** (fleet logistics outside friendly space, deficits, market, branch offices). Choose a Trade Policy that converts trade to what you need.
6. **Tech is half-cost, job research lower** → research stations on deposits and science ships are relatively strong early.
7. **Crises are relatively tougher** after 4.3; plan for repeatables, titans (AoE damage), and choke-point citadels.
8. **Factions in 4.5 respond to ethic attraction** — use policies/promotion to steer them (attraction sources add, not multiply, since 4.5.3).
9. Utopia/Synthetic Dawn/Humanoids content is **base game**.
10. When a reference doc quotes a number, if it is from a page tagged 4.3 or earlier, cross-check against §4–6b before giving precise figures.
11. **Habitability above 100% pays in full up to the species' ceiling** (4.5.3): Mutation authority 125%, raised by Environmental Integration; check the Adapted Habitability tooltip for the actual ceiling. **One of each strategic-resource specialization per planet.**
