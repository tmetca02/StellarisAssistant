# Version changes 4.5.3 → 4.6.0 "Corona Borealis" + Willpower DLC

**Authoritative over everything older, including `01-version-changes-4.0-to-4.5.2`.** Built 2026-11-23 (release day).

## Sources and confidence
| Tag | Source | Confidence |
|---|---|---|
| **[PN]** | Official 4.6.0 release notes (Steam, Dev Diary #441, 19 Nov), plus the release announcement (23 Nov). | High. The notes were labelled "preliminary", but the 23 Nov announcement repeats the same items. |
| **[WIKI]** | Wiki pages updated for 4.6 on 23 Nov (one editor): Factions, Traditions, Edicts, Galaxy settings, Commander/Common leader/Official traits, Empire modifiers, AI personalities, Fallen empire, Waystation. | High for exact numbers. Coverage is partial. |
| **[DD]** | Dev Diaries #436–#441 (Oct–Nov 2026). | Medium. They describe mechanics, but the screenshots were pre-release and numbers may differ. |
| **[4.5.3] / [4.5.4]** | Patches released 4 Nov and 11 Nov 2026. | High. |

**Wiki status on release day:** there is **no "Patch 4.6" page and no "Willpower" or "Ideology" page yet.** Only 11 pages carry the `{{Version|4.6}}` tag. Every other `ref-*` page is still 4.5-or-older. Re-run the harvester in a few days (see the last section).

DLC code on the wiki: `wil` = Willpower. Lines marked **(wil)** need the DLC.

---

## Part A — Patches 4.5.3 and 4.5.4 (also missing from the KB, which stopped at 4.5.2)

### 4.5.3 balance and mechanics [4.5.3]
- **Pop and country ethics attraction are now *added together*, not multiplied.** This changes how attraction modifiers stack.
- Betharian Processing, Exotic Gas Capture, Rare Crystal Extraction and Volatile Motes Harvesting specializations: **max one per planet**.
- Virtual Bliss Plaza and Omni-Bliss Nexus automate Logistic Drone jobs for Gestalts.
- Hedonists on Decadent Lifestyle use half the amenities while there is no Consumer Goods deficit.
- Tankbound empires start with one extra Generator District, instead of converting Agri or Mining districts.
- New **Volcanic Climate Mods** trait for Cybernetic empires (Adapted Habitability on Volcanic worlds). Dry Climate Mods no longer grants it.
- Habitability display fixed: values above 125% (up to 175% or 250%) now show correctly everywhere. Resettlement and auto-migration no longer count the source planet's Auto-Modding when judging a destination.
- Subject jobs that produce for the overlord now scale with job **workforce**, automation included, not with pop count. Occupied subject colonies produce nothing for the overlord.
- When a colony changes owner or loses requirements, specializations convert sensibly (e.g. Mixed or Civilian Industry → Heavy Industry; Subterranean Urbanization → Mineral Extraction).
- Pleasure Seekers start with extra Civilian Industries and Holo-Theatres. Infernals with Tree of Life or Here Be Dragons start with an Agriculture District.
- Station Upkeep and Waystation upkeep modifiers now work. Exemplary Genetics now correctly discounts advanced genetic traits.
- Protected Severed Drones and Pre-Sapients work in Alien Zoos.

### 4.5.4 [4.5.4]
Hotfix, mostly multiplayer OOS. Gameplay-relevant fixes:
- Federation joiners no longer lose their custom ship designs.
- Governor and general modifiers return after a colony changes controller and comes back.
- Colony modifiers from species traits and cosmic storms no longer creep upward daily.
- Market prices and trade stats no longer double-count a month on each save load.

---

## Part B — 4.6.0 free update (everyone)

### Ethics and factions [PN][WIKI]
- **Megacorps can be Fanatic Authoritarian or Fanatic Egalitarian.** **Worker Cooperative now requires Fanatic Egalitarian.**
- **Faction actions (new costs):** Promote **1000 Unity** (+100% attraction for the faction's primary ethic). Suppress **1000 Unity** (−75% attraction, −50% approval). A faction destroyed while suppressed **can't return for 15–25 years** and keeps its attraction malus for 10 years. Embrace is unchanged: **5000 Unity**, needs ≥20% support, once per 10 years, not available to Dominions.
- Faction actions are locked for 10 years after losing an Overthrow Government or Impose Ideology war.
- Council and ruler approval effects are percentages: +5% if a council member shares the ethic, −20% if none does, +15% if the ruler shares it, −30% if the ruler opposes it.
- Special factions (Manifesti, Pyrolatry/Scourge of the Volcano) count as factions of their ethic for attraction checks.
- Crowdsourcing empires can only embrace factions that don't hold one of the empire's ethics.
- **One Vision** is renamed One Mind (Hive) and One Protocol (Machine). All Gestalts now get a Planetary Ascension cost reduction from it instead of ethics attraction. (wil) It also gives +15% Ideological Faction Attraction, or −10 Deviancy for Gestalts.

### Leaders and council [PN]
- **A Philosopher King can govern the capital.** A ruler in any non-council post now gains normal monthly XP for that post.
- **The 5th council seat now needs the Galactic Administration tech, not a third civic.**
- Leader backgrounds follow ethics: Authoritarian favours the ruling class, Egalitarian favours workers and specialists, Materialist favours researchers, and so on. Shared Burdens and Worker Cooperative draw leaders evenly from all classes.
- Species traits affect which species produce leaders. Good-leader traits make a species more likely, bad ones less likely.
- Starting leaders always share the empire's ethics. A fanatic or absolute empire's starting ruler holds the regular form.

### Economy and balance [PN]
- **Culture Workers are back.** Unity and memorial buildings now give Culture Worker jobs instead of civilian or maintenance-drone ethic bonuses: **+100 / +200 / +300** jobs at tiers 1/2/3. Affected: Autochthon Monument, Heritage Site, Hypercomms Forum, their corporate and gestalt versions, Galactic Memorials, and the Entropy Drinkers Leeching Tower, Siphon Battery and Synergy HQ lines. **(wil)** Ideological buildings give **+200 / +400 / +600**. Culture Worker output depends on the ethic.
- **Empire Size reduction from colony ascension is capped at −90%.**
- **Match** (Enmity) now gives **+10% Worker and Simple Drone *Workforce*** (was Output) and no longer speeds up Research Lab construction.
- **Tankbound civics can be removed** after taking the Synthetic tradition tree.
- Hard Reset: Augmentation Centers give +10% job efficiency to Cybernetic pops on the planet once Augmentation Overload is adopted. The Totalitarian faction demand can now be fulfilled.
- **Fallen Empires now get Ascension Perks and/or Traditions when they ascend.** [WIKI] On awakening: Enigmatic Observers → Cybernetic; Militant Isolationists → Purity (with BioGenesis) or Genetic; Holy Guardians → Psionic; Keepers of Knowledge → Synthetic; Ancient Caretakers → Nanotech (with Machine Age) or Synthetic.
- The Exile world starts with districts and buildings matching authority, origin, civics and ethics. End of the Cycle no longer consumes the Exile world.
- Queued buildings or specializations are now cancelled **and refunded** when their district or specialization is removed or converted. Before, the cost was lost.
- Non-gestalt Nomads start with Planetary Administration on their Arkship. Cybernetic Creed empires get their ethic starting buildings and Civilian Industries.
- Wording change on the wiki: "Starbase upgrade speed/cost" now reads **"Station** upgrade speed/cost", and "Available Envoys" now reads **"Envoy Capacity"**.

### Regeneration rework [PN]
- Docked Ship Hull and Armor Repair Speed are now **Hull and Armor Regen Speed**. They **multiply** regeneration instead of adding a flat amount. This affects the Nomad origin, the starbase building and the waystation modules that gave them.
- **Starbases and Defense Platforms repair 5× faster out of combat** (matching ships) and benefit from Regen Speed.
- Shield Projectors (both versions) now change Shield **Regen Speed**, not Regen Rating.
- The UI shows regen as a "Regen Rating". Databank entries were added for Regeneration, Shipyard Repairs and Station Repairs.

### AI [PN]
- The AI trades on the market far more sensibly: it sells before reaching the cap, spends surplus Trade, respects storage caps and strategic minimums, and Nomads trade on Operational Reserves.
- The AI founds Mercenary Enclaves again after wars, and keeps setting pop and naval goals when it exactly meets one.

### Deferred
- **Scenarios are not in 4.6.** They are moved to **4.7 "Capricornus" (Q1 2027)**.
- More beta-feedback changes are expected in **4.6.2**.

---

## Part C — Willpower DLC (wil)

### C1. Ideologies: the core loop [DD][PN]
1. **Fanatic factions.** If the empire has a fanatic ethic, a *promoted* faction with ≥75% approval has a 0.1%/month chance to become fanatic. An empire that starts fanatic has one matching fanatic faction. Fanatic factions produce **+50% resources** and take **+50% approval penalty** from unmet demands. [WIKI]
2. **Founding an Ideology.** Use the **Advocate** faction action: **1000 Unity + 100 Influence**. It needs a faction with a fanatic ethic, communications with another empire, and no current ideology. An Ideology has a **monthly Influence upkeep**. A fanatic faction may also prompt you through an event. [WIKI][DD]
3. **Ideological Reach** spreads from colonies (from Waystations for Nomads). Reach grows with Unity production, Amenities, Trade and many new modifiers: happy, productive followers spread it further. Inside your Reach, foreign pops gain attraction to your ethic and form factions. Reach also **cuts Claim and outpost Influence cost outside your borders and lowers Starbase upkeep**.
4. **Ideological Push / Resistance** multiply Reach outward and inward. Where two Reaches meet, **Ideological Clashing** strengthens both sides: more rivals means more Strength. You can also declare an **Ideological Rival**.
5. **Ideological Authority.** The founder holds this role, with inherent bonuses. Another adopter takes it only by beating you in **both** Ideological Strength and Diplomatic Weight. Bonuses grow as more empires adopt.
6. **Tenets.** Only the Authority codifies them, unlocked as **Ideological Strength** grows. There are 90+ in total: generic, ethic-locked, and civic or origin-specific (those are always listed first). Normally **3 slots, and intensity rises per slot**: a tenet put in slot 3 is stronger than the same tenet in slot 1. Most modifiers scale this way, not all. **Reformulate** rerolls the options for Influence and time. Tenets benefit **every** follower empire. Each ideology has a **Propagandism** tenet that unlocks a Broadcasting edict (see C6).
7. **Momentum** tracks recent Strength trend. **Negative Momentum** means penalty events (e.g. the **Dissident** leader trait: −10 stability on its planet, −10% agenda speed on council) and the **Ideological Revolt** situation, which can spawn an opposing ideology or make several colonies secede together.
8. **Ideological Policies** unlock at high Strength. At **max Strength they auto-spend 25% of it**, and that spending does **not** hurt Momentum.
9. Other empires can adopt your Ideology through diplomacy, the **Impose Ideology** CB (see C5) or Galactic Community resolutions. Empires sharing an Ideology generally like each other more. A faction used to found an ideology gives −7% approval if you lack a Non-Aggression Pact with the ideology's Authority. [WIKI]
10. Fanatic factions can issue **ultimatums** [WIKI]: when suppressed; when you shift toward their opposite ethic (they demand 50 Influence); or when they hold ≥90% support for 5 years and you have no ideology of their ethic (they demand you adopt one). Refusing gives a 25% chance of a consequence (50% on later refusals): −3 Encryption and Intel to a rival, −3 Stability with +10% Enforcer upkeep, +5% building upkeep, a loss of 500 minerals and 100 alloys, or a leader MIA for 250 days.
11. Spiritualist ideologies are called **Religions**, with Churches as ethical buildings. It is flavour only.

**Gestalts** [DD]: Hives codify **Instincts** and Machines codify **Directives**, after contacting individualist empires and finishing a special project (an Agenda or an event triggers it). Gestalt pops can't be converted one by one; foreign Reach causes **Deviancy** instead, and high Deviancy lowers Strength and Momentum. Tenets adapt, so Specialist bonuses become Complex Drone bonuses.

**Galaxy settings** [WIKI]: there is an "Ideologies" on/off option and an **Ideological Reach Strength** multiplier (0.1×–1.5×). There is also an Ideologies map mode.

### C2. Galactic Halls, Beacons, Ethical Buildings [DD][PN]
- **Galactic Hall tech** appears once you have an ideology and enough Strength.
- The Hall is a **relocatable megastructure**. Build it over a colony for its bonuses: some are shared by all Halls, some depend on the ethic (e.g. the Egalitarian Hall raises pop political power). You can also place it at any celestial body in an owned system to aim your Reach. **Relocating costs Energy and has a 10-year cooldown.** Nomads build Halls as modules.
- Each Hall starts with **1 Chamber slot**. Any Chamber is allowed except your opposing ethic's (e.g. Authoritarians can't take the Chamber of Welfare).
- **Ideological Beacon**: a starbase building that gives Unity and raises Ideological Push.
- **Ethical Buildings**: colony-unique and unlocked by the Hall tech. They raise Ideological Strength and give Culture Workers (+200/+400/+600). They upgrade twice through special Ideological society techs.
- Nomads get the **Ideological Array** waystation module (100 alloys; needs an adopted ideology). It emits 20% of the arkships' combined Reach and adds +10% waystation Reach per waystation in the Wayline. [WIKI]

### C3. Absolute Ethics [DD][WIKI]
- Available once your Ideology's Strength is high. You **Embrace** toward the absolute form, which needs an ideology at **750–1000 Ideological Strength** and starts a 6-month special project. An event also offers it. It costs Unity and **drops all your other ethics**.
- Absolute ethics amplify the fanatic version and add unique modifiers (e.g. Absolute Militarist: lower War Exhaustion and more Naval Capacity).
- **Individualist Fallen Empires use the absolute ethic** when Willpower is installed.
- New AI personality: **Utopian Missionaries**, used by AIs at Force of Will level 5.

### C4. Ideological Paragons [DD][WIKI]
These need a Galactic Hall **and** an Absolute ethic. There is one per ethic, and each **leaves if you take any degree of the opposing ethic**. Known so far (trait → paragon):
- Absolute Militarist — **Tahqeq Qattak** (Commander *Harkaloid Organ*: can't die before age 600; +50% XP at war; +10 days lifespan per ship destroyed; colony Reach +50% per active war).
- Absolute Xenophobe — **TDEC-VII.21797** (Commander *Abduction Protocol*: Raiding bombardment, Unity from raiding, +25% bombardment army damage).
- Absolute Egalitarian — **Ephari** (Official *Citizen Advocate*: Reach, plus job efficiency and upkeep for egalitarian pops).
- Absolute Xenophile — **Babil Li'bab** (Official *Harmonist*: +2 stability, +2% job efficiency and +10% Reach per species on the colony, up to 5 species).
- Absolute Pacifist — **Hulaandi** (Official *Tranquil Steward*: +4 stability, −4 crime, +10% governing ethic attraction, +10% unity from jobs; +0.5 Strength/month on council).
- Absolute Authoritarian — **Hox** (Official *Unitary Admin*: Bureaucrat +20% efficiency, −20% upkeep, −20% admin building cost).
- Absolute Spiritualist — **Sybanus** [GAME, 2026-11-24]. Trait *The Awakener*: unlocks the **Awakening** colony decision (1,000 Unity + 1,000 Energy + 100 Influence: converts every non-Spiritualist pop on the colony to Spiritualist; usable on any planet in the sector Sybanus governs; instant, but only one planet every 1,800 days); as planet/sector governor +125/+75 Priest jobs, +10%/+5% Unity from Priests, +2/+1 Society per 100 Priests, −25%/−15% Temple cost. Also had Society Focus, Gifted (+1 trait option), Unifier (+15%/7.5% Unity from jobs), Architectural Interest (−20%/10% infrastructure upkeep, +20%/10% build speed) and Reclusive (−5% Diplomatic Weight as councilor). Joined shortly after the Absolute embrace finished. Absolute Materialist — not yet documented.

### C5. Diplomacy, war, Galactic Community [PN][DD]
- **The Impose Ideology CB now forces the loser to adopt your Ideology** (you need one). **The old Impose Ideology is renamed Overthrow Government** (it changes authority and ethics).
- **Sow Peace** diplomatic action: trades Influence and Opinion for War Exhaustion on the target and pressure to end its wars of aggression. It **stacks up to 5×** on one empire. It comes from Social Concord **and the Diplomacy tradition finisher**.
- New GalCom resolutions: **Ideology Act** (boosts one ideology), **Denounce Ideology** (the opposite), and **Proclaim Imperial Truth** (Imperium only: all subjects adopt the Emperor's ideology).
- **Disarmament** tenet (Pacifist): its Council Agenda melts down fleets in exchange for benefits. It is available to every adopter.

### C6. Changes to existing content with Willpower [PN][WIKI]
- **Traditions:** The Greater Good +7.5% Ideological Faction Attraction. Utopian Dream and Collective Reasoning +5% Reach. Marketplace of Better Ideas and Galactic Exchange +5% Reach (Megacorp). Diplomatic Networking −5% Reach resistance. Interstellar Franchising −15% Empire Size inside your Reach (Megacorp). Outpace +15% damage to Ideological Rivals. Consummate Contrarian +5% resistance to foreign and rival ideologies. **Enmity** counts Rival Ideologies as rivals (growth, assembly, leader capacity, Eclipse output, Match's "weaker than" check) and adoption gives +1 Ideological Rivalry. The Diplomacy finisher unlocks Sow Peace.
- **Edicts:** Fleet Supremacy +10% docked-fleet push (Militarist). Research Subsidies +15 Reach per 100 Researchers (Materialist). Information Quarantine +10% resistance. A Grand Fleet, Scientific Revolution and Hearts and Minds give +0.25 Strength each (Militarist / Materialist / non-Materialist). Will to Power +10% Reach. Networked Movement +5% hyper-relay push. **Land of Opportunity +20% governing ethics attraction.** New: **Peaceful Prosperity** (tenet; 20 Unity; +2.5% job efficiency, −10% naval cap) and **Sacrifice: Dutiful** (Sacrifism tenet; +0.5 Strength/month; kills 600 pops). **Broadcasting edicts** come from the Propagandism tenet: Consumer Goods (base 5), +10% foreign push, +10% colony Reach, +10% happiness for matching followers (individualist), −5 Deviancy (gestalt). [WIKI]
- **Agendas:** the ethic agendas (A Higher Purpose, Display of Power, Give and Take, Open Arms, Preserve the Order, Progressive Growth, Strong on our Own, We Come in Peace) give −5% ideological upkeep and +5% Reach while being prepared, doubled once launched.
- **Buildings, decisions, megastructures:** Autochthon Monument, Heritage Site and Hypercomms Forum give +50% governing ethics attraction on their planet. Planetary Luxuries +50%. Grand Archives +20%.
- **Jobs:** 100 Telepaths give +15 Reach. 100 Criminals give −5% governing ethics attraction.
- **Civics:** Shared Burdens +8 Reach per 100 Civilians. Oppressive Autocracy +15 Reach per 100 Rulers. Fanatic Purifiers gain Strength from purges (up to +2). The Cradle of Souls "Vision" accord adds +10% Reach.
- **Federation officials:** Camaraderie, Greeter, Peacemaker and Joint Exercise give extra effects when the official is assigned as **Ideology Advocate** or to a **Cultural Envoy**. The diplomacy traits now give **Envoy Capacity**. [WIKI]
- **Ideologue official traits** (8, one per ethic): they appear only when the leader shares the ideology's ethic and you are inside some ideology's Reach. They are more likely for Delegate or Industrialist veterans. Effects: +50% ethic attraction on the governed planet, +25% in the system, +10% as a councilor, +50% Strength as Advocate. A Philosopher King always has the matching Ideologue trait. [WIKI]

### C7. Force of Will Ambition [DD][PN]
- **The in-game name depends on the ideology's ethic** [GAME, 2026-11-24]. "Force of Will" is the dev-diary/patch-note name. For a **Spiritualist** ideology (Religion), the perk list shows **Divine Mandate** and Force of Will doesn't appear even under Unavailable. The player confirmed this in the Sildoran game: Divine Mandate unlocked Doctrinal Proxy. Expect other ethics to have their own flavoured names too; to identify the perk, look for Doctrinal Proxy or Cultural Envoys in its tooltip.
- It can be your **4th Ascension Perk** (after 3 APs). You must be the **Ideological Authority of an ideology whose ethic is not Militarist, Authoritarian or Xenophobe**.
- **Stage 1:** the **Doctrinal Proxy** subject type, which gives up much of its military in exchange for Unity and Ideological Strength. Also **Cultural Envoys**: civilian ships, each **crewed by an Official**, that ignore borders, convert pops at foreign colonies (applying the ethic's envoy modifier to the colony) and can be automated. They are **very fragile**, so escort them. Assigned officials get an envoy trait you can reroll: *Indoctrinator* (+25 pops converted/month), *Negotiator* (trade, cheaper envoys and conversion), *Persuasive Luminary* (−50% opinion loss from conversion), *Zealot* (+50% sublight speed, +25% agenda speed).
- **In-game correction [GAME, 2026-11-24]:** Cultural Envoy ships are unlocked by the **Cultural Envoys technology**, not by the perk itself. In the Sildoran game it came up around the Absolute embrace, about 20 years after the perk. They cost 50 Influence, 500 Consumer Goods and 250 Alloys each. Embracing Absolute also reduced Ideological Strength to 750.
- **Stage 2 needs an Absolute ethic.** It unlocks the **Impose Ideological Subjugation** CB, which makes the loser your Doctrinal Proxy.
- **Later stages:** a **4th Tenet slot** (no 4th intensity level) and **converting enemy fleets**. In-game [GAME, 2026-11-24], both come at **ambition level 4**. Level 3 was reached in 2266, about 18 months after the Absolute embrace.
- **Endgame:** **Fallen Empires object**, and your ideology's size makes it stronger against them. **Victory comes when ≥50% of the galaxy's population follows the Ideology.** The **whole ideology wins**, so other followers share the victory, and the Authority need not be the empire that took the AP.

### C8. New origins [DD][PN][WIKI]
- **Golden Generation** (any ethic): starts with the **Golden Academy**, a cohort of young leaders still in training (not recruitable until they graduate), and event choices that shape them, with long-term consequences. After **18 years** the origin paragons get the *Golden Generation* trait: **+3 skill and no leader-capacity cost**. Other traits: *Golden Cooperator* (+5% agenda speed per other Golden councilor), *Golden Exclusivist* (+30% agenda speed if they are the only one), and *Elite Alumnus* (+1 skill, from the Elite Academy building). After graduation you keep the Academy at reduced capacity or turn it into a museum (removing it gives *Prestige of Leadership*: +20% Elite efficiency, +20% leader XP). Later modifiers: *Learning from the Past* (+1 starting skill) and the *Memorial Scholarship*. It can found a unique ideology with a choice-dependent tenet.
- **Lost Makers** (Machine Intelligence only): your creators are one of the galaxy's precursors, so the story differs each run. You start with the negative **Redundant Module** trait and later reconfigure it. It unlocks an origin-unique civic and can found a unique ideology. Declining the ideology gives *Obsolete Data Cleanup* (+1 research alternative).
- **Great Mosaic** (mechanics-only, no story): an ethically diverse start with **+1 civic slot** (4 civics with Galactic Administration). Unification is harder. The Factions panel now shows recent pop-ethic gains and losses.

### C9. New fanatic civics [PN][DD]
- **Social Concord** (Fanatic Pacifist): Sow Peace, plus a strong modifier while **every** GalCom member is at peace (the GalCom UI shows who is at war).
- **Warmongers** (Fanatic Militarist): you are penalised for staying at peace or fighting weaker empires, and want strong enemies. You get the **Defect Filtering** living standard, military strata **instead of Civilians**, and a **Chief of Personnel** council seat. (The AI-personality page gives Warmongers a +1000 weight, so AI Warmongers are near-certain to pick an aggressive personality.)
- **Open Stars Sovereignty** (Fanatic or Absolute Xenophile): **Immigration Bureaus** in systems bordering foreign empires bring a diverse population to all your planets.
- **Path of the Self** (Fanatic Spiritualist): a repeating **Spirit Cultivation** situation, each cycle slower than the last. Paths are Mind (Unity, happiness, stability), Body (leaders) or Nerve Stapling (both, at a fixed rate with a research penalty). The **Meditation** planetary decision speeds it up but **doubles meditating pops' amenity or housing use**; without a path it still gives ethics attraction and Reach. Bonuses per completion [WIKI]: +5% leader lifespan (no limit); +3% Unity (×10); +3% happiness (×5); +3 stability (×5); −5% leader upkeep (×5); +1 councilor skill (×1); plus civic-specific picks (Exalted Priesthood, Gospel of the Masses, Ascensionists, Death Cult, Dimensional Worship). *Divine Solutions* also uses it. The *Spiritual Prodigy* outcome trait gives +33% lifespan, happiness, unity and agenda speed, and +3 councilor skill.
- **Megacity Architects** (Fanatic Materialist), with corporate version **Megacity Industries**: the **Urban Expansion Framework** decision pushes planets toward Ecumenopolis. It is active on the homeworld from the start and costs an investment elsewhere.
- Willpower also unlocks **Shared Burdens** and **Oppressive Autocracy** without MegaCorp or Galactic Paragons. **Fanatic Purifiers is base game.**

### C9b. Other new civics seen in-game (player's empire creator, 2026-11-23) [GAME]
Not yet on the wiki or in the release notes. These are the player's readings from the empire creator and the game.
- **Chosen** (Spiritualist): you start in contact with a Shroud patron **you choose** at game start, with +300 attunement. That was enough for the Composer of Strands' first accord (Growth: +20% pop growth, +0.15 Influence). Also: the Psionic Aura tech at start, +10 Psionic Aura intensity, Unity that scales with attunement to that patron, and a **Shroudspeaker** council seat (+1% Priest output per councilor level). **Requires** some degree of Spiritualist. **Can't be combined with** Imperial Cult, Augmentation Bazaars, Natural Design, Chosen Executives, Cybernetic Creed, Synthetic Fertility, Evolutionary Predators, Mindwardens, Endbringers or Hard Reset. Teachers of the Shroud is allowed.
- **Galvanic Retrofitting** and **Experience Cache** (machine civics), and the **Art Generator** trait: see `14-lessons-iribot-link`.

### C10. Cosmetic and content
Inquisitor shipset, city set and advisor; 40+ ideology events; 4 music tracks; 2 new pre-scripted empires.

---

## Advisor quick-hits for 4.6.0
1. **Faction management costs Unity now** (Promote and Suppress 1000 each). Budget for it, and remember a suppressed faction you destroy stays gone for 15–25 years.
2. **The 5th council seat is a tech** (Galactic Administration), not a third civic. Plan research for it.
3. **Culture Workers** fill your unity buildings. Expect more jobs and a different Unity profile on Monument and Heritage Site planets.
4. **Starbases self-repair 5× faster** out of combat, which makes defensive chokepoints stickier.
5. With Willpower, **adopting an Ideology costs Influence upkeep** but gives cheaper claims and outposts inside your Reach, lower starbase upkeep, tenets, and diplomatic goodwill. Watch **Momentum**: negative Momentum means revolts.
6. **Impose Ideology ≠ Overthrow Government** now. Pick the CB that matches the goal.
7. Since 4.5.3, **ethics attraction stacks additively**, so old multiplicative estimates overstate big modifiers.

## Re-harvesting
The `harvest.py` script can't run from Claude's sandbox: the proxy allowlist blocks both the wiki and PyPI (`cloudscraper` is missing there). Run it yourself on Windows once the wiki fills in. The manifest is already pinned to 4.6.0, and the `insource:"{{Version|4.6}}"` rule will pick up pages as editors retag them. Suggested additions to `curated.tier1`: `Ideology`, `Willpower`, `Galactic Hall`, `Absolute ethics`, `Force of Will`, `Cultural Envoy`, `Patch 4.6` (once those pages exist). Use `--incremental` to pull only pages changed since the last run.
