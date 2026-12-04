# Economy & Planet Management (Stellaris 4.5.2)

Sources: wiki pages Population, Jobs (Worker/Specialist/Elite), Districts, District specialization, Designation, Colony management, Colonization, Capital building, Buildings, Resources, Economic policies (mostly verified 4.4–4.5), reconciled with patch notes in `01-version-changes`. Numbers are per 100 pops / per 100 workforce unless stated (4.0+ pop scale).

---

## 1. Core loop in one paragraph
Pops (grouped by species + stratum) produce **workforce** → workforce fills **jobs** → jobs produce resources, scaled by **job efficiency** (traits, habitability, designation, stability, tech, ethics). **Districts** create jobs and housing; each district can take a **specialization (zone)** that sets its job mix and opens **3 building slots**; **buildings** mainly add jobs or modify job output/efficiency. Excess pops become **Civilians** (gestalt: Maintenance Drones) — not unemployed (unemployment was removed in 4.3/4.4). Growth is planet-wide logistic growth; **new colonies are fed mainly by auto-migration**.

## 2. Base job outputs (per 100 workforce, before modifiers)
| Job | Output | Upkeep | Notes |
|---|---|---|---|
| Technician (Tech-Drone) | 6 energy (+2 if robotic main species) | — | Generator districts (200 jobs/district) |
| Miner (Mining Drone) | 4 minerals | — | Mining districts |
| Farmer (Agri-Drone) | 6 food (−1 if robotic main species) | — | Agriculture districts |
| Angler (Anglers civic, wet worlds) | 8 food + 2 trade | — | replaces Farmers |
| Clerk | 3 trade + 3 amenities, +1% trade value | — | City districts / Commercial Zones |
| Metallurgist (Foundry Drone/Fabricator) | 3 alloys (+1 Machine Int.) | 6 minerals (−2 for MI) | Industrial districts, Alloy Foundries |
| Catalytic Technician | 3.75 alloys | 9 food | Catalytic Processing civic |
| Artisan (Artisan Drone) | 6 consumer goods (+2 gestalt) | 6 minerals | |
| Artificer (Masterful Crafters) | 8 CG + 2 trade | 6 minerals | |
| Physicist / Biologist / Engineer | 6 research | 1.5 CG (MI: 3 energy, Hive: 4 minerals) | |
| Bureaucrat (Synapse Drone / Coordinator) | 4 unity | 2 CG (MI 4 energy) | Administrative Offices |
| Priest | 4 unity + amenities | 2 CG | Temples (Spiritualist) |
| Soldier / Warrior Drone / Battle Thrall | **4 naval capacity**, +0.25 stability, 3 defense armies | **1 alloy** | Specialist stratum since 4.3 |
| Chemist / Gas Refiner / Translucer | 2 strategic resource | 10 minerals | refinery buildings |
| Crystal Miner / Gas Extractor / Mote Harvester | 2 strategic resource | — | strategic deposits + specialization |
| Politician (Elite) | 6 unity + 300 amenities | 2 CG | capital building |
| Executive (Corporate) | 6 unity + 300 amenities + 4 trade | 2 CG | |
| Merchant (Elite) | 12 trade + 300 amenities | 2 CG | Merchant Guilds / Stock Exchange |
| Science Director (Elite) | 4 unity + 2 research + 300 amenities | 2 CG | Technocracy / Research Institute |
| High Priest (Elite) | 8 unity + 300 amenities | 2 CG | Exalted Priesthood |
| Noble (Elite) | 6 unity + 300 amenities + 2 stability | 2 CG | Aristocratic Elite |
| Maintenance Drone | 4 amenities | — | gestalt fallback |

**Rule of thumb on value** (market base prices in trade): energy/minerals/food = 1, consumer goods = 2, alloys = 4, strategic resources = 10, rare (Zro, Dark Matter, Living Metal) = 20. A metallurgist turns 6 minerals (6) into 3 alloys (12): refining is always value-positive.

## 3. Strata & job competition
- **Individualist strata:** Elite → Specialist → Worker → Civilian; also Criminal, Slave, Pre-sapient, Undesirable, etc. Higher strata = more political power and more CG upkeep.
- **Gestalt:** Complex Drone → Menial Drone → Maintenance Drone (fallback). Bio-Trophies (Rogue Servitors) have huge political power.
- Stratum workforce modifiers: Authoritarian (+5/+10% worker eff.), Egalitarian (+5/+10% specialist eff.), Meritocracy (+10% specialist), Strong/Very Strong traits on workers.
- **4.4 job competition:** a better-suited pop displaces a worse one over time (slaves/robots take worker jobs; intelligent pops take research). Turnover: workers ~3 months, specialists ~7, elites ~13. Underpopulated planets fill capped jobs proportionally unless you **prioritize** jobs. Use job **sliders** to cap a job; automated jobs have their own slider.
- Robots: worker jobs with *Artificial Workforce*; specialists with *Artificial Specialists*; elites only with *Artificial Administration* + Citizen Rights. Hive Minds cannot build robots.

## 4. Districts
- **District slots = planet size**, modified by features/blockers/traditions. Resource districts are further capped by deposits. Each district adds **0.5 empire size**.
- Each planet: **one primary district (2 specialization slots) + up to three secondary district sets (1 specialization each)**. The 2nd primary specialization needs a **tier II capital** (on habitats: Habitat Expansion tech or Void Dwellers capital / Functional Architecture / Constructobot).
- **City District:** +1000 housing (+tech bonuses), 2 energy upkeep, 500 minerals.
- **Resource districts** (Generator/Mining/Agriculture): +200 housing (+100 gestalt, +300 Agrarian Idyll), +200 jobs, 1 energy upkeep, 300 minerals. Each resource district roughly pays for its own housing; building-job workers need city districts or housing buildings.
- **Habitat districts:** Habitation (1000 housing, alloys cost), Reactor (+100 Technicians), Astro-Mining Bay (+100 Miners), Research District (30 of each researcher); habitat resource districts limited by orbital deposits in-system (1 + ½ deposit size). Void Dwellers/Voidborne: habitat district jobs ×1.5.
- **Ring World segments:** 2500 housing; **Ecumenopolis arcologies:** 1500 housing + clerks; ecumenopolis districts cost **alloys** (4.3).
- Volcanic worlds (Infernals): Geothermal Powerplant, Magma Conduit (Thermoforgers), Thermotechnic Forum (Thermotechnic Mentors).
- Resource district buildings (+2/+4/+6/+8 max resource districts) can raise caps.
- Shattered Ring/Subterranean/Anglers etc. have uncapped variants.

## 5. District specializations (zones)
- Cost **1000 minerals, 1 year** (arkships: 500 alloys). Can be replaced any time; tooltip shows which buildings survive.
- Typical urban specialization: **+100 jobs per district, −200 housing**, opens a building set (3 slots).
- **Job multipliers:** Habitat w/ Void Dwellers/Voidborne ×1.5; **Ecumenopolis, Hive World, Machine World, Nanite World ×3; Ring World ×5**; secondary urban district ×2; arkship primary urban ×2.
- **Urban specializations:** Mixed Industry (50 metallurgists + 50 artisans), Heavy Industry (100 metallurgists), Civilian Industry (100 artisans), Military Defenses (100 soldiers), Commercial Nexus (100 traders), Research Enclave (30/30/30), Engineering/Physics/Society Research Specialization (100 of one), Administrative Hub (100 bureaucrats; non-spiritualist), Spiritual Enclave (100 priests; spiritualist), Sanctuary Enclave (500 bio-trophies; Rogue Servitor).
- **Primary-only:** Urban Expansion (+200 housing, no jobs), Archives (20/20/20 researchers + 40 bureaucrats), Spawning Nest / Replication Hub (Hive/Machine Worlds), plus origin-specific (Order's Hall, Consecrated Community, Central Spire on relic worlds, Unshackled Memorial, Uplift Center).
- **Resource specializations** (need tech unless Functional Architecture/Constructobot; Agrarian Idyll skips farm tech): Energy Generation (Global Energy Management), Mineral Extraction (Mineral Purification), Agricultural Focus (Food Processing) — each +100 jobs. **Strategic resource specializations** need the deposit + tech: **Volatile Motes Harvesting** (generator), **Rare Crystal Extraction** (mining), **Exotic Gas Capture** (agriculture) — these swap the base workers to strategic gatherers (e.g. per 100 miners −2 minerals, +0.5 rare crystals). Since 4.3 this is the main source of natural strategic resources.
- Special: Betharian Processing (+6 energy per 100 miners), Gravitonic Mines (miners + physicists), Subterranean Urbanization (miners + traders), Agrarian Villages / Aquaculture / Coastal Hamlets (Agrarian Idyll/Anglers combos), Solar Farming Bays (habitat reactors → food).
- 4.0.15: basic city specializations have no tech requirement.

**Advice:** pick specializations that match the planet's designation (designation bonus applies to the matching jobs), and build the 3 slots of a specialization with the buildings of its set (e.g. Research zone → research buildings). Don't mix unity/trade zones with research/industry zones on the same planet unless intentional — the AI was patched to avoid exactly that.

## 6. Designations (job efficiency since 4.3; boosted in 4.4)
- Capital designations (all): +5 stability, +1000 amenities, +1000 housing, +10% resettlement destination chance, +100% governing ethics attraction (individualist).
  - **Empire Capital / Machine Capital / Hive Capital:** +10% job efficiency.
  - **Capital Extraction World** +15% worker/menial eff.; **Forge Capital** +15% metallurgist; **Factory Capital** +15% artisan; **Trade Capital** +15% trader. (Heart World for Wilderness: +10% resources from jobs.)
- Standard planet designations (+15% to their jobs): **Tech-World** (all three researchers), **Generator World**, **Mining World**, **Agri-World**, **Forge World**, **Factory World**, **Fortress World** (soldiers, army build speed, −10% bombardment damage, +20% defense army damage), **Industrial World** (+10% metallurgist & artisan, +20% laborer), **Unification Center** (bureaucrats) / **Ecclesiastical Center** (priests), **Urban World** (traders), Nest World / Machine Nexus (logistic drones).
- Special: Penal Colony (+15% worker eff., +200 enforcers), Resort World (+15% elite eff., empire amenities), Thrall-World (+10% worker eff., army XP). Habitats, Ring Worlds and Ecumenopolises have their own sets (Ring World designations also +10% pop growth/assembly).
- **Adaptability tradition finisher** adds +5% (some +2%) to most designations.
- **Planetary Ascension** (unity): each tier +10% designation effect and −5% empire size from that planet. Cost = empire size × 10 × (1 + 0.6 × total ascension tiers you already have). First tier unlocked by your 3rd ascension perk slot, +1 tier per further slot, max 10 after all 8 slots. Cost reduction capped at 90%. Ascensionists civic and Harmony/Synchronicity finishers +25% ascension effect.
- Planetary automation follows the designation; it handles amenities/crime first.

## 7. Capital buildings (tiers)
| Tier | Name (individualist) | Needs | Housing / Amenities | Politicians / Enforcers |
|---|---|---|---|---|
| I | (colony start) | — | small | colonists |
| II | Planetary Administration | Planetary Government tech, **1000 pops** | 1000 / 1000 | 200 / 100 |
| III | Planetary Capital | Colonial Centralization, **2500 pops** | 1500 / 1500 | 300 / 200 |
| IV | System Capital-Complex | Galactic Administration, **5000 pops** | 2000 / 2000 | 400 / 300 |
| V | Imperial Palace | Galactic Emperor, empire capital | 3000 / 3000 | 600 / 500 |
Capital Productivity techs (Improved Production / Efficiencies of Scale / Maximized Productivity) give +5% job efficiency each to tier II+/III+/IV+ capitals. **Tier II capital unlocks the 2nd primary specialization** and more building slots. Hive: Hive Core (II), Hive Nexus (IV). Imperious Architecture tradition adds housing & politician jobs per tier.

## 8. Housing, amenities, stability, crime
- **Housing:** 1 per pop (100 per 100 pops). Overcrowding: stability −40 × (missing/required) and +50 emigration push.
- **Amenities:** 1 per pop (slaves 0.75, non-citizen robots 0.5); 5 always lost per colony. Surplus up to 2× need → up to +20% happiness; deficit down to 25% of need → −50% happiness (gestalt: stability instead). Housing buildings: Luxury Residences +1500 housing, Communal Housing +2000, Hive Warren / Drone Storage +1500.
- **Stability** base 50 (0–100). Each point >50: +0.6% resources from jobs; each point <50: −1%. **<25 for a year can trigger Planetary Revolt.** With slaves, keep >40. Since 4.3 most stability bonuses were cut to ⅓–½, so small sources matter: Pacifist (+5/+10), Police State (+3 per current civic page), Shared Burdens (+5), Enforcers/Planetary Wardens, Nobles (+2 each per 100), soldiers (+0.25 per 100), Martial Law commander governors, edicts (Enhanced Surveillance +5, Information Quarantine +5, Lessons of Harmony +5), Utopian Dream tradition (+5), Inner Stability agenda (+5).
- **Approval rating** (political-power-weighted happiness) → stability: +0.6 per point above 50%, −1 per point below.
- **Happiness:** base 50%; living standards, amenities, faction approval, CG deficits (−5/−10/−15/−20%).
- **Crime/Deviancy:** 0 at 100% happiness to +2/pop at 0%. Above 30 → Criminal Underworld and escalating modifiers (−20 stability, −20% output, −20% trade). Enforcers / Hunter-Seeker Drones reduce it; under 10 for 15 years clears modifiers.

## 9. Growth, migration, resettlement
- Logistic growth per species: (1/400) × (pop − pop²/capacity − 1), total capped at 5.0/month per planet; modified by pop growth speed (habitability, traits, Gaia +15%, Ring World designations +10%). Empire-wide **Country Growth Scale penalty** rises with total population. **Bonus growth** (clone vats, assembly buildings, Augmentors) ignores growth-speed penalties.
- **Auto-migration:** civilians (not enslaved, migration controls off) move to planets with jobs + housing + ≥20% habitability; base 10 pops/month per source planet; colonies <61 months old don't send migrants. Boosts: Transit Hub (+20/mo), Hyperlane Breach Points & Hyperspace Slipstreams (+25% = +2.5/mo each), Frontier Spirit councilor, Resettlement Prohibited policy (+100% automatic migration).
- **Resettlement (manual):** 100 energy + 10 unity per 100 free pops (50 energy enslaved); free with Corvée System / Subsumed Will / OTA Updates. Needs Allowed resettlement policy.
- **Colonization:** colony ship ~1 year to build, then ~2y10m development (speed: Expansion tradition +25%, Superior Colonies agenda +25%, AI-Controlled & Self-Aware Colony Ships +50% each, Frontier Spirit councilor). Colony starts at tier I capital with 100 pops; completes at 100 colonists. Organic individualist colony ship: 200 alloys + 200 food + 200 CG. Abandoning a colony costs 50 influence.
- **Habitability → efficiency:** each 1% below 100% = +1% upkeep & amenities usage, −0.5% job efficiency and growth (floor: −50%). Exact match 80% (homeworld +30% for natives), climate-group match 60%, mismatch 20%; Gaia/Ecumenopolis/Ring World 100%; Habitats 40/50/60% by tier. Green ≥70%, yellow 40–69%, red <40%.
- **Terraforming:** same climate 2000 energy/5y; different climate 5000/10y (Terrestrial Sculpting); Gaia needs World Shaper (7500/10y); Hive/Machine worlds need their APs (10000/20y); terraforming candidates need Climate Restoration.

## 10. Resources, storage, market, trade policy
- Storage 15,000 per material resource (trade 50,000); Resource Silos +5000 (+5000 w/ Construction Templates); Galactic Market +10,000; Mega-Engineering +20,000. Influence caps at 1,000. Unity and research are unlimited.
- **Colony deficits** cost trade (logistics): 0.125/unit basic, 0.25 CG, 0.5 alloys, 1.25 strategic, 2.5 rare — avoid planet-level deficits of expensive resources.
- **Market:** prices 20%–500% of base; buying/selling too much in a month moves price. Monthly auto-trades only sell stored stock (an over-sized sell order sells nothing).
- **Economic Policy:** Civilian (+25% CG, −25% alloys), Mixed, **Militarized (+25% alloys, −25% CG)**. Gestalt **Production Policy:** Balanced / Extraction (+20% menial, −20% complex) / Manufacturing (opposite).
- **Trade Policy** (what internal trade converts to; since 4.5 also converts commercial-pact and branch-office trade): Wealth Creation (50% trade + 50% energy), Consumer Benefits (50% trade + 25% CG; Adaptive Economic Policies tradition), Marketplace of Ideas (50% trade + 12.5% unity), Mutual Aid (Worker Cooperative), Trade League (federation), Holy Covenant (federation L3). Gestalt: Logistics Policy (100% trade).
- **Strategic resources:** Exotic Gases (plasma, shields, advanced buildings), Rare Crystals (lasers, hull), Volatile Motes (kinetics/missiles). Rare: Zro (psionics), Dark Matter, Living Metal, Nanites. Shortages of rare resources cause empire-wide penalties (e.g. −30% resources from jobs for Dark Matter/Living Metal deficits).

## 11. Planet-building playbook (advisor heuristics)
1. **Homeworld early:** fill generator/mining/agri districts to employ pops; use the capital's 2 primary specializations for Industry (alloys/CG) and Research; build research/unity buildings in matching zones. Keep CG and energy positive.
2. **Specialize every colony** with one designation and matching zones; don't spread research labs across 10 planets of 20 pops — concentrate jobs where pops are.
3. **Pop flow > districts:** new colonies need migration; keep housing + jobs available on targets and avoid building many empty districts (each adds empire size and upkeep).
4. **Civilians on a planet = idle workforce** — add districts/zones there or let them migrate (orange briefcase in outliner = ≥500 civilians).
5. **Watch stability ≥ 50** (output bonus) — enforcers, amenities surplus, governors.
6. **Strategic resources:** plan specializations on deposit planets once techs are in; refineries are expensive (10 minerals per 2 SR).
7. **Automation:** worker automation buildings cost +4 energy/100 jobs; useful when pops are scarce. FE buildings are the only specialist automation.
8. **Resettle** pops from low-habitability or overcrowded worlds when allowed; resettlement is cheaper than letting jobs sit empty.
