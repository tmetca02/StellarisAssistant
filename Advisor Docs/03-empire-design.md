# Empire Design: Ethics, Authority, Civics, Origins, Species (Stellaris 4.5.2)

Sources: wiki Ethics, Government, Civics, Corporate/Hive/Machine civics, Origin, Biological/Machine traits, Empire (verified 4.4–4.5) + patch notes. Full per-item tables live in `ref-empire-design` (ethics, governments, civics, origins) and `ref-species-traits`. This doc explains how to *choose*.

---

## 1. Ethics (3 points; moderate = 1, fanatic = 2, Gestalt = 3)
| Ethic | Moderate | Fanatic | Key principles |
|---|---|---|---|
| Authoritarian | +0.5 influence/mo, +5% **worker job efficiency** | +1 influence, +10% worker eff. | Stratified Economy living standard; can enslave aliens; no Democracy (fanatic: must be Dictatorial/Imperial) |
| Egalitarian | +15% faction output, +5% **specialist job efficiency** | +30%, +10% | Utopian Abundance; no autocracy (fanatic: must be Democratic) |
| Militarist | +10% ship fire rate, −10% claim cost | +20%, −20% | No Retreat doctrine; can't use Defensive Wars |
| Pacifist | −10% empire size from pops, +5 stability | −20%, +10 stability | can't wage unrestricted wars; fanatic: defensive wars only |
| Spiritualist | +10% monthly unity, −10% edict cost & upkeep | +20% / −20% | Temples; no AI Citizen Rights |
| Materialist | +5% research speed, −10% robot upkeep | +10%, −20% | Academic Privilege; robots can't be outlawed |
| Xenophile | +10% trade from jobs, +1 envoy | +20%, +2 envoys | better alien opinion; no purge/displacement |
| Xenophobe | +10% pop growth/assembly, −20% starbase influence cost | +20%, −40% | can purge/enslave aliens; no alien full citizenship |
| Gestalt Consciousness | −20% war exhaustion, +1 influence, +2 encryption | — | Hive Mind / Machine Intelligence / Mutualistic (Wilderness); no factions, no happiness |

Each ethic also nudges Shroud patron attunement (Shadows of the Shroud) and decides starting buildings (e.g. Materialist starts with Research Labs, Militarist with a Stronghold, Pacifist Luxury Residences, Xenophile Commercial Zones).

**Pop ethics & factions (4.5):** pop groups now hold *percentages* of ethics/factions. Attraction multipliers: empire has ethic ×2 (fanatic ×3); planetary governor with ethic ×1.5; each councilor with the ethic +10%; happiness above 50 adds governing-ethics attraction. Strong shifts: war (militarist ×2), occupation (militarist ×3), slavery present (authoritarian/xenophobe up), AI Citizen Rights (materialist ×1.25), long peace (pacifist ×1.33 per 20-yr step). Governing-ethics attraction sources: Hearts and Minds edict (+100%), One Vision AP (+50%), Information Quarantine (+50%), The Greater Good tradition (+25%). **Changing empire ethics:** embrace a faction (every 10 years). Trick: suppress the ethic you want removed so it has the lowest attraction when you shift.

## 2. Authority (government reform every 20 years for 10 unity × empire size)
| Authority | Key effects |
|---|---|
| Democratic | elections every 10 y; +10% faction approval; +1 recruitable leader per class; ruler change resets policy & reform cooldowns; ruler +2% faction output/level |
| Oligarchic | 20-y terms, emergency elections; **+2 effective councilor skill**; ruler +5% councilor XP/level |
| Dictatorial | ruler for life; +25% ruler XP; −1 recruitable leaders; ruler +5 edict fund & −2% amenities usage per level |
| Imperial | heirs; **+10% resources from jobs in capital system**; −1 recruitable leaders; ruler +0.25 max influence from power projection per level |
| Corporate (MegaCorp) | branch offices, Mercantile stance, +1 envoy (4.3), **+10% trade from jobs & contracts**, **+50% empire size from planets** |
| Machine Intelligence | +1 nexus district on colonize, +1 mech. pop assembly, +10% mining stations, +25% colony development; ruler +200 amenities/colony & −1% size from pops per level |
| Hive Mind | **+25% pop growth**, **−25% empire size**; ruler +2% unity/level |
| Mutualistic Intelligence (Wilderness) | −25% size effect but +200% size from districts, +100% from planets |

Ascension paths later unlock **advanced authorities** (synthetic physical/virtual, cybernetic individualist/collectivist, biological Cloning/Purity/Mutation variants, psionic variants) — see `04-progression`.

## 3. Civics — how to pick (2 at start, 3rd from Galactic Administration tech; reform every 20 y)
Since 4.0, each civic also grants a **council position** (Galactic Paragons) and most give +60 attunement to a Shroud patron. Civic restrictions vs origins were relaxed in 4.0.

**Generally strong, flexible picks (advisor heuristics — values from the wiki):**
- *Economy/tempo:* **Functional Architecture** (−15% infrastructure cost, +15% build speed, specialize districts with no tech — huge early), **Masterful Crafters** (Artificers: 8 CG + 2 trade), **Mining Guilds** (+1 mineral per 100 miners), **Catalytic Processing** (alloys from food), **Agrarian Idyll** (housing from rural districts, amenities from farmers; no Arcology).
- *Research:* **Technocracy** (+1 research alternative, +1 scientist cap, Science Directors replace politicians; −1 official cap), **Meritocracy** (+10% specialist output, +1 leader trait option), **Static Research Analysis** (MI).
- *Unity/admin:* **Efficient Bureaucracy**, **Byzantine Bureaucracy** (+1 unity & +1 stability per 100 bureaucrats), **Exalted Priesthood** (High Priests), **Imperial Cult**, **Ascensionists** (+25% planetary ascension effect, −10% cost, −25% tradition cost from empire size), **Beacon of Liberty** (+10% unity, −10% size from pops).
- *Military:* **Distinguished Admiralty** (+2 commander level, +10% fire rate, +20% command limit), **Citizen Service** (+15% naval cap, unity from soldiers), **Warrior Culture**, **Nationalistic Zeal** (−20% war exhaustion).
- *Stability:* **Police State** (+3 stability, +10% enforcer eff.), **Shared Burdens** (+5 stability; egalitarian), **Aristocratic Elite** (Nobles: +2 stability each 100, +10% elite eff.).
- *Diplomacy:* **Diplomatic Corps** (+2 envoys, +15% diplomatic weight, +40 trust cap), **Pompous Purists**.
- *Leaders:* **Philosopher King** (+5 effective ruler skill), **Shadow Council** (+1 councilor skill, cheap elections), **Ruthless Competition / Precision Cogs / Pooled Knowledge** (leader capacity).
- **Corporate:** Gigacorp (Ascensionist analogue), Brand Loyalty (+15% unity), Free Traders, Media Conglomerate (early factions → trade), Private Prospectors (cheap expansion), Naval Contractors, Franchising (4.5.2: subjugate ignoring opinion/trust/embassy), Knowledge Mentorship.
- **Hive:** Divided Attention (−25% size effect), One Mind (+15% unity), Subsumed Will (free resettlement, −10% size from pops), Strength of Legions, Subspace Ephapse, Natural Neural Network, Ascetic.
- **Machine:** Constructobot (= Functional Architecture), OTA Updates, Rapid Replicator (+20% assembly), Unitary Cohesion (+15% unity), Zero-Waste Protocols, Static Research Analysis, Introspective (+20% engineering).
- **Permanent "flavor" civics** change the whole game: Fanatic Purifiers, Devouring Swarm / Terravore, Determined Exterminator, Driven Assimilator, Rogue Servitor, Inward Perfection, Barbaric Despoilers, Galactic Doorstep-style… Pick them for a specific playstyle, not for numbers.
- Challenging civics (marked in empire creation since 4.4.4): Eager Explorers, Privatized Exploration, Stargazers, Exploration Protocols.

**4.3/4.5 civic changes to remember:** Aristocratic Elite +10% elite eff. & +10% leader upkeep; Police State +10% enforcer eff.; Parliamentary System +20% faction output (+50% disapproval of unmet demands); Media Conglomerate early factions; Technocracy council seat gives cross-discipline research; Tankbound −25% upkeep applies only to automated workforce; Pleasure Seekers start with Civilian Industries (4.5); Fire Cult & Experimental Sentencing reworked (4.5.2).

## 4. Origins — categories and when to pick
Origins are the biggest single empire-creation choice. Groups (wiki categories):
- **Standard/economy:** *Prosperous Unification* (+400 starting pops, extra districts, Societal Unification as permanent research option — safest), *Clone Army* (fast clone growth via Ancient Clone Vats, limited), *Mechanist* (robots early, +15% mechanical assembly), *Syncretic Evolution* (1200 Serviles pops), *Overtuned* (overtuned traits, +2 trait points), *Necrophage*, *Evolutionary Predators* (adaptive evolution situation).
- **Homeworld-focused:** *Life-Seeded* (size 30 Gaia; no nearby habitables), *Remnants* (relic world), *Shattered Ring*, *Void Dwellers* (habitats), *Subterranean* (+2 max districts on all planets; cave dwellers), *Ocean Paradise*, *Post-Apocalyptic*, *Red Giant* / *Cosmic Dawn* (volcanic, Infernals), *Arc Welders* (Arc Furnace, +1 megastructure capacity), *Resource Consolidation* (Machine World homeworld), *Calamitous Birth* (lithoid meteorite colonization), *Doomsday* (planet explodes → become nomads with Nomads DLC), *Wilderness* (planetary gestalt).
- **Diplomacy:** *Common Ground* (federation president from start), *Hegemon*, *Scion* (Fallen Empire overlord), *Imperial Fiefdom* (subject), *Broken Shackles*, *Payback*, *Lost Colony*, *Galactic Doorstep*, *Slingshot to the Stars* (−75% starbase influence distance cost, −15% outpost cost).
- **Combat/threat:** *Here Be Dragons* (allied Sky Dragon), *Hard Reset*, *Mindwardens* (anti-psionic), *Starlit Citadel* (early Deep Space Citadel), *Heirs of the Khan* (nomad).
- **Ascension-focused:** *Teachers of the Shroud* (psionic), *Shroud-Forged*, *Endbringers* (End of the Cycle-like doom clock), *Cybernetic Creed*, *Synthetic Fertility* (synthetic), *Riftworld* (astral rifts), *Storm Chasers* (cosmic storms), *Treasure Hunters*, *Primal Calling* (space fauna), *Progenitor Hive*, *Fear of the Dark* (+1 civic slot when finished), *On the Shoulders of Giants*, *Under One Rule* (Luminary ruler).
- **Nomadic (Nomads DLC):** *Voidfarers* (general), *Heirs of the Khan*, *The Sacred Path*, *Forever Cruise* (passenger satisfaction balancing act). Plus Knights of the Toxic God (now also for nomads).

**Beginner-safe:** Prosperous Unification, Void Dwellers (if comfortable with habitats), Remnants, Shattered Ring, Life-Seeded (slow expansion but huge capital). **Strong but demanding:** Clone Army, Necrophage, Evolutionary Predators, Wilderness, Doomsday, Resource Consolidation, nomads.

## 5. Species traits
- Default: 2 trait points, 5 picks (Overtuned +2 points; various origins/civics add picks). Since 4.0 there are **phenotype traits** (BioGenesis) by species class (e.g. Spatial Mastery: −10% housing, +1 effective leader level; Chromalogs; Shelled −30% housing).
- **Job-efficiency traits matter most** in 4.x: Intelligent (research), Industrious (minerals), Ingenious (energy), Agrarian (food), Thrifty (trade), Strong/Very Strong (worker/soldier eff.), Natural Engineers/Physicists/Sociologists (+ materialist attraction), Erudite (+20% researcher eff. post-4.3), Charismatic/Repugnant (also affect elite & bio-trophy efficiency since 4.0.22).
- **Growth/housing:** Rapid Breeders, Fertile (+20% growth post-4.3), Communal, Conservationist, Shelled; growth is the scarce resource early because colonies depend on migration.
- **Habitability:** Adaptive/Extremely Adaptive, Robust (+30%), Nonadaptive (−10%). Remember habitability now hits job efficiency (−0.5% per 1% below 100).
- **Leader traits:** Venerable/Enduring (lifespan), Talented, Quick Learners, Erudite (−1 max negative leader traits).
- Lithoids: +50% habitability, mineral upkeep, slow growth. Thermophiles (Infernals): volcanic habitability, alloy-related traits. Cybernetic: +20% habitability, +10% job efficiency (4.5). Machines: climate-group habitability; robo-modding has no tech requirement.
- Genetic modification costs were halved in 4.0; species templates can be set as default and **integrate** subspecies over time (monthly).

## 6. Quick "build archetypes" for advising
| Goal | Ethics | Authority | Civics (example) | Origin |
|---|---|---|---|---|
| Tall research | Fan. Materialist + Egalitarian | Democratic/Oligarchic | Technocracy + Meritocracy (+Functional Architecture) | Prosperous Unification / Remnants |
| Wide unity/tradition | Spiritualist + Authoritarian | Imperial/Dictatorial | Exalted Priesthood + Ascensionists / Imperial Cult | Prosperous Unification |
| Warmonger | Fan. Militarist + Authoritarian | Imperial | Distinguished Admiralty + Citizen Service / Warrior Culture | Clone Army / Prosperous Unification |
| Trade/megacorp | Xenophile + Egalitarian | Corporate | Free Traders + Media Conglomerate / Brand Loyalty | Prosperous Unification |
| Stable peaceful builder | Fan. Pacifist + Materialist | Democratic | Shared Burdens/Beacon of Liberty + Technocracy | any |
| Hive economy | Gestalt | Hive Mind | Divided Attention + One Mind / Subsumed Will | Prosperous Unification / Progenitor Hive |
| Machine | Gestalt | Machine Intelligence | Constructobot + Rapid Replicator / OTA Updates | Resource Consolidation / Prosperous Unification |
(Archetypes are heuristics for discussion, not data from the wiki.)
