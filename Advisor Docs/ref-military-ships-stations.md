# Stellaris 4.5.2 Reference Library — Ships, designer, components, space & land warfare, wars/CBs, starbases, FTL, citadels, orbital rings, megastructures, arkships, waystations, contracts

Cleaned copies of Stellaris wiki pages (snapshot fetched 2026-10-18, pinned to game version 4.5.2). Each page begins with an HTML comment giving its wiki version tag and whether it is flagged potentially outdated. Pages tagged below 4.5 may predate the latest patch: cross-check numbers against `01-version-changes-4.0-to-4.5.2` and the `ref-patch-notes` bundle. Tables keep the wiki layout (cells separated by |); icon names may appear as words before values.

Pages in this file: ship, ship-designer, core-components, utility-components, space-warfare, land-warfare, warfare, starbase, ftl-travel, deep-space-citadel, orbital-ring, orbital-stations, megastructures, arkship, waystation, contracts


---

<!-- page: Ship | wiki version tag: 4.5 | potentially outdated: false | DLC: Apocalypse, Federations, First Contact, Nemesis, Nomads, Overlord, The Machine Age -->
# Ship
A ship is a spaceborne vessel controlled by an empire. They are the primary way of interacting with objects and entities in the galaxy via specific ship orders. Ships are classified into civilian and military vessels, the former being controlled individually while the latter form fleets. All ships must be constructed at a Starbase or Orbital ring with a shipyard module, or with Federations enabled a Mega Shipyard or a Juggernaut. Each shipyard module can construct or upgrade one ship at a time. Ships can be repaired at any controlled, operational starbase above outpost level.
## Shipsets
Each empire will use a shipset, which determines the appearance of its ships and stations and the texture of its megastructures. Randomly generated empires will always match their shipset to their phenotype.
If the BioGenesis DLC is installed, shipsets have a far greater impact than aesthetics. Ships will be categorized into two types: Mechanical and Biological.
- **Mechanical ships** use Alloys in the construction and upkeep or ships, stations and megastructures. They have 5 shipset-specific ship sizes available: Corvette, Frigate, Destroyer, Cruiser and Battleship. Their G-slots can mount torpedo weapons. The Voidcraft tech tree will be expanded to include technologies that unlock or improve ships. Ships gain increasing penalties if the empire has an Energy shortage situation. Cosmogenesis crisis progression can unlock 3 more ship sizes: Riddle Escort, Enigma Battlecruiser and Paradox Titan. Mechanical ships have visible turrets.
- **Biological ships** use a combination of Alloys and Food in the construction and upkeep or ships, stations and megastructures. They have 4 shipset-specific ship sizes available: Mauler, Weaver, Harbinger and Stinger. Those ships come in three growth stages, while other designs have only a single growth stage. Their G-slots can mount mandible weapons. The Biology tech tree will be expanded to include technologies that unlock or improve ships. Ships gain increasing penalties if the empire has a Food shortage situation. Cosmogenesis crisis progression can unlock 4 more ship sizes: Cipher Mauler, Quandary Weaver, Maze Harbinger and Cryptic Stinger. Biological ships do not use turrets.
| Shipset | Type | Description |
| **Arthropoid** | Mechanical | Chitin or steel, form or function - there is no distinction. These ships are built less to inspire than to endure, their layered hulls a testament to a philosophy of pure survival. |
| **Avian** | Mechanical | Graceful and sleek, these versatile vessels embody the beauty of flight. Every curve and contour speaks of a species that views space not as an obstacle, but as an extension of the sky. |
| **Fungoid** | Mechanical | These bulbous vessels evoke the beauty of fungal blooms. Built for self-sufficiency, specialized systems form intricate internal networks, mirroring the logic of the mycelium. |
| **Humanoid** | Mechanical | Sturdy and resolute, these vessels are built to endure the trials of deep space. Designed to conquer the unknown, they carry the hopes and dreams of their creators to the farthest stars. |
| **Mammalian** | Mechanical | Built to last, these formidable vessels echo their makers' endurance. Dense hulls insulate and protect, while redundant systems ensure survival in the harshest conditions. |
| **Molluscoid** | Mechanical | Graceful yet durable, these vessels are both shelter and spear. Beneath hardened shells, complex systems regulate power flow and nutrient cycles with quiet efficiency. |
| **Reptilian** | Mechanical | Boxy and utilitarian, this rugged design evokes the resilience of a predator. Their presence in the void is a testament to the cold-blooded tenacity of their makers. |
| DLC plantoids species pack **Plantoid** | Mechanical | These verdant vessels do not merely travel the stars - they take root among them. Photosynthetic nacelles maintain equilibrium, balancing shipboard biomes. |
| Lithoids **Lithoid** | Mechanical | Forged by time and pressure, these rocklike vessels embody permanence. Silicon-crystal matrices buttress core systems, drawing strength from the same forces that shape worlds. |
| Necroids **Necroid** | Mechanical | Dark and foreboding, these floating cathedrals are monuments to death and rebirth. Their entropic cores and ritualistic designs whisper of voidborne power and eternal ambition. |
| Nemesis **Imperial** | Mechanical | Massive and overbearing, these designs command submission. Reinforced superstructures and redundant systems project an aura of peerless dominion. |
| Aquatics **Aquatic** | Mechanical | Flowing yet turgid, these ships channel oceanic power. Aqueous interiors and hydrodynamic contours embody the grace of their creators. |
| Toxoids **Toxoid** | Mechanical | These vessels leak fumes, rattle ominously, and defy every regulation - but they run. Fueled by waste and held together by stubborn ingenuity, they endure where others fail. |
| The Machine Age **Cybernetic** | Mechanical | Chrome gleams, circuits hum, and reflexes are a thing of the past. Direct neural uplinks mean no lag, no limits - just pure, high-octane precision. |
| The Machine Age **Machine** | Mechanical | These designs reflect the purity of tireless minds. Heat-coiled hulls disperse energy from overclocked mainframes, ensuring flawless operation in the pursuit of absolute efficiency. |
| Shadows of the Shroud **Mindwarden** | Mechanical | Equipped with advanced plating and psi-deflector arrays, these ships are ready to evade, repel, and destroy psionic weaponry. |
| Shadows of the Shroud **Psionic** | Mechanical | These ships are specialized for psionic crews. Mind interfaces ensure flight and combat control takes place at the speed of thought. |
| Infernals **Thermophile** | Mechanical | The bright, molten heat of these ships burns away the cold darkness of space itself. Their tough panels barely contain the fire of the worlds their makers call home. |
| BioGenesis **Shellcraft** | Biological | Bred for the bold, these hard-shelled starships do not serve - they endure, growing alongside the fearless explorers that call them home. |
| BioGenesis **Spinovore** | Biological | Born as much as built, these living warships embody apex predation. Their semi-sentient biomass adapts, hunts, and strikes with insatiable will. |
## Utility ships
Utility ships represent all unarmed vessels of an empire and are controlled individually. Their shields, armor, and core components are automatically upgraded once the next tier component tech is unlocked at no cost, and they do not need to return to a Starbase to receive component upgrades. Each utility ship, excluding transports, has a monthly maintenance cost of 1 energy. Construction, science and logistics ships cost 100 alloys if the empire uses a mechanical shipset and 50 alloys and 175 food if the empire uses a biological shipset.
Utility ships use the *evasive* fleet stance by default, meaning that they will attempt to escape the system whenever a hostile fleet enters it. They can also be set to a *passive* stance to ignore hostile fleets.
### Construction ship
Construction ships are available to settled empires and used to build every space structure. They are not used up during construction, meaning that they can go on to do other tasks after they have finished their building project. Construction ships also have a Fleet Order that makes them build mining and research stations automatically. Giving an order to a construction ship while it is building something will only add the next order to the queue but the current order can still be canceled via the stop button. Construction ships can construct the following:
| Build order | Mechanical cost | Biological cost |
| **Outpost** | Influence 75 per hyperlane from closest owned system Alloys 100 if not Auth machine intelligence Machine Intelligence Alloys 150 if Auth machine intelligence Machine Intelligence | Influence 75 per hyperlane from closest owned system Alloys 50 if not Auth machine intelligence Machine Intelligence Food 175 if not Auth machine intelligence Machine Intelligence Alloys 75 if Auth machine intelligence Machine Intelligence Food 263 if Auth machine intelligence Machine Intelligence |
| **Mining Station** | Minerals 100 Minerals | Food 125 Food |
| **Research Station** | Minerals 100 Minerals | Food 125 Food |
| **Observation Post** | Minerals 100 Minerals | Food 125 Food |
| **Megastructure** | Unknown depends on Megastructure | Unknown depends on Megastructure |
| | |
| Overlord | Available only with the Overlord DLC enabled. |
 Tier 3 Bulwark subjects can construct Battlewright construction ships, which provide all friendly ships in the same system 5% Daily Hull Regen.
### Science ship
Arthropoid science ship surveying a molten world
Empires can build science ships from the start of the game, and most empires start with a science ship which is ready to be sent out to survey the stars. Every science ship must be assigned a Scientist leader for the ship to perform tasks such as surveying, exploring uncharted hyperlanes or researching a special project.
By default, science ships are set to Evasive stance, which means they will flee any system where hostile ships or spaceborne life forms are present unless they are cloaked and undetected. They can be set to Passive stance instead, which lets the ship continue its current orders even if the system contains hostile aliens.
Mechanical Science ships cost 100 Alloys, while Biological counterparts cost 175 Food and 50 Alloys instead. They are built at starbase shipyards, like all other ships. They do not have weapons but are automatically equipped with the latest sensors, engines, reactors, armor, and shields based on the empire's current technology. Science ship components are automatically upgraded as technology advances without the need to refit them at shipyards.
Science ships can do the following actions, all of which require a scientist to be assigned to the science ship:
- **Survey** gives detailed information about a celestial object, namely deposits, habitability, planet modifiers, planetary features, and discoveries.
- **Research Anomaly** investigates an anomaly, with the investigation time dependent on the relative levels of the scientist and of the anomaly.
- **Science Ship Automation** opens a menu to automate various tasks.
- **Experimental Subspace Navigation** requires the **Speculative Hyperlane Breaching** technology and the passive stance and allows traveling directly to any explored destination as MIA rather than through the hyperlane network.
- **Assist Cloaking Detection** requires the **Advanced Detection Algorithms** technology, is only available while the ship is not cloaked and grants +1-5 Detection Strength to the selected starbase depending on the skill level of the scientist.
- **Active Reconnaissance** is only available while the ship is cloaked and grants +20-100 Intel Cap and +10-50% Intel Gain towards the owner of the targeted world depending on its capital tier.
| | |
| Overlord | Available only with the Overlord DLC enabled. |
 Tier 3 Scholarium subjects can construct Arctrellis science ships, which penalize all enemy ships with AI combat computers in the same system with −25% to Accuracy, Fire Rate, and Ship Speed.
| | |
| First Contact | Available only with the First Contact DLC enabled. |
Science ships are always equipped with the latest cloaking components researched, if any. This allows them to investigate inside the borders of empires that do not allow it.
### Colony ship
*See also: Colonization*
Colony ships allow an empire to settle habitable planets or megastructures in owned systems. When ordering the construction of a colony ship, the player is given the option of choosing the species or sub-species of the pop(s) that is sent to the new colony. Pops are neither consumed nor transported in this process. Once constructed, the colony ship may be sent to any habitable world within an owned system to start a colony. Colony ships take one year to build and their upkeep cost is maintained throughout the whole colonization process. Colony ships can also be built through the interface of the world to be colonized, which automatically queues the colonization order as long as the path is not blocked. Selecting a colony ship will display the species inside.
Species require the Colonization Allowed species rights to be selected for new colony ships and if the species rights are changed afterwards those colony ships will not be able to colonize worlds.
The cost of a colony ship depends on the empire and its founder species class.
Tabber requires Javascript to function.
| Empire Founder species | Individualist | Gestalt consciousness | Origins tree of life | Genesis GuidesAstrogenesis Technologies | Genesis SymbiotesGenesis Architects | Origins tree of life + Genesis Symbiotes |
| Trait organic Organic | - Alloys 200 Alloys - Food 200 Food - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Food 500 Food | - Alloys 100 Alloys - Food 1000 Food | - Alloys 400 Alloys - Food 200 Food - Consumer goods 200 Consumer Goods | - Alloys 400 Alloys - Food 500 Food | - Alloys 200 Alloys - Food 1000 Food |
| Lithoid | - Alloys 200 Alloys - Minerals 200 Minerals - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Minerals 500 Minerals | - Alloys 100 Alloys - Minerals 500 Minerals - Food 500 Food | - Alloys 400 Alloys - Minerals 200 Minerals - Consumer goods 200 Consumer Goods | - Alloys 400 Alloys - Minerals 500 Minerals | - Alloys 200 Alloys - Minerals 500 Minerals - Food 500 Food |
| - Thermophile | - Alloys 300 Alloys - Consumer goods 200 Consumer Goods | - Alloys 300 Alloys - Energy Credits 400 Energy | - Alloys 150 Alloys - Energy Credits 400 Energy - Food 500 Food | - Alloys 400 Alloys - Food 200 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) - Consumer goods 200 Consumer Goods | - Alloys 400 Alloys - Food 500 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) | - Alloys 200 Alloys - Food 1000 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) |
| - Machine - Mechanical | - Alloys 200 Alloys - Energy Credits 200 Energy - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Energy Credits 500 Energy | No | - Alloys 400 Alloys - Energy Credits 200 Energy - Consumer goods 200 Consumer Goods | - Alloys 400 Alloys - Energy Credits 500 Energy | No |
| Virtual | - Alloys 100 Alloys - Energy Credits 400 Energy - Consumer goods 100 Consumer Goods | - Alloys 100 Alloys - Energy Credits 700 Energy | No | - Alloys 200 Alloys - Energy Credits 400 Energy - Consumer goods 100 Consumer Goods | - Alloys 200 Alloys - Energy Credits 700 Energy | No |
| Empire Founder species | Individualist | Gestalt consciousness | Origins tree of life | Genesis GuidesAstrogenesis Technologies | Genesis SymbiotesGenesis Architects | Origins tree of life + Genesis Symbiotes |
| Trait organic Organic | - Alloys 100 Alloys - Food 550 Food - Consumer goods 200 Consumer Goods | - Alloys 100 Alloys - Food 850 Food | - Alloys 50 Alloys - Food 1350 Food | - Alloys 200 Alloys - Food 900 Food - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Food 1200 Food | - Alloys 100 Alloys - Food 1700 Food |
| Lithoid | - Alloys 100 Alloys - Minerals 200 Minerals - Food 350 Food - Consumer goods 200 Consumer Goods | - Alloys 100 Alloys - Minerals 500 Minerals - Food 350 Food | - Alloys 50 Alloys - Minerals 500 Minerals - Food 850 Food | - Alloys 200 Alloys - Minerals 200 Minerals - Food 700 Food - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Minerals 500 Minerals - Food 700 Food | - Alloys 100 Alloys - Minerals 500 Minerals - Food 1200 Food |
| - Thermophile | - Alloys 200 Alloys - Food 350 Food - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Energy Credits 400 Energy - Food 350 Food | - Alloys 100 Alloys - Energy Credits 400 Energy - Food 850 Food | - Alloys 200 Alloys - Food 900 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Food 1200 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) | - Alloys 100 Alloys - Food 1700 Food[[1]](#cite_note-Thermophile_Genesis_Ark_bug-1) |
| - Machine - Mechanical | - Alloys 100 Alloys - Energy Credits 200 Energy - Food 350 Food - Consumer goods 200 Consumer Goods | - Alloys 100 Alloys - Energy Credits 500 Energy - Food 350 Food | No | - Alloys 200 Alloys - Energy Credits 200 Energy - Food 700 Food - Consumer goods 200 Consumer Goods | - Alloys 200 Alloys - Energy Credits 500 Energy - Food 700 Food | No |
| Virtual | - Alloys 50 Alloys - Energy Credits 400 Energy - Food 175 Food - Consumer goods 100 Consumer Goods | - Alloys 50 Alloys - Energy Credits 700 Energy - Food 175 Food | No | - Alloys 100 Alloys - Energy Credits 400 Energy - Food 350 Food - Consumer goods 100 Consumer Goods | - Alloys 100 Alloys - Energy Credits 700 Energy - Food 350 Food | No |
Meteorite Colony Ship
Empires with the Corporate Dominion or Private Prospectors civics can also construct **Private Colony Ships**, which cost 500 trade instead.
Empires with the Calamitous Birth origin can also construct **Lithoid Meteorites**, which cost 500 minerals instead, have no upkeep cost, and take only 150 days to build. Lithoid Meteorites also have a much faster sublight speed than regular colony ships. A planet colonized by a lithoid meteorite gains two Buried Lithoids blockers and the Lithoid Crater modifier.
civics cannot construct regular colony ships, instead constructing **Genesis Arks**. A planet colonized by a Genesis Ark gains a species with 300 Pre-Sapient pops and Genesis Preserve planetary feature.
Empires with Synthetic Fertility origin have same cost as Mechanical empires.
Empires with Wilderness origin cannot construct colony ships, they colonize worlds by terraforming instead.
Councilors with the Frontier Spirit trait reduce the cost of colony ships by −10%.
### Logistics ship
| | |
| Nomads | Available only with the Nomads DLC enabled. |
Logistics ships are available to Nomadic empires. They can only construct waystations and megastructures and cannot build arkships. Each empire can initially have only two logistics ships but the number can be increased by certain technologies and by building Logistics Hub waystation modules.
Logistics ships can perform the Harvest Resources action, which works like the Arkship order but the resources are added to the logistics ship's stockpile instead. Each logistics ship has a stockpile capacity of 2500 resources. These resources are transferred to the empire stockpiles when the logistic ship orbits an arkship. Resources stored in a logistics ship can be displayed either by selecting the ship or by hovering over it in the outliner.
The Improved Wayline Logistics and Advanced Wayline Logistics technologies will increase logistics ship capacity by +2 and their stockpile capacity by +25% each.
## Transport ships
Transport ships are the space based form of assault armies. An army embarking from a planet will automatically generate a transport ship to house it, with the option to automatically "deploy in orbit" being enabled by default on all worlds. While armies have an upkeep cost, transport ships cost no additional energy to maintain. Transport ships are collected in fleets like military ships, but cannot be combined with military ships and are not listed in the fleet manager.
During war, transport ships must be carefully escorted by a military fleet since they are unarmed. Their only purpose is to carry assault armies into enemy planets so that they can occupy them. Transport fleets use the *passive* fleet stance by default, and can be set to use the *aggressive* stance, which will cause them to follow a military fleet and land on enemy planets with similar or less army strength. Additionally, some special projects require a transport ship to be completed.
| | |
| First Contact | Available only with the First Contact DLC enabled. |
Transport ships will always equip the most advanced cloaking device researched.
## Military ships
*See also: Space warfare*
Military ships represent the armed vessels of an empire. Military ships require both Energy and Alloys as monthly maintenance, and if they are not stationed at a star base, they will have a trade upkeep. Military ships have a number of base stats, but derive most of their stats from components. A military ships components can be customized via the ship designer.
Military ships are classified by their hull size, which determines their base combat stats, base cost, and available sections. What hull sizes are available depends on researched technologies and whether the empire uses a mechanical or biological shipset. Empires with the Progenitor Hive origin can construct more powerful *Offspring* versions of their regular military ships, while empires with an ambition ascension perk will also unlock new types of military ships.
Titans can only be built at a Citadel-level starbase with a Titan Assembly Yards or a completed Mega Shipyard. The other regular classes can be built at any starbase or orbital ring with a shipyard module, or at a Mega Shipyard or Juggernaut.
### Fleets
A Fleet is a group of military or transport ships operating as a single unit and can be assigned a Commander to act as an admiral or general respectively. Military fleets each maintain a fleet template accessible through the fleet manager and can be assigned a home base to return to automatically. All ships within a fleet must remain within the same system and will synchronize their FTL methods to remain together, though ships can be merged with a fleet anywhere in the galaxy. Merging can either be performed manually between specific ships, or automatically by reinforcing a fleet with missing ships in its fleet template. Reinforcing immediately begins building the most amount of ships possible at the nearest available starbase, with ships entering transit mode to try and reach the same system as their target fleet as soon as they are finished building. Manually built military ships will instead attempt to automatically merge with any fleets in orbit around the same starbase, splitting off into a new fleet if no fleets are found or if none have sufficient fleet command limit available.
### Upgrading ships
Whenever a design is updated, military ships of that design must be upgraded manually at a starbase or orbital ring with a shipyard module, Mega Shipyard, or Juggernaut. The cost of upgrading a ship is the difference in construction cost between the new design and the current one. If the newer design costs less of a resource than the current one, then the upgrade cost is free but resources are not refunded. Each ship upgrades individually, with multiple ships being upgraded simultaneously if the starbase (or equivalent) contains multiple shipyards.
When upgrading a ship, the system attempts to use the current version of the same design name. If no design of the same name exists, then the upgrade process retrofits them to the most-recently saved design of the same ship class instead.
Ships obtained from events that contain components not yet researched should not be allowed to upgrade; upgrading these ships replaces the unresearched components with the latest researched ones, even if those are inferior.
### Naval capacity
 Naval capacity represents the number of military ships that an empire can effectively support. Going beyond this limit will increase ship maintenance costs by a percentage proportional to the exceeded capacity. For example, if an empire were to exceed its naval capacity by 50%, it would increase the maintenance cost of each ship by 50%. An empire's base naval capacity is 20 and is modified by the following:
| Naval capacity0 | |
| Source | Effect |
| Unknown Civilian difficulty | +100% |
| Unknown Cadet difficulty | +50% |
| Mutual Defense resolutions | +10%/+20%/+30%/+40%/+50% |
| Fanatic Purifiers civic | +33% |
| Devouring Swarm / Terravore civic | +33% |
| Determined Exterminator civic | +33% |
| Supremacist diplomatic stance | +20% |
| Fleet Logistics Corp tradition | +20% |
| A Grand Fleet edict | +20% |
| Citizen Service civic | +15% |
| Subspace Ephapse civic | +15% |
| Naval Contractors civic | +15% |
| Diplomatic stance belligerent Belligerent diplomatic stance | +10% |
| Master's Teachings: Warring States Master's Teachings: Warring States edict | +10% |
| The Crusade of Steel edict | +10% |
| Unknown The Tithe of the Navy empire modifier | +10% |
| Galactic Commerce Leveraged Privateering resolution (2) | −10% |
| Galactic Commerce Holistic Asset Coordination resolution (4) | −15% |
| Rules of War Demobilization Initiative resolution (5) | −25% |
| Minister of Defense unassigned or absent | −25% |
| We Come in Peace agenda | −25% |
| Diplomacy issatrapy Satrapy | −30% |
| Specialist subject scholarium Scholarium tier 1 | −30% |
| Specialist subject scholarium Scholarium tier 2 | −40% |
| Specialist subject scholarium Scholarium tier 3 | −50% |
| Defense Privatization resolutions | −10%/−25%/−40%/−60%/−80% |
Maximum Naval Capacity may never exceed 9999 but empires can still build over it as long as their economy supports the upkeep costs.
#### Naval coverage
Naval coverage is equal to twice the naval capacity used and is used to calculate *power projection*. Power projection adds monthly influence based on the ratio of naval coverage to empire size. If naval coverage equals or exceeds empire size, power projection adds +2 monthly influence; Imperial authority empires gain +3 monthly influence instead. If naval coverage is less than empire size, power projection is scaled by the percentage ratio. For example, with naval coverage of 50 and empire size of 100 (i.e. 50%), power projection would add +1 monthly influence, or +1.5 monthly influence for imperial authority.
### Titan Capacity
Titans have a strict build limit based on the amount of **Titan Capacity** available. **Titan Capacity** is a hidden value representing how much Naval Capacity worth of titan class ships can be fielded. Every titan class ship will use an amount of **Titan Capacity** equal to its size, in addition to using Naval Capacity like other military ships. Empires, Federations and the GDF all have their own **Titan Capacity** value based on the Naval Capacity available to them.
**Titan Capacity** starts at 80 (1 free **Titan**) and is increased by 1/10 of Naval Capacity. Titan class ships can only be built if their construction would not cause current **Titan Capacity** to be exceeded, it acts as a limit.
Due to a maximum Naval Capacity of 9999, the maximum number of Titans an empire can field are:
- 13 **Titan** or Cosmogenesis **Paradox Titan** (size 80) at 9600 Naval Capacity
- 33 Cosmogenesis **Cryptic Stinger** (size 32) at 9760 Naval Capacity
All titan class ships share the same **Titan Capacity** limit with their Naval Capacity source. However, the empire Naval Capacity tooltip reports **Titan Capacity** indirectly as an unique ship build limit for each available titan class ship. The reported limit should only be used to quickly gauge how many extra of each titan class ship could be built. Eg. if you have a **Titan Capacity** of 800 (7200 Naval Capacity) with 5 **Titan** and 3 **Paradox Titan** (640 **Titan Capacity** used) then the Naval Capacity tooltip will show *Titan: 5/7* and *Paradox Titan: 3/5* since you will have enough unspent **Titan Capacity** to build 2 more of either type of titan.
With federation and the GDF fleets, **Titan Capacity** is entirely hidden to the player. Without manually doing the maths, it is easiest to find the limit experimentally by building Titans until the limit is reached.
Typical **Titan** limits for federation and the GDF fleets are:
- 1000 Naval Capacity allows 2 **Titan**. The maximum size with the smallest fleet laws.
- 3000 Naval Capacity allows 4 **Titan**. The typical maximum size with the largest fleet laws.
- 3700 Naval Capacity allows 5 **Titan**. The maximum size of the GDF with a Defender of the Galaxy Galactic Custodian.
There are no penalties for exceeding **Titan Capacity** as a result of reducing Fleet Capacity or changing fleet laws. Titan class ships will remain equally effective although may not be replaced if lost beyond the current **Titan Capacity** limit.
### Offspring Ships
 Offspring ships have a strict build limit too:
- Every 1 Naval Capacity increases Offspring Corvette cap by 1
- Every 2 Naval Capacity increases Offspring Destroyer cap by 1
- Every 4 Naval Capacity increases Offspring Cruiser cap by 1
- Every 8 Naval Capacity increases Offspring Battleship cap by 1
### Fleet command limit
Fleet command limit determines how large any one individual fleet in an empire can be. An empire's base command limit is 50, increased by the following:
| Fleet command limit0 | |
| Source | Effect |
| Galactic Force Projection ascension perk | +100 |
| War Games tradition | +20 |
| Doctrine: Space Combat Doctrine: Space Combat technology | +20 |
| Doctrine: Reactive Formations Doctrine: Reactive Formations technology | +20 |
| Doctrine: Interstellar Warfare Doctrine: Interstellar Warfare technology | +20 |
| Doctrine: Fluid Fleet Templates Doctrine: Fluid Fleet Templates technology | +20 |
| Doctrine: Armada Battle Formation Doctrine: Armada Battle Formation technology | +20 |
| Admiralty Support Staff technology (repeatable 5 times) | +10 |
| Destroyers tech | +10 |
| Cruisers tech | +10 |
| Battleships tech | +10 |
| Titans tech | +10 |
| Distinguished Admiralty civic | +20 |
### Ship rank
As ships partake in battle, they will increase their rank. Ships start with zero experience. Ships gain +5 experience every day they are in combat.
Ranks are classified as follows:
| Rank | Exp Points | Mod ship damage mult Damage | Health Hull Points | Evasion |
| Regular | 0-99 | **0** | **0** | **0** |
| Experienced | 100-999 | +10% | **0** | **0** |
| Veteran | 1000-9999 | +20% | +5% | +5% |
| Elite | 10000 | +40% | +10% | +10% |
Ship starting experience can be increased by the following:
| Source | Effect |
| Fleet Supremacy edict | +100 |
| Federation military Martial Alliance federation | +100 |
| Fleet Academy Built from a Starbase with a Fleet Academy building | +100 |
| Tech mega shipyard Built from a Mega Shipyard | +100 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait military leader.pngLeader trait overlay councilor.pngInspired Commander III Inspired Commander III ruler trait | +300 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait military leader.pngLeader trait overlay councilor.pngInspired Commander II Inspired Commander II ruler trait | +150 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait military leader.pngLeader trait overlay councilor.pngInspired Commander Inspired Commander ruler trait | +75 |
| Leader trait bg basic.pngLeader trait retired fleet officer.pngLeader trait overlay councilor.pngRetired Fleet Officer Retired Fleet Officer councilor trait | +200 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait destroyer focus.pngLeader trait overlay councilor.pngNavy Instructor II Navy Instructor II councilor trait | +200 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait destroyer focus.pngLeader trait overlay councilor.pngNavy Instructor Navy Instructor councilor trait | +120 |
| Lord High Admiral council position | +50 per level |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait military overseer.pngLeader trait overlay councilor.pngMilitary Overseer Military Overseer | +500 |
## Colossal ships
Colossal ships are the largest ships an empire can construct. There are three classes of colossal ships: the Colossus, the Juggernaut, and the Star-Eater. Each Colossal Ship requires a citadel with the Capital Assembly Yards building or a Mega-Shipyard to be constructed and all colossal ships apart from the Star-Eater can only be constructed once, though they can be rebuilt if lost. Integrating a subject with a colossal ship in its navy will grant the ship to the overlord, bypassing the limit, however these additional ships cannot be rebuilt once lost. Colossal ships cannot use the Phase Fleet order if unlocked.
### Colossus
Humanoid empire using a World Cracker
| | |
| Apocalypse.pngThe Machine Age | Available only with the Apocalypse *or* The Machine Age DLC enabled. |
The colossus is a single-purpose weapons platform built around a Planet-Killer weapon slot, a weapon of mass destruction capable of affecting an entire world. Colossi lack the weapons to attack enemy fleets and, during space battles, will ignore enemies entirely to maneuver straight to its designated target. This means that the colossus will do things such as going straight through an ongoing space battle to fire upon an enemy world, unless its stance is set to Evasive. Each Fallen Empire has a 10% chance to start the game with a colossus and can build more if they have awakened. Constructing a Colossus requires the Colossi technology, which can be obtained by taking the Colossus Project ascension perk and then finishing the special project it offers. When the special project is halfway completed, the empire is prompted to choose a starting colossus weapon. The empire can later research other types of colossus weapons and retrofit it into their colossus via the ship designer.
An empire that owns a colossus gains the Colossus casus belli on every empire and gives every empire the Stop Colossus casus belli on it. If the colossus is destroyed during such a war the casus belli are lost but this will not affect wars already declared.
Using a colossus causes large amounts of war exhaustion on the targeted empire and gives it +50% ethics attraction towards Militarist and Xenophobe, causing the diplomatic and political climate of a region to grow increasingly hostile over time.
Targeting a world with a pre-FTL civilization requires owning the system and the *Aggressive Interference* Native Interference policy. Using a colossus on a pre-FTL civilization gives −40 Opinion with every empire that is not Xenophobe, Xenophile or Genocidal and −60 Opinion with every empire that is Xenophile.
A colossus can carry the following weapons:
| | Weapon | Effects | Diplomacy opinion Opinion when used (stacks up to 5x) | Requirements for research | Notes |
| Ship part global pacifier | Global Pacifier | - The celestial object is irreversibly turned into a Shielded variant - It gains a deposit of 10 Society research Society Research | - −200 Victim - −20 Victim's Federation - −20 Egalitarian.pngFanatic egalitarian.pngXenophile.pngFanatic xenophile.pngMilitarist.pngFanatic militarist | | If used on a Pm consecrated worlds.pngHoly World Holy World, the Holy Guardians will instantly awaken and declare a war on the perpetrator |
| Ship part world cracker | World Cracker | - If target is a planet, it becomes a Planet barren Shattered World - If target is a habitable megastructure, it will be ruined - If it was a habitable planet it gains a deposit of 4–16 Minerals | - −1000 Victim - −100 Victim's Federation - −100 Egalitarian.pngFanatic egalitarian.pngXenophile.pngFanatic xenophile | No.pngPacifist.pngFanatic pacifist Pacifist | - Fanatic Purifiers and Determined Exterminator empires gain 600–3000 Unity on first use - If Earth is shattered, there is a 50% chance of creating a wormhole with another system - Can be test fired on uninhabited planets - If used on a Pm consecrated worlds.pngHoly World Holy World, the Holy Guardians will instantly awaken and declare a war on the perpetrator |
| Ship part neutron sweep | Neutron Sweep | - All pops are killed - World gets Mod habitability −30% Habitability for 10 years | - −800 Victim - −80 Victim's Federation - −80 Egalitarian.pngFanatic egalitarian.pngXenophile.pngFanatic xenophile.pngSpiritualist.pngFanatic spiritualist | - No.pngPacifist.pngFanatic pacifist Pacifist - No.pngOrigins teachers of the shroud Teachers of the Shroud - If Spiritualist.pngFanatic spiritualist Spiritualist: - No.pngMind over Matter Mind Over Matter - No.pngInterdimensional Processing Interdimensional Processing | - Fanatic Purifiers and Determined Exterminator empires gain 600–3000 Unity on first use - Planet infested Infested Worlds can be targeted and turned into Barren World Barren Worlds with the Pm planet from space.pngTerraforming Candidate Terraforming Candidate modifier |
| Ship part divine enforcer | Divine Enforcer | - Pops change ethics to Spiritualist - Pops that do not have any ethic are killed instead - World gets Spiritualist +999% Spiritualist ethic attraction for 10 years - Owned worlds can be targeted but will also gain Mod pop happiness −20% happiness for 10 years | - −400 Victim - −40 Victim's Federation - −40 Materialist.pngFanatic materialist.pngEgalitarian.pngFanatic egalitarian.pngAuth machine intelligence | - Spiritualist.pngFanatic spiritualist Spiritualist - Either: - Mind over Matter Mind Over Matter - Interdimensional Processing - Origins teachers of the shroud Teachers of the Shroud | Planet ai AI Worlds can be targeted and turned into Planet barren Broken Worlds |
| Ship part nanobot diffuser | Nanobot Diffuser | - Biological Trait organic Organic Lithoid Thermophile pops are assimilated and gain the Cybernetic trait - Mechanical, Machine and Hive-Minded Pops are killed - Owned worlds can be targeted if there is any pop that can be assimilated - Gain ownership of the world if not already owned | - −600 Victim - −60 Victim's Federation - −60 Egalitarian.pngFanatic egalitarian.pngSpiritualist.pngFanatic spiritualist | Driven Assimilator | |
| Ship part devolution beam | Devolving Beam | - Biological armies are destroyed - Most biological pops gain the Trait primitive Forcefully Devolved trait and become pre-sapient - 1 biological pop remains unaffected - With Archaeo-Engineers Mechanical and Machine Pops are killed - With Archaeo-Engineers robot armies are destroyed | - −800 Victim - −80 Victim's Federation - −80 Spiritualist.pngFanatic spiritualist.pngXenophile.pngFanatic xenophile.pngAuth hive mind | Ancient Relics DLC | - Must wait at least 1 year before the same world can be targeted again - If the perpetrator picks the Archaeo-Engineers ascension perk: - Planet ai AI Worlds can be targeted and turned into Planet barren Broken Worlds |
| Ship part planet smelter | Planet Smelter | - Pops that aren't Thermophile, Lithoid, Machine or Mechanical are killed - Planet becomes a Planet molten Volcanic World if habitable or Planet molten Molten World if uninhabitable - Owned planet can be targeted - If any pops remain, gain ownership of the planet if not already owned | - −600 Victim - −60 Victim's Federation - −60 Everyone | - Either: - Thermophile founder species - Planet ForgersPlanetary Architects Planet Forgers Planet Forgers Planetary Architects - Red Giant - Galactic Hyperthermia | - Ring World Ring Worlds, Planet habitat Habitats and Planet molten Volcanic Worlds cannot be targeted - Can be test fired on uninhabited planets - If used on a Pm consecrated worlds.pngHoly World Holy World, the Holy Guardians will instantly awaken and declare a war on the perpetrator |
| Ship part deluge | Deluge Machine | - Pops without the Aquatic or Waterproof trait are killed - All districts are removed - Planet is terraformed into an Planet ocean Ocean World - Owned planet can be targeted - If any pops remain, gain ownership of the planet if not already owned | - −600 Victim - −60 Victim's Federation - −60 Everyone | Hydrocentric ascension perk | - Planet ai AI Worlds can be targeted and turned into Planet barren Broken Worlds - Ring World Ring Worlds, Planet habitat Habitats and Planet ocean Ocean Worlds cannot be targeted - If used on a Pm consecrated worlds.pngHoly World Holy World, the Holy Guardians will instantly awaken and declare a war on the perpetrator |
#### Unique colossi
Certain colossus ships may be fought during the game and obtained after defeating them. They do not count towards the single-colossus limit and unlike the constructed version they are armed.
- **The Toxic Entity** is a guardian created at the end of the Knights of the Toxic God story. If the empire with the origin defeats it, it will gain the option to take control of the colossus. The colossus has a weapon that turns habitable planets into Toxic Worlds with the Toxic Terraforming Candidate modifier and causes the same Opinion penalties as World Crackers.
- **Cetana's Colossus** is used by the Synthetic Queen crisis and can be obtained by defeating her via the Shroud option. It uses a World Cracker and has the biggest component loadout in the game.
### Juggernaut
Real scale of a humanoid juggernaut
| | |
| Federations | Available only with the Federations DLC enabled. |
The Juggernaut is the mobile center of operations of an entire empire, equipped with shipyards that can construct, repair, and upgrade ships the same way a starbase can. It has 10 times the hull points of a Titan and features six Hangar slots and two turreted Extra Large slots. It also has its own set of aura components, which are significantly more powerful than the Titan's auras. Juggernauts do not have logistical upkeep and reduce the logistical upkeep of ships in the same system by 75%.
Juggernauts have 6 shipyards and can thus build or upgrade up to 6 ships at a time. It cannot build Titans or colossal ships, but it can upgrade or repair them. It can also upgrade itself, or upgrade at any shipyard if its own shipyards are busy.
The Juggernaut will automatically start repairing itself after a battle like most stations, and it neither can nor needs to be repaired at a starbase.
Juggernauts can retreat and go Missing in Action to reappear at the nearest friendly starbase like all regular fleets. Fleets can set a Juggernaut as their homebase, though the target location of a "return to homebase", "repair", or "upgrade" order will fail to update in real time if the Juggernaut is still in motion.
Ships built by a juggernaut will automatically follow it until given a different order for the first time.
Fallen Empires do not have access to the single-Juggernaut cap and cannot build them.
### Star-Eater
Real scale of a Star-Eater
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
The Star-Eater is a massive superweapon used after reaching the fifth tier of the Galactic Nemesis progression level.
The main weapon of a Star-Eater is a Star Cracker that targets the core of a star, collapsing the celestial object into a black hole and destroying the surrounding solar system while collecting massive amounts of dark matter to fuel the Aetherophasic Engine. Reaching the final ambition level grants the empire two Star-Eaters as well as the technology to build more. Unlike Colossi, Star-Eaters are equipped with regular weapon slots and therefore can engage in regular fleet combat and will always cost an unchanging amount of dark matter to build regardless of the design. Star-Eaters do not require components to be fully powered in order to save a design.
All fleets present except the firing Star-Eater will go MIA. If a system contains multiple stars, firing upon any of them destroys all stars in the system. Cracking a star grants dark matter based on the galaxy size:
| Galaxy size | Dark matter |
| Tiny | 3000 |
| Small | 2500 |
| Medium | 2000 |
| Large | 1500 |
| Huge | 1000 |
Star-Eaters can target owned stars as well, unless the system contains the empire capital.
If a Star-Eater destroys a system containing the Holy World, the Holy Guardians will instantly awaken and declare a war of subjugation.
## Paladin ships
| | |
| Nomads | Available only with the Nomads DLC enabled. |
A paladin ship
Paladin ships can only be designed and built by members of the Galactic Council after the Paladin Initiative resolution is passed and the Galactic Custodian finishes the paladin ships special project. Each empire can only build one paladin ship and cannot merge it with regular fleets. Paladin ships of other empires can be controlled by the Galactic Custodian if the Direct Command resolution is passed. If an empire takes the council seat of another empire it will also gain control of its paladin ship.
A Commander can be assigned to a paladin ship. Once assigned the leader will gain the Paladin trait as well as a second trait. The second trait can be changed at the cost of 10000 Unity when the leader is first assigned. If they are replaced they will lose both traits and if they are later assigned to the paladin ship again they will regain them but will not have the option to change the second trait again. The second trait is chosen at random when the leader is assigned to the paladin ships and can be re-rolled by reloading a save.
If the Paladin Initiative resolution is repealed all paladin ships are scuttled.
Paladin ships can have up to 5 abilities:
| Ability | Energy Credits Cost | Time Cooldown | Effects |
| Paladin super shield **Paladin Aegis** | 5000 | 360 days | +1000% Shield Hit Points, +75% Daily Shield Regen and +15% Shield Hardening for 3 months |
| Paladin thunderclap **Lance of Valor** | 5000 | 360 days | Random hostile fleet's ship takes 750 Damage 5 times. Repeats for each 100000 Diplomatic weight Diplomatic Weight |
| Paladin recall **Recall** | 1000 | 720 days | Teleports to the nearest non-hostile Starbase or Arkship and repairs 25% of Hull and Armor |
### Commander abilities
One of the following abilities will become available if a Commander is assigned to the paladin ship, depending on its traits.
| Ability | Energy Credits Cost | Time Cooldown | Effects | Trait |
| Paladin air superiority **Air Superiority** | 7500 | 270 days | −85% Point Defense Damage, Strike Craft Damage and Strike Craft Regenerations for all enemy ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin ace.pngAce Pilot Ace Pilot |
| Paladin field repairs **Field Repairs** | 7500 | 270 days | +10% Hull Regen, Armor Regen and Armor Hardening for all friendly ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin logistician.pngDefender Architect |
| Paladin for the order **For the Order** | 7500 | 270 days | +30% Ship Fire Rate, +30 Damage Reduction, +2.5 Bonus Damage Relative to Size and −125% Combat Disengagement Chance for all friendly ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin knight.pngKnight Knight |
| Paladin hold the line **Hold the Line** | 7500 | 270 days | +25% Ship Fire Rate, +25 Damage Reduction, +25 Armor Penetration, +2 Bonus Damage Relative to Size and −75% Combat Disengagement Chance for all friendly ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin spearhead.pngSpearhead Spearhead |
| Paladin plan b **Plan B** | 7500 | 270 days | +10 Damage Reduction, +25% Shield and Armor Penetration and +50% Accuracy for all friendly ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin strategist.pngMastermind Mastermind |
| Paladin sudden strike **Sudden Strike** | 7500 | 270 days | +35% Ship Fire Rate, +75% Shield and Armor Penetration and +20% Accuracy for all friendly ships for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin ambusher.pngRanger Ranger |
| Paladin taunt **Taunt** | 7500 | 270 days | +35 Damage Reduction, +45% Damage Reduction and 1000% focus fire effect for 3 months | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait paladin defender.pngDefender Defender |
### Paladin Focus abilities
The following abilities are unlocked by the Focus Paladin Initiative resolutions. Only one can be passed
| Ability | Energy Credits Cost | Time Cooldown | Effects | Resolution |
| Paladin field testing **Field Testing** | 10000 | 360 days | - 20% Chance the every hostile ship in system takes 450-850 damage - 20% Chance the largest hostile ship in system takes 9000 damage - 20% Chance largest hostile fleet in system loses 15-99% of hull - 20% Chance every owned ship takes 250 damage | Resolution paladins Paladin Focus: Field Testing |
| Paladin harmony **Harmony** | 10000 | 360 days | +7.5% Damage Reduction, Fire Rate and Evasion Chance per paladin in system for 3 months | Resolution paladins Paladin Focus: Harmony |
| Paladin on my command **On My Command** | 10000 | 360 days | +20% Range, Damage and Sublight Speed for all friendly ships for 3 months | Resolution paladins Paladin Focus: Leadership |
### Paladin Training abilities
The following abilities are unlocked by the Training Paladin Initiative resolutions. Only one can passed
| Ability | Effects | Resolution |
| **Synergy** | - Paladins in a system grant eachother +2.5% damage reduction and fire rate | Resolution paladins Paladin Training: Synergy |
| **Defense** | - The Paladin leader trait now grants +25% evasion chance and +20% daily shield regen | Resolution paladins Paladin Training: Defense |
| **Offense** | - The Paladin leader trait now grants +30% ship weapons damage and +25% ship weapons range | Resolution paladins Paladin Training: Offense |
## Cloaking
| | |
| First Contact | Available only with the First Contact DLC enabled. |
Cloaking allows a fleet to become invisible and ignore closed borders and will not become MIA if war is declared against the system's current owner. It also allows a Science Ship to conduct Active Reconnaissance and if the empire is Nomadic it prevents the Opinion penalty if the settled empire uses the Outlawed nomad border policy. However most cloaking components will disable shields and even the ones that don't impose certain restrictions on shields. A ship can only cloak every 120 days and will automatically decloak if attacking. Ships and fleets that are cloaked are marked with horizontal stripes on the galaxy map. Science and transport ships are always equipped with the latest researched cloaking device.
Each ship has a Cloaking Strength, and each fleet has a Cloaking Strength determined by the lowest one of all ships in the fleet. It determines what penalties a fleet will suffer while cloaked as well as how easy it is to detect.
| Cloaking Strength | Mod ship speed mult Sublight Speed | Time Hyper Jump Charge Time | Description |
| **Non-Existent** | Cannot cloak | Cannot cloak | This fleet is incapable of projecting a Cloaking Field. |
| **Very Low (1)** | −50% | +125% | This fleet is capable of projecting a severely unstable Cloaking Field, with significant limitations of Sublight Speed and Hyper Jump Charge Time. |
| **Low (2)** | −40% | +100% | This fleet is capable of projecting an unstable Cloaking Field, with major limitations of Sublight Speed and Hyper Jump Charge Time. |
| **Medium (3)** | −30% | +75% | This fleet is capable of projecting a Cloaking Field of normal stability, with some limitations of Sublight Speed and Hyper Jump Charge Time. |
| **High (4)** | −20% | +50% | This fleet is capable of projecting a high stability Cloaking Field, with minor limitations of Sublight Speed and Hyper Jump Charge Time. |
| **Very High (5)** | −10% | +25% | This fleet is capable of projecting an incredibly stable Cloaking Field, with insignificant limitations of Sublight Speed and Hyper Jump Charge Time. |
| **Exceptional 6+** | No penalty | No penalty | This fleet is capable of projecting an exceptionally stable Cloaking Field, without any limitations of Sublight Speed and Hyper Jump Charge Time. |
 Cloaking Strength can be increased by the following, up to the maximum of 10:
- +1-5 by cloaking ship Auxiliary components, depending on the size of the ship and the level of the component. A ship without a cloaking device can't cloak, even if it would gain additional strength from other sources.
- +1 from finishing the Subterfuge tradition tree
- +1 from the Void Reavers civic
- +1 from the Criminal Heritage civic
- +1 from the
 Dark Consortium
 Dark Consortium
 Shadow Corporation
 Obsidian Veil edict
- +1 from the Astral Cloaking edict
- +1 from the Ranger Paladin commander trait
- +1 from the Material Liberator II commander trait
- +2 from the Cunning trait
- +2 from the Guerilla Tactician commander trait
- +2 from the Enigmatic Engineering ascension perk
- +2 from the Confidential Research I scientist trait
- +3 from the Confidential Research II scientist trait
- +3 from the Confidential Research III scientist trait
- +3 during Cosmogenesis Blackout outcome of Infinity Thesis
- +3 if the fleet is inside a Nebula
- +10 if the fleet is inside a Stardust Storm
- +2 from forming a covenant with Whisperers in the Void if Shadows of the Shroud is not installed
- +2 from the Aura of Whispers if Shadows of the Shroud is installed
A cloaked fleet will be detected if it is within the sensor range of a starbase with Detection Strength higher than or equal to the fleet's Cloaking Strength, or the empires have max Intel on the cloaked fleet owner, or have sensor link with an empire that detected the fleet. Non-allied cloaked fleets, once detected, are forced to decloak in border.


---

<!-- page: Ship designer | wiki version tag: 4.5 | potentially outdated: false | DLC: BioGenesis, First Contact, Nemesis, The Machine Age -->
# Ship designer
The **Ship Designer** (Hotkey F9) is where players may create, update and customize ship templates and defense stations. If a ship of a design is under construction or being upgraded, the design cannot be edited. Many naval strategies advise that their empires deploy several types of warships to fill different tactical roles and face different opponents, and it is convenient for these to have different class names.
Clicking the Auto-Generate box on the lower left of the menu orders computer designers to continually update ship designs based on the latest technology research and the selected ship role. Note that they do not take account of the enemies that the fleet is facing or may face, so it might choose components that an opponent can counter instead of a less up-to-date component that has proven successful. For example, the computer might auto-generate a design with an advanced laser that is statistically superior although the current enemy has heavily invested in shield technology that will heavily impair laser weapons but is vulnerable to attacks with the existing missile weapons.
Direct involvement in ship design is optional. An alert icon will appear if a ship design is obsolete, and a toggle enables automatic upgrading of components for player convenience. Stellaris can be played without touching this menu very often, but it is always advisable to be aware of the strengths and weaknesses of current and potential enemies.
## Cost
Every ship design has an associated cost to build. This is the sum of the costs of its sections and components. The build time is determined by the ship type. The base monthly upkeep of a ship is determined as a percentage of its total build cost. Upkeep is split into 2 parts:
- Hull Upkeep: determined by the ship type.
- Component Upkeep: around 0.833% of its build cost in Energy Credits and around 0.15% of its build cost in other resources.
## Upgrading
If a ship design is edited, a fleet containing ships of that design can be ordered to return to a shipyard to upgrade. Upgrading will take all ships of a given name to the most recent design with the same name (e.g. a Victory-class will upgrade to the design for the Victory-class). Switching designs is done in the fleet manager via the Retrofit button - in this case, "upgrading" the fleet will switch all ships of the appropriate hull type to the newly selected ship design. This is useful for maintaining two designs of a type and switching between them.
If you delete a ship design that is currently in use, ships in a fleet will automatically be designated for a retrofit to the most recently changed ship design of that hull type. There must always be one design per hull type. The upgrade button will send the fleet back to a shipyard to change designs. (e.g. if you have a fleet of Victory-class corvettes and then make a Constellation-class of corvette and delete the design for the Victory-class, all Victory-class corvettes will be automatically marked for upgrading to the Constellation-class)
The upgrade cost is the difference in build cost between the new ship type and the old ship type. This will not refund resources if the new design is cheaper or uses different strategic resources in construction.
## Power
Power is generated by the ship's reactor, as well as any Reactor Booster components the ship might have. Many components and subsystems require power to operate. A ship design cannot be approved if it has a negative power balance.
Excess power will give a small bonus to the ship's evasion, speed, and weapon damage using the following formula:
{\displaystyle {\text{excess power bonus }}=10\%\cdot \left(1-{\frac {\text{required power}}{\text{supplied power}}}\right)}
## Ship size
Some weapons do "Additional multiplicative damage based on X% of the **target's ship size**."
You can find a ship size listed in the ship designer.
Ship size is equal to a ship's naval cap (and command points) and can be viewed in the tables below. (e.g. Corvette is size 5).
Not listed anywhere in-game, but for information, Starbases are size 20 (Outpost) / 40 (Starport) / 60 (Starhold) / 80 (Star Fortress) / 100 (Citadel)
## Types
The type of the ship determines its base statistics.
### Mechanical ships
Mechanical ships are available only to empire with a mechanical shipset.
Empires with the Progenitor Hive origin can construct Offspring versions of Corvette, Destroyer, Cruiser and Battleship ships, which are visually larger, that have their hull, armor and shields increased by 50%, their weapon range increased by 25%, their cost and upkeep doubled, and an additional core component slot dedicated to Offspring Oversight.
Empires that reach Galactic Hyperthermia crisis level 3 can construct Ember Cruisers regardless of their shipset. Ember Cruisers are identical to cruisers but their cost and upkeep is not affected by installed components. They have a fixed cost of 225 Crystallized Entropy that cannot be reduced and an upkeep of 4 Energy and 2 Crystallized Entropy which can be reduced.
Empires that reach Galactic Hyperthermia crisis level 5 can construct Ember Battleships regardless of their shipset. Ember Battleships are identical to battleships but their cost and upkeep is not affected by installed components. They have a fixed cost of 550 Crystallized Entropy that cannot be reduced and an upkeep of 8 Energy and 4 Crystallized Entropy which can be reduced. They can also equip the Lensed Paralyzer weapon component.
| Type | Sections | Fleet size CPs/Naval capacity | Alloys Base cost | Time Build time | Trade value Logistics upkeep | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Corvette | 1 | 5 | 40 | 60 | 0.1 | 3 | 3 | 1 | 200 | 60% | 160 | 1.0 |
| Frigate | 1 | 8 | 60 | 90 | 0.1 | 3 | 5 | 2 | 600 | 20% | 140 | 1.0 |
| Destroyer | 2 | 10 | 240 | 120 | 0.2 | 5-6 | 6 | 1-2 | 1200 | 35% | 140 | 1.5 |
| Cruiser | 3 | 20 | 720 | 240 | 0.4 | 12 | 16 | 2-3 | 2400 | 10% | 120 | 1.5 |
| Battleship | 3 | 40 | 1920 | 480 | 0.8 | 24 | 24 | 2-3 | 4800 | 5% | 100 | 1.25 |
### Biological ships
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Biological ships are only available to empires that use a biological shipset. Instead of sections biological ships have three growth stages, with the latter two having to be unlocked through research. Reactor output is increased by 25% for ships in the Mature growth stage and by 50% for ships in the Elder growth stage.
Empires with the Progenitor Hive origin can construct Offspring versions of biological ships, which are visually larger, that have their hull, armor and shields increased by 50%, their weapon range increased by 25%, their cost and upkeep doubled, and an additional core component slot dedicated to Offspring Oversight.
| Type | Growth stage | Naval capacity | Food Base cost | Time Build time | Trade value Logistics upkeep | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Fleet size CPs | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Mauler | Juvenile | 4 | 140 | 75 | 0.1 | 3 | 2 | 1 | 300 | 40% | 4 | 140 | 1.0 |
| Mature | 6 | 280 | 150 | 0.2 | 4 | 4 | 1 | 450 | 30% |
| Elder | 8 | 560 | 300 | 0.4 | 6 | 6 | 2 | 600 | 20% |
| Weaver | Juvenile | 8 | 280 | 120 | 0.2 | 6 | 6 | 2 | 600 | 35% | 8 | 140 | 1.5 |
| Mature | 12 | 560 | 240 | 0.4 | 9 | 8 | 2 | 900 | 35% |
| Elder | 16 | 1120 | 480 | 0.8 | 12 | 10 | 3 | 1200 | 20% |
| Harbinger | Juvenile | 16 | 700 | 240 | 0.4 | 12 | 16 | 2 | 1800 | 10% | 16 | 120 | 1.5 |
| Mature | 24 | 1400 | 480 | 0.8 | 18 | 20 | 2 | 2700 | 10% |
| Elder | 32 | 2800 | 960 | 1.6 | 24 | 24 | 3 | 3600 | 5% |
| Stinger | Juvenile | 32 | 1260 | 480 | 0.8 | 24 | 20 | 1 | 3000 | 10% | 32 | 120 | 1.25 |
| Mature | 48 | 2520 | 960 | 1.6 | 36 | 28 | 2 | 4500 | 10% |
| Elder | 64 | 5040 | 1920 | 3.2 | 48 | 36 | 3 | 6000 | 5% |
### Hard Cap ships
Unlike most other ships, the following ships have a hard limit for how many a single empire can own. The mechanical and biological versions of these ships are statistically identical, and only the Titan ships vary in their base cost.
| Type | Sections | Naval capacity | Mech. Cost | Bio. Cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Titan | 3 | 80 | Alloys 4800 | Food 16800 | 1800 | 40 | 48 | 3 | 20000 | 5% | 100 | 1.25 |
| Juggernaut | 1 | 100 | Alloys 10000 | | 3600 | 48 | 84 | 4 | 100000 | 2% | 100 | No |
| Colossus | 1 | 100 | Alloys 10000 | | 3600 | W | 24 | 0 | 30000 | 2% | 80 | No |
| Paladin | 1 | 10 | Alloys 2000 | | 480 | 10 | 12 | 3 | 1500 | 50% | 120 | No |
### Defensive Structures
All defensive structures have no Evasion or Disengagement Chance. Deep Space Citadels' cost and upkeep are not impacted by installed components.
| Type | Sections | Fleet size CPs | Mechanical cost | Biological cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship armor mult Base armor | Shield Base shields |
| Defense Platform | 2 | 1 | Alloys 240 | Food 420 Alloys 120 | 60 | 8 | 12 | 2 | 3000 | 0 | 0 |
| Ion Cannon | 1 | 8 | Alloys 1500 | | 480 | 16 | 24 | 3 | 10000 | 0 | 0 |
| Deep Space Citadel I | 1 | 40 | Alloys 500 Unity 2500 | Food 875 Alloys 250 Unity 2500 | 720 | 33 | 24 | 1 | 20000 | 10000 | 10000 |
| Deep Space Citadel II | 1 | 60 | Alloys 2500 Rare crystals 100 Unity 2500 | Food 4375 Alloys 1250 Rare crystals 100 Unity 2500 | 1080 | 57 | 44 | 2 | 40000 | 20000 | 20000 |
| Deep Space Citadel III | 1 | 80 | Alloys 5000 Rare crystals 500 Unity 5000 | Food 8750 Alloys 2500 Rare crystals 500 Unity 5000 | 1440 | 77 | 72 | 3 | 80000 | 40000 | 40000 |
### Mechanical fallen empire ships
Mechanical fallen empire ships are normally only available to fallen empires that use a mechanical shipset. However empires that take the Cosmogenesis ascension perk, reach the required ambition level and use a mechanical shipset can research the technology to build these ships. They only have one section each. Access to these ships is lost if the empire submits to the Keepers of Knowledge demand to renounce its aspirations.
| Type | Fleet size CPs/Naval capacity | Alloys Base cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Riddle Escort | 10 | 1100 | 200 | 16/14 | 12 | 2 | 2000 | 50% | 140 | 1.5 |
| Enigma Battlecruiser | 40 | 3200 | 600 | 40 | 32 | 3 | 10000 | 10% | 100 | 1.0 |
| Paradox Titan | 80 | 18000 | 1800 | 88 | 80 | 4 | 40000 | 2% | 100 | 0.5 |
### Biological fallen empire ships
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Biological fallen empire ships are normally only available to the Shattered Fragments fallen empires. However empires that take the Cosmogenesis ascension perk, reach the required ambition level and use a biological shipset can research the technology to build these ships. They only have one section and growth stage each. Access to these ships is lost if the empire submits to the Keepers of Knowledge demand to renounce its aspirations.
The Cryptic Stinger is considered a titan class ship, using **Titan Capacity** proportional to its size. This works out at 2/5 (from the Naval Capacity 32/80) the **Titan Capacity** usage of a regular Titan or in other words you can build 5 Cryptic Stingers for every 2 regular Titan worth of **Titan Capacity**.
| Type | Fleet size Naval capacity | Fleet size CPs | Base cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Cipher Mauler | 8 | 4 | Food 1150 Alloys 200 | 300 | 12 | 8 | 2 | 600 | 20% | 140 | 1.0 |
| Quandary Weaver | 16 | 8 | Food 1950 Alloys 200 | 480 | 18 | 10 | 3 | 1200 | 20% | 140 | 1.5 |
| Maze Harbinger | 32 | 16 | Food 4875 Alloys 500 | 960 | 32 | 24 | 3 | 3600 | 5% | 120 | 1.5 |
| Cryptic Stinger | 64 | 32 | Food 11575 Alloys 2500 | 1920 | 80 | 48 | 3 | 6000 | 5% | 120 | 0.5 |
### Menacing ships
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
Menacing ships are only available to empires that took the Galactic Nemesis ascension perk and reached the required ambition level. Their cost and upkeep are not impacted by installed components but can be reduced by percentage modifiers. They only have one section each.
| Type | Fleet size CPs/Naval capacity | Cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance | Energy Credits Upkeep | Minerals Upkeep |
| Menacing Corvette | 4 | Minerals 300 | 30 | 3 | 3 | 2 | 200 | 60% | 160 | 1.0 | 0.30 | 0.20 |
| Menacing Destroyer | 8 | Minerals 550 | 60 | 6 | 6 | 2 | 1200 | 25% | 140 | 1.5 | 0.60 | 0.40 |
| Menacing Cruiser | 16 | Minerals 900 | 120 | 10 | 12 | 2 | 2400 | 10% | 140 | 1.5 | 1.20 | 0.80 |
| Star-Eater | 40 | Dark matter 10000 | 6000 | 53 | 80 | 4 | 150000 | 5% | 120 | No | 0 | 0 |
### Nanite ships
| | |
| The Machine Age | Available only with the The Machine Age DLC enabled. |
Nanite ships are available only to empires that have adopted the Nanotech traditions. The Flood of Supremacy tradition unlocks Nanite Swarmer ships and the Nanite Augmentations tradition unlocks the Nanite Interdictor. Installed components do not affect the ship cost or upkeep but those can be reduced by percentage modifiers. They only have one section each.
The Nanite Interdictor does not follow the small slot equivalent formula, with the Torpedo section lacking the equivalent of 8× compared to the Carrier section.
| Type | Fleet size CPs/Naval capacity | Nanites Cost | Time Build time | Small Slot Equivalent (W/U/A) | | | Mod ship hitpoints add Base hull | Mod ship armor mult Base armor | Mod ship auto repair add Hull and armor regen | Mod ship evasion mult Base evasion | Mod ship speed mult Base speed | Mod ship disengagement Disengagement Chance |
| Nanite Swarmer | 1 | 500 | 24 | 4 | 0 | 1 | 50 | 100 | 5 | 60% | 140 | 1.0 |
| Nanite Interdictor | 15 | 7500 | 240 | 22/14 | 12 | 1 | 2000 | 1500 | 15 | 20% | 120 | 1.25 |
## Components
Components are the individual systems and modules that define the capabilities of a ship, including weapons, defenses, hyperdrives, and utility systems. Most components have an individual cost that adds to build cost and to upkeep cost for ships with upkeep costs. The initial cost may be in Alloys or any of several strategic resources, but upkeep costs are limited to Energy and Alloys. Downgrading components or leaving slots empty can lower the build and upkeep costs of ships of that design. When changing components in a design, ships can be upgraded at a shipyard for the change in costs (downgrading designs is also done with the "upgrade" button, but will return resources). Upgrading ships when you do not have sufficient resources will cause them to wait at the shipyard until the resources become available and upgrade as soon as the resources become available. If you have neither reserves nor income of the required resources (e.g. you have 0(+0) Dark Matter for Dark Matter Thrusters) then the ships will idle at the shipyard indefinitely.
All Ships have similar Core components, displayed on the right side of the star-background part of the ship designer UI. Most of these slots cannot be left empty (the exception being an FTL Drive, but this component is necessary for inter-system travel; a ship without one will be stuck in the system it was built in). Immobile ship types (Defense Platforms and Ion Cannons) have limited slots to reflect that they are immobile. Titans and Juggernauts have an additional slot for auras. The article on core components goes into detail on what options are available, what stats those options have, and any special mechanics related to the components.
All Ships have slots for Weapon components and Utility components. These slots can be left empty. What specific slots are available will change based on what Sections are used in the design (see below). Weapon component slots are at the top of the star background part of the UI, separated by section. Utility component slots are on the bottom, also separated by section. There are a great amount of options for these types of slots, so please reference the articles on each type for what can be fitted in the slots as well as statistics and mechanics.
## Sections
Each ship and station is made up of 1-3 sections, and each section may have its own design. Ship section designs vary based on where they are in the ship (bow, core, stern), while station section designs are all the same. Each section design has space for a variety of offensive and defensive modules. For example, one station section may be designed to carry a single large weapon or four small weapons. Changing sections is done by clicking the section name in the top-center of the Ship Designer UI, above the star background. Changing sections will reset all component slots to being empty.
To add an item to a module, click on the module (in the center part of the menu, identified by , , , , , , , , , , ) to see what items can be added.
The components that can be placed in , , , and weapon slots, as well as , , , , and slots, can be found on the Weapon components page. The components that can be placed in , , and utility slots, as well as slots, are found on the Utility components page.
Weapon slots trade at a fixed ratio, with the following being equivalent:
- 1×
- 2× or
- 4× or
- 8× or
The only exception is the Destroyer section Bow / Picket Ship, which lacks 1× or compared to the other sections.
**Corvette sections**
| Name | Weapon Slots | Utility Slots |
| Interceptor | Small 3 | Small 3 Auxiliary 1 |
| Picket Ship | Small 2 Point defense 1 | Small 3 Auxiliary 1 |
**Frigate sections**
| Name | Weapon Slots | Utility Slots |
| Missile Boat | Small 1 Guided 1 | Small 5 Auxiliary 2 |
**Destroyer sections**
Bow
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 1 | Small 6 |
| Gunship | Small 2 Medium 1 | Small 6 |
| Picket Ship | Small 2 Point defense 1 | Small 6 |
Stern
| Name | Weapon Slots | Utility Slots |
| Gunship | Medium 1 | Auxiliary 1 |
| Interceptor | Small 2 | Auxiliary 2 |
| Picket Ship | Point defense 2 | Auxiliary 1 |
**Cruiser sections**
Bow
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 1 | Medium 4 |
| Broadside | Medium 2 | Medium 4 |
| Torpedo | Small 2 Guided 1 | Medium 4 |
Core
| Name | Weapon Slots | Utility Slots |
| Artillery | Medium 1 Large 1 | Medium 4 |
| Broadside | Medium 3 | Medium 4 |
| Hangar | Point defense 2 Hangar 1 | Medium 4 |
| Torpedo | Small 2 Guided 2 | Medium 4 |
Stern
| Name | Weapon Slots | Utility Slots |
| Broadside | Medium 1 | Auxiliary 2 |
| Gunship | Small 2 | Auxiliary 3 |
**Battleship sections**
Bow
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 2 | Large 3 |
| Broadside | Small 2 Medium 1 Large 1 | Large 3 |
| Hangar | Medium 1 Point defense 2 Hangar 1 | Large 3 |
| Spinal Mount | Extra large 1 | Large 3 |
Core
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 3 | Large 3 |
| Broadside | Medium 2 Large 2 | Large 3 |
| Carrier | Small 2 Point defense 2 Hangar 2 | Large 3 |
| Hangar | Medium 4 Hangar 1 | Large 3 |
Stern
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 1 | Auxiliary 2 |
| Broadside | Medium 2 | Auxiliary 3 |
 **Titan sections**
Bow
| Name | Weapon Slots | Utility Slots |
| Titan Bow | Titan 1 | Large 6 |
Core
| Name | Weapon Slots | Utility Slots |
| Titan Core | Large 4 | Large 6 |
Stern
| Name | Weapon Slots | Utility Slots |
| Titan Stern | Large 2 | Auxiliary 3 |
 **Colossus sections**
| Name | Weapon Slots | Utility Slots |
| Colossus | World destroyer 1 | Large 6 |
 **Juggernaut sections**
| Name | Weapon Slots | Utility Slots |
| Juggernaut | Extra large 2 Hangar 6 Medium 5 | Large 21 Auxiliary 4 |
 **Menacing corvette sections**
| Name | Weapon Slots | Utility Slots |
| Brawler | Small 1 Medium 1 | Small 3 Auxiliary 2 |
| Interceptor | Small 3 | Small 3 Auxiliary 2 |
 **Menacing destroyer sections**
| Name | Weapon Slots | Utility Slots |
| Artillery | Large 1 Small 2 | Medium 3 Auxiliary 2 |
| Multirole | Medium 1 Guided 1 Small 1 Point defense 1 | Medium 3 Auxiliary 2 |
 **Menacing cruiser sections**
| Name | Weapon Slots | Utility Slots |
| Menacing Cruiser | Large 1 Medium 2 Small 2 | Medium 6 Auxiliary 2 |
 **Star-Eater sections**
| Name | Weapon Slots | Utility Slots |
| Star-Eater | World destroyer 1 Hangar 4 Large 3 Medium 9 Small 6 Point defense 6 | Large 20 Auxiliary 4 |
 **Nanite Swarmer sections**
| Name | Weapon Slots | Utility Slots |
| Carrier | Hangar 1 | Auxiliary 1 |
| Gunship | Medium 2 | Auxiliary 1 |
| Torpedo | Guided 2 | Auxiliary 1 |
| Screen | Point defense 4 | Auxiliary 1 |
 **Nanite Interdictor sections**
| Name | Weapon Slots | Utility Slots |
| Carrier | Large 1 Point defense 2 Hangar 4 | Large 3 Auxiliary 1 |
| Torpedo | Guided 5 Small 4 | Large 3 Auxiliary 1 |
 **Riddle escort sections**
| Name | Weapon Slots | Utility Slots |
| Artillery Frame | Small 4 Point defense 4 Large 2 | Medium 6 Auxiliary 2 |
| Torpedo Frame | Small 4 Point defense 4 Guided 3 | Medium 6 Auxiliary 2 |
 **Enigma battlecruiser sections**
| Name | Weapon Slots | Utility Slots |
| Artillery Frame | Extra large 2 Medium 4 Hangar 2 Large 2 | Large 8 Auxiliary 3 |
| Torpedo Frame | Extra large 2 Medium 4 Hangar 2 Guided 4 | Large 8 Auxiliary 3 |
 **Paradox titan sections**
| Name | Weapon Slots | Utility Slots |
| Paradox Titan | Titan 2 Hangar 4 Large 8 Medium 4 | Large 20 Auxiliary 4 |
 **Mauler sections**
| Name | Growth stage | Weapon Slots | Utility Slots |
| Swarm | Juvenile | Small 1 Guided 1 | Small 2 Auxiliary 1 |
| Mature | Small 2 Guided 1 | Small 4 Auxiliary 1 |
| Elder | Small 2 Guided 2 | Small 6 Auxiliary 2 |
| Picket | Juvenile | Point defense 1 Guided 1 | Small 2 Auxiliary 1 |
| Mature | Point defense 2 Guided 1 | Small 4 Auxiliary 1 |
| Elder | Point defense 2 Guided 2 | Small 6 Auxiliary 2 |
 **Weaver sections**
| Name | Growth stage | Weapon Slots | Utility Slots |
| Buffer | Juvenile | Medium 2 Point defense 2 | Small 6 Auxiliary 2 |
| Mature | Medium 3 Point defense 3 | Small 4 Medium 2 Auxiliary 2 |
| Elder | Medium 4 Point defense 4 | Small 2 Medium 4 Auxiliary 3 |
| Debuffer | Juvenile | Medium 2 Point defense 2 | Small 6 Auxiliary 2 |
| Mature | Medium 3 Point defense 3 | Small 4 Medium 2 Auxiliary 2 |
| Elder | Medium 4 Point defense 4 | Small 2 Medium 4 Auxiliary 3 |
 **Harbinger sections**
| Name | Growth stage | Weapon Slots | Utility Slots |
| Picket | Juvenile | Hangar 2 Point defense 4 | Medium 8 Auxiliary 2 |
| Mature | Hangar 3 Point defense 6 | Medium 3 Large 3 Auxiliary 2 |
| Elder | Hangar 4 Point defense 8 | Large 6 Auxiliary 3 |
| Artillery | Juvenile | Hangar 2 Guided 2 | Medium 8 Auxiliary 2 |
| Mature | Hangar 3 Guided 3 | Medium 3 Large 3 Auxiliary 2 |
| Elder | Hangar 4 Guided 4 | Large 6 Auxiliary 3 |
 **Stinger sections**
| Name | Growth stage | Weapon Slots | Utility Slots |
| Line | Juvenile | Medium 6 Large 3 | Large 5 Auxiliary 1 |
| Mature | Large 9 | Large 7 Auxiliary 2 |
| Elder | Large 12 | Large 9 Auxiliary 3 |
| Artillery | Juvenile | Extra large 2 Large 2 | Large 5 Auxiliary 1 |
| Mature | Extra large 3 Large 3 | Large 7 Auxiliary 2 |
| Elder | Extra large 4 Large 4 | Large 9 Auxiliary 3 |
 **Cipher Mauler sections**
| Name | Weapon Slots | Utility Slots |
| Ancient Mauler | Small 2 Point defense 2 Guided 4 | Small 8 Auxiliary 2 |
 **Quandary Weaver sections**
| Name | Weapon Slots | Utility Slots |
| Ancient Weaver | Medium 6 Point defense 6 | Small 2 Medium 4 Auxiliary 3 |
 **Maze Harbinger sections**
| Name | Weapon Slots | Utility Slots |
| Ancient Harbinger | Hangar 6 Guided 4 | Large 6 Auxiliary 3 |
 **Cryptic Stinger sections**
| Name | Weapon Slots | Utility Slots |
| Ancient Stinger | Titan 2 Extra large 4 Large 4 | Large 12 Auxiliary 3 |
**Defense platform sections**
Left
| Name | Weapon Slots | Utility Slots |
| Light | Small 4 | Medium 3 Auxiliary 1 |
| Medium | Medium 2 | Medium 3 Auxiliary 1 |
| Heavy | Large 1 | Medium 3 Auxiliary 1 |
| Point-Defense | Point defense 4 | Medium 3 Auxiliary 1 |
| Missile | Guided 2 | Medium 3 Auxiliary 1 |
| Hangar | Hangar 1 | Medium 3 Auxiliary 1 |
Right
| Name | Weapon Slots | Utility Slots |
| Light | Small 4 | Medium 3 Auxiliary 1 |
| Medium | Medium 2 | Medium 3 Auxiliary 1 |
| Heavy | Large 1 | Medium 3 Auxiliary 1 |
| Point-Defense | Point defense 4 | Medium 3 Auxiliary 1 |
| Missile | Guided 2 | Medium 3 Auxiliary 1 |
| Hangar | Hangar 1 | Medium 3 Auxiliary 1 |
 **Ion Cannon sections**
| Name | Weapon Slots | Utility Slots |
| Ion Cannon Core | Titan 1 | Large 6 Auxiliary 3 |
## Auto-design
Initially all ship designs are created and updated automatically, although this behavior can be disabled by the player. Auto-design will design ships that spread their defenses and damage types evenly. Auto-design can also be given a ship role to create more specialized designs.
| Ship Role | Ship Sizes |
| **Screen** | Corvette, Destroyer, Mauler, Nanite Swarmer, Defense Platform |
| **Brawler** | Corvette, Destroyer, Mauler, Deep Space Citadel |
| **Gunship** | Corvette, Destroyer, Cruiser, Battleship, Titan, Stinger, Nanite Swarmer, Defense Platform |
| **Artillery** | Corvette, Destroyer, Cruiser, Battleship, Titan, Harbinger, Stinger, Riddle Escort, Enigma Battlecruiser, Paradox Titan, Defense Platform, Deep Space Citadel, Juggernaut |
| **Siege** | Frigate, Cruiser, Riddle Escort, Enigma Battlecruiser, Nanite Swarmer, Nanite Interdictor |
| **Energy Torpedo** | Frigate, Cruiser, Riddle Escort, Enigma Battlecruiser, Nanite Interdictor, Defense Platform |
| **Carrier** | Cruiser, Battleship, Harbinger, Enigma Battlecruiser, Nanite Swarmer, Nanite Interdictor, Defense Platform, Deep Space Citadel, Juggernaut |
| **Support** | Weaver |
| **Suppressor** | Weaver |
| | |
| First Contact | Available only with the First Contact DLC enabled. |
If a cloaking device powerful enough to be mounted on a ship size is available, that ship will also have a stealth variant for its roles. The stealth variant will add a cloaking device and use only armor for defense unless this cloaking device is Dark Matter Cloaking Field Generator which will not completely nullify shields, and only accept psionic-related shields components with Psi-Phase Field Generator.


---

<!-- page: Core components | wiki version tag: 4.5 | potentially outdated: false | DLC: Apocalypse, BioGenesis, Federations, Grand Archive, The Machine Age -->
# Core components
On the right side of the designer, one can select options for different subsystems of the ship. Most of them are required and it is not possible to design a ship without some version of them, but few of them are optional, having the option to install no subsystem in its slot.
| | |
| Grand Archive | Available only with the Grand Archive DLC enabled. |
Space fauna designs can only use the starting core components until the matching bio-integration technology has been researched, at which point they can use all researched core components. Their components do not use power.
## Power generation
The power generation component provides power for the ship's other components, and a new ship design cannot be saved if it has negative power. Excess power slightly increases a ship's evasion, movement speed, and damage.
- Mechanical ships use reactors. They cost Alloys in construction and upkeep.
- Biological ships use metabolisms. They cost Food in construction and upkeep. They cost 3.5 times as much as reactors. Their output is increased by 25% if the ship reaches the Mature growth stage and by 50% if the ship reaches the Elder growth stage.
| Power source | Corvette / Frigate / Mauler / Swarmer | | Destroyer / Weaver | | Cruiser / Harbinger / Escort | | Battleship / Stinger | | Titan / Enigma Battlecruiser | | Defense platform | | Juggernaut / Star-Eater / Paradox Titan | | Colossus | Required technology |
| Cost | Power | Cost | Power | Cost | Power | Cost | Power | Cost | Power | Cost | Power | Cost | Power | Power |
| 1.pngShip part bio reactor 1 **Fission** | Alloys 10 | 75 | Alloys 20 | 140 | Alloys 40 | 280 | Alloys 80 | 550 | Alloys 160 | 1100 | Alloys 20 | 200 | Alloys 560 | 3850 | No | Tech fission power Fission Power |
| 2.pngShip part bio reactor 2 **Fusion** | Alloys 13 | 100 | Alloys 26 | 180 | Alloys 52 | 360 | Alloys 104 | 720 | Alloys 208 | 1450 | Alloys 26 | 260 | Alloys 730 | 5000 | No | Tech fusion power Fusion Power |
| 3.pngShip part bio reactor 3 **Cold Fusion** | Alloys 17 | 130 | Alloys 34 | 240 | Alloys 68 | 480 | Alloys 136 | 950 | Alloys 272 | 1900 | Alloys 34 | 340 | Alloys 950 | 6500 | No | Cold Fusion Power |
| 4.pngShip part bio reactor 4 **Antimatter** | Alloys 22 | 170 | Alloys 44 | 320 | Alloys 88 | 620 | Alloys 176 | 1250 | Alloys 352 | 2500 | Alloys 44 | 440 | Alloys 1230 | 8460 | No | Antimatter Power |
| 5.pngShip part bio reactor 5 **Zero-Point** | Alloys 28 | 220 | Alloys 56 | 430 | Alloys 112 | 800 | Alloys 224 | 1550 | Alloys 448 | 3200 | Alloys 56 | 575 | Alloys 1600 | 11000 | 10000 | Tech zero point power Zero Point Power |
| Ship part dark matter power core.pngShip part bio dark matter power core **Dark Matter** | Alloys 37 Dark matter 1 | 285 | Alloys 74 Dark matter 2 | 550 | Alloys 148 Dark matter 4 | 1030 | Alloys 296 Dark matter 8 | 2000 | Alloys 592 Dark matter 16 | 4200 | Alloys 74 Dark matter 4 | 750 | Alloys 2080 Dark matter 32 | 14300 | 10000 | Dark Matter Power |
## FTL
The FTL component is optional, but without one the ship is incapable of moving between systems. They cannot be reverse-engineered from ship debris.
- Mechanical ships use drives. They cost Alloys in construction and upkeep.
- Biological ships use bio-fields. They cost Food in construction and upkeep. They cost 3.5 times as much as drives.
- Space fauna use bio-drives. They cost Food if the cloned space fauna is Tiyanki or Space Amoeba, Minerals if the clone space fauna is Crystalline Entity or Cutholoid, and both at half cost if the cloned space fauna is Voidworm. They cost quadruple as much as drives.
Tactical jumps allow the ship to make a direct jump within a limited range, indicated by a yellow dotted circle. Initiate a jump by selecting the fleet, clicking the "Initiate Jump" button and left-clicking the target. After jumping the fleet spends 200 days recharging, during which time it suffers −50% sublight speed and weapons damage.
| FTL | Alloys Cost | Power | Mod ship disengagement Disengagement Opportunities | Hyper jump | Fleet action button jump Tactical jump | Required technology | Crisis date |
| Ship part subspace drive **Subspace** | 5 | 5 | 0 | No | Yes −25% Cooldown −50% Range | Tech subspace drive Subspace Drive | regular |
| 1.pngShip part bio hyper drive 1.pngShip part warp drive 1 **Hyper I** | 5 | 10 | 1 | Yes | No | 1 Hyperspace Travel | regular |
| 2.pngShip part bio hyper drive 2.pngShip part warp drive 2 **Hyper II** | 10 | 15 | 1 | Yes −25% Charge time | No | 2 Hyperlane Breach Points | regular |
| 3.pngShip part bio hyper drive 3.pngShip part subspace drive BIO **Hyper III** | 15 | 20 | 1 | Yes −50% Charge time | No | 3 Hyperspace Slipstreams | regular |
| 1.pngShip part bio jump drive 1.pngShip part jump drive 1 BIO **Jump** | 20 | 30 | 1 | Yes −70% Charge time | Yes | 1 Jump Drive | 25 years earlier |
| 1.pngShip part bio psi jump drive 1.pngShip part psi jump drive 1 BIO **Psi Jump** | 20 | 30 | 2 | Yes −80% Charge time | Yes +50% Range | 1 Psi Jump Drives | 25 years earlier |
## Computer system
This component predominantly improves fire-rate as well as various combat stats depending on behavior type.
- Mechanical ships use combat computers. They cost Alloys in construction and upkeep.
- Biological ships use neural implants. They cost Food in construction and upkeep. They cost 3.5 times as much as combat computers.
- Space fauna use neurochips. They cost Food if the cloned space fauna is Tiyanki or Space Amoeba, Minerals if the clone space fauna is Crystalline Entity or Cutholoid, and both at half cost if the cloned space fauna is Voidworm. They have the same cost as combat computers.
When in combat, every military ship will advance to within a certain distance of its target and fire its weapons. The engagement range is determined by the ship's designated role and the effective range of the ship's weapons. Weapon range modifiers will also increase this range. Ships that have similar roles will typically cluster together, stay in formation with each other and attack in groups.
- **Swarm:** The ship will charge straight at enemies and try to deal as much damage as possible from the range of their shortest range weapon.
- **Siege:** The ship will charge straight at enemies in strafing runs intended to use against large opponents.
- **Picket:** The ship will advance to medium range and attempt to intercept incoming enemies.
- **Line:** The ship will hold advance to medium range and hold formation.
- **Artillery:** The ship will stay at maximum range, firing its longest range weapons on the target.
- **Carrier:** The ship will stay at the maximum engagement range of its hangars.
- **Platform:** The defensive platform will remain stationary and fire at any enemies in range.
- **Colossus:** The ship will ignore any attackers and carry on with its current task.
| Level | Alloys | Power | Effects | | | | | | | | |
| Swarm | Siege | Picket | Line | Artillery | Carrier | Platform | Starbase | Colossus |
| Ship part computer default Basic | 0 | 0 | Default for corvette Default for mauler | Default for frigate | Default for destroyer | Default for cruiser Default for riddle escort Default for star-eater Default for paladin ship | Default for battleship Default for stinger Default for titan Default for paradox titan | Default for harbinger Default for juggernaut Default for enigma battlecruiser | | - +5% Fire rate - Tracking +10 Tracking | Only option |
| Specialized Combat Computers Specialized | 5 | 10 | - +5% Fire rate - Evasion +5% Evasion | - Damage +5% Explosive weapons damage - Damage +50% Damage vs starbases - +50% Bombardment damage | - +5% Fire rate - Tracking +10 Tracking | - +5% Fire rate - +5% Chance to hit | - +5% Fire rate - +5% Weapons range | - Mod ship damage mult+25% Engagement range | - +25% Fire rate - Tracking +15 Tracking | - +10% Fire rate - Tracking +20 Tracking | No |
| Extended Combat Algorithms Advanced | 10 | 15 | - +10% Fire rate - Evasion +10% Evasion | - Damage +10% Explosive weapons damage - Damage +65% Damage vs starbases - +65% Bombardment damage | - +10% Fire rate - Tracking +20 Tracking | - +10% Fire rate - +10% Chance to hit | - +10% Fire rate - +10% Weapons range | - +50% Engagement range | - +30% Fire rate - Tracking +20 Tracking | - +15% Fire rate - Tracking +30 Tracking | No |
| Sapient Combat Simulations Sapient Autonomous Ship Intellects Autonomous | 20 | 25 | - +15% Fire rate - Evasion +25% Evasion | - Damage +15% Explosive weapons damage - Damage +80% Damage vs starbases - +80% Bombardment damage - Evasion +10% Evasion | - +15% Fire rate - Tracking +30 Tracking - Evasion +10% Evasion | - +20% Fire rate - +20% Chance to hit | - +20% Fire rate - +20% Weapons range | +100% Engagement range | - +35% Fire rate - Tracking +25 Tracking - +10% Chance to hit | No | No |
| Tech precognition interface Precognitive | 20 | 25 | - +15% Fire rate - Evasion +15% Evasion - +20% Sublight speed | - Damage +15% Explosive weapons damage - Damage +80% Damage vs starbases - +80% Bombardment damage - Tracking +10 Tracking | - +20% Fire rate - Tracking +40 Tracking | - +15% Fire rate - +15% Chance to hit - Tracking +10 Tracking | - +15% Fire rate - +15% Weapons range - Tracking +10 Tracking | - +75% Engagement range - Tracking +10 Tracking | - +35% Fire rate - Tracking +35 Tracking | No | No |
| Allowed ship types | | | Corvette - BioGenesis Mauler - The Machine Age Nanite swarmer - Grand Archive Space fauna | - Frigate - Cruiser - The Machine Age Riddle Escort - The Machine Age Nanite swarmer - The Machine Age Nanite interdictor - Grand Archive Space fauna | - Corvette - Destroyer - Cruiser - BioGenesis Mauler - The Machine Age Riddle escort - The Machine Age Nanite swarmer - Grand Archive Space fauna | - Destroyer - Cruiser - Battleship - BioGenesis Stinger - Nemesis Star-eater - The Machine Age Riddle escort - The Machine Age Enigma battlecruiser - Grand Archive Space fauna - Nomads Paladin ship | - Corvette - Frigate - Destroyer - Cruiser - Battleship - BioGenesis Harbinger - BioGenesis Stinger - Apocalypse Titan - Federations Juggernaut - Nemesis Star-eater - The Machine Age Riddle escort - The Machine Age Enigma battlecruiser - The Machine Age Paradox titan - The Machine Age Nanite interdictor - Grand Archive Space fauna | - Cruiser - Battleship - BioGenesis Harbinger - Federations Juggernaut - Nemesis Star-eater - The Machine Age Enigma battlecruiser - The Machine Age Paradox titan - The Machine Age Nanite swarmer - The Machine Age Nanite interdictor - Grand Archive Space fauna | - Defense platform - Apocalypse Ion Cannon | - Starbase - Overlord Orbital Ring - BioGenesis Citadel | Apocalypse Colossus |
### Weaver Neural Implants
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Weavers use special neural implants. They have two designated role: Supressor or Support.
| Level | Food | Power | Effects | | | | | | | | |
| Supressor | Support |
| Ship part neurochips default Basic | 0 | 0 | | |
| Specialized Combat Computers Specialized | 17.5 | 10 | - +5% Supressor Weapon Fire rate - +5% Chance to hit | - +5% Support Weapon Fire rate - Evasion +5% Evasion |
| Extended Combat Algorithms Advanced | 35 | 15 | - +10% Supressor Weapon Fire rate - +10% Chance to hit | - +10% Support Weapon Fire rate - Evasion +10% Evasion |
| Sapient Combat Simulations Sapient Autonomous Ship Intellects Autonomous | 70 | 25 | - +20% Supressor Weapon Fire rate - +20% Chance to hit | - +20% Support Weapon Fire rate - Evasion +20% Evasion |
| Tech precognition interface Precognitive | 70 | 25 | - +15% Supressor Weapon Fire rate - +15% Chance to hit - Tracking +10 Tracking | - +15% Support Weapon Fire rate - Evasion +15% Evasion - +20% Sublight speed |
## Propulsion
The propulsion component determines how fast the ship moves within a star system and increase its chance to evade weapons fire.
- Mechanical ships use thrusters. They cost Alloys in construction and upkeep.
- Biological ships use stellar motor organs. They cost Food in construction and upkeep. They cost 3.5 times as much as thrusters.
- Space fauna use bio thrusters. They cost Food if the cloned space fauna is Tiyanki or Space Amoeba, Minerals if the clone space fauna is Crystalline Entity or Cutholoid, and both at half cost if the cloned space fauna is Voidworm. They cost quadruple as much as thrusters except starting bio thrusters which cost nothing, and Dark Matter bio thrusters cost fewer Dark Matter than Artificial counterpart.
| Propulsion | Cost | | | | | | Power | | | | | | Evasion Chance | | | | | | Mod ship speed mult Sublight Speed |
| Corvette | Destroyer | Cruiser | Battleship | Titan | Colossal ships | Corvette | Destroyer | Cruiser | Battleship | Titan | Colossal ships | Corvette | Destroyer | Cruiser | Battleship | Titan | Colossal ships |
| 1.pngShip part bioship thruster 1.pngShip part bio thruster 1 **Chemical** | Alloys 3 | Alloys 6 | Alloys 12 | Alloys 24 | Alloys 48 | Alloys 60 | 10 | 20 | 40 | 80 | 160 | 200 | | | | | | | |
| 2.pngShip part bioship thruster 2.pngShip part bio thruster 2 **Ion** | Alloys 6 | Alloys 12 | Alloys 24 | Alloys 48 | Alloys 96 | Alloys 120 | 15 | 30 | 60 | 120 | 240 | 300 | +5 | +4 | +3 | +2 | +1 | | +25% |
| 3.pngShip part bioship thruster 3.pngShip part bio thruster 3 **Plasma** | Alloys 9 | Alloys 18 | Alloys 36 | Alloys 72 | Alloys 144 | Alloys 180 | 20 | 40 | 80 | 160 | 320 | 400 | +10 | +8 | +6 | +4 | +2 | | +50% |
| 4.pngShip part bioship thruster 4.pngShip part bio thruster 4 **Impulse** | Alloys 12 | Alloys 24 | Alloys 48 | Alloys 96 | Alloys 192 | Alloys 240 | 25 | 50 | 100 | 200 | 400 | 500 | +15 | +12 | +9 | +6 | +3 | | +75% |
| 5.pngShip part bioship thruster 5.pngShip part bio thruster 5 **Dark Matter** | Alloys 12 Dark matter 1 | Alloys 24 Dark matter 2 | Alloys 48 Dark matter 4 | Alloys 96 Dark matter 8 | Alloys 192 Dark matter 16 | Alloys 300 Dark matter 32 | 30 | 60 | 120 | 240 | 480 | 600 | +20 | +16 | +12 | +8 | +4 | | +125% |
## Sensors
The sensors components determines the ship's detection range on the galaxy map. They also increase tracking of all weapon components.
- Mechanical ships use sensors. They cost Alloys in construction and upkeep.
- Biological ships use radiosensors. They cost Food in construction and upkeep. They cost 3.5 times as much as sensors.
- Space fauna use sensory organs. They cost Food if the cloned space fauna is Tiyanki or Space Amoeba, Minerals if the clone space fauna is Crystalline Entity or Cutholoid, and both at half cost if the cloned space fauna is Voidworm. They cost quadruple as much as sensors.
| Sensors | Alloys Cost | Power | Tracking | Mod planet sensor range mult Sensor range | Mod planet hyperlane range Hyperlane detection range | Requirements |
| 1.pngShip part bioship sensor 1.pngShip part bio sensor 1 **Radar** | 2 | 5 | | 1 | 2 | |
| 2.pngShip part bioship sensor 2.pngShip part bio sensor 2 **Gravitic** | 4 | 10 | +5 | 2 | 3 | Gravitic Sensors |
| 3.pngShip part bioship sensor 3.pngShip part bio sensor 3 **Subspace** | 6 | 15 | +10 | 3 | 4 | Subspace Sensors |
| 4.pngShip part bioship sensor 4.pngShip part bio sensor 4 **Tachyon** | 8 | 20 | +15 | 4 | 5 | 4 Tachyon Sensors |
| 4 **Seer-Pattern** | | 25 | | 9 | 11 | The Pattern Maker |
## Field emitters
All field emitter components apply either a buff to allied ships (own, subjects, federation members and war time allies) or a debuff to all enemy ships that are in the system. Multiple instances of the same field emitter effect do not stack.
| Field emitter | Ship | Target | Effects |
| Ship part aura snare FTL Inhibitor | - Starbase (Starport and above) - BioGenesis Deep Space Citadel | Hostiles | - +100% Emergency FTL Jump Cooldown - FTL magnet Enemy ships can only leave the system via the hyperlane they arrived through |
| Ship part offspring aura Offspring Oversight | Overlord Offspring ships | Allies | - +55% Accuracy - +55% Evasion - +55% Ship Fire Rate - +55% Sublight Speed - BioGenesis +2 Growth Progress Rate if Biological Shipset (self only) |
| Ship part aura battlefield repairs Bulwark Battlefield Repairs | Overlord Battlewright construction ship | Allies | +0.25% Daily Hull Regen |
| Ship part aura snare Electromagnetic Disruptor | Overlord Arctrellis science ship | Hostiles | - Only applies to ships if they're owned by an empire using a Sapient Combat Simulations Sapient or Autonomous Ship Intellects Autonomous combat computer or Machine founder species - −25% Accuracy - −25% Ship Fire Rate - −25% Sublight Speed |
| Ship part paladin crest Paladin Crest | Nomads Paladin ship | Allies | - +30% Ship Fire Rate - −15% Ship Upkeep |
### Titan field emitters
| | |
| Apocalypse.pngThe Machine Age.pngBioGenesis | Available only with the Apocalypse, The Machine Age, *or* BioGenesis DLC enabled. |
Titan field emitter components can only be installed on titan and paradox titan ships and tier 3 deep space citadels. Arkships can gain them via aura emitter systems too but those still require one of the aforementioned ships.
| Field emitter | Effects |
| Quantum Destabilizer | −10% Hostiles Fire Rate |
| Shield Dampener | −20% Hostiles Shield Hit Points |
| Ship part aura snare Subspace Snare | - +100% Hostiles Emergency FTL Jump Cooldown - −20% Hostiles Combat Disengagement Chance |
| Ship part aura inspiring presence Inspiring Presence | +5% Fire Rate for titan's fleet or citadel and its defense platforms |
| Nanobot Cloud | - +5% Daily Hull Regen for titan's fleet or citadel and its defense platforms - +15% Daily Armor Regen for titan's fleet or citadel and its defense platforms |
| Ship part aura targeting grid Targeting Grid | +10 Tracking for titan's fleet or citadel and its defense platforms |
| Ship part aura detection scrambler Ancient Target Scrambler | +5% Evasion Chance for titan's fleet or citadel and its defense platforms |
### Juggernaut field emitters
| | |
| FederationsBioGenesis | Available only with the Federations *or* BioGenesis DLC enabled. |
Juggernaut field emitter components can only be installed on juggernauts and tier 3 deep space citadels. Arkships can gain them via aura emitter systems too but those still require one of the aforementioned ships.
| Field emitter | Effects |
| Ship part aura pd penetration ECM Emitters | - −30% Hostiles Point Defense Damage - −30% Hostiles Point Defense Firing Rate |
| Ship part aura bombardment Munitions Plant | Damage +30% Allied Orbital Bombardment Damage |
| Ship part aura strike craft Strike Command | - +20% Allied Strike Craft Damage - +20% Allied Strike Craft Speed |
| Ship part aura hyperlane Subspace Amplifier | - −40% Allied Hyper Jump Charge Time - −40% Allied Hyper Jump Cooldown - −40% Allied Jump Drive Cooldown |
| Ship part aura range Target Acquisition Array | +40% Ship Weapons Range |
### Deep Space Citadel field emitters
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Deep Space Citadel field emitter components can only be installed on deep space citadels.
| Field emitter | Effects |
| **Cognition Scrambler** | Damage −25% Hostiles Strike Craft Damage |
| **Micro-Singularity Destabilizer** | Damage −25% Hostiles Kinetic Weapon Damage |
| **Multi-Target Generators** | Damage −25% Hostiles Explosive Weapon Damage |
| **Anti-Polaron Emitter** | Damage −25% Hostiles Energy Weapon Damage |
## Supplementary organs
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Supplementary organs are components available to biological ships once that ship's development technology has been researched.
| Supplementary organ | Growth stage | Effects | Cost | | | |
| Mauler | Weaver | Harbinger | Stinger |
| **Juvenile Growth Gland** | Juvenile | Time +1 Growth Progress Rate | Food 21 | Food 43 | Food 86 | Food 171 |
| **Accelerated Juvenile Growth Gland** | Juvenile | Time +2 Growth Progress Rate | Food 21 Exotic gases 0.5 | Food 43 Exotic gases 0.5 | Food 86 Exotic gases 0.5 | Food 171 Exotic gases 0.5 |
| **Mature Growth Gland** | Mature | Time +1 Growth Progress Rate | Food 43 | Food 143 | Food 171 | Food 342 |
### Mauler supplementary organs
Mauler supplementary organs cost 16 Food. Tier 1 components require 5 power while tier 2 components require 10 power.
| Supplementary organ | Effects | Cost |
| **Corrosive Fluids** | - +5% Mandible Weapon Damage - Damage +5% Armor Damage | |
| **Caustic Fluids** | - +10% Mandible Weapon Damage - Damage +10% Armor Damage | Exotic gases 0.5 |
| **Metabolic Recycler** | - +5% Sublight Speed - Evasion +2% Evasion Chance | |
| **Energetic Recycler** | - +10% Sublight Speed - Evasion +5% Evasion Chance | Volatile motes 0.5 |
### Weaver supplementary organs
Weaver supplementary organs cost 16 Food. Tier 1 components require 5 power while tier 2 components require 10 power.
| Supplementary organ | Effects | Cost |
| **Developmental Pheromones** | - Time +1 Growth Progress Rate for Biological Ships in fleet - +50% Upkeep for Biological Ships in fleet | |
| **Exotic Developmental Pheromones** | - Time +2 Growth Progress Rate for Biological Ships in fleet - +100% Upkeep for Biological Ships in fleet | Exotic gases 0.5 |
| **Basic Symbiotic Amplifier** | - +5% Support Weapon Fire Rate - +5% Suppressor Weapon Fire Rate - Damage +5% Ship Weapons Range | |
| **Upgraded Symbiotic Amplifier** | - +10% Support Weapon Fire Rate - +10% Suppressor Weapon Fire Rate - Damage +10% Ship Weapons Range | Volatile motes 0.5 |
### Harbinger supplementary organs
Harbinger supplementary organs cost 16 Food. Tier 1 components require 5 power while tier 2 components require 10 power.
| Supplementary organ | Effects | Cost |
| **Chitin Growth Regulators** | - Damage +5% Ship Engagement Range - Armor +5 Strike Craft Armor | |
| **Crystalline Growth Regulators** | - Damage +10% Ship Engagement Range - Armor +10 Strike Craft Armor | Rare crystals 0.5 |
| **Incubation Matrix** | - Damage +5% Ship Engagement Range - Time −5% Strike Craft Cooldown | |
| **Rapid Incubation Matrix** | - Damage +10% Ship Engagement Range - Time −10% Strike Craft Cooldown | Exotic gases 0.5 |
### Stinger supplementary organs
Stinger supplementary organs cost 16 Food. Tier 1 components require 5 power while tier 2 components require 10 power.
| Supplementary organ | Effects | Cost |
| **Rangefinder Cluster** | - Tracking +5 Tracking - Damage +5% Ship Weapons Range | |
| **Improved Rangefinder Cluster** | - Tracking +10 Tracking - Damage +10% Ship Weapons Range | Rare crystals 0.5 |
| **Heat Exhaust Spiracles** | - Tracking +5 Tracking - +5% Ship Fire Rate | |
| **Volatile Spiracles** | - Tracking +10 Tracking - +10% Ship Fire Rate | Volatile motes 0.5 |


---

<!-- page: Utility components | wiki version tag: 4.4 | potentially outdated: true | DLC: First Contact, Grand Archive -->
# Utility components
Utility components are devices that can be installed on military ships to enhance their defensive capabilities and thus increase their survivability in combat against enemies. They are unlocked by researching or obtaining the technology with the same name. Utility components have the same costs for both mechanical and biological ships but their upkeep is changed accordingly.
## Defenses
 Small, Medium, and large utility components increase the durability of a ship by providing extra hit points. These come in three forms: shields, armor, and hull.
### Shields
Shields form the first layer of hit points of a ship. They are effective against energy weapons but vulnerable to kinetic weapons and penetrated by guided weapons and strike craft. Shields regenerate but also consume power.
Tabber requires Javascript to function.
| Component | Small | | Medium | | Large | | Reverse-engineerable | Notes |
| Cost | Effects | Cost | Effects | Cost | Effects |
| **Deflectors** | Alloys 5 Power 15 | Shield 100 Shield Points Shield 0.5 Shield Regen | Alloys 13 Power 30 | Shield 300 Shield Points Shield 1.5 Shield Regen | Alloys 33 Power 60 | Shield 900 Shield Points Shield 4.5 Shield Regen | Yes | |
| **Improved Deflectors** | Alloys 8 Power 20 | Shield 125 Shield Points Shield 0.6 Shield Regen Shield 1% Shield Hardening | Alloys 20 Power 40 | Shield 375 Shield Points Shield 1.8 Shield Regen Shield 1% Shield Hardening | Alloys 50 Power 80 | Shield 1125 Shield Points Shield 5.6 Shield Regen Shield 1% Shield Hardening | Yes | |
| **Shields** | Alloys 12 Power 25 | Shield 160 Shield Points Shield 0.8 Shield Regen Shield 2% Shield Hardening | Alloys 30 Power 50 | Shield 480 Shield Points Shield 2.4 Shield Regen Shield 2% Shield Hardening | Alloys 75 Power 100 | Shield 1440 Shield Points Shield 7.2 Shield Regen Shield 2% Shield Hardening | Yes | |
| **Advanced Shields** | Alloys 12 Exotic gases 0.25 Power 35 | Shield 205 Shield Points Shield 1 Shield Regen Shield 3% Shield Hardening | Alloys 30 Exotic gases 0.5 Power 70 | Shield 615 Shield Points Shield 3 Shield Regen Shield 3% Shield Hardening | Alloys 75 Exotic gases 1 Power 140 | Shield 1845 Shield Points Shield 9.2 Shield Regen Shield 3% Shield Hardening | Yes | |
| **Hyper Shields** | Alloys 18 Exotic gases 0.33 Power 45 | Shield 260 Shield Points Shield 1.3 Shield Regen Shield 4% Shield Hardening | Alloys 45 Exotic gases 0.66 Power 90 | Shield 780 Shield Points Shield 3.9 Shield Regen Shield 4% Shield Hardening | Alloys 113 Exotic gases 1.33 Power 180 | Shield 2340 Shield Points Shield 11.7 Shield Regen Shield 4% Shield Hardening | Yes | |
| **Dark Matter Deflectors** | Alloys 27 Dark matter 0.25 Power 55 | Shield 325 Shield Points Shield 1.6 Shield Regen Shield 5% Shield Hardening | Alloys 68 Dark matter 0.5 Power 110 | Shield 975 Shield Points Shield 4 Shield Regen Shield 5% Shield Hardening | Alloys 170 Dark matter 1 Power 220 | Shield 2925 Shield Points Shield 8.1 Shield Regen Shield 5% Shield Hardening | Yes | - Can only be acquired through reverse-engineering Fallen Empire or Awakened Empire ships, Cosmogenesis crisis progression, or Agenda dark matter breakthrough Dark Matter Breakthrough agenda |
| **Psionic Shields** | Alloys 41 Zro 0.11 Power 60 | Shield 400 Shield Points Shield 2 Shield Regen Shield 5% Shield Hardening | Alloys 103 Zro 0.22 Power 120 | Shield 1200 Shield Points Shield 6 Shield Regen Shield 5% Shield Hardening | Alloys 258 Zro 0.33 Power 240 | Shield 3600 Shield Points Shield 18 Shield Regen Shield 5% Shield Hardening | No | - Can only be acquired as a psionically ascended empire through Shroud events - If the ship has a Ship part cloak psi Psi-Phase Field Generator cloaking does not nullify shields |
| **Psionic Barrier** | Alloys 8 | Shield 125 Shield Points Shield 1.3 Shield Regen Shield 5% Shield Hardening | Alloys 20 | Shield 375 Shield Points Shield 3.9 Shield Regen Shield 5% Shield Hardening | Alloys 50 | Shield 1125 Shield Points Shield 11.7 Shield Regen Shield 5% Shield Hardening | No | - Can only be acquired via The Doorway event - If the ship has a Ship part cloak psi Psi-Phase Field Generator cloaking does not nullify shields |
| **Suspension Field** | Alloys 18 Minor artifacts 8 Power 45 | Shield 160 Shield Points Shield 1.6 Shield Regen Shield 15% Shield Hardening | Alloys 45 Minor artifacts 20 Power 90 | Shield 480 Shield Points Shield 4 Shield Regen Shield 15% Shield Hardening | Alloys 113 Minor artifacts 50 Power 180 | Shield 1440 Shield Points Shield 8.1 Shield Regen Shield 15% Shield Hardening | Yes | - The Archaeo-Engineers ascension perk increases shield hit points by ~40% (on average)[[1]](#cite_note-:0-1) |
| Component | Small | | Medium | | Large | | Reverse-engineerable | Notes |
| Cost | Effects | Cost | Effects | Cost | Effects |
| **Deflector Musculature** | Alloys 5 Power 15 | Shield 80 Shield Points Shield 1 Shield Regen | Alloys 13 Power 30 | Shield 240 Shield Points Shield 3 Shield Regen | Alloys 33 Power 60 | Shield 720 Shield Points Shield 9 Shield Regen | Yes | |
| **Improved Deflector Musculature** | Alloys 8 Power 20 | Shield 100 Shield Points Shield 1.2 Shield Regen Shield 1% Shield Hardening | Alloys 20 Power 40 | Shield 300 Shield Points Shield 3.7 Shield Regen Shield 1% Shield Hardening | Alloys 50 Power 80 | Shield 900 Shield Points Shield 11.2 Shield Regen Shield 1% Shield Hardening | Yes | |
| **Shielded Musculature** | Alloys 12 Power 25 | Shield 128 Shield Points Shield 1.6 Shield Regen Shield 2% Shield Hardening | Alloys 30 Power 50 | Shield 384 Shield Points Shield 4.8 Shield Regen Shield 2% Shield Hardening | Alloys 75 Power 100 | Shield 1152 Shield Points Shield 14.4 Shield Regen Shield 2% Shield Hardening | Yes | |
| **Advanced Shielded Musculature** | Alloys 12 Exotic gases 0.25 Power 35 | Shield 164 Shield Points Shield 2 Shield Regen Shield 3% Shield Hardening | Alloys 30 Exotic gases 0.5 Power 70 | Shield 492 Shield Points Shield 6.1 Shield Regen Shield 3% Shield Hardening | Alloys 75 Exotic gases 1 Power 140 | Shield 1476 Shield Points Shield 18.4 Shield Regen Shield 3% Shield Hardening | Yes | |
| **Hyper Shielded Musculature** | Alloys 18 Exotic gases 0.33 Power 45 | Shield 206 Shield Points Shield 2.6 Shield Regen Shield 4% Shield Hardening | Alloys 45 Exotic gases 0.66 Power 90 | Shield 624 Shield Points Shield 7.8 Shield Regen Shield 4% Shield Hardening | Alloys 113 Exotic gases 1.33 Power 180 | Shield 1872 Shield Points Shield 23.4 Shield Regen Shield 4% Shield Hardening | Yes | |
| **Dark Matter-Infused Musculature** | Alloys 27 Dark matter 0.25 Power 55 | Shield 260 Shield Points Shield 3.2 Shield Regen Shield 5% Shield Hardening | Alloys 68 Dark matter 0.5 Power 110 | Shield 780 Shield Points Shield 9.7 Shield Regen Shield 5% Shield Hardening | Alloys 170 Dark matter 1 Power 220 | Shield 2340 Shield Points Shield 29.2 Shield Regen Shield 5% Shield Hardening | Yes | - Can only be acquired through reverse-engineering Fallen Empire or Awakened Empire ships, Cosmogenesis crisis progression, or Agenda dark matter breakthrough Dark Matter Breakthrough agenda |
| **Zro-Infused Musculature** | Alloys 41 Zro 0.11 Power 60 | Shield 320 Shield Points Shield 4 Shield Regen Shield 5% Shield Hardening | Alloys 103 Zro 0.22 Power 120 | Shield 960 Shield Points Shield 12 Shield Regen Shield 5% Shield Hardening | Alloys 258 Zro 0.33 Power 240 | Shield 2880 Shield Points Shield 36 Shield Regen Shield 5% Shield Hardening | No | - Can only be acquired as a psionically ascended empire through Shroud events - If the ship has a Ship part cloak psi Psi-Phase Field Generator cloaking does not nullify shields |
| **Psi-Resonant Tissue** | Alloys 8 | Shield 100 Shield Points Shield 2.6 Shield Regen Shield 5% Shield Hardening | Alloys 20 | Shield 300 Shield Points Shield 7.8 Shield Regen Shield 5% Shield Hardening | Alloys 50 | Shield 900 Shield Points Shield 23.4 Shield Regen Shield 5% Shield Hardening | No | - Can only be acquired via The Doorway event - If the ship has a Ship part cloak psi Psi-Phase Field Generator cloaking does not nullify shields |
| **Suspension Field Tissue** | Alloys 18 Minor artifacts 8 Power 45 | Shield 128 Shield Points Shield 3.2 Shield Regen Shield 15% Shield Hardening Mod ship hull regen 0.16 Armor Regen | Alloys 45 Minor artifacts 20 Power 90 | Shield 384 Shield Points Shield 9.7 Shield Regen Shield 15% Shield Hardening Mod ship hull regen 0.48 Armor Regen | Alloys 113 Minor artifacts 50 Power 180 | Shield 1152 Shield Points Shield 29.2 Shield Regen Shield 15% Shield Hardening Mod ship hull regen 1.44 Armor Regen | Yes | - The Archaeo-Engineers ascension perk increases shield hit points by ~40% (on average)[[1]](#cite_note-:0-1) - Armor regeneration only applies when below 50% armor points |
### Armor
Armor forms the second layer of hit points of a ship. They are effective against kinetic weapons but vulnerable to energy weapons. Compared to shields, armor does not regenerate but has around 33% more hit points when tiers are equal.
civic unlock regenerative versions of their standard armor components. They cost Living Metal instead of Alloys, equal to twice their original cost, but their upkeep is still paid in Alloys. These components have the same stats but also provide +2% Energy Weapons Fire Rate and provides regeneration the following way:
- If the ship is mechanical it regenerates 0.01% of its Hull and Armor daily during combat, and 0.05% of its Hull and Armor daily outside of combat, for each regenerative armor component.
- If the ship is biological, regenerative armor component offers 1.6x the daily armor regen compared to standard armor of the same size and tier and armor regeneration does not stop when ships goes above 50% armor.
Tabber requires Javascript to function.
| Component | Small | | Medium | | Large | | Notes |
| Cost | Effects | Cost | Effects | Cost | Effects |
| 1.pngShip part lm armor 1 **Nanocomposite Armor** | Alloys 5 | Armor 100 Armor Points | Alloys 13 | Armor 300 Armor Points | Alloys 33 | Armor 900 Armor Points | |
| 2.pngShip part lm armor 2 **Ceramo Armor** | Alloys 8 | Armor 125 Armor Points Armor 1% Armor Hardening | Alloys 20 | Armor 375 Armor Points Armor 1% Armor Hardening | Alloys 50 | Armor 1125 Armor Points Armor 1% Armor Hardening | |
| 3.pngShip part lm armor 3 **Plasteel Armor** | Alloys 12 | Armor 160 Armor Points Armor 2% Armor Hardening | Alloys 35 | Armor 480 Armor Points Armor 2% Armor Hardening | Alloys 75 | Armor 1440 Armor Points Armor 2% Armor Hardening | |
| 4.pngShip part lm armor 4**Durasteel Armor** | Alloys 18 | Armor 205 Armor Points Armor 3% Armor Hardening | Alloys 45 | Armor 615 Armor Points Armor 3% Armor Hardening | Alloys 113 | Armor 1845 Armor Points Armor 3% Armor Hardening | |
| 5.pngShip part lm armor 5 **Neutronium Armor** | Alloys 27 | Armor 260 Armor Points Armor 4% Armor Hardening | Alloys 68 | Armor 780 Armor Points Armor 4% Armor Hardening | Alloys 170 | Armor 2340 Armor Points Armor 4% Armor Hardening | |
| Ship part dragon armor **Dragonscale Armor** | Alloys 41 | Armor 325 Armor Points Armor 5% Armor Hardening | Alloys 103 | Armor 975 Armor Points Armor 5% Armor Hardening | Alloys 258 | Armor 2925 Armor Points Armor 5% Armor Hardening | - Can only be acquired by defeating a Ether Drake or Sky Dragon, as a gift from Cetana, or from Cosmogenesis crisis progression |
| Ship part archaeo armor **Ancient Pulse Armor** | Alloys 35 Minor artifacts 8 Power 25 | Armor 160 Armor Points Shield 100 Shield Points Armor 5% Armor Hardening Shield 0.8 Shield Regen | Alloys 88 Minor artifacts 20 Power 50 | Armor 480 Armor Points Shield 300 Shield Points Armor 5% Armor Hardening Shield 2.4 Shield Regen | Alloys 220 Minor artifacts 50 Power 100 | Armor 1440 Armor Points Shield 900 Shield Points Armor 5% Armor Hardening Shield 7.2 Shield Regen | - The Archaeo-Engineers ascension perk increases shield hit points by ~62.5% (on average)[[1]](#cite_note-:0-1) |
| Component | Small | | Medium | | Large | | Notes |
| Cost | Effects | Cost | Effects | Cost | Effects |
| 1.pngShip part bio lm armor 1 **Nanocomposite Carapace/Ferrodermis** | Alloys 5 | Armor 80 Armor Points Health 8 Hull Points Mod ship hull regen 0.1 Armor Regen up to 50% | Alloys 13 | Armor 240 Armor Points Health 24 Hull Points Mod ship hull regen 0.3 Armor Regen up to 50% | Alloys 33 | Armor 720 Armor Points Health 72 Hull Points Mod ship hull regen 0.9 Armor Regen up to 50% | - Armor regen increases 5 times outside combat |
| 2.pngShip part bio lm armor 2 **Ceramo Carapace/Ferrodermis** | Alloys 8 | Armor 100 Armor Points Health 10 Hull Points Armor 1% Armor Hardening Mod ship hull regen 0.12 Armor Regen up to 50% | Alloys 20 | Armor 300 Armor Points Health 30 Hull Points Armor 1% Armor Hardening Mod ship hull regen 0.37 Armor Regen up to 50% | Alloys 50 | Armor 900 Armor Points Health 90 Hull Points Mod ship hull regen 1.12 Armor Regen up to 50% |
| 3.pngShip part bio lm armor 3 **Plasteel Carapace/Ferrodermis** | Alloys 12 | Armor 128 Armor Points Health 13 Hull Points Armor 2% Armor Hardening Mod ship hull regen 0.16 Armor Regen up to 50% | Alloys 35 | Armor 384 Armor Points Health 39 Hull Points Armor 2% Armor Hardening Mod ship hull regen 0.48 Armor Regen up to 50% | Alloys 75 | Armor 1152 Armor Points Health 117 Hull Points Armor 2% Armor Hardening Mod ship hull regen 1.44 Armor Regen up to 50% |
| 4.pngShip part bio lm armor 4 **Durasteel Carapace/Ferrodermis** | Alloys 18 | Armor 164 Armor Points Health 17 Hull Points Armor 3% Armor Hardening Mod ship hull regen 0.2 Armor Regen up to 50% | Alloys 45 | Armor 492 Armor Points Health 51 Hull Points Armor 3% Armor Hardening Mod ship hull regen 0.61 Armor Regen up to 50% | Alloys 113 | Armor 1476 Armor Points Health 153 Hull Points Mod ship hull regen 1.84 Armor Regen up to 50% |
| 5.pngShip part bio lm armor 5 **Neutronium Carapace/Ferrodermis** | Alloys 27 | Armor 208 Armor Points Health 21 Hull Points Armor 4% Armor Hardening Mod ship hull regen 0.26 Armor Regen up to 50% | Alloys 68 | Armor 624 Armor Points Health 63 Hull Points Armor 4% Armor Hardening Mod ship hull regen 0.78 Armor Regen up to 50% | Alloys 170 | Armor 1872 Armor Points Health 189 Hull Points Armor 4% Armor Hardening Mod ship hull regen 2.34 Armor Regen up to 50% |
| Ship part bio dragon armor **Draconic Carapace** | Alloys 41 | Armor 260 Armor Points Health 26 Hull Points Armor 5% Armor Hardening Mod ship hull regen 0.32 Armor Regen up to 50% | Alloys 103 | Armor 780 Armor Points Health 78 Hull Points Armor 5% Armor Hardening Mod ship hull regen 0.97 Armor Regen up to 50% | Alloys 258 | Armor 2340 Armor Points Health 234 Hull Points Armor 5% Armor Hardening Mod ship hull regen 2.92 Armor Regen up to 50% | - Can only be acquired by defeating a Ether Drake or Sky Dragon, as a gift from Cetana, or from Cosmogenesis crisis progression |
| Ship part bio archaeo armor **Pulse Carapace** | Alloys 35 Minor artifacts 8 Power 25 | Armor 128 Armor Points Shield 80 Shield Points Health 13 Hull Points Armor 5% Armor Hardening Shield 1.6 Shield Regen Mod ship hull regen 0.16 Armor Regen up to 50% | Alloys 88 Minor artifacts 20 Power 50 | Armor 384 Armor Points Shield 240 Shield Points Health 39 Hull Points Armor 5% Armor Hardening Shield 4.8 Shield Regen Mod ship hull regen 0.48 Armor Regen up to 50% | Alloys 220 Minor artifacts 50 Power 10 | Armor 1152 Armor Points Shield 720 Shield Points Health 117 Hull Points Armor 5% Armor Hardening Shield 14.4 Shield Regen Mod ship hull regen 1.44 Armor Regen up to 50% | - The Archaeo-Engineers ascension perk increases shield hit points by ~62.5% (on average)[[1]](#cite_note-:0-1) |
### Plating
Plating components increase a ship's hull points. They can be acquired either by completing first contact with Crystalline Entities, by reverse-engineering destroyed Crystalline Entities, or through searching an abandoned ship left by Caravaneers.
| Component | Small | | | Medium | | | Large | | |
| Rare crystals cost | Health Hull points | Damage reduction | Rare crystals cost | Health Hull points | Damage reduction | Rare crystals cost | Health Hull points | Damage reduction |
| **Crystal-Infused Plating** | 0.25 | 50 | 1 | 0.5 | 150 | 2 | 1 | 350 | 3 |
| **Crystal-Forged Plating** | 0.33 | 100 | 2 | 0.65 | 300 | 3 | 1.3 | 900 | 4 |
## Auxiliary
Auxiliary components go in Auxiliary slots and have a variety of effects. They do not increase ship upkeep except cloaking fields.
| Component | Cost | Power usage | Effects | DLC |
| **Afterburners** | Alloys 4 | 10 | +10% Sublight speed Mod ship evasion mult +5% Evasion | |
| **Advanced Afterburners** | Alloys 6 | 20 | +20% Sublight speed Mod ship evasion mult +10% Evasion | |
| **Reactive Armor** | Alloys 10 Rare crystals 1 | 15 | Armor +15% Armor hardening | |
| **Living Reactive Armor** | Alloys 30 Living Metal 1 | 25 | Armor +25% Armor hardening | |
| **Shield Capacitor** | Alloys 10 Exotic gases 1 | 20 | Shield +10% Shield hit points | |
| **Shield Hardener** | Alloys 10 Exotic gases 1 | 15 | Shield +15% Shield hardening | |
| **Advanced Shield Hardener** | Alloys 30 Zro 1 | 25 | Shield +25% Shield hardening | |
| **Auxiliary Fire-Control** | Alloys 10 | 10 | +5 Chance to hit | |
| **Enigmatic Decoder** | Alloys 20 | 20 | +5 Chance to hit Tracking +5 Tracking | Leviathans The Machine Age |
| **Enigmatic Encoder** | Alloys 20 | 20 | +1 Disengagement opportunities | Leviathans The Machine Age |
| **Orbital Trash Disperser** | Alloys 10 | 10 | +25% Orbital bombardment damage | MegaCorp |
| **Asteroidal Carapace** | Minerals 40 | 10 | Armor +8% Armor hit points | Grand Archive |
### Reactor boosters
Reactor booster components improve the output of the ship's reactor. As a result the bonus they provide is larger the more advanced the ship's reactor is.
| Component | Cost | Power Reactor power |
| **Reactor Booster** | Alloys 5 | +20% |
| **Improved Reactor Booster** | Alloys 10 | +33% |
| **Advanced Reactor Booster** | Alloys 15 | +50% |
### Regeneration
Regeneration components allow ships to repair the Hull and Armor automatically. The healing effect is increased by 5 times out of combat.
Due to what is likely a bug the repair effects are only 1/100 of the rate displayed in game and the following table.
| Component | Cost | Power usage | Health Daily hull regen | Armor Daily armor regen | DLC |
| **Regenerative Hull Tissue** | Alloys 20 | 10 | +5% | +10% | |
| **Nanite Repair System** | Alloys 10 Nanites 1 | 15 | +15% | +20% | Distant Stars The Machine Age |
| **Cetana's Nanite Repair System** | Alloys 10 Nanites 3 | 20 | +25% | +20% | The Machine Age |
### Marks
Marks are components unlocked by forming a Covenant with a Shroud major patron. if the Shadows of the Shroud DLC is not installed they also need maximum Attunement with the patron. All of them cost 20 Alloys and 2 Zro and need 20 Power. They cannot be reverse-engineered from ship debris.
| Component | Effects |
| Ship part composer covenant Mark of the Composer | - +10% Daily hull regen - +15% Daily armor regen |
| Ship part eater covenant Mark of the Eater | - +5 Chance to hit - Damage +20% Orbital bombardment Damage |
| Ship part instrument covenant Mark of the Instrument | +25% Sublight speed |
| Ship part whisperers covenant Mark of the Whisperers | +15% Evasion |
| Ship part cradle covenant Mark of the Cradle | - Shield +10% Shield hit points - Diplomatic weight +50% Naval diplomatic weight |
### Cloaking devices
| | |
| First Contact | Available only with the First Contact DLC enabled. |
Cloaking devices are components that allow ships to Activate Cloaking. Each ship can only have one cloaking device.
| Component | Corvette / Frigate / Mauler / Science Ship / Nanite Swarmer | | | Destroyer / Weaver / Riddle Escort | | | Cruiser / Harbinger / Nanite Interdictor | | | Battleship / Singer / Titan / Battlecruiser | | | Shield nullification |
| Cost | Power | Fleet cloaked Strength | Cost | Power | Fleet cloaked Strength | Cost | Power | Fleet cloaked Strength | Cost | Power | Fleet cloaked Strength |
| **Basic Cloaking Field Generator** | Alloys 20 | 20 | 1 | No Cannot be mounted on larger ships | | | | | | | | | 100% |
| **Advanced Cloaking Field Generator** | - Alloys 25 - Exotic gases 7 - Rare crystals 7 | 25 | 2 | - Alloys 25 - Exotic gases 7 - Rare crystals 7 | 25 | 1 | No Cannot be mounted on larger ships | | | | | | 100% |
| **Elite Cloaking Field Generator** | - Alloys 35 - Exotic gases 9 - Rare crystals 9 | 35 | 3 | - Alloys 35 - Exotic gases 9 - Rare crystals 9 | 35 | 2 | - Alloys 70 - Exotic gases 17 - Rare crystals 17 | 70 | 1 | No Cannot be mounted on larger ships | | | 100% |
| **Dark Matter Cloaking Field Generator** | - Alloys 45 - Exotic gases 11 - Dark matter 0.125 | 45 | 4 | - Alloys 45 - Exotic gases 11 - Dark matter 0.125 | 45 | 3 | - Alloys 90 - Exotic gases 22 - Dark matter 0.25 | 90 | 2 | - Alloys 180 - Exotic gases 44 - Dark matter 0.5 | 180 | 1 | 50% |
| **Psi-Phase Field Generator** | - Alloys 55 - Rare crystals 14 - Zro 0.125 | 45 | 5 | - Alloys 55 - Rare crystals 14 - Zro 0.125 | 45 | 4 | - Alloys 110 - Rare crystals 29 - Zro 0.25 | 90 | 3 | - Alloys 220 - Rare crystals 57 - Zro 0.5 | 180 | 2 | 100% except Psionic Shields/Barrier |
### Boarding cables
| | |
| Grand Archive | Available only with the Grand Archive DLC enabled. |
Boarding Cables are a component only available to empires with the Treasure Hunters origin that defeat the second Black Needle fleet. They cost 15 Alloys and need 15 Power. Each component has a 5% chance to capture an enemy ship and a 0.5% chance to capture the enemy Commander if the enemy fleet had any. If a Commander is captured its owner will be offered the option to pay Energy that scales with the empire's total Trade Value to receive them back. If the owner refuses the captor empires has the following options:
- All empires can imprison the leader to gain 100 Intel on its empire
- Empires that are not Pacifist or Xenophile can execute the leader to gain 250-1000000 Unity
- Empires that are not Militarist or Xenophobe can keep the leader on the capital to gain 40-100 Influence
The legendary paragon Captain Ness also applies the same effect to the entire fleet.
Titans and colossal ships cannot be captured. Nanite and offspring ships can only be captured if the empire is already capable of building them.


---

<!-- page: Space warfare | wiki version tag: 4.4 | potentially outdated: true | DLC: none listed -->
# Space warfare
War
Warfare
Space warfare
Land warfare
Space battle between two empires with biological shipsets
Most warfare is settled through space combat. Though ground warfare is necessary to achieve ultimate victory, landing armies is safer once the fleet has eliminated the threat of enemy vessels intercepting and destroying vulnerable troop transports. Winning battles across the stars is about adapting to the enemy's loadout and using effective counters. Each offensive or defensive component has a counter-measure to it, meaning that component choices are likely to evolve and change as empires encounter new enemies and try to build ships that counter those of the opponent.
## Combat
Combat in Stellaris takes place in real-time, out of the player's control save for the emergency FTL order. Though the player can direct a fleet toward or away from enemies, there is no control over individual ships (unless they make up a fleet on their own) or which ships they target.
Each fleet is shown on the screen with a strength number. This number represents the power of this fleet, measured by the combined offensive strength of all of the ships in the fleet. This is a rough guide to a fleet's prowess, but **cannot** be understood as an **absolute determinant** in how combat will play out. A fleet that has a lot of offensive weapons that are unsuited for the enemy it is facing (Alien entities with regenerating hulls or skins, enemies with sophisticated and appropriate countermeasures) may still lose to this enemy even though its strength number is considerably higher.
When a fleet engages an enemy ship, enemy station or alien creature in combat, the player gets an alert and the fleet listing in the Outliner has a red battle icon beside it. Select this fleet and you will see a real-time report of the ongoing combat.
At the top of the results sub-screen is a bar measuring the approximate strength of the opposing sides in combat. This bar changes as combat progresses and the odds shift in favor of one or the other side. As the battle progresses, the report sub-screen shows breakdowns of the effectiveness of the weapons systems in use and how much damage the shields, armor and hulls have taken. Analyzing this data helps determine whether current ship builds are effective against this opponent and may indicate ways to improve.
When in combat, every military ship will advance to within a certain range of its intended target and fire its weapons; combat computers determine what range the ship will engage its target from when in combat. Ships that have similar combat computers tend to cluster together, stay in formation with each other and attack in groups.
### Damage
Damage by space combat is distributed onto three layers of protection: Hull Points, Armor, and Shields. Different **weapons** do different amounts of damage to each.
- Hull Points represent the ship's "health" and is the final layer of protection. When Hull Points reach 0, the ship will be destroyed. Furthermore, ships will have their fire rate decreased by a percentage equal to half of the percentage of Hull Points lost. Hull Points are determined by ship size and tech bonuses; a few specialized components can also increase Hull Points.
- Armor provide a second layer of protection, based on the types of Armor components added and tech bonuses.
- Shields provide the first layer of protection, based on the types of Shield components added and tech bonuses. Shields require energy from the ship's reactor, but always regenerate, unlike Hull Points and Armor.
When being attacked, Shields will absorb damage first. After Shields are depleted, Armor will be damaged. After Armor is depleted, Hull Points will be damaged. Some weapons are better or worse than others at depleting Shields and/or Armor; in general, kinetic weapons are strong against shields and weak against armor while energy weapons are strong against armor and weak against shields. Energy weapons also do a bit more damage to Hull Points. Missiles and torpedoes bypass shields to directly damage armor or hull. A few weapons, notably Disruptors, damage Hull Points directly, bypassing all shields and armor, albeit at the cost of dealing much less damage overall and possessing extremely high damage variance. Some components or other sources, like leader traits, can offer armor or shield "hardening", which directly counteracts shield or armor penetration.
When a ship's Hull and/or Armor are damaged, the fastest way to repair them is by docking the fleet with an upgraded Starbase. It is possible to repair ships other than by docking, such as a ship having a self-repair component (like regenerative hull tissue) or a fleet's commander having traits that grant self-repair capability (like Engineer). However, self-repairing is slower than dock-repairing (2% per day or 60% per month). Defense Platforms have a base self-repair rate of 2% per day. It takes 30 days before a Starbase starts to repair itself after combat and there not being any hostile warships in the system. Disabled Starbases reactivate after 6 ticks of repair (36 days).
Some edicts, civics, leader traits and repeatable technologies grant bonuses to shield, armor or hull point capacity:
| Source | Hull bonus |
| Leader trait bg basic.pngLeader trait unyielding.pngUnyielding Unyielding commander trait | +20% |
| Devouring Swarm civic | +25% |
| Source | Armor bonus |
| Menu icon edicts Volatile Reactive Armor edict | +25% |
| Tech repeatable improved armor output Matter Compression repeatable technology | +5% |
| Source | Shield bonus |
| Menu icon edicts Exotic Gases for Shield Boost edict | +25% |
| Tech repeatable improved shield output Shield Harmonics repeatable technology | +5% |
### Accuracy, Tracking, Evasion
Three parameters determine the chance of a weapon to hit its target: the accuracy and tracking of the attacker, and the evasion of the defender.
- **Accuracy** comes primarily from the weapon stats. Accuracy is the percentage chance to hit a target with no evasion. Weapons with high accuracy tend to have comparatively low damage or other weaknesses. Accuracy is capped at 100.
- **Tracking** comes primarily from the weapon stats as well. Tracking will cancel out some or all of the defender's evasion, and the actual chance to hit is the attacker's accuracy minus the defender's remaining evasion, if any. Smaller weapon sizes usually have significantly higher tracking, with some exceptions.
- **Evasion** is primarily based on hull type and is a defining feature of the Corvette, Destroyer, Transport and similar small ships. It can be increased by thrusters, by the combat computer for some hull sizes, and by Auxiliary modules like the Enigmatic Encoder and by having surplus power in the ship design. The evasion rate is capped at 90%; because of this, tracking higher than 90% has no benefit.
The formula to calculate the chance of a specific attack to hit the target is (remember that evasion is capped at 90 and accuracy plus chance to hit is capped at 100):
{\displaystyle {\text{actual chance to hit}}=min(100\%,{\text{accuracy}}+{\text{chance to hit bonus}})-max(0,{\text{evasion}}-{\text{tracking}})}
Battleships, stingers, titans, juggernauts and ion cannons will avoid attacking ships with more than 70 evasion unless there are no enemies with less evasion.
Generally, the goal is to pick a weapon that has just enough tracking to maintain the weapon's baseline accuracy, i.e. tracking equal to the enemy's evasion. Thrusters and Sensors mostly cancel each other out when on the same level, so without a serious tech disadvantage, the hull size and weapon sizes matter the most. Large weapons sport much higher damage than smaller weapons, allowing them to destroy their intended targets in just a few shots. However, since said large weapons also tend to have low tracking, ships with high evasion may become nigh-invulnerable to them as they can simply dodge the shots. Weapons with higher tracking, such as small weapons or missiles, are needed when engaging ships with high evasion, such as Corvettes. Conversely, small weapons have high tracking, ensuring that they are able to hit their target without missing much at all. However, they also have low damage and therefore struggle to deal with larger ships such like Cruisers and Battleships due to them having very high shield/armor/hull values, allowing them to absorb shots from small weapons without much difficulty. Large weapons with high damage are needed for dealing with ships that have such high durability.
### Ship military power
Military power of a ship or a fleet is an estimate of its combined offensive and defensive capabilities. Armor and shields are weighted equally, while ship hull points get a 0.5 multiplier. Ship evasion also increases the effective health. Weapon damage per day and other properties of weapons, such as shield and armor penetration, are factored in too. Ship Speed is not part of this equation.
{\displaystyle {\text{military power}}\thicksim ({\text{effective health}}\cdot {\text{damage per day}})^{0.65}}
~~
### Force Disparity
Force Disparity is a combat bonus applied when a smaller force is engaged with a larger one (based on total combined fleet size) in battle and gives a bonus to the Fire Rate of all ships belonging to the smaller force. Force Disparity scales linearly with the fleet size difference (however an extra 20? Fleet Size is added to each side) so, for example, a ship force that is engaging a hostile ship force 50% larger will have up to +50% fire rate, representing how the smaller force has an easier time maneuvering and targeting the larger enemy force. It caps at 100%, when fighting a fleet twice larger.
Force Disparity alone will not enable a much smaller force to win unless it has a significant technological advantage. It will, however, ensure that all but the most overwhelming forces will take casualties and bear a cost for their victory.
## Ship disengagement
Once a ship loses 50% of its Hull Points, it will attempt to disengage. A ship that disengages will instantly leave the battle and rejoin the fleet at the end, until then appearing in the combat interface with a white flag icon indicating that it has disengaged. If a fleet contains only disengaged ships, it will make an emergency retreat.
Ships will never disengage if the owner uses the No Retreat War Doctrine policy.
The chance for a ship to disengage is the following:
{\displaystyle {\text{chance}}={\frac {\text{damage}}{\text{hull}}}\times 1.5\times {\text{ship multiplier}}\times 1.25\ {\text{if within friendly borders}}}
Damage: Amount of damage the hit inflicted
Hull: The ship's maximum hull points
Ship multiplier: Ship type multiplier
| Ship multiplier | Ship type |
| 2 | Science Ship |
| 1.5 | Destroyer, Cruiser, Transport Ship |
| 1.25 | Battleship, Titan |
| 1 | Corvette, Frigate, Construction Ship |
| 0.5 | Colony Ship |
| 0.2 | Meteor Colony Ship |
The chance for ships to disengage can also be affected by the following modifiers:
| Combat disengagement chance (empire)0 | |
| Source | Effect |
| The Key triumph effect (3 months) | +75% |
| Hit and Run War Doctrine policy | +33% |
| Energy Credits Energy minor deficit | −10% |
| Energy Credits Energy major deficit | −25% |
| Energy Credits Energy severe deficit | −50% |
| Energy Credits Energy catastrophic deficit | −75% |
| No Retreat War Doctrine policy | −100% |
| Combat disengagement chance (system)0 | |
| Source | Effect |
| Planet black hole Black Hole system | −50% |
| Sb communication jammer Communications Jammer starbase aura | −20% |
| Ship part aura snare Subspace Snare titan aura | −20% |
| Combat disengagement chance (assigned leader)0 | |
| Source | Effect |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait slippery.pngEvasiveness III Evasiveness III scientist trait | +100% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait slippery.pngEvasiveness II Evasiveness II scientist trait | +50% |
| Leader trait bg basic.pngLeader trait trickster.pngTrickster II Trickster II commander trait | +40% |
| Leader trait bg psionics.pngLeader trait instrument chosen.pngChosen of the Instrument Chosen of the Instrument commander trait | +35% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait slippery.pngEvasiveness Evasiveness I scientist trait | +25% |
| Leader trait bg basic.pngLeader trait trickster.pngTrickster Trickster I commander trait | +20% |
| Leader trait bg basic.pngLeader trait erudite.pngErudition Erudition commander trait | +10% |
| Subclass commander admiral medium Admiral veteran class | +5% |
| Leader trait bg basic.pngLeader trait cautious.pngPrudence II Prudence II commander trait | +5% |
| Leader trait bg basic.pngLeader trait unyielding.pngUnyielding II Unyielding II commander trait | −20% |
| Leader trait bg basic.pngLeader trait unyielding.pngUnyielding Unyielding I commander trait | −33% |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait hells heart.pngHell's Heart Hell's Heart paragon trait | −33% |
| Leader trait bg negative.pngLeader trait reckless.pngReckless Reckless I commander trait | −20% |
| Leader trait bg negative.pngLeader trait reckless.pngReckless II Reckless II commander trait | −60% |
If a ship fails every disengagement attempt, it must remain until the end of combat or its destruction. Ships have no disengagement opportunities by default. Disengagement opportunities are gained for each of the following:
| Source | Disengagement Opportunities |
| Commander level 5-9 | +1 |
| Commander level 10 | +2 |
| Leader trait guerilla tactics Guerilla Tactician commander trait | +1 |
| Menu icon policies Hit and Run War Doctrine policy | +1 |
| Ship part enigmatic encoder Enigmatic Encoder ship component | +1 |
| 1 Hyperdrives except Subspace Drive and Psi Jump Drive | +1 |
| 1 Psi Jump Drive ship component | +2 |
## Emergency retreat
All ships of a fleet in combat have the opportunity to trigger an emergency retreat in the middle of a battle. This is a sudden escape using each individual ship's equipped FTL engine, whether it is a Hyperdrive or Jump Drive, that allows the fleet to escape destruction. The order is given by pressing the **Retreat** button in the combat sub-screen and the retreat can be triggered even from deep within the system. While in Evasive stance, a fleet will automatically retreat once the option is available. AI fleets in neutral or hostile territory will always retreat if half of the fleet is destroyed.
There are some tradeoffs, however:
1. The fleet will go "missing in action" upon retreat for a number of months depending on how far the ship was from its home starbase. While MIA, it can be neither controlled nor attacked while moving back to its home starbase. Its leader, if any, can also not be reassigned.
2. Ships require 14 days after entering combat before they can retreat. Smaller, weaker fleets (like newly built ships attempting to reinforce a larger fleet) are therefore especially vulnerable to being annihilated.
3. The hastily calculated nature of the FTL jump leads to each ship having a 25% chance to take up to 75% hull damage. There is also a 5% chance for each ship to be destroyed outright.
The chances to take damage can be reduced by Emergency FTL Damage Risk modifiers:
| Source | Modifier |
| Menu icon policies *Hit and Run* War Doctrine policy | −25% |
| Leader trait bg basic.pngLeader trait trickster.pngTrickster Trickster admiral trait | −15% |
| Leader trait bg basic.pngLeader trait enclave trader.pngCaravan Counter Caravan Counter admiral trait | −10% |
The 14-day charge time can be increased by Emergency FTL Jump Cooldown modifiers:
| Source | Modifier |
| Ship part aura snare FTL Inhibitor starbase aura | +100% |
| Ship part aura snare Subspace Snare titan aura | +100% |
| Black Hole Black hole | +50% |
| Menu icon policies *No Retreat* War Doctrine policy | +50% |
## AI of fleets in space combat
### Positioning
In combat, each ship of a fleet will function independently. Ships have two modes of operation during combat: an attack-move-pattern and a passive-move-pattern, and they can switch between them due to conditions during the battle. For example, a ship with a Swarm combat computer installed would
– pick a target
– turn on the passive-move-pattern and *charge* at the target until the distance to target is 10 (the so-called *formation distance*),
– then, as *formation distance* is reached, the attack-move-pattern will turn on and the ship will start to *orbit* the target and attack it. This orbit radius is defined by the *preferred attack range*, and in this case it will be the *minimal range* or the smallest range among all weapons equipped.
In general, the *preferred attack range* depends on the ship's installed combat computer and on the ranges of its weapons. The wording *"medium range"* for the Picket and Line combat computers should be interpreted as the mathematical median of all the weapons' ranges the ship has. As an example: if a ship has 5 weapons with max ranges 30, 30, 30, 100, 150, then the ship's "medium range" would be 30. However, if the ship has even number of weapons, the "medium range" will fall on the one with longer range among the two weapons in the middle instead of their average. For example: if a ship has 4 weapons with max ranges 30, 30, 120, 150, the "medium range" of the ship would be 120.
It is noticeable that when calculating the minimal/maximal/median range of a ship, strike craft are often excluded, meaning that installing strike craft on a battleship with an Artillery combat computer will **not** have any effect on its preferred attack range. The only exception in the game for now is the Carrier combat computer, which counts **only** the ranges of its strike craft and ignores other weapons if there are strike craft installed. If there aren't any strike craft on the ship, then a Carrier combat computer will behave like an Artillery combat computer, calculating the distances using other weapons' ranges.
The condition for a ship to switch back from the attack-move-pattern to the passive-move-pattern is the following: a set *return to formation distance* is smaller than the distance from the ship to a chosen position in space, corresponding to the *preferred attack range* for target. In other words – the target is too far away.
This table gives a overview of all move patterns and distance rules used by each combat computer:
| Combat computer program | Preferred attack range | attack-move-pattern | Formation distance | passive-move-pattern | Return to formation distance |
| Specialized Combat Computers Swarm | minimal range | Orbit | minimal range | Charge | 1500 |
| Specialized Combat Computers Picket | medium range | Stay at range | medium range | Orbit | 250 |
| Specialized Combat Computers Line | medium range | Stay at range | medium range | Charge | 500 |
| Specialized Combat Computers Artillery | maximal range | Maintain distance | maximal range | Stay at range | 1000 |
| Specialized Combat Computers Carrier | maximal range | Maintain distance | maximal range | Stay at range | 1000 |
| Specialized Combat Computers Torpedo | 10 | Charge | 10 | Charge | 1200 |
| Specialized Combat Computers Platform | maximal range | Stationary | 40 | none | 20 |
The behaviors seem self-explanatory, but many of them don't contain necessary details about how the ship will move in combat, which will be explained below.
*Charge* is very simple: the ship charges at max speed, quickly approaching the target.
*Orbit* is not very clear; it is observed that, when ships *orbit*, they seems to be drawing arcs and circles around but not centering the target.
*Stay at range* means that a ship will attempt to keep the target within its range. More specifically, as a passive-move-pattern, it will make the ship head for the target at max speed before it reaches *formation distance*. After that, as a attack-move-pattern, it makes the ship slow down and push in a slow speed that is not affected by the ship's speed, until it reaches 70% of its *formation distance*, where it will stay stationary and fire at the target. If the target gets closer to the ship, it will not do anything; if the target gets further, then it will start pushing slowly until it reaches 70% of its *formation distance* again. It should be noted that, if the ship is using a weapon that has a minimum range like kinetic artillery, and the ship is using *stay at range* behavior, it will not move even when the target is too close for the weapon to fire!
*Maintain distance* is similar to *stay at range* in some ways, though it is only used in game as an attack-move-pattern (as of version v3.14.1592). A ship using this behavior will also push slowly, but instead of 70%, stops at 90% of *formation distance*. After the target moves closer than 70% of *formation distance*, the ship will "back off" in order to increase its range to the target. In other words, the ship will attempt to keep the enemy in the range of 70% to 90% of its *formation distance*. Note that since ships need time to turn back and accelerate, using this behavior will not keep the distance between the ship and the target larger than 70% *formation distance*.
### Targeting
Ship targeting is done in an automatic fashion using a system of weights and conditions during space combat. It is hidden from the player and can't be manipulated by the player, but it might still be helpful to know some of the mechanics used in the process. The exact mechanics are not fully known. However, a number of values can be extracted from the Stellaris/common/defines/00\_defines.txt file.
- There is a mechanic to target smaller or more fragile ships. The weight is small, and because of the influence of other variables like evasion, in real combat scenarios it turns out that ships with bigger sizes are usually targeted first, as bigger ships usually have lower evasion and ships prefer targeting enemies with lower evasion. However, it seems that there is a size cap for this mechanism, which is 10, so when titans and battleships are fighting together and assuming that they have same evasion, titans might be a little less likely to be the target.
- There is a mechanic for high-tracking ships to specifically target high-evasion ships.
- There is a mechanic for low-health ships (50% health threshold) to be priority targeted.
- There is a mechanic for closer ships to be targeted first.
- There is a mechanic to ignore and not target civilian and unarmed ships during space combat.
- There is a mechanic for ships to be a bit less likely to target Starbases over military ships and defense platforms.
- There is a mechanic for ships which have a size larger than or equal to 8, like battleships and titans, to avoid firing on highly evasive targets (70% evasion threshold).
- There is a mechanic for missiles to re-target should they lose their initial target. The first re-target success chance is 100%, second re-target attempt is 65%, third 30%, fourth 0%.
| Name | Value | Description |
| COMBAT\_BACK\_OFF\_RATE | 0.50 | When ships are attacking, they will try to stay at max range and orbit their target. - If the ship is closer than max range, this value determines how fast it will "back off" in order to get to max range. - 0.0 means that the ship will not back off and orbit with whatever radius it already has. - 1.0 means that the ship will prioritize orbit velocity the same as "back-off"-velocity. i.e a 45 degree angle. |
| COMBAT\_DAYS\_BEFORE\_TARGET\_STICKYNESS | 5 | Combat must have gone on at least this many days before ships "lock in" their target |
| COMBAT\_TARGET\_STICKYNESS\_FACTOR | 1.5 | The higher this is, the less likely ships are to switch targets |
| RANDOM\_TARGETING\_WEIGHT | 3.0 | The higher this is, the more random ship targeting will be |
| COMBAT\_SHIP\_TARGETING\_SIZE\_MULT | 0.03 | The higher this weight is, the more likely smaller, more fragile ships are to be targeted first |
| COMBAT\_SHIP\_TARGETING\_SIZE\_MAX | 10 | |
| COMBAT\_SHIP\_TARGETING\_TRACKING\_MULT | 2.0 | This weight is needed to ensure high-tracking ships target high-evasion ships |
| COMBAT\_SHIP\_EVASION\_TARGETING\_WEIGHT | 2.0 | The higher this is, the less likely ships are to target enemy ships with high chance to evade their shots |
| COMBAT\_SHIP\_LOW\_HEALTH\_THRESHOLD | 0.5 | The health threshold at which the low health targeting weight is applied |
| COMBAT\_SHIP\_LOW\_HEALTH\_TARGETING\_WEIGHT | 1.5 | |
| COMBAT\_SHIP\_DISTANCE\_TARGETING\_WEIGHT | 0.002 | The higher this is, the less likely ships will be to fire on distant targets |
| COMBAT\_SHIP\_DISTANCE\_TARGETING\_WEIGHT\_MIN | 0.10 | Target weight can't be multiplied by less than this due to distance |
| COMBAT\_SHIP\_UNARMED\_TARGETING\_WEIGHT | 0.005 | The lower this is, the less likely ships are to target unarmed enemies over armed ones |
| COMBAT\_SHIP\_STARBASE\_TARGETING\_WEIGHT | 0.75 | The lower this is, the less likely ships are to target Starbases over military ships & defensive platforms |
| COMBAT\_SHIP\_EVASION\_AVOID\_MIN\_SHIP\_SIZE | 8 | Minimum size of ships that should try to avoid firing on highly evasive targets |
| COMBAT\_SHIP\_EVASION\_AVOID\_THRESHOLD | 0.7 | Above this level of evasion, try to find a less evasive target |


---

<!-- page: Land warfare | wiki version tag: 4.4 | potentially outdated: true | DLC: none listed -->
# Land warfare
War
Warfare
Space warfare
Land warfare
Wars are not decided in space alone. To secure ultimate victory, one must seize control of enemy planets, and to capture enemy worlds, entire armies are needed, along with the preparation and stratagems to properly use them. Worlds may only be invaded if the system's starbase has been occupied.
## Orbital bombardment
Orbital bombardment occurs when a fleet is in orbit around a hostile world, and causes damage to any armies but also kills pops, causes Devastation and has a chance to ruin districts or buildings. Effectiveness is based on the fleet size of the fleet in orbit, although it suffers diminishing returns after 100 and every 10 planet size halves damage from orbital bombardment and the maximum number of pops it can kill simultaneously is 200 regardless of fleet size. The more pops and buildings a world has relative to its size, the more damage it receives from orbital bombardment. Enemy assault armies on the planet take double damage from orbital bombardment.
If orbital bombardment destroys the last army, the world has a chance to surrender if the attacking empire has the *Allowed* Orbital Surrender Acceptance policy. Worlds from Gestalt Consciousness empires will never surrender.
While a hostile fleet is orbiting a world, defense armies cannot respawn and Devastation does not decrease.
| Stance | Planet damage | Army damage | Pop kill chance | Other effects | Requirements |
| **Selective** | 50% | 100% | 25% | - Does not kill the last 2100 pops - Does not bombard worlds with no armies on it - Does not bombard worlds with active ground combat | - Not a Behemoth Hatchling ship - Either: - Not a standard empire - Menu icon policies Selective orbital bombardment policy - Menu icon policies Indiscriminate orbital bombardment policy - Menu icon policies Armageddon orbital bombardment policy |
| **Indiscriminate** | 100% | 150% | 50% | - Does not kill the last 1100 pops | - Not a Behemoth Hatchling ship - Either: - Not a standard empire - Menu icon policies Indiscriminate orbital bombardment policy - Menu icon policies Armageddon orbital bombardment policy |
| **Armageddon** | 150% | 200% | 100% | - If the last pop is killed, the planet becomes a Planet nuked Tomb World | - Either: - Galactic Nemesis - Menu icon policies Armageddon orbital bombardment policy - Menace icon deathfromabove Death from Above menace perk - Overlord Mercenary for one of the above |
| **Firestorm** | 125% | 125% | 100% | - Generates Unity with the Scorched World Heralds or Pyromanic Instinct civics | - Either: - Menu icon policies Devastation orbital bombardment policy - Hyper icon flames Engulfing Flames menace perk |
| **Seismic Carpet Bombing** | 150% | 200% | 125% | - At 15%, 16.67%, 25%, 33.33%, and 41.67% Devastation generates a D seismic bombing.pngVolcanic Crater Volcanic Crater blocker | - Menu icon policies Devastation orbital bombardment policy |
| **Javorian Pox** | 20% | 150% | 150% | - Does not kill Mechanical or Machine pops - If the last pop is killed, the planet becomes a Planet nuked Tomb World | - Not a Behemoth Hatchling ship - Either: - R pox sample Javorian Pox Sample relic triumph - Overlord Mercenary for empire with Javorian Pox Sample relic triumph - Either: - Not a standard empire - Menu icon policies Indiscriminate orbital bombardment policy - Menu icon policies Armageddon orbital bombardment policy |
| **Raiding** | 50% | 50% | 15% | - Abducts pops instead of killing them - Species with *Displacement*, *Neutering* or *Extermination* species rights will still be killed - Does not cause Terror Bombing opinion if successfully abducted - Does not kill or abduct the last 200 Pops - Each defense army prevents 200 pops from being abducted | - Not a Behemoth Hatchling ship - Either: - Barbaric Despoilers - Nihilistic Acquisition - Origins slavers Your Ladder to the Sky - Origins khan successor Khanate Successor - Overlord Mercenary for one of the above - First Contact Debt Collectors |
| **Seed Bombing** | 100% | 50% | 0% | - For every 10% Devastation, spawns a D fungal forest.pngExplosive Growth Explosive Fungal Growth blocker (Fungoid) - For every 10% Devastation, spawns a D dense jungle.pngExplosive Growth Explosive Sylvan Growth blocker (Plantoid) | - Origins gardeners Fruitful Partnership |
| **Voidworm Spores** | 100% | 100% | 50% | - Does not kill the last 1000 pops - Devastation does not increase above 25% - Every 100 killed pops spawn 3 Voidworm Nymphs - Has no effect if the world's owner researched the Tech voidworm immunity Voidworm Immunity technology - Double damage when used by natural Voidworms | - Ship category voidworm troika Fleet contains only Voidworm Troikas |
| Voidworm Spores (Crisis) Voidworm Spores (Crisis) Voidworm Spores destroy population and create new Voidworm Nymphs. | 200% | 100% | 50% | - Devastation does not increase above 25% - Every 100 killed pops spawn 3 Voidworm Nymphs | - Ship category voidworm troika Fleet contains only Voidworm Troikas - Voidworm Plague crisis |
| **Mutated Voidworm Spores** | 100% | 0% | 0% | - Devastated planets turn into Planet barren Shattered Worlds | - Frenzied Voidworms |
| **Brood Bombing** | 300% | 100% | 200% | - 3% chance to spawn a Army xenomorph Titanic Beasts army and grow one of the behemoth hatchlings | - Behemoth Hatchling ship |
| **Plundering** | 100% | 25% | 10% | - Does not kill the last 200 pops - While Devastation is below 70% there is a chance to steal 40% of the planet's output each month - Each army on the planet reduces the chance of sealing resources | - Void Reavers |
## Combat
Although secondary to space battles, ground warfare is a vital aspect of many wars.
Ground combat takes place between the world owner's armies and the invader's armies. It takes 10 days for armies in orbit to land on a world. The number of armies that can be engaged in combat on either side is five plus one-fifth (20%) of the planet size. Excess armies are initially placed in a reserve area behind the frontline and replace any disengaged or destroyed armies as combat progresses.
Each day, each army engaged in combat deals its health and morale damage to a randomly selected enemy army; armies with less than 50% health are twice as likely to be selected. Armies below 50% health may also *disengage* from battle; this moves them from the frontline area to the reserve area. Disengaged armies cannot return to the frontline but can still be attacked by enemy armies and destroyed, although they are half as likely to be selected as the target of an enemy army.
Unless an army is immune to morale damage, when its morale drops below certain thresholds, the army is negatively affected by the following modifiers:
| Morale perc. | Penalty |
| < 50% | −25% Army damage |
| 0% | −75% Army damage |
After 30 days, the attacker can choose to retreat at any time. However, there is a chance that each retreating army is destroyed while attempting to return to space, with the chance increasing as the army is more damaged. This makes retreating a risky endeavor and something to do only in particularly serious emergencies. A small amount of war exhaustion is gained for each assault army that is destroyed. Some types of assault armies cause more or less war exhaustion upon their demise.
As long as the ground combat is ongoing, it is possible for either side to land reinforcements, though typically this is only feasible for the attacker. The ground combat ends when the attacker retreats or all armies of either side are destroyed. If assault armies land on an enemy planet with no opposing armies present, then the planet is captured instantly and occupied with no combat taking place.
### Army rank
| Rank | XP | Effects |
| Regular | 0 – 100 | None |
| Experienced | 100 – 1000 | - +10% Damage - +10% Morale |
| Veteran | 1000 – 10000 | - +20% Damage - +20% Morale - +10% Health |
| Elite | ≥ 10 000 | - +40% Damage - +40% Morale - +20% Health |
As armies fight battles, they will increase in rank, improving their stats based on their experience points. Armies get +2 experience points each time they deal damage and +1 when they take damage. Army starting experience can be increased by +100 by each of the following:
- Strength of Legions civic
- Private Military Companies civic
- Dread Encampment building
- Mercenary Liaison Office Corporate holding
- Pirate Free Haven corporate holding
### Army stat modifiers
In addition to army rank, several technologies, civics, species and leader traits, and other sources affect army damage, health, and other stats. Additionally, Commanders provide +5% army damage per level and plus other bonuses from traits. Modifiers from species traits affect armies recruited from that species, while Commander and Official traits affect armies led by that general or on world's in that governor's sector.
| Army damage (empire)0 | |
| Source | Effect |
| 3 Pacification Modules tradition | +50% |
| Unknown Killer Microorganism empire modifier | +50% |
| Unknown Eater of Worlds covenant (50 favor) | +50% |
| Devouring Swarm / Terravore civic | +40% |
| Fanatic Purifiers civic | +33% |
| Unknown Eater of Worlds covenant | +25% |
| Warrior Culture civic | +20% |
| Strength of Legions civic | +20% |
| Warbots civic | +20% |
| Private Military Companies civic | +20% |
| Supremacy tradition tree | +20% |
| War Drone Campaign edict | +15% |
| Knight Commanders Knightly Duties policy | +10% |
| Tech powered exoskeletons Powered Exoskeletons technology | +5% |
| Minor artifacts Minor Artifacts Military Application | +5% |
| Army damage (species)0 | |
| Source | Effect |
| Trait robot ancient dreadnought Ancient Dreadnought trait | +500% |
| Trait robot integrated weaponry Integrated Weaponry trait | +100% |
| Clone Soldier Ascendant trait | +75% |
| Noxious trait | +50% |
| Clone Soldier trait | +50% |
| Very Strong trait | +40% |
| Trait juiced power Juiced Power trait | +40% |
| Strong trait | +20% |
| Clone Soldier Descendant trait | +20% |
| Slavery Battle Thralls slavery | +20% |
| Trait presapient proles Proles trait | +10% |
| Cybernetic trait | +10% |
| Limited Regeneration trait | +10% |
| Trait robot history warbot War Machine trait | +5% |
| Trait cyborg ritualistic implants Ritualistic Implants trait | +5% |
| Serviles Forcefully Devolved trait | −10% |
| Weak trait | −20% |
| Trait cyborg delicate frames Delicate Frames trait | −50% |
| Trait robot delicate frames Delicate Chassis trait | −50% |
| Army damage (assigned commander)0 | |
| Source | Effect |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait fortress cracker.pngFortress Cracker Fortress Cracker commander trait | +40% |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait supreme warrior.pngSupreme Warrior Supreme Warrior commander trait | +33% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait heavy hitter.pngHeavy Hitter III Heavy Hitter III commander trait | +30% |
| Leader trait bg psionics.pngLeader trait eater chosen.pngChosen of the Eater Chosen of the Eater commander trait | +30% |
| Leader trait bg psionics.pngLeader trait whisperers chosen.pngChosen of the Whisperers Chosen of the Whisperers leader trait | +20% |
| Leader trait bg psionics.pngLeader trait psionic chosen one.pngChosen One Chosen One leader trait | +20% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait heavy hitter.pngHeavy Hitter II Heavy Hitter II commander trait | +15% |
| Leader trait bg basic.pngLeader trait butcher.pngButcher II Butcher II commander trait | +15% |
| Leader trait bg psionics.pngLeader trait composer chosen.pngChosen of the Composer Chosen of the Composer leader trait | +10% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait heavy hitter.pngHeavy Hitter Heavy Hitter I commander trait | +10% |
| Leader trait bg basic.pngLeader trait butcher.pngButcher Butcher I commander trait | +10% |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait crusader.pngCrusader III Crusader III commander trait | +10% |
| Leader trait bg basic.pngLeader trait mercenary warrior.pngMercenary Warrior Mercenary Warrior commander trait | +10% |
| Subclass commander general medium General veteran class | +5% |
| Leader trait bg basic.pngLeader trait erudite.pngErudition Erudition leader trait | +5% |
| Leader trait bg basic.pngLeader trait synthetic.pngSynth Synth leader trait | +5% |
| Leader trait bg negative.pngLeader trait armchair commander.pngArmchair Commander Armchair Commander I leader trait | −5% |
| Leader trait bg negative.pngLeader trait armchair commander.pngArmchair Commander II Armchair Commander II leader trait | −20% |
## Defense armies
Defense armies are automatically recruited by certain jobs that spawn them, based on the species working that job. Defense armies cannot be moved from the world they are recruited on and are used only to defend against enemy armies. While they are stronger one-for-one than assault armies, do not cause War Exhaustion when destroyed and they do not cause Collateral Damage when fighting, their limited recruitment means that significant investment is necessary to fend off a concentrated attack.
The type of army recruited depends on the pop working the building that spawns them. Defense armies do not incur any upkeep beyond that of the building and pop which creates the army. The most powerful army available will always be the one recruited.
| Type | Mod army damage mult Base Damage | Army morale damage Morale Damage | Mod army health Health | Mod army morale Morale | Requirements |
| **Defense Army** | 2.25 - 4.50 | 2.25 - 4.50 | 250 | 250 | Biological pops No.pngOrigins wilderness Wilderness |
| **Presapient Herd** | 2.25 - 4.50 | 2.25 - 4.50 | 250 | 250 | Origins wilderness Wilderness |
| **Robotic Defense Army** | 1.50 - 3.00 | 1.50 - 3.00 | 250 | Immune | Mechanical pops |
| **Defense Android Army** | 1.65 - 3.30 | 1.65 - 3.30 | 250 | Immune | Machine Individualist Machine pops |
| **Drone Grid** | 1.65 - 3.30 | 1.65 - 3.30 | 220 | Immune | Auth machine intelligence Machine Intelligence |
| **Undead Defense Army** | 2.25 - 4.50 | 3.93 - 7.87 | 350 | Immune | Necromancer jobs present |
| **Offspring-Led Army** | 2.62 - 5.25 | 3.41 - 6.82 | 400 | Immune | Offspring Drone jobs present |
| **Fanatic Guardians** | 4.50 - 9.00 | 4.50 - 9.00 | 500 | 500 | Sovereign GuardianshipCorporate Protectorate Individualist Sovereign Guardianship |
| **Matrix Unit** | 3.30 - 6.60 | 6.60 - 13.20 | 440 | Immune | Guardian ClusterGuardian Matrix Gestalt Sovereign Guardianship |
| **Sentinels** | 6.00 - 12.00 | 30.00 - 60.00 | 1400 | Immune | Archaeology map icon The Sentinels archaeological site |
| **Titanic Guardian** | 3.00 - 6.00 | 6.00 - 12.00 | 1000 | 600 | Titanic Lifeforms event chain |
### Pre-FTL armies
Pre-FTL armies are only used by primitive civilizations. They are weaker than any army and even the strongest Pre-FTL army can easily be defeated by an equal number of any regular army.
| Type | Mod army damage mult Base Damage | Army morale damage Morale Damage | Mod army health Health | Mod army morale Morale | Ages |
| Primitive Army | 0.15 - 0.30 | 0.15 - 0.30 | 100 | 160 | Bronze Age - Steam Age |
| Industrial Army | 0.60 - 1.20 | 0.60 - 1.20 | 100 | 160 | Industrial Age - Machine Age |
| Post-Atomic Army | 0.90 - 1.80 | 0.90 - 1.80 | 200 | 200 | Atomic Age - Early Space Age |
| Ketling Army | 0.90 - 1.80 | 0.90 - 1.80 | 200 | 200 | Pre-FTL Ketlings |
## Assault armies
An empire can recruit assault armies from a world based on the species living there. The species must not have the Exempt Military Service species rights or the Tankbound trait to recruit an army from it. The number of assault armies that can be recruited by an empire from a species is equal to 1% of the total number of pops of that species living in the empire (which equates to 1 army for every 100 pops), with the exception of Clone Armies and Undead Armies. Armies not tied to a species, such as the Xenomorph Army, are unlimited unless otherwise specified.
Unlike defense armies, assault armies are based mostly in space; each assault army comes with its own *transport ship*, which is used to carry them to their destination. Each assault army will board its transport ship when recruited and will be based aboard that transport ship when not stationed on a planet. Transport ships are unarmed but automatically upgraded with the latest defense and utility components, including cloaking devices. Assault armies can be ordered to land on an enemy planet to initiate an invasion and planetary battle to gain control of it, and they can also be ordered to land on any owned or allied world to provide additional defense.
Assault armies have a chance to cause Collateral Damage when fighting, which will increase planet Devastation and have a chance to kill pops, ruin buildings or destroy districts. The chance to kill pops scales with the number of pops on the planet, however the last 300 pops cannot be killed by Collateral Damage. Assault armies that are defending a planet cause 75% less Collateral Damage.
| Type | Mec. Cost | Bio. Cost | Nomad toggle Cost | Time | Upkeep | Mod army damage mult Damage | Army morale damage Morale Damage | Mod army collateral damage mult | Mod army health | Mod army morale | Mod country war exhaustion | Requirements | Species | DLC |
| **Assault Army** | Minerals 100 | Food 125 | Alloys 50 | Time 90 | Energy Credits 1 | 1.50 - 3.00 | 1.50 - 3.00 | 100% | 200 | 200 | 100% | No.pngOrigins wilderness Wilderness origin | Biological | |
| **Slave Army** | Minerals 50 | Food 63 | Alloys 25 | Time 60 | Energy Credits 0.5 | 1.50 - 3.00 | 1.12 - 2.25 | 150% | 200 | 150 | 50% | Slave Processing Facility | Biological (enslaved) | |
| **Clone Army** | Minerals 75 | Food 94 | Alloys 37 | Time 30 | Energy Credits 0.75 | 1.50 - 3.00 | 1.50 - 3.00 | 125% | 200 | 200 | 50% | Gene Banks No.pngOrigins wilderness Wilderness origin | Biological | |
| **Robotic Assault Army** | Minerals 150 | Minerals 150 | Alloys 75 | Time 90 | Energy Credits 1.5 | 1.50 - 3.00 | 1.50 - 3.00 | 150% | 400 | Immune | 50% | Artificial Specialists Robotic Workers policy is Allowed | Mechanical | |
| **Psionic Army** | Minerals 250 | Food 313 | Alloys 125 | Time 120 | Energy Credits 2.5 | 3.00 - 6.00 | 4.50 - 9.00 | 50% | 350 | 500 | 300% | Tech telepathy Telepathy | Biological (Psionic) | |
| **Xenomorph Army** | Minerals 200 | Food 250 | Alloys 100 | Time 100 | Energy Credits 2 | 3.00 - 6.00 | 6.00 - 12.00 | 500% | 400 | Immune | 25% | Tech morphogenetic field mastery Morphogenetic Field Mastery No.pngOrigins wilderness Wilderness origin | None | |
| **Gene Warrior Army** | Minerals 300 | Food 375 | Alloys 150 | Time 150 | Energy Credits 3 | 3.00 - 6.00 | 3.00 - 6.00 | 75% | 500 | 500 | 300% | Gene Seed Purification No.pngOrigins wilderness Wilderness origin | Biological | |
| **Titanic Beast** | Minerals 300 | Food 375 | Alloys 150 | Time 90 | Energy Credits 1 | 4.50 - 9.00 | 9.00 - 18.00 | 300% | 1000 | 600 | 200% | Titanic Lifeforms event chain Only 3 can be recruited | None | |
| **Azizian Army** | Minerals 250 Energy Credits 50 | Food 313 Energy Credits 50 | Alloys 150 Energy Credits 50 | Time 90 | Energy Credits 1 | 4.50 - 9.00 | 9.00 - 18.00 | 100% | 1000 | 400 | 100% | Ice Alien event chain Only 3 can be recruited | None | Distant Stars |
| **Cybrex Warform** | Alloys 250 | Alloys 250 | Alloys 250 | Time 500 | Energy Credits 8 | 7.50 - 15.00 | 15.00 - 30.00 | 500% | 1400 | Immune | 400% | R war forge Cybrex War Forge relic Empire Capital | None | Ancient Relics |
| **Undead Army** | Energy Credits 100 | Energy Credits 100 | Energy Credits 100 | Time 60 | Energy Credits 0.75 | 1.50 - 3.00 | 2.40 - 4.80 | 125% | 200 | Immune | 50% | Necromancer jobs | Biological | Necroids |
| **Imperial Legion** | Minerals 300 | Food 375 | Alloys 150 | Time 150 | Energy Credits 3 | 3.75 - 7.50 | 3.75 - 7.50 | 75% | 600 | 600 | 300% | Galactic Emperor Resolution imperial institutions Imperial Legions resolution | None | Nemesis |
| **Flamestorm Troopers** | Astral threads 100 | Astral threads 100 | Astral threads 100 | Time 150 | Energy Credits 3 | 3.00 - 6.00 | 9.00 - 18.00 | 500% | 600 | 600 | 50% | Astral rift map icon Siege of Paradise astral rift | Any | Astral Planes |
| **Warplings** | Astral threads 100 | Astral threads 100 | Astral threads 100 | Time 100 | Energy Credits 1 Astral threads 0.1 | 7.50 - 15.00 | 15.00 - 30.00 | 50% | 500 | Immune | 50% | Astral rift map icon Abandoned Complex astral rift | None | Astral Planes |
| **Perfected Clone Army** | Minerals 75 | Food 125 | Alloys 50 | Time 30 | Energy Credits 1 | 2.25 - 4.50 | 2.25 - 4.50 | 50% | 300 | 300 | 25% | Cloning tradition tree | Biological | BioGenesis |
| **Presapient Horde** | No | Food 200 | No | Time 90 | Energy Credits 1 Food 1 | 2.25 - 4.50 | 2.80 - 5.60 | 500% | 650 | 100 | 0% | Origins wilderness Wilderness origin | None | BioGenesis |
### Machine armies
The following armies can only be recruited by empires with a Machine founder species and only from robot species. If the empire has Machine Intelligence authority the armies will also be immune to Morale damage.
| Individualist army | Auth machine intelligence Machine Intelligence army | Mec. Cost cost | Bio. Cost | Nomad toggle Cost | Time | Upkeep | Mod army damage mult Base Damage | Army morale damage Morale Damage | Mod army collateral damage mult | Mod army health | Mod army morale | Mod country war exhaustion | Required technology | Uses species |
| **Combat Android Army** | **Hunter-Killer Army** | Minerals 100 | Food 125 | Alloys 50 | Time 90 | Energy Credits 1 | 1.50 - 3.00 | 1.50 - 3.00 | 200% | 200 | 200 | 50% | | Yes |
| **Advanced War Android Army** | **Battle Frame Army** | Minerals 200 | Food 250 | Alloys 100 | Time 120 | Energy Credits 2 | 2.25 - 4.50 | 3.00 - 6.00 | 200% | 500 | 300 | 100% | Adaptive Combat Algorithms | Yes |
| **Mega War Android** | **Mega-Warform** | Minerals 800 | Food 1000 | Alloys 400 | Time 500 | Energy Credits 8 | 6.00 - 12.00 | 9.00 - 18.00 | 400% | 1200 | 400 | 400% | Biomechanics | No |
### Civic armies
The following assault armies can only be recruited by empires with certain civics.
| Type | Mec. Cost | Bio. Cost | Nomad toggle Cost | Time | Upkeep | Mod army damage mult Damage | Army morale damage Morale Damage | Mod army collateral damage mult | Mod army health | Mod army morale | Mod country war exhaustion | Requirements | Species | DLC |
| **Abominations** | Minerals 50 | Food 63 | Alloys 25 | Time 100 | Energy Credits 0.5 | 2.00 - 4.00 | 3.00 - 6.00 | 250% | 300 | 300 | 50% | Slave Processing Facility Experimental SentencingJudicial R&DCorrective Consciousness Experimental Sentencing | Biological (enslaved) | Shadows of the Shroud |
| **Mimetic Strike Force** | Living Metal 150 | Living Metal 150 | Living Metal 150 | Time 180 | Energy Credits 2 Minerals 1 | 3.00 - 6.00 | 6.00 - 12.00 | 125% | 500 | Immune | 25% | Galvanic SynthesisBiometallic Cartel Galvanic Synthesis Galvanic Synthesis Biometallic Cartel | Any | Infernals |
| **Ember Legion** | Minerals 250 | Food 250 | Alloys 125 | Time 180 | Energy Credits 2 | 3.00 - 6.00 | 6.75 - 13.50 | 125% | 500 | 200 | 25% | Fire Cult | Any | Infernals |
### Enclave armies
The following assault armies cannot be recruited and can only be obtained by purchasing them from an enclave.
| Type | Upkeep | Mod army damage mult Base Damage | Army morale damage Morale Damage | Mod army collateral damage mult | Mod army health | Mod army morale | Mod country war exhaustion | Enclave |
| **Mercenary Army** | Energy Credits 2 | 1.65 - 3.30 | 1.65 - 3.30 | 250% | 200 | 100 | 50% | Overlord Mercenary enclave |
| **Mechanized Mercenary Army** | Energy Credits 5 | 3.3 - 6.6 | 3.3 - 6.6 | 300% | 360 | 200 | 50% | Overlord Mercenary enclave |
| **Assault Wardens** | Energy Credits 2 | 1.65 - 3.30 | 1.65 - 3.30 | 250% | 200 | 100 | 50% | Shadows of the Shroud Mindwardens |
### Other armies
The following assault armies cannot be recruited and can only be obtained from events. They do not have Morale.
| Type | Upkeep | Mod army damage mult Base Damage | Army morale damage Morale Damage | Mod army collateral damage mult | Mod army health | Mod country war exhaustion | Requirements |
| Army psionic Psionic Avatar | — | 7.50 - 15.00 | 15.00 - 30.00 | 100% | 1400 | 500% | Shroud event |
| Army xenomorph Xenofloran Army | — | 3.00 - 6.00 | 6.00 - 12.00 | 500% | 400 | 25% | Origins gardeners Fruitful Partnership Grow Armies special project |
| Army assault m Nanite Warform | — | 15.00 - 30.00 | 90.00 - 180.00 | 500% | 3600 | 400% | Distant Stars A Quiet Stroll event |
| Army undead Skeletal Giant | Energy Credits 1.5 | 4.50 - 9.00 | 13.50 - 18.00 | 350% | 1400 | 50% | Reanimators Strange Mountain Formation anomaly |
#### Unobtainable armies
Some hostile armies are produced by events or a crisis.
| Type | Mod army damage mult Base Damage | Morale Damage | Mod army collateral damage mult Collateral Damage | Mod army health Health | Mod army morale Morale | Source |
| Army xenomorph Mutant Horde | 2.25 - 4.50 | 3.00 - 6.00 | 100% | 400 | Immune | Abandoned Terraforming Equipment Underground Vault The Doorway |
| Army xenomorph Rampaging Forest | 1.50 - 3.00 | 1.50 - 3.00 | 100% | 200 | Immune | Migrating Forests |
| Army xenomorph Enraged Colonists | 0.75 - 1.50 | 0.75 - 1.50 | 100% | 100 | 200 | Rudimentary Robots planet event |
| Army xenomorph Living Snow Warrior | 2.25 - 4.50 | 3.00 - 6.00 | 100% | 400 | Immune | Unusual Snow |
| Army xenomorph Prethoryn Army | 3.00 - 6.00 | 6.00 - 12.00 | 100% | 400 | Immune | Prethoryn Swarm |
| Army assault m C.A.R.E Mega-Warform | 6.00 - 12.00 | 9.00 - 18.00 | 400% | 1200 | Immune | Archaeology map icon Planetary Machinery archaeological site |
| Army undead Subterranean Crystalline Entity | 52.50 - 105.00 | 2625.00 - 5250.00 | 100% | 11000 | Immune | Unexpected Mineral Seams |
| Army undead Giant Undead Army | 4.50 - 9.00 | 4.50 - 9.00 | 350% | 1400 | Immune | Gigantic Skeleton event |
## Devastation
Devastation is a measure of damage inflicted on a world's infrastructure from war. Values range from 0 to 100%. Every 1% Devastation causes a 1% decrease in housing, amenities, trade, resources from jobs, upkeep from jobs and pop growth speed. Pops will not automatically resettle to a world that has at least 10% Devastation or more.
Devastation is primarily caused by orbital bombardment and, to a lesser degree, by Collateral Damage from armies. Assault armies have a Collateral Damage modifier that quantifies how quickly they cause devastation.
Devastation decreases by 0.05% daily if the world is not being invaded or orbited by a hostile fleet.
| Devastation | Orbital Bombardment | | FTL magnet FTL inhibitors | D huge tree Tree of Life | Mod planet migration all pull Immigration |
| Damage to armies | Undesirables Kills pops |
| 0%-9.9% | 50% | No | Functional | Alive | Yes |
| 10%-24.9% | 50% | No | Functional | Alive | No |
| 25%-49.9% | 100% | Yes | Functional | Alive | No |
| 50%-74.9% | 100% | Yes | Disabled | Destroyed | No |
| 75%-100% | 200% | Yes | Disabled | Destroyed | No |


---

<!-- page: Warfare | wiki version tag: 4.4 | potentially outdated: true | DLC: Shadows of the Shroud -->
# Warfare
War
Warfare
Space warfare
Land warfare
As long as there is at least one empire present that is not Fanatic Pacifist, **war** is an almost inevitable aspect in any game and can be anything from a small border skirmish to a massive interstellar war of conquest. Wars are how mid-game and end-game borders are usually drawn. Each belligerent states a war goal of a predetermined "Surrender acceptance" cost; achieving it through imposing war exhaustion, system occupation and relative fleet size. Wars may end with neither side achieving their goal.
Depending on diplomatic agreements, wars may have more than one empire on either side. In that case the empire that declared war and the empire that was declared war upon will be designated war leaders. Only war leaders can offer or accept surrenders or status quos. Empires who are not war leaders can negotiate with the enemy war leader to leave the war via the trade menu. If an empire is part of a Federation the requirements to be able to declare war depend on the War Declaration federation law, and if an empire is an overlord then its subjects may or may not join the war depending on the Overlord Conflicts terms.
Other empires can offer or be asked to join a war via the trade menu. Pacifist empires always refuse if an attacker asks them. Fallen empires and empires too far away always refuse. Empires are more likely to offer to join a war if it's against a Rival or they have claims on the enemy's systems and less likely if they are far from the war.
When an AI empire is about to declare war, it will first move fleets towards the border of the target. Targeted empires that have any military intel on the aggressor will receive a warning, with higher military intel levels providing a more accurate estimate on when war will be declared. AI allies in a war will occasionally send their fleets to follow the fleets of the war leader.
## Casus belli and wargoals
In order for an empire to start a war, it needs a Casus Belli – a reason to declare war. Each casus belli grants access to at least one type of wargoal, which represents the purpose of the war. Once a war is declared, the attacked empire has a year to choose its wargoals.
All wars, regardless of wargoals, has the following common effects, triggered before any other effects:
- Status quo effect: Each side keeps all systems they have fully occupied if they have claims on them. This excludes the defender's capital, in case of status quo the defender will retain its capital system regardless of occupation.
- Victory effect: Winner gain control of all systems with claims from the loser, even if not occupied. All systems occupied by the loser are returned, regardless of claims.
Surrender acceptance modified by −10 per unoccupied claimed system, and −100 per unoccupied claimed colonized system.
| Casus belli and wargoals | Requirements | Surrender acceptance value | Victory effect | Status quo effect |
| - **Claim** - Diplomacy war Conquer | Existing claims on the target's systems | **0** | Generate 25% less threat. | Generate 25% less threat. |
| - **Counterattack** - Diplomacy war Counterattack | - Mutual Defense The Enemy of My Enemy resolution (3) - No.pngDiplomacy restore community Target is not a member of the Galactic Community - Diplomacy war Target is at offensive war with a Galactic Community member | **0** | Generate 33% less threat. | Generate 33% less threat. |
| - **Animosity** - Diplomacy opinion Humiliate | - Either: - Diplomacy rivalry Rivalry - Mutual Defense Castigation Proclamation resolution (4) - Diplomacy war 2 Defender | −25 | Gain 100 Influence. Loser gains Influence −33% monthly influence gain and Mod pop happiness −10% happiness for 10 years. If the loser had the Supremacist Diplomatic Stance policy, it is changed to Diplomatic stance belligerent Belligerent. | |
| - **Ideology** - Diplomacy force ideology Impose Ideology | - Menu icon policies War philosophy policy set to *Liberation Wars* - No.pngGestalt consciousness Target is not a Gestalt Consciousness | −100 | Loser and all its individualist subjects are forced to shift ethics towards those of the victor and their rulers are replaced. Loser will leave a federation if it's part of one and any rivalry with the attacker is ended. Authority is also shifted to that of the winner unless the winner has Corporate authority. If the winner has the Shared Burdens or Crusader Spirit civics and the loser does not, they gain them. If the loser has the Shared Burdens or Crusader Spirit civic while the winner does not they lose them. If the loser has a sovereign civic it gets removed. | If at least 1 colonized system is fully occupied, then all systems fully occupied by the attacker will be turned into an empire with the attacker's ethics and the Origins separatists Liberated origin. |
| - Apocalypse **Despoliation** - Diplomacy war Plunder | Barbaric Despoilers civic | −25 | Take 250 Energy Credits Energy and Minerals from the loser for every planet they control, even if they didn't have enough. Loser gets −20% Energy Credits Energy and Minerals for 10 years. During the war, if the attacking empire invades and captures the capital of the defending empire, there is a 90% chance to steal one of the defenders owned Relics. | |
| - MegaCorp **Expropriation** - Diplomacy commercial pact Expel Corporation | - No.pngDiplomacy commercial pact Commercial Pact with the target empire - No.pngDiplomacy federation Members of the same Federation - Corporate empire has at least one branch office on an owned planet | −50 | Corporate empire closes all branch offices on the attacker's planets. Gain 1000 Trade value Trade per branch office. | Corporate empire closes all branch offices on the attacker's planets. Corporate empire gains 1000 Trade value Trade per branch office. |
| - MegaCorp **Hostile Takeover** - Diplomacy commercial pact Seize Assets | - Corporate Both empires have Corporate authority - Yes Target has at least one branch office - No.pngCriminal Heritage Criminal Heritage civic | −75 | All branch offices on planets whose owners have a commercial pact or federation with victor are transferred to the victor. If loser is part of a federation, branch offices on other members' planets are kept. | |
| - MegaCorp **Claim the Galatron** - Diplomacy closed borders Take Galatron | - R galatron Target empire used the Galatron relic - Menu icon policies War philosophy policy set to *Unrestricted Wars* - No.pngGestalt consciousness Gestalt Consciousness | −40 | Gain the Galatron relic and 100 Influence influence. Loser loses all of its Influence and gains Influence −33% monthly influence gain and Mod pop happiness −10% happiness for 10 years. | Attacker gains 1000 Energy Credits energy. |
| - MegaCorp **Galatron Access Denied** - Diplomacy closed borders Seize Galatron | - R galatron Target empire used the Galatron relic - Diplomacy closed borders Target empire has closed borders - No.pngDriven Assimilator Driven Assimilator - No Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct | −40 | Gain the Galatron relic and 100 Influence influence. Loser loses all of its Influence and gains Influence −33% monthly influence gain and Mod pop happiness −10% happiness for 10 years. | Attacker gains 1000 Energy Credits energy. |
| - Nemesis **Trial of Advancement** - Diplomacy seize council seat Council Seat | - Target is a member of the Imperial Council - Resolution create council By Trial of Advancement resolution | −100 | Replace the loser in the Imperial Council. | |
| - Galactic Paragons **Pirate Raid** - Diplomacy war Plunder | Letters of Marque civic or Captain Ness | −25 | Take 500 Energy Credits Energy and 50 Minerals from the loser for every planet they control, even if they didn't have enough. Loser gets −20% Energy Credits Energy and Minerals for 10 years. | |
| - Shadows of the Shroud **Proxy War** - Diplomacy war Proxy War | Can only be used for a Proxy War | −100 | Generate 33% less threat. | Generate 33% less threat. |
| - Nomads **Nomadic Raiding Right** - Diplomacy waystation Nomadic Raid | - Nomad toggle Both empires are Nomadic - Yes Both empires have an arkship in the same system or adjacent waystations | −50 | Attacker gains all disabled waystations and arkships and takes all resources stored in waystations adjacent to its own waystations. | Attacker gains all disabled waystations. |
| - Nomads **Demarcation** - Diplomacy waystation Nomadic Expulsion | - Spaceport 1 Target has a waystation inside borders - No.pngDiplomacy waystation Wayline Pact | −100 | Nomadic empire loses all waystations in the attacker's systems and their stockpiles are transferred to the settled empire's stockpile. For the duration of the truce the nomadic empire can't enter the borders of the settled empire. | Nomadic empire loses all waystations in the attacker's systems and their stockpiles are transferred to the nomadic empire's stockpile. For the duration of the truce the nomadic empire can't enter the borders of the settled empire. |
| **Punishment** - - Diplomacy opinion Humiliate - Diplomacy opinion Stop Atrocities - Diplomacy opinion Outlaw AI - Diplomacy opinion Cleanse Holy Worlds - Diplomacy opinion Decontaminate Border Territories | - Origins elder race Only available to fallen empires - Either the fallen empire's demand was refused or they were rivaled | **0** | The refused demands are enforced. If the losing empire is not a Gestalt consciousness Gestalt Consciousness, its ruler will also be killed by the winning fallen empire, unless they are the Ancient Caretakers. Loser loses all of its Influence, gains Influence −33% monthly influence gain and Mod pop happiness −10% happiness for 10 years. If the loser had the Supremacist Diplomatic Stance policy, it is changed to Diplomatic stance belligerent Belligerent. If the loser had the Cosmogenesis ascension perk it also gains Mod country all tech research speed −50% research speed for 10 years. | |
### Subjugation CBs
Subjugation CBs seek to end the independence of the targeted empire. If it has any subjects, the effects will apply to them as well. And if the loser is part of a Federation, it will leave it. Subjugation CBs cannot be used if all systems of the targeted empire are already claimed or against a fallen empire, the Custodian or the Galactic Emperor. All of them have a surrender acceptance of −100. Using them for a Proxy War costs 200 Influence.
In case of a status quo, if at least 1 colonized system is fully occupied then all systems fully occupied will be turned into a new empire with the Liberated origin and the victory conditions will be imposed upon it.
| Casus belli and wargoals | Requirements | Victory subjugation |
| - **Subjugation** - Diplomacy isvassal Vassalize - Diplomacy istributary Make Tributary - Diplomacy istributary Make Subsidiary | Superior relative power to the target empire. - No.pngDriven Assimilator Driven Assimilator - No.pngDevouring Swarm Devouring Swarm - No.pngFanatic Purifiers Fanatic Purifiers and not same species - No.pngDetermined Exterminator Determined Exterminator and not machine species | Diplomacy isvassal Subject (initial terms of agreement and Trade cat loyalty Loyalty depend on the Menu icon policies Subjugation War Terms policy) |
| - **Imposed Inclusion** - Diplomacy pathofchains Bring Into Fold - Diplomacy issatrapy Call for Satrapies | - Galactic Nemesis ascension perk or The Horde - No Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct | Diplomacy isvassal Subject (initial terms of agreement and Trade cat loyalty Loyalty depend on the Subjugation War Terms policy) |
| - Federations **Hegemon** - Diplomacy federation Establish Hegemony | Federation hegemony President of a level 3+ Hegemony federation - No.pngDiplomacy federation Target is not in federation | Federation hegemony Hegemony member |
| - Federations **Scion** - Diplomacy isvassal Bring Into Fold | 1 Scion origin | Diplomacy hasvassal Scion of the same overlord |
| - Nemesis **Imperial Crusade** - Diplomacy imperial crusade Force Into Imperium | Resolution galactic market Imperial Crusade resolution | GalacticEmpire mainButton Galactic Imperium member |
### Paired CBs
The following CBs are paired together. If an empire starts a war with either of the paired CBs, the defender will automatically use the other casus belli and cannot pick another one.
| Casus belli and wargoal 1 | Casus belli and wargoal 2 | Requirements | Victory effect | Status quo effect | Notes |
| **Subject** - Diplomacy integrating Independence | **Subject** - Diplomacy isvassal Assert Overlordship | - Diplomacy isvassal Subject and overlord - Diplomacy federation Subject not in a federation with overlord | If the subject wins, it becomes independent and the former overlord loses all claims on the former subject's systems. | The subject becomes independent and the former overlord gains claims on the former subject's systems. | |
| **Secession** - Diplomacy integrating Leave Hegemony | **Secession** - Diplomacy isvassal Assert Hegemony | - Diplomacy federation President refused member to leave federation - No Federation is at war | If the attacker wins, it leaves the federation and the president loses all claims on the former member's systems. If the president wins, both empires gain a temporary Diplomacy opinion −20 opinion towards each other. | The attacker leaves the federation and the president gains claims on the former member's systems. | All empires that have the same casus belli as part of the same federation can be invited as attackers. |
| **Allegiance War** - Diplomacy secret fealty Secret Fealty | **Allegiance War** - Diplomacy secret fealty Maintain Servitude | Diplomacy secret fealty Secret Fealty from one of target's subjects | If the attackers win, all empires that pledged Secret Fealty to the main attacker will become the attacker's subjects and gain +2.5 Monthly Trade cat loyalty Loyalty for 10 years. If the defender wins, the attacking subjects will gain +5 Monthly Trade cat loyalty Loyalty for 5 years and cannot pledge Secret Fealty during that time. | The subject cannot pledge Secret Fealty for 5 years. | All empires which swore secret fealty to the attacker will join the attacker's side. |
| **Imperium** - Diplomacy restore community Restore Community | **Imperium** - Galactic Imperium Crush the Rebellion | - Nemesis *Imperium: Spark Rebellion* operation | Losers gain −60% Diplomatic weight Diplomatic Weight for 6 years. If the attackers win, the Galactic Imperium becomes the Galactic Community again. If the defenders win, the Galactic Imperium gains 100 Imperial Authority. | All attackers leave the Galactic Imperium and form a federation. | |
| **Imperial Rebuke** - Diplomacy opinion Imperial Rebuke | **Animosity** - Diplomacy opinion Humiliate | - Diplomacy rivalry Rivalry - Galactic Emperor | Gain 100 Influence. Loser loses all of its Influence, gains Influence −33% monthly influence gain and Mod pop happiness −10% happiness for 10 years. If the loser had the Supremacist Diplomatic Stance policy, it is changed to Diplomatic stance belligerent Belligerent. If the defenders win, the Galactic Imperium loses 25 Imperial Authority. | | |
#### Total War
Certain paired CBs have as objective the complete destruction of the opposing empire will cause a Total War. In Total Wars all occupied systems automatically change ownership. Their new owner will be the participant with the highest claim count on it or the nearest war participant if none of them claim the system. In case of a status quo each side keeps all conquered systems. What happens if a Nomadic empire conquers a planet during a Total War depends on the Total War Behavior policy.
During a Total War surrender is not possible - the war continues until either one side is fully conquered or a status quo. If a defeated empire had starbases in uncolonized systems that were not conquered, they are removed, making the territory neutral again.
Proxy War with a Total War casus belli costs 200 Influence.
| Casus belli and wargoal 1 | Casus belli and wargoal 2 | Requirements | Notes |
| **Containment** - Diplomacy war End Threat | **Subjugation** - Diplomacy isvassal Domination | Yes Awakened Empire | |
| **Purification** - Diplomacy war Cleansing | Fanatic Purifiers or Determined Exterminator | |
| **Cleansing Blaze** - Diplomacy war Devastation | Scorched World Heralds or Pyromanic Instinct | |
| **Hunger** - Diplomacy war Absorption | Devouring Swarm or Behemoth level 5 Behemoth Fury ambition level 5 | |
| **Sublimation** - Diplomacy war Assimilation | Driven Assimilator | |
| **Existential Expulsion** - Diplomacy pathofblood Wipe Them Out | Existential Campaigns technology or Galactic Nemesis ascension perk | Starbases are instantly destroyed instead of being captured in battles. |
| **Psionic Containment** - Diplomacy war Psionic Containment | Mindwardens against Psionic or Trait latent psionic species Latent Psionic founder species | |
| **Imposed Inclusion** - Diplomacy issatrapy Call for Satrapies | Warrior Culture The Horde is the target | |
| **Fired the Dyson Gun** - Diplomatic rival mutual icon Fired the Dyson Gun | Nomads Target hit a system with a Stellar Cannon | |
| **Colossus** - Diplomatic rival mutual icon Total War | **Stop Colossus** - Diplomatic rival mutual icon Stop Colossus | Apocalypse Either empire has a Colossus | War will not end if the colossus is destroyed |
| **Renegade Containment** - Diplomatic rival mutual icon Preemptive War | **Self-Defense** - Diplomatic rival mutual icon End Threat | - Mutual Defense resolution 5 - No.pngDiplomacy restore community One empire is not a member of the Galactic Community | |
| **Crisis War** - Diplomacy pathofblood Crisis War | **Crisis War** - Diplomacy pathofblood Crisis War | Resolution declare crisis Declare Crisis resolution | Can be ended by the Resolution declare crisis Repeal Crisis resolution |
| **Raid Contract** - Diplomacy waystation Raid | **Animosity** - Diplomacy opinion Humiliate | Contract raid planet small Raid Planet contract | War ends when the contract is complete |
| **Payback** - Diplomacy pathofblood End Threat | **Payback** - Diplomacy istributary Impounding Assets | Origins payback Payback origin story choice | |
| **Event** - Diplomatic rival mutual icon Machine Uprising | **Event** - Diplomatic rival mutual icon Machine Uprising | Navbar icons situation Creator empire and AI rebellion | Victor gains 2000-6000 Unity and 200-600 Influence |
| **Event** - Leviathans War in Heaven | **Event** - Leviathans War in Heaven | Leviathans Awakened Empire | |
| **Event** - First Contact Worst Contact | **Event** - First Contact Worst Contact | Origins fear of the dark Fear of the Dark first contact choice | |
| **Event** - Shadows of the Shroud The Psionic War | **Event** - Shadows of the Shroud The Psionic War | Mindwardens story choice | |
## Claims
While casus belli and wargoals represent the purpose of a war, **claims** represent territorial ambitions — the systems which will be controlled by the victor. Which systems can be claimed depends on an empire's War Philosophy policy, with the Unrestricted Warfare philosophy allowing for the claiming of any system not owned by a fellow Federation member. It is possible to claim the same system multiple times to gain a stronger claim on it, which can outbid the competing claims of allies when going to war together. If multiple empires have the same number of claims on a system, the oldest claim is considered the strongest. In general, claims are expensive in the early game and become less so later on to allow for more decisive wars to be fought. Claims cannot be rescinded while at war.
Claims have a base cost of 50 influence, modified by the following:
- +25 per hyperlane distance from owned territory
- +25 if the system has an upgraded Starbase (i.e. not just an Outpost)
- +25 if the system is colonized
- All costs are increased by +100% during an offensive war
- All costs are reduced by −20% if the claimed system belongs to a Rival
If the modifier reaches a total of −100%, claims then cost 0 influence.
Defenders can freely claim systems owned by their attackers in a defensive war regardless of their War Philosophy policy. Any system lost by any side during a conquest war or total war will give the former owner 10 claims on it.
Winning war with any wargoals, Conquer or not, will always enforce all claims made by the victorious empires before any other effects, regardless of whether these systems were occupied. For example, an empire winning a war with the Subjugation casus belli will annex all claimed systems from the loser before making a Vassal of the loser's remaining systems. Therefore, if enforcing all claims would lead to the destruction of the target empire, casus belli like Ideology and Subjugation will become unavailable. The Claim casus belli instead benefits a reduced threat generation.
## Ending wars
Wars can end in two ways: With the surrender of either side or with a negotiated Status Quo peace.
**Surrender** means that the victor's wargoal is enforced; any claims the winning side has on the losing side are automatically ceded regardless of occupation status and the defeated empire is forced to keep borders open towards the attacker for 10 years. All wars except those of independence have a negative surrender acceptance, which are countered by factors such as relative navy strength (up to +50 toward surrender cost), war exhaustion (up to +100 toward surrender cost) and occupation percentage (up to +100 toward surrender cost). If an empire and all of its allies (if any) has lost control of all of its systems and/or planets during the war, then a surrender will occur automatically.
**Status Quo** means that the war has reached a point where neither side is able to score a decisive victory against the other or all wargoals have been achieved decisively before any major battles took place, and both sides agree to cease hostilities and settle for whatever gains or losses they have acquired/suffered. Under a Status Quo peace, all **fully** occupied systems claimed by a belligerent empire are ceded to the belligerent with the strongest claim. In the case of a tie, whoever has the oldest claim on the system is considered the stronger claimant. In addition both sides must keep their borders open towards each other for 10 years. Since AI won't surrender to a Total War, they can end only in Status Quo or the destruction of one empire. Status Quo can be enforced by either side as soon as 24 months have passed since the opposing side reached 100% war exhaustion, and if both sides reach 100% war exhaustion, the Status Quo is enforced automatically after 24 months.
### War exhaustion
War Exhaustion goes from 0% to 100%, and measures the total weariness and attrition suffered by all empires on one side in a war. War exhaustion goes up from suffering losses during space and ground warfare, destruction of planets (either from Colossus weapons or Armageddon Bombardment), and a passive accumulation over time called Attrition. When a side's war exhaustion hits 100% they can be forced into a status quo peace after 24 months. The speed at which war exhaustion accumulates is influenced by factors such as ethics, traditions, technology and the amount of claims being pressed - an empire that is fighting to hold onto a handful of border systems will tire faster in a costly conflict than one whose very independence is being threatened. War exhaustion also means that an empire that is losing a war can still fight to minimize their territorial losses by inflicting high war exhaustion on the enemy.
If all of an empire's worlds are occupied or all its arkships are disabled they will start to take 1% Attrition each month.
War exhaustion gain can be lowered by the following factors:
If these modifiers add up to −100%, then no War exhaustion will ever be accumulated.
| War exhaustion gain0 | |
| Source | Effect |
| Relentless Aggression (Galactic Nemesis Level 2) Relentless Aggression ambition perk (Galactic Nemesis Level 2) | −75% |
| Blazing Armada (Galactic Hyperthermia Level 4) Blazing Armada ambition perk (Galactic Hyperthermia Level 4) | −50% |
| Democratic Surrogacy authority swap | −50% |
| Origins endbringers Embracing the End Shroud blessing | −50% |
| Never Surrender tradition | −25% |
| Gestalt consciousness Gestalt Consciousness ethic | −20% |
| Nationalistic Zeal civic | −20% |
| Supremacist diplomatic stance | −20% |
| Display of Power agenda | −5% (initial) −20% (launch) |
| Impenetrable Border agenda | −5% (initial) −20% (launch) |
| Military Buildup agenda | −20% (launch) |
| Colossus Project ascension perk | −15% |
| Cycle of Conflict Shroud cycle | −13% |
| Warrior Culture civic | −10% |
| Diplomatic stance belligerent Belligerent diplomatic stance | −10% |
| Tech interstellar campaigns Interstellar Campaigns technology | −10% |
| Galactic Campaigns technology | −10% |
| Echo In Eternity Inspired Rhetoric leader event modifier | −10% |
| Rules of War Demobilization Initiative resolution (5) | −5% |
| Rules of War Last Resort Doctrine resolution (4) | −5% |
| Rules of War Independent Tribunals resolution (3) | −5% |
| Rules of War Reverence for Life resolution (2) | −5% |
| Prime Scorcher councilor job | −2% per level |
| Cycle of Harmony Shroud cycle | +13% |
## Proxy wars
| | |
| Shadows of the Shroud | Available only with the Shadows of the Shroud DLC enabled. |
Empires with the Secret Societies civic can start wars between other empires as long as all empires have completed First Contact with each other. Starting a Proxy War requires either 70 Trust or 60 Infiltration with the empire declaring the Proxy War. Proxy Wars can use any casus belli unlocked by the empire declaring war as well as the Proxy War casus belli. Multiple empires can be invited to join the attacker side as long as the requirements are met with each empire. Empires that are Fanatic Xenophobe, Barbaric Despoilers, Criminal Heritage, Driven Assimilator, Bodysnatcher or Genocidal cannot be made to start a Proxy War.
Starting a Proxy War costs Influence and either Infiltration or Trust depending on which one is used.
- Claims and Proxy War costs 90 Influence and 30 Infiltration or Trust
- Subjugation CBs and well as CBs that start a Total War cost 150 Influence and 50 Infiltration or Trust
- Other CBs cost 80 Influence and 25 Infiltration or Trust
For every attacker invited in the proxy war there is a 10% chance that the reason for the war is discovered. If it is discovered, every empire on either side of the war will lose a temporary −200 Opinion with the empire that started the proxy war. If the empire that started the proxy war joined the Galactic Community it will also receive −20% Diplomatic Weight for 10 years.
If the Nemesis DLC is also installed, empires that finish the Subterfuge tradition tree also gain the ability to start a Proxy War but the cost is increased by 25%.
## War names
Wars will always be named after the attacker and the defender, followed by one of the following names depending on the wargoal:
| Name | Wargoal | Other requirements |
| War | Any | Offensive war against a Fallen Empire |
| - Federation War - Galactic War - Great War - War of the Alliances | Any | War between two Federations |
| - Annexation Attempt - Territorial Invasion - War of Aggression - War of Conquest | Conquer | |
| - War of Beliefs - War of Ideologies - War of Philosophies | Impose Ideology | |
| - Border War - Confrontation - War of Humiliation - War of Rivalry | Humiliate | Regular empire |
| Punitive Expedition | Humiliate | Fallen Empire |
| Anti-AI Police Action | Outlaw AI | |
| Buffer Zone Creation | Decontaminate Border Territories | |
| Holy Purge | Cleanse Holy Worlds | |
| Moral Intervention | Stop Atrocities | |
| - Freedom Struggle - Independence War - Secessionist War - War of Independence - War of Liberation | Independence | |
| - Servitude Campaign - War of Obedience - War of Overlordship - War of Subjugation | Vassalize | |
| Tributary War | Make Tributary | |
| Enforced Sponsorship | Make Subsidiary | |
| The War In Heaven | War in Heaven | |
| Holy World War | Make Dominion | Target destroyed a Holy World |
| - Intervention War - Preemptive Action - Preventative War - Self Protection War | End Threat | |
| - War of Cleansing - Xeno Filth Removal - Xeno Purification | Cleansing | Fanatic Purifiers civic |
| - Extermination Campaign - Organic Disinfection Program - Organic Euthanization War | Cleansing | Determined Exterminator civic |
| - Absorption War - Biomass Accumulation - Great Gorging | Absorption | Devouring Swarm civic |
| Machine Uprising | Machine Uprising | |
| Subsidiary Acquisition | Make Subsidiary | |
| Hostile Takeover | Hostile Takeover | |
| - Embargo War - Expulsion War - War of Expropriation | Expel Corporation | |
| War for the Galatron | Take Galatron | |
| Crisis War | Crisis War | |


---

<!-- page: Starbase | wiki version tag: 4.5 | potentially outdated: false | DLC: Ancient Relics, Cosmic Storms -->
# Starbase
Starbases are upgradeable military installations that establish and secure ownership of star systems.
## Mechanics
Mammalian Citadel
### Construction
Constructing a starbase requires first fully surveying the desired system.
The build cost is 100 alloys if Mechanical shipset or 50 alloys and 175 food if using Biological shipset, and an additional influence cost on top of that.
The influence cost is a base of 75, multiplied by the number of hyperlane jumps, including bypasses, between the target systems and the empire's closest owned system. This is reduced by the Slingshot to the Stars origin, which reduces the distance multiplier by 75%. For example, an adjacent system (1 jump) costs 75 influence, a system 2 jumps away costs 150 influence, or 94 influence with Slingshot to the Stars. Other modifiers to the total influence cost can be found below.
| Starbase influence cost0 | |
| Source | Effect |
| Devouring Swarm civic | −50% |
| Fanatic xenophobe Fanatic Xenophobe ethic | −40% |
| Determined Exterminator civic | −30% |
| Xenophobe ethic | −20% |
| Interstellar Dominion ascension perk | −20% |
| Reach for the Stars tradition | −10% |
Once built, the starbase will appear orbiting the center point of the system. A starbase cannot be destroyed by any regular means; when a starbase is reduced to 0 hull points it is disabled, but not destroyed.
A starbase can be destroyed by:
- being dismantled by its owner during peacetime if it is of no more than outpost level (higher-level starbases will need to be downgraded first) and the system is not colonized.
- being reduced to 0 hull points, and the attacker was a Crisis faction or using the Existential Expulsion casus belli
- a star in the system of the starbase being cracked by a Star-Eater.
- its owner has been destroyed and the system isn't fully occupied by who has claims upon it.
If a starbase is dismantled or destroyed, the system reverts to being neutral and unowned and can then be claimed by any empire. Stations in the system will become unowned and slowly lose health.
If a system has a colony, but no starbase, and there is no hostile fleet present nor the colony is occupied, a new outpost will be built at the start of the next month.
### Upgrades
Besides the initial influence cost, upgrading the starbase to a higher level costs either alloys or a mixture of alloys and food. Apart from increasing the starbase's base potency and durability upgrades enable the construction of modules and buildings, each of which offer additional capabilities, and enable it to better contribute to your empire beyond its normal role of system control.
One such important module is the Shipyard, which enables the construction of ships at the starbase, and having multiple allows it to effectively act as a "fleet manufactory" by constructing several ships simultaneously in parallel. Shipyard build order is independent from the main build order of starbase. Another important module is the Gun Battery, which adds two Medium weapon slots directly to the starbase, and one extra defense platform capacity. An entire starbase outfitted with multiple becomes a wall of guns, useful for delaying early game fleet aggression and acting as a stopgap until your more powerful and mobile fleets can arrive.
Though it is not possible to design a starbase, its components will be auto-fitted with the latest advanced technology as soon as they are made available (at no additional cost to the owner).
### Starbase capacity
The number of upgraded starbases that an empire can support without penalty is determined by the Starbase Capacity. Every upgraded starbase exceeding that capacity adds 25% upkeep for all starbases. Any penalty to upkeep also affects the upkeep of modules and buildings on starbases. Regardless of their level, each starbase above "outpost" level occupies only one capacity slot.
The base Starbase Capacity is 3. This is increased by 1 for every 10 owned systems, and can also be increased by the following:
| Starbase capacity0 | |
| Source | Effect |
| Tech strategic coordination Strategic Coordination Center (Stage III) | +6 |
| Grasp the Void ascension perk | +5 |
| Trading Posts civic | +4 |
| Tech strategic coordination Strategic Coordination Center (Stage II) | +4 |
| Fortify the Border edict | +2 |
| Leader trait bg basic.pngLeader trait unyielding.pngUnyielding Unyielding tradition tree adoption effect | +2 |
| Fortress Doctrine tradition | +2 |
| Stellar Expansion technology | +2 |
| Tech manifest destiny Manifest Destiny technology | +2 |
| Tech strategic coordination Strategic Coordination Center (Stage I) | +2 |
| Tech repeatable improved starbase capacity Interstellar Expansion technology (repeatable 5 times) | +1 |
If the need arises, an empire can always downgrade existing starbases back to outpost level to reduce the number of upgraded starbases to within the cap.
## Warfare behavior
Systems with starbases above outpost level require 25 more influence to claim. Additionally, those starbases grant a higher war-score if occupied successfully (**10** occupation value). During war, an attacker must disable the enemy's starbase within the system in order to be able to seize control of any colonies within said system. As starbases cannot be destroyed, this is achieved by reducing the Hull points down to 0, disabling the starbase. The starbase will then remain incapacitated for a duration of 30 days (after the latest attack), during which time any military ships in close proximity to the starbase will be able to gain control over it. If control of the starbase is uncontested, it will enter a self-repair phase and then become operational again as soon as it regains 5% Hull points. When a starbase is disabled, control of the starbase will be assigned to its owner, the war participant with the strongest system claim, or the war participant with the nearest fleet, in that order.
Occupied starbases are fully operational and can repair ships of the side that controls it, inhibit FTL for "enemy" ships, and all empire-wide bonuses will also be applied, including *home territory* modifiers. However, the buildings and modules cannot be changed, and the starbase cannot be upgraded or downgraded, although it can be returned to the owner. If a starbase is occupied all stations in the system will be taken over by the occupier. The Army Builder tab will also display all armies currently being recruited by its original owner.
It is worth noting that auto-upgrading a starbase can "gift" higher tech components to occupied starbases (including FTL inhibitors), while keeping their own more advanced components. They will stay equipped even if said starbase is reclaimed back, so repeated re-conquering might become harder for both sides.
Starbases have the following inherent bonuses, making their weapons stronger than those of ships and platforms:
- +50% Fire Rate
- +20% Weapons Range
After the FTL Inhibition technology has been researched upgraded starbases will include an FTL inhibitor which prevents enemy ships from leaving the system via any hyperlane other than the one they arrived through until the starbase is disabled or occupied.
## Level
A starbase is auto-fitted with the latest components as soon as they are available to the empire. This is done automatically and has no additional cost for the empire - as such this also does not affect a starbase's level upgrade cost.
The weapon slots are fitted with the most effective kinetic and energy weapons (though not necessarily by equal division). The utility slots are divided equally between shield and armor components (auto-fitting does not add hull components here), while the auxiliary slot uses standard auto-fitting of a shield capacitor or auxiliary fire-control (whatever is available in order of priority).
Upgrading a starbase requires the technology of the same name and can only be done in sequential order - meaning that upgrading a basic outpost to a citadel requires going through every level in between to get to the desired level. Downgrading a starbase reduces it to outpost level immediately and removes all buildings and modules. Defense platforms will remain even if above the outpost's capacity. Any resources invested into the starbase prior to downgrading will not be refunded.
Starting from starport level, all starbases have an FTL inhibitor if the FTL Inhibition technology has been researched.
**Note:** The table lists the *base* properties of each starbase level. The actual values themselves will differ due to one's progress in-game (technology, tradition, and etc.), existing modifiers (if any) as well as individual starbase composition (buildings, modules, and etc.).
| | Level | Ship size | Mechanical cost | Biological cost | Time | Upkeep | Modules | Buildings | Platforms | Hull | Armor | Weapons | Utilities | Repairs docked fleets |
| 1 | **Outpost** | 20 | Alloys 100 | Alloys 50 Food 175 | Time 100 | Energy Credits 1 | Building module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | 3 | Health 5000 | Armor 1000 | Medium 1 | Large 2 Auxiliary 1 | No |
| 2 | **Starport** | 40 | Alloys 200 | Alloys 100 Food 350 | Time 360 | Energy Credits 2 | Building module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | 6 | Health 10000 | Armor 2000 | Medium 3 | Large 4 Auxiliary 1 | Yes |
| 3 | **Starhold** | 60 | Alloys 500 | Alloys 250 Food 875 | Time 720 | Energy Credits 3 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot | 9 | Health 20000 | Armor 5000 | Medium 5 | Large 8 Auxiliary 1 | Yes |
| 4 | **Star Fortress** | 80 | Alloys 1250 | Alloys 625 Food 2187 | Time 1080 | Energy Credits 4 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module locked slot | 12 | Health 40000 | Armor 10000 | Medium 7 | Large 12 Auxiliary 1 | Yes |
| 5 | **Citadel** | 100 | Alloys 3500 | Alloys 1750 Food 6125 | Time 1440 | Energy Credits 5 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | 15 | Health 80000 | Armor 20000 | Medium 13 | Large 24 Auxiliary 1 | Yes |
## Modules
Depending on its level a starbase can support up to 6 modules, which are visible on the starbase. It is possible to construct multiple modules of the same type and the starbase will be described in the outliner depending on the majority module type. Each module takes 180 days to construct.
| Module | Cost | Upkeep | Effects | Requirements | DLC |
| **Anchorage** | Alloys 50 | Energy Credits 1 Trade value 4 | - +5 Naval capacity - +3 with Naval Logistics Office building | | |
| **Ancient Rampart** | - Alloys 50 - Minor artifacts 125 | Energy Credits 1 | - Defense platform cap +2 Defense platform cap - Health +15% Station hull points - Armor +15% Station armor points - Health +5% Defense platform hull points - Damage +5% Defense platform damage - With Archaeo-Engineers: - Armor +5% Station armor points - Armor +10% Station armor hardening | Ancient Rampart **Ancient Rampart** | Ancient Relics |
| **Detection Array** | Alloys 100 | Energy Credits 1 | Cloaking detection +1 Detection strength | Detection Array **Detection Array** technology | First Contact |
| **Vivarium Tank** | Alloys 50 | Energy Credits 1 | - +10% Space fauna growth rate - +50 Vivarium capacity | Gravity Snares technology | Grand Archive |
### Fleet modules
Fleet modules allow the starbase to construct utility ships as well as either military ships or space fauna. Multiple fleet modules may be constructed to produce multiple ships or space fauna in parallel but only one type of fleet module can be constructed on a starbase. Both fleet modules 50 alloys and have an energy upkeep of 1 unit per month.
| Module | Effects | Requirements |
| **Shipyard** | - Yes Can produce military ships | |
| **Beastport** | - Yes Can produce space fauna - +25 Vivarium capacity | Artificial Breeding technology |
### Defenses
Defense modules add additional weapons to the starbase and increases its Hull and Armor by +10% each. Defense modules take 180 days to construct and their upkeep is 1 Energy as well as the upkeep of the installed weapons.
| Module | Cost | Weapons added | Required technology | DLC |
| **Laser Battery** | Alloys 120 | - Medium Latest laser component - Medium Latest laser component | | |
| **Mass Driver Battery** | Alloys 120 | - Medium Latest mass driver component - Medium Latest mass driver component | | |
| **Particle Launcher Battery** | Alloys 120 | - Guided Latest particle launcher component - Guided Latest particle launcher component | Proton Launchers | |
| **Swarmer Missiles** | Alloys 120 | - Medium Latest swarmer missile component - Medium Latest swarmer missile component | Swarmer Missiles | |
| **Hangar Bays** | Alloys 120 | Hangar Latest hangar component | Carrier Operations | |
| **Amoeba Flagella Hangars** | Alloys 120 | Slot bg.pngShip part amoeba strike craft 1.pngAmoeba Flagella | Amoeba Breeding Program | |
| **Swarm Strikers Hangars** | Alloys 120 | Slot bg.pngShip part swarm strike craft.pngSwarm Strikers | Swarm Spawning Pools | |
| **Scourge Missiles** | Alloys 120 | Slot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge Missile | 1 Scourge Missiles | |
| **Ancient Cavitation Battery** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation Collapser | Tech archaeo lasers Ancient Cavitation Collapser | Ancient Relics |
| **Ancient Macro Batteries** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro Batteries | Tech archaeo mass drivers Ancient Macro Batteries | Ancient Relics |
| **Ancient Driller Drones Hangars** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo strike craft.pngAncient Driller Drones | Tech archaeo strike crafts Ancient Driller Drones | Ancient Relics |
| **Zro Launcher Battery** | - Alloys 120 - Zro 100 | Slot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro Launchers | Tech zro launcher Zro Launchers | Shadows of the Shroud |
| **Psionic Bomber Hangars** | - Alloys 120 - Zro 100 | Slot bg.pngShip part psionic bombers.pngPsionic Bombers | Tech psionic bombers Psionic Bombers | Shadows of the Shroud |
### Economic support
| Module | Cost | Upkeep | Effects | Requirements | DLC |
| **Trading Hub** | Alloys 50 | Energy Credits 2 | Trade value +8 Trade | | |
| **Solar Panel Network** | Alloys 50 | | - Energy Credits +6 Energy - Energy Credits +6 with Unchained Knowledge Astral Studies Network resolution | No.pngAstro-Mining Drones Astro-Mining Drones | |
| **Astro-Mining Bay** | Alloys 25 | | - +15% Mining station output - +10% with Astro-Mining Hub building - Energy Credits +5 Energy - Energy Credits +6 with Unchained Knowledge Astral Studies Network resolution | Astro-Mining Drones | MegaCorp |
## Buildings
Depending on its level a starbase can support up to 4 buildings. Unlike modules, it is only possible to construct a single building of any type. Building cost is reduced by −25% by the **Modular Engineering** technology. Many starbase buildings can also be built on orbital rings.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements | DLC |
| **Resource Silos** | Time 180 | Alloys 50 | | - +5000 Resource storage capacity - +5000 with Tech construction templates **Construction Templates** (+10000 total) | Yes | | |
| **Crew Quarters** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Yes | Individualist | |
| **Crew Gestation Chambers** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Yes | Auth hive mind Hive Mind | |
| **Service Umbilicals** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Yes | Auth machine intelligence Machine Intelligence | |
| **Transit Hub** | Time 180 | Alloys 100 | Energy Credits 3 | - +200% Automatic resettlement chance for every colony in system - Mod planet migration all pull Non-sapient robots can automatically resettle from this system | Yes | - 2 Hyperlane Breach Points technology - Max 1 per system | |
| **Deep Space Black Site** | Time 360 | Alloys 100 | Energy Credits 2 | - Unity +1 Unity - +25% Governing Ethics Attraction for system colonies - +2 Stability for system colonies | No | - Tech living state The Living State technology - Colony System has a colony | |
| **Listening Post** | Time 360 | Alloys 100 | Energy Credits 2 | - +2 Sensor range - +4 Hyperlane detection range - With Unchained Knowledge Astral Studies Network resolution: - +1 Sensor range - +1 Hyperlane detection range - With Tech unusual senses **Unusual Senses**, for each 3 Detection Array Detection Arrays: - +1 Sensor range - Cloaking detection +1 Detection strength | No | Gravitic Sensors technology | |
| **Cordyceptic Reanimation Facility** | Time 180 | Alloys 100 | Food 10 | - Menu icon fleet manager Creates a fleet every 5 years: - If built in Tiyun Ori or Tiyana Vek: - 8 large and 8 small Tiyanki Space Whales - If built in Amor Alveo: - 12 large and 6 small Space Amoeba | No | - Cordyceptic Drones - Must be built in either: - Tiyana Vek - Tiyun Ori - Amor Alveo | Necroids |
| **Interstellar Recruitment Office** | Time 720 | Alloys 50 | Energy Credits 2 | - +1 External Recruitable Leaders per Class - +10% Leader Experience Gain - Unknown +200% Chance to be contacted by a Renowned Paragon | Yes | - Xeno-Linguistics technology - Max 1 per empire | Galactic Paragons |
| **Voidlure** | Time 360 | Alloys 100 | | - +25 Vivarium capacity - Feature Attracts the selected space fauna in 5 years - Feature Hovering over the constructed building will show remaining time - Feature Attracted space fauna will be pacified for the first 12 months even if their species wasn't pacified - Unknown Crystalline Entities requires a pulsar - Unknown Space Amoeba requires a nebula - Unknown Tiyanki requires a Gas Giant in the system - Unknown Voidworm requires a black hole - Unknown Cutholoid requires an asteroid | Yes | - Yes Either: - Domestication tradition tree finished - Origins primal calling Primal Calling | Grand Archive |
| **Gravitational Centrifuge** | Time 360 | Alloys 100 | Energy Credits 2 | Entropy crystals +10 Yearly Crystallized Entropy | No | - Crystallized Entropy ambition perk - Yes System has a Black Hole or multiple stars | Infernals |
### Resource buildings
The following starbase buildings affect resource production or storage. Many of them can only be built if the system contains a certain celestial object.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements | DLC |
| **Hydroponics Bay** | Time 180 | Alloys 50 | Energy Credits 1 | Food +10 Food | Yes | Tech hydroponics Hydroponics Farming technology | |
| **Stellar Observatory** | Time 360 | Alloys 100 | Energy Credits 2 | - Physics research +1 Physics in unary systems - Physics research +3 Physics in binary systems - Physics research +5 Physics in trinary systems - Physics research +10 Physics in black hole systems - Engineering research +5 Engineering in pulsar, neutron star and black hole systems - Dark matter +1 Dark Matter in black hole systems with Dark Matter Drawing technology - Volatile motes +5 Volatile Motes in Viridescent Lightbringer system - Exotic gases +5 Exotic Gases in Viridescent Lightbringer system - Astral threads +1 Astral Threads in galactic core system - AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling +50% Output with Astrometeorology civic - Unchained Knowledge +100% Output with Astral Studies Network resolution | Yes | Subspace Sensors technology | |
| **Nebula Refinery** | Time 360 | Alloys 100 | Energy Credits 2 | - Minerals +10 Minerals - Exotic gases +1 Exotic Gases with Exotic Gas Extraction | Yes | - 1 Zero-G Refineries technology - System hazards icon System is inside a nebula | |
| **Ice Mining Station** | Time 360 | Alloys 100 | | - +15% Mining station output - Expand Planetary Sea Enables the Expand Planetary Sea decision | No | - Hydrocentric ascension perk - Planet frozen Frozen world or ice asteroids in system | Aquatics |
| **Dimensional Shrine** | Time 360 | Alloys 100 | Energy Credits 3 | Unity +10 Unity | Yes | - Dimensional WorshipDimensional Enterprise Dimensional Worship Dimensional Worship Dimensional Enterprise - Yes System has either: - Wormhole map icon Wormhole - L-gate map icon L-Gate - Astral rift map icon Astral Rift - Planet astralscar Astral Scar | Astral Planes |
| **Nanite Harvester** | Time 360 | Alloys 500 | Energy Credits 4 per celestial object | Nanites +0.1 Nanites deposit on every planet, moon and asteroid | No | Nanotech tradition tree | The Machine Age |
| **Pyroclastic Resonator** | Time 360 | Alloys 100 | Exotic gases 1 | - Energy Credits +10 Energy - Energy Credits +5 Energy per Molten World | No | Tech pyroclastic resonation Pyroclastic Resonation technology | Shadows of the Shroud |
### Module support buildings
The following buildings enhance the capabilities of starbase modules. They require at least one of the said modules to be either constructed or in the build queue but are not automatically removed if the last required module is removed or replaced.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements | DLC |
| **Fleet Academy** | Time 360 | Alloys 100 | Energy Credits 2 | +100 Ship Starting Experience | No | - Shipyard module - Tech interstellar fleet traditions Interstellar Fleet Traditions technology - No.pngGestalt consciousness Gestalt Consciousness | |
| **Battle Simulators** | Time 360 | Alloys 100 | Energy Credits 2 | +100 Ship Starting Experience | No | - Shipyard module - Tech interstellar fleet traditions Interstellar Fleet Traditions technology - Gestalt consciousness Gestalt Consciousness | |
| **Offworld Trading Company** | Time 360 | Alloys 100 | Energy Credits 1 | Trade value +4 Trade per Trading Hub | No | - Trading Hub module - Tech space trading Space Trading technology | |
| **Naval Logistics Office** | Time 360 | Alloys 100 | Energy Credits 2 | +3 Naval Capacity per Anchorage | Yes | - Anchorage module - Tech interstellar fleet traditions Interstellar Fleet Traditions technology | |
| **Capital Assembly Yards** | Time 720 | Alloys 1250 | Energy Credits 25 | - +2 Shipyard Capacity - Apocalypse Titan construction enabled - Apocalypse Colossus construction enabled - Federations Juggernaut construction enabled - Nemesis Star-Eater construction enabled - The Machine Age Paradox Titan construction enabled - BioGenesis Cryptic Stinger construction enabled | No | - Citadel - Shipyard module - Yes Either: - Titans technology - Colossi **Colossi** technology - Tech juggernaut **Juggernaut** technology - Star-Eater ambition perk - Tech cosmogenesis FE titan **Paradox Titan** technology - Tech cosmogenesis stinger **Cryptic Stinger** technology | - Apocalypse - Federations - Nemesis - The Machine Age - BioGenesis |
| **Astro-Mining Hub** | Time 360 | Alloys 50 | | +10% Mining station output per Astro-Mining Bay | No | Astro-Mining Drones civic | MegaCorp |
| **Dark Matter Resonance Chamber** | Time 360 | Alloys 500 Dark matter 25 | Energy Credits 5 Dark matter 0.25 | Cloaking detection +1 Detection Strength per 3 Detection Array Detection Arrays | No | - Detection Array module - Dark Matter Detection technology | First Contact |
| **Growth Chamber** | Time 360 | Alloys 100 Exotic gases 50 | Food 10 Exotic gases 2 | - Time +2 Docked Ship Growth Progress Rate - +100% Docked Ship Upkeep | Yes | - Shipyard module - 1 Growth Chamber technology | BioGenesis |
### Defenses
The following buildings improve the starbase's defense capabilities by either boosting the starbases or allied fleets or inflicting penalties upon enemy fleets.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements | DLC |
| **Target Uplink Computer** | Time 360 | Alloys 100 | Energy Credits 2 | - +50% Station weapons range - +50% Defense platform weapons range | Yes | | |
| **Defense-Grid Supercomputer** | Time 360 | Alloys 150 | Energy Credits 2 | - Upkeep +33% Defense Platform Upkeep - Defense platform cap +8 Defense platform cap | Yes | Synchronized Defenses **Synchronized Defenses** | |
| **Ancient Shield Overcharger** | Time 360 | Alloys 100 Minor artifacts 125 | Energy Credits 15 Exotic gases 2 | - Spaceport 1 Station and defense platforms: - Shield +33% Shield hit points (+50% with Archaeo-Engineers) - Shield +33% Shield hardening (+50% with Archaeo-Engineers) | No | Ancient Shield Overcharger **Ancient Shield Overcharger** | Ancient Relics |
| **Reloading Bay** | Time 360 | Alloys 100 | Energy Credits 2 | - +25% Fire rate - Defense platform cap +2 Defense platform cap | Yes | Sovereign GuardianshipCorporate ProtectorateGuardian ClusterGuardian Matrix Sovereign Guardianship Sovereign Guardianship Corporate Protectorate Guardian Cluster Guardian Matrix | Astral Planes |
### Aura emitters
Aura emitters give a bonus to all allies ships in the system or a penalty to each enemy ship.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements |
| **Communications Jammer** | Time 180 | Alloys 50 | Energy Credits 1 | - −20% Enemy combat disengagement chance in system - −20% Enemy sublight speed in system | Yes | Max 1 per system |
| **Disruption Field Generator** | Time 180 | Alloys 100 | Energy Credits 2 | Shield −20% Enemy shield hit points in system | Yes | Max 1 per system |
| **Command Center** | Time 360 | Alloys 250 | Energy Credits 5 | +10% Allied ship fire rate in system | Yes | - Star Fortress or Outliner ring 3 Orbital Ring Tier 3 - Command Matrix technology - Max 1 per system |
| **Hyperlane Registrar** | Time 180 | Alloys 100 | Energy Credits 2 | - Trade value +2 Trade per Trading Hub - −40% Hyper Jump Charge Time - −40% Hyper Jump Cooldown - −40% Jump Drive Cooldown | No | Tech interstellar economics Interstellar Economics technology |
### Origin buildings
The following starbase buildings are only available to empires with a certain origin.
| Building | Time | Cost | Upkeep | Effects | 1 | Requirements | DLC |
| **Dark Matter Listening Post** | Time 360 | Alloys 500 Dark matter 50 | Energy Credits 10 Dark matter 0.5 | - +2 Sensor range - +4 Hyperlane detection range - Cloaking detection +6 Detection strength | No | Origins elder race Elder Race | |
| **Starseed Garden** | Time 180 | Alloys 50 | Energy Credits 1 | - Text icon seed Non-hostile space fauna are attracted and collect Seed Pods - Feature Owned organic fleets will collect Seed Pods if in orbit | Yes | Origins gardeners Fruitful Partnership | DLC plantoids species pack |
| **Dragon Hatchery** | Time 720 | Alloys 750 | Energy Credits 10 | Feature Allows the construction of Fledgling Dragons | No | - Origin here be dragons Here Be Dragons conclusion - Citadel - Shipyard At least 1 fleet module of any type - Yes Sky Dragon is alive | Aquatics |
| **Dragon Hatchery** | Time 180 | Alloys 150 | Energy Credits 2 | - +65% Accuracy in system - +65% Evasion in system - +65% Fire rate in system - +65% Sublight speed in system - No Does not stack with Offspring ship auras | No | Origins progenitor hive Progenitor Hive | Overlord |
### Enclave buildings
The following starbase buildings require an agreement with an enclave and/or the enclave's presence in the system. They cannot be constructed on orbital rings. Most enclave buildings gain a bonus if the Advanced Xenostudies resolution (3) is passed.
| Building | Time | Cost | Upkeep | Effects | Unchained Knowledge Advanced Xenostudies bonus | Requirements | DLC |
| **Curator Think Tank** | Time 360 | Alloys 100 | Energy Credits 2 | Research +5 Research | Research +5 Research | - Agreement with the Curator enclave - System has a Curator station | Leviathans Distant Stars Grand Archive |
| **Shroud Beacon** | Time 720 | Alloys 500 Rare crystals 25 | Energy Credits 3 | - Feature Creates a Shroud Tunnel bypass - Feature Allows use of Shroud Tunnel bypasses | | - Agreement with the Shroudwalkers enclave - No Wormhole in system - Max 1 per empire | Overlord Shadows of the Shroud |
| **Art College** | Time 360 | Alloys 200 | Energy Credits 2 | Unity +10 Unity | Unity +10 Unity | - Agreement with the Artisan enclave - System has an Artisan station | Leviathans |
| **Trader Proxy Office** | Time 360 | Alloys 100 | | −5% Market fee | Trade value +5 Trade | - System has a Trader enclave - Yes Galactic Market access - No.pngGestalt consciousness Gestalt Consciousness | Leviathans |
| **Salvage Works** | Time 360 | Alloys 100 | Energy Credits 3 | - −20% Docked ship upkeep - +30% Docked ship hull repair speed - +30% Docked ship armor repair speed | Alloys +5 Alloys | - Agreement with the Salvager enclave - System has the Salvager enclave | Overlord |
| **Mercenary Garrison** | Time 360 | Alloys 100 | Energy Credits 10 Trade value 5 | +15% Allied Fire Rate in system | +5 Naval capacity | Agreement with a Mercenary enclave | Overlord |
| **Psionic Projector** | Time 180 | Alloys 500 | Energy Credits 3 Zro 1 | Tech psionic aura Generates a Psionic Aura | | Agreement with the Shroudwalkers enclave | Shadows of the Shroud |
### Storm array buildings
| | |
| Cosmic Storms | Available only with the Cosmic Storms DLC enabled. |
Storm array buildings are unlocked by the Storm Manipulation technology and are used to attract or repeal cosmic storms to and from the system. A starbase can only have one storm array building constructed and they cannot be constructed if the system already contains the opposite effect on any colony or deep space citadel. They cannot be constructed on orbital rings.
| Building | Time | Cost | Upkeep | Effects |
| **Storm Attraction Array** | Time 360 | Alloys 100 Rare crystals 25 | Energy Credits 5 Rare crystals 0.75 | - 80% Storm attraction - No rare crystals cost or upkeep if Origin storm chasers Storm Chasers |
| **Storm Repulsion Array** | Time 360 | Alloys 100 Rare crystals 25 | Energy Credits 5 Rare crystals 0.75 | 80% Storm repulsion |
### Precursor buildings
| | |
| Ancient Relics | Available only with the Ancient Relics DLC enabled. |
The following starbase buildings can only be constructed after completing the special project to delve into the secrets of one of the precursors and researching a unique technology. They cannot be constructed on orbital rings, except for the Hyperlane Detailer. Precursor buildings gain a bonus with the Archaeo-Engineers ascension perk.
| Building | Time | Cost | Upkeep | Effects | Requirements |
| **Cybrex Mining Hub** | Time 360 | Alloys 100 Minor artifacts 50 | Energy Credits 1 | +100% Mining station output (+150% with Archaeo-Engineers) | Cybrex Mining Hub **Cybrex Mining Hub** technology |
| **Irassian Naval Yards** | Time 360 | Alloys 100 Minor artifacts 125 | Energy Credits 2 | - +1 Shipyard capacity from all shipyards - +20% Ship build speed (+30% with Archaeo-Engineers) | - Shipyard module - Irassian Naval Yards **Irassian Naval Yards** technology |
| **Yuht Astronomical Interferometer** | Time 360 | Alloys 100 Minor artifacts 125 | Energy Credits 2 | - +7 Sensor range (+10 with Archaeo-Engineers) - +14 Hyperlane detection range (+20 with Archaeo-Engineers) | Yuht Astronomical Interferometer **Yuht Astronomical Interferometer** technology |
| **Zroni Storm Caster** | Time 360 | Alloys 100 Minor artifacts 125 Zro 100 | Energy Credits 20 Zro 1 | - Shield +50% Shield hit points in system - Armor 100% Armour nullification in system - −50% Sublight speed in system - Tracking −30% Accuracy in system - −30% Fire rate in system - Damage −10% Daily hull to enemy ships[[1]](#cite_note-zroni_daily_hull-1) with Archaeo-Engineers - No Cannot see inside this system without a ship or station present | Zroni Storm Caster **Zroni Storm Caster** technology |
| **Hyperlane Detailer** | Time 180 | Alloys 150 Minor artifacts 45 | Energy Credits 5 | +10% Sublight speed in system (+15% with Archaeo-Engineers) | Unknown Secrets of the Inetian Traders empire modifier |
## Defenses
Mammalian Ion Cannon
Because starbases are vital targets during warfare, an empire must ensure that they can maintain control over their own starbases to prevent their opponents from seizing control of the system. Investing resources into arming a starbase can allow it to function as a strong deterrent to enemy invasions, a powerful supporting power during a fleet battle in the system, and a starbase that is heavily armed enough can potentially even repel an entire enemy fleet by itself. Successfully maintaining control over every single starbase in the empire is by itself enough to allow an empire to end the war through a status-quo without losing any systems, earning them a defensive victory.
The basic starbase defenses are turrets. Starbase turrets are always of medium size. The number of slots increases with each starbase level and more can be added by building Gun Batteries. The type of weapon cannot be chosen; slots will be filled by the highest possible tier of an automatically chosen type of weapon. The only way to diversify the armaments is to add guided weapons by building Missile Batteries or strikecraft by building Hangar Bays. It is advised to reinforce critical starbases with defense platforms and to not rely only on turrets.
Defense platforms are smaller military stations that are deployed around the starbase and act as additional weapons platforms, adding their firepower to the starbases while diverting enemy fire. Unlike starbases, their loadout can be customized in the ship designer, allowing for several designs to be built based on the different needs on each front and to be upgraded based on these designs. However, unlike ships, platforms cannot be retrofitted to a different design once built, necessitating dismantling and completely rebuilding in order to change designs. It also renders any transferred platforms non-upgradable.
When compared with ships, platforms are situated between destroyer and cruiser classes, their hull and armament slightly better than the former, while their armor potential is equivalent to the latter. However, due to them having no evasion whatsoever, individual platforms are still very vulnerable, and if strong, sustainable firepower is a priority, it is wiser to put more turrets on the base itself and only add in defense platforms once the starbases available armaments have been maxed out.
Each starbase has a base capacity of 3 defense platforms. It can be increased by the following:
| Defense platform cap (empire)0 | |
| Source | Effect |
| Tech strategic coordination Strategic Coordination Center (Stage III) | +12 |
| Tech strategic coordination Strategic Coordination Center (Stage II) | +8 |
| Eternal Vigilance ascension perk | +5 |
| Tech strategic coordination Strategic Coordination Center (Stage I) | +4 |
| Overlord modifiers | |
| Vigil Command holding (Specialist subject bulwark Bulwark tier III) | +4 |
| Vigil Command holding (Specialist subject bulwark Bulwark tier II) | +2 |
| Vigil Command holding (Specialist subject bulwark Bulwark tier I) | +1 |
| Subject modifiers | |
| Specialist subject bulwark Bulwark tier III | +8 |
| Specialist subject bulwark Bulwark tier II | +5 |
| Specialist subject bulwark Bulwark tier I | +2 |
| Defense platform cap (starbase)0 | |
| Source | Effect |
| Citadel | +12 |
| Star Fortress | +9 |
| Defense Grid Supercomputer | +8 |
| Starhold | +6 |
| Starport | +3 |
| Reloading Bay | +2 |
| Ancient Rampart | +2 |
| Sb gun battery Gun Battery | +1 |
| Sb hangar bay Hangar Bay | +1 |
| Sb missile battery Torpedo Battery | +1 |
 With Apocalypse DLC, a fully upgraded Citadel can also support an Ion Cannon, a more powerful platform type with a single titan weapon. It takes up 8 defense platform capacity slots.
### Defense platform modifiers
Defense platforms have +30% Weapons Range. Additional modifiers which affect various defense platform parameters are summarized below. Note that general modifiers to ship hull, armor, shield, and damage also apply to defense platforms.
| Defense platform damage | Damage |
| +100% | Specialist subject bulwark Bulwark Tier 3 |
| +75% | Specialist subject bulwark Bulwark Tier 2 |
| +50% | Specialist subject bulwark Bulwark Tier 1 |
| +50% | Specialist subject bulwark Bulwark with *A Voice for All* Resolution |
| +33% | Defensive Zeal |
| +25% | Eternal Vigilance |
| +25% | Agenda Secure the Borders |
| +10% | Tech repeatable improved military station damage **Synchronized Firing Patterns** |
| Defense platform hull points | Hull points |
| +100% | Specialist subject bulwark Bulwark Tier 3 |
| +75% | Specialist subject bulwark Bulwark Tier 2 |
| +50% | Specialist subject bulwark Bulwark Tier 1 |
| +50% | Specialist subject bulwark Bulwark with *A Voice for All* Resolution |
| +33% | Defensive Zeal |
| +25% | Agenda Secure the Borders |
| +10% | Tech repeatable improved military station health **Fortified Core Layers** |
| +500 | 1 **Improved Structural Integrity** |
| Defense platform build cost | Build cost |
| −33% | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait fortifier.pngLeader trait overlay councilor.pngFortifier Fortifier ruler trait |
| −25% | Specialist subject bulwark Bulwark Prefabs (overlord) (Per tier) |
| −15% | Agenda Secure the Borders |
| +25% | Specialist subject bulwark Bulwark Prefabs (subject) (Per tier) |
| Upkeep | Upkeep |
| −25% | Specialist subject bulwark Bulwark Prefabs (overlord) (Per tier) |
| +25% | Specialist subject bulwark Bulwark Prefabs (subject) (Per tier) |


---

<!-- page: FTL travel | wiki version tag: 4.4 | potentially outdated: true | DLC: Astral Planes, Distant Stars, Overlord -->
# FTL travel
Faster-than-light travel, often abbreviated to **FTL**, is the method by which ships traverse the vast emptiness of space between star systems. FTL drives are improved with advancing technology, eventually unlocking drives which can "jump", moving from one system to another in an instant.
A fleet initiates FTL travel when any ship in the fleet reaches the hyperlane jump point or bypass, regardless of the current position of other ships.
## Hyperlanes
Star systems are connected to one another by **hyperlanes**, safe passages across interstellar space. A star system can either be part of a *cluster* – highly interconnected with neighboring systems – or a *chokepoint* – a system which must be traversed to access the systems on its other side. Hyperlane density, how interconnected star systems are, can be adjusted at game start, from *0.5×* to *2.75×* or *Full*. Higher density reduces the number of chokepoint systems and vice versa; at the extreme end, *Full* attempts to connect every star system with each neighboring system – unless that would cross another existing hyperlane – thereby eliminating nearly all chokepoints.
The hyperlane network through the galaxy is not initially visible and must be discovered. Ship, starbase, and planetary sensors detect and reveal hyperlanes during exploration, with the hyperlane detection range typically twice the regular sensor range. Hyperlanes connecting to unexplored systems are colored pale gray on the galaxy map. Hyperlanes between explored systems are colored light blue, unless the system is owned by an empire with closed borders, then the hyperlane is colored red.
Distances between systems in the galaxy are typically measured in terms of hyperlane connections. The main exceptions are Tactical Jumps and Quantum Catapults, which use a direct distance scale instead.
### Hyperlane travel
All ships, unless manually designed otherwise, have an FTL drive, which allows them to travel along hyperlanes. Hyperlanes have entry points within the star systems at either end, indicated by a corresponding arrow on the system map. These entry points can only be used outside of the system's main gravity well, but are slightly short of the full sublight extent of the system.
Within a star system, ships move at sublight speed until they reach an entry point, where the ship or fleet will take several days to charge its hyper drive and enter the hyperlane. This takes 15 days by default, with more advanced FTL drives benefiting from reduced windup times. Ships will stop and face into the hyperlane during the windup, and will exit facing towards their target star, allowing them to be ambushed by ships stationed between the entry point and the true edge of the system.
Unlike all other forms of FTL, hyperlanes have a short travel time between systems, during which they do not have access to normal navigation options. Fleets taking the same hyperlane in opposite directions will bypass each other without incident, however fleets cannot change or reverse their transit once they enter the hyperlane apart from simply exiting and reentering. This can create a situation in which two fleets hostile to one another enter a lane at the same time, only to exit at either end without one ever encountering the other.
A fleet traveling through a hyperlane will create a small hyperspace distortion at its destination, which can be used to predict incoming fleets even if one was not previously aware of them. Mousing over the distortion will communicate the total amount of ships in the fleet. Multiple fleets traveling in the same direction along a hyperlane will layer their distortions over one another, visibly intensifying the effect but potentially obfuscating the total amount of incoming ships.
Tactical jump drives function identically to the maximum tier of hyperspace technology when using hyperlanes.
civic do not start with the Hyperspace Travel technology, and thus do not start with hyperspace travel. Instead, these empires start with Subspace Drives and thus travel by tactical jump exclusively until researching and designing ships with hyperspace drives.
### FTL Inhibitors
 **FTL Inhibitors** are present in upgraded starbases and Fortress buildings once the FTL Inhibition technology is researched. Hostile fleets can only leave a system with an FTL inhibitor through the same hyperlane they entered from; fleets that entered the system via jumping, catapulting or bypass cannot leave the system through any hyperlane at all.
By disabling and capturing a starbase, its FTL inhibitors are turned off. Fortress FTL inhibitors can be taken over by occupying the colony, or by causing at least 50% devastation to the colony to disable it. A system with multiple colonies, each with a Fortress and a Planetary Shield Generator, can thus be a very effective method of blocking hostile fleets from traversing a strategic chokepoint system.
### Hyper Relays
Real scale of a Hyper Relay
| | |
| Overlord | Available only with the Overlord DLC enabled. |
Hyper Relays can be constructed once the **Hyper Relays** technology is researched and allow ships to jump to Hyper Relays in adjacent systems instead of using the existing hyperlane connections, thereby avoiding having to traverse systems at sublight speeds. They are constructed directly in a single stage. Hyper Relay links are shown on the galaxy map as a thicker hyperlane. Potential (inactive) links are shown as yellow connections on the galaxy map. A link may be inactive because of closed borders, war, or if the Hyper Relay is ruined. Dismantling a Hyper Relay costs 500 Energy and takes 1 year; empires with a
 Scavengers
 Scavengers
 Refurbishment Division
civic gain 50 alloys, and 10 rare crystals.
Constructing a Hyper Relay takes one year and has the following cost:
- 25 Influence
- 100 Rare Crystals
- 500 Alloys if the empire uses a Mechanical shipset
- 250 Alloys and 875 Food if the empire uses a Biological shipset
Hyper Relays can grant additional effects based on edicts and subject specializations. Hyper Relay edicts require the empire's capital system to be part of the network, while the benefits granted by subject specializations require a connection between the overlord's capital and the subject's capital. Subjects do not benefit from their overlord's network effects.
Hyper Relays can be built from the galaxy view, which places them semi-randomly within the system. In systems with wormholes or existing gateways, it is recommended to instead go into the system view to manually place the Hyper Relay near to the wormhole or gateway to better facilitate travel, as Hyper Relays do not connect through wormholes or gateways.
## Direct FTL travel
While hyperlane travel is the primary method of traversing the galaxy, there are a few ways to travel between two points more directly. They can be used to travel faster as well as bypass impassable systems, such as those with hostile space creatures, a closed empire's borders, or the galactic core.
- **Experimental Subspace Navigation** requires the Speculative Hyperlane Breaching technology and a Scientist assigned to a science ship. The ship goes MIA and eventually arrives at its destination.
- **Tactical Jumps** require all ships to be equipped with a Jump Drive, Psi Jump Drive or Subspace Drive and allows the fleet to travel to any system within the range indicated by a yellow dashed circle. After jumping, the fleet spends 200 days recharging, during which time it suffers a −50% penalty to Sublight Speed and Weapons Damage.
- **Catapulting** requires either a Quantum Catapult megastructure or an Exodus Jump Coordinator spinal mount. It has the greatest distance of all direct travel methods and gives the fleet +33% Fire Rate for 4 months. However, there is a chance the fleet arrives in a nearby system rather than the targeted destination, indicated by a circle around the target. If a fleet arrives in a system with closed borders, it immediately goes MIA.
- **Astral Jump** requires the *Folding Hyperspace* astral action and 500 Astral Threads and allows the fleet to instantly travel to any owned system or waystation. It has a cooldown of 900 days.
### Roiling subspace tides
The L-Cluster, galactic core as well as the system housing the Corrupted Avatar guardian cannot be entered via these methods and attempting to do so shows a notification about roiling subspace tides allowing only conventional travel. Direct FTL travel can be used to leave these systems however. Furthermore, the roiling subspace tide around the Corrupted Avatar system recedes once the system has been entered at least once via its wormhole.
### MIA
MIA, or missing-in-action, refers to any ship or fleet that has been temporarily removed from the map. MIA fleets return to an owned starbase after some time, depending on the hyperlane distance from the system they left and the system they return to and capped at 10 years. This time can be reduced by various modifiers.
Fleets that are "stuck" can be ordered to go MIA. Additionally, fleets that are defeated in battle and fleets in systems with closed borders (due to decloaking, access change, or first contact made) go MIA. Certain events can also make fleets go MIA.
Fleet reinforcements may go MIA to reach their fleet, depending on how far the fleet is from the shipyard.
## Bypasses
Humanoid Empire using a wormhole
Bypasses are another alternative to hyperlane travel. There are two basic types of bypasses in Stellaris: **wormholes** and **gateways**. Both offer instantaneous travel but require research to be usable. The number of wormholes and gateways can be adjusted individually in the settings before the start of a game session. Ships automatically use bypasses – if the route is shorter. Fleet paths through a bypass are shown on the galaxy view by a blue travel line. Inactive bypasses are shown with a red icon in the system and galaxy view, while active bypasses have a white icon. Active bypasses act identically to hyperlanes for most purposes, except that sectors never extend through them.
### Wormholes
 Wormholes are natural formations that come in pairs, with each pair linking two systems across the galaxy regardless of distance. Wormholes can be explored by selecting any ship and right clicking on an unexplored (red and black) wormhole in system view. If the selected ship is a manned science ship, this can instead be done from galaxy view on any system with a wormhole. Furthermore, the system on the other side may not be automatically visible and likely requires a manned science ship anyways. Exploring a wormhole requires the **Wormhole Stabilization** technology. This only activates that wormhole pair for that empire; other empires must explore the wormhole pair themselves before being able to use it. Clicking on a wormhole shifts the camera to the connecting system.
| | |
| Distant Stars | Available only with the Distant Stars DLC enabled. |
One wormhole always leads to the Sealed System, a trinary system with no hyperlane connection containing a Gaia world that is guarded by a Corrupted Psionic Avatar. This wormhole is present in the galaxy even if wormholes have been disabled.
#### Shroud Tunnel
| | |
| Overlord | Available only with the Overlord DLC enabled. |
A Shroud Tunnel is a special wormhole created by building a Shroud Beacon, which can only be constructed once per empire by empires that reached an agreement with the Shroudwalkers enclave or have the Teachers of the Shroud origin. It costs 500 alloys, 25 rare crystals to build and has an upkeep of 3 energy; it cannot be built in systems that already have a wormhole. The systems of the Shroudwalkers enclave will always contain a Shroud Tunnel.
Shroud Tunnels work similarly to L-Gates, as each Shroud Tunnel connects to the Shroudwalkers system with the Shroud Tunnel nexus, which then connects to all other Shroud Tunnels. If the Shroud Beacon is dismantled, fleets are no longer able to use the tunnel in that system until it is rebuilt. Empires that have purchased and built a Shroud Beacon or have researched **Psionic Theory** can use any Shroud Tunnel, as long as they have access to the destination.
Each time a fleet travels through the Shroud Tunnel, the following may happen:
- 74% chance nothing happens.
- 10% chance a leader changes appearance and gains 200 experience. Xenophobe and Gestalt Consciousness empires have the option to dismiss the leader for a small amount of Society Research.
- 10% chance a leader gains the Shroud-Touched trait.
- 5% chance the fleet is randomly enhanced.
- 1% chance a Corrupted Avatar guardian attacks the Shroud Beacon system.
#### Wormhole generation events
The *Alien Machine* event can be triggered by investigating an anomaly with the same name that can appear on asteroids. One of the two event options creates a new wormhole pair, with one end in a system 2-8 hyperlanes away and the other in a system 15-50 hyperlanes away. In addition, if Earth is destroyed with a World Cracker, there is a 50% chance of creating a wormhole in the system leading to another newly created wormhole.
### Dimensional lock
| | |
| Astral Planes | Available only with the Astral Planes DLC enabled. |
Owned bypasses can be locked so that empires at war with, with closed borders or without completed First Contact cannot use the said bypass. They require the either the empire applying the lock or one of its subjects to either own the system or have a waystation in it. Only bypasses that lead to a single destination can be locked so the L-Gate in Terminal Egress and the Shroud Tunnel in the Shroud-Touched Coven system cannot be locked. There are two ways to lock a bypass:
- The Dimensional Lock astral action allows locking one owned bypass for 10 years. The process requires a science ship and takes 6 months to complete.
- The Daedalus Seal relic can lock all owned bypasses for 5 years.
The Daedalus Seal also increases the length of the Dimensional Lock astral action by +25%, to 12.5 years.
### Gateways
Real scale of a Gateway
While exploring the galaxy, empires may find abandoned gateways that were once part of a massive, galaxy-spanning network. Gateways always appear spread out from each other. The number of abandoned gateways can be scaled or disabled by galaxy settings but will never be higher than 15. Note that even if gateways are disabled, at least one gateway will exist in the galaxy if any empire has the Galactic Doorstep or Imperial Fiefdom origin.
Once an abandoned gateway is discovered, the **Gateway Activation** technology can be drawn; this technology allows abandoned gateways to be repaired. Repairing an abandoned gateway takes 2 years and costs 6000 energy and 2500 alloys. When a gateway is activated for the first time in the galaxy, another random gateway is also activated along with it.
Gateways allow travel to any other gateway instantly, so long as the borders are open and the destination is not controlled by an enemy empire. As a bypass, Gateways generally act like a hyperlane connection between systems, such that claims can be extended through them, however sectors do not extend through gateways. Dismantling a gateway costs 2500 Energy and takes 1 year.
Once the **Gateway Activation** technology is researched, the **Gateway Construction** technology can appear, which allows new gateways to be constructed. Gateways are constructed in two stages. The first stage requires a construction ship to place the site outside the system's gravity wall. The second stage does not require a construction ship.
| Stage | Time | Mechanical cost | Biological cost |
| **Gateway Site** | 3 years | - Alloys 2500 Alloys - Influence 75 Influence | - Alloys 1250 Alloys - Food 4375 Food - Influence 75 Influence |
| **Gateway** | 5 years | - Alloys 2500 Alloys - Energy Credits 6000 Energy | - Alloys 1250 Alloys - Food 4375 Food - Energy Credits 6000 Energy |
| | |
| Galactic Paragons | Available only with the Galactic Paragons DLC enabled. |
Repairing any gateway has a 20% chance to discover the legendary paragon, Skrand Sharpbeak; this chance increases to 50% on subsequent repairs or if the planet Skravird has been discovered. If the empire has the Galactic Doorstep origin, the chance is 33% for the first gateway and 67% for subsequent gateways or if Skravird has been discovered.
L-Gates
| | |
| Distant Stars | Available only with the Distant Stars DLC enabled. |
 L-gates are a special type of gateway, with a separate network from regular gateways. Instead of jumping from any to any, L-Gates all jump to the Terminal Egress system in the L-Cluster, then from there to any other L-Gate, so long as that system's borders are open or the fleet's owner is at war with the system's owner. L-Gates are opened through a special project, and new L-Gates cannot be constructed.


---

<!-- page: Deep space citadel | wiki version tag: 4.5 | potentially outdated: false | DLC: Cosmic Storms -->
# Deep space citadel
**Deep Space Citadels** are large defensive stations that can contain certain starbase buildings and can support defense platforms. Similar to a starbase, a Deep Space Citadel that runs out of hull points is occupied if the attacker was an empire and destroyed if the attacker was a crisis or using the Existential Expulsion casus belli.
Normally, only Fallen Empire systems have Deep Space Citadels, which can be captured but their components cannot be changed. If the BioGenesis DLC is enabled, all settled empires can research the Deep Space Citadel technology to construct their own Deep Space Citadels. Deep Space Citadels can be constructed anywhere in a system. Each system can have one Deep Space Citadel, and the number is increased by one for each of the following:
- Eternal Vigilance ascension perk
- Starlit Citadel origin
## Levels
Tier 3 deep space citadel
Deep Space Citadels are designed in the ship designer and when constructing or upgrading one, there will be a prompt to choose which design to use. Their cost is not affected by the installed components. Deep Space Citadels come in three tiers, are constructed at tier I and then upgraded. Deep Space Citadels can have their design changed if the empire has the technology to build them but the current construction or upgrade cost must be paid again.
| Tier | Buildings | Weapon slots | Utility slots | Mechanical cost | Biological cost | Build time |
| Deep space citadel 1 | - Building module slot.pngBuilding module locked slot - Building module locked slot.pngBuilding module locked slot | - LargeLargeLarge - HangarHangarHangar - Point defensePoint defensePoint defensePoint defensePoint defense | - Auxiliary - LargeLargeLargeLargeLargeLarge | - Unity 2500 - Alloys 1000 | - Unity 2500 - Alloys 500 - Food 1750 | 3 years |
| Deep space citadel 2 | - Building module slot.pngBuilding module slot - Building module locked slot.pngBuilding module locked slot | - LargeLargeLargeLargeLargeLarge - HangarHangarHangarHangarHangarHangar - Point defensePoint defensePoint defensePoint defensePoint defense | - AuxiliaryAuxiliary - LargeLargeLargeLargeLargeLarge - LargeLargeLargeLargeLarge | - Unity 2500 - Alloys 1250 - Rare crystals 100 | - Unity 2500 - Alloys 625 - Food 2188 - Rare crystals 100 | 3 years |
| Deep space citadel 3 | - Building module slot.pngBuilding module slot - Building module slot.pngBuilding module slot | - Extra large - LargeLargeLargeLargeLargeLarge - HangarHangarHangarHangarHangarHangarHangarHangarHangar - Point defensePoint defensePoint defensePoint defensePoint defense | - AuxiliaryAuxiliaryAuxiliary - LargeLargeLargeLargeLargeLargeLargeLargeLarge - LargeLargeLargeLargeLargeLargeLargeLargeLarge - Core | - Unity 5000 - Alloys 3500 - Rare crystals 500 | - Unity 5000 - Alloys 1750 - Food 6125 - Rare crystals 500 | 4 years |
## Buildings
Depending on its level, a Deep Space Citadel can support up to 4 buildings. Many starbase buildings are not available for Deep Space Citadels but their effects can be added to tier 3 Deep Space Citadels through core design components.
| Building | Time | Cost | Upkeep | Effects | Requirements | DLC |
| **Crew Quarters** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Individualist | |
| **Crew Gestation Chambers** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Auth hive mind Hive Mind | |
| **Service Umbilicals** | Time 180 | Alloys 50 | Energy Credits 1 | −25% Docked ship upkeep | Auth machine intelligence Machine Intelligence | |
| **Deep Space Black Site** | Time 360 | Alloys 100 | Energy Credits 2 | - Unity +1 Unity - +25% Governing Ethics Attraction for system colonies - +2 Stability for system colonies | - Tech living state The Living State technology - Colony System is colonized | |
| **Salvage Works** | Time 360 | Alloys 100 | Energy Credits 3 | - −20% Docked ship upkeep - +30% Docked ship hull repair speed - +30% Docked ship armor repair speed - Unchained Knowledge Advanced Xenostudies resolution: - Alloys +5 Alloys | - Yes Agreement with the Salvager enclave - Salvagers System has the Salvager enclave | Overlord |
| **Pyroclastic Resonator** | Time 360 | Alloys 100 | Exotic gases 1 | - Energy Credits +10 Energy - Energy Credits +5 Energy per Molten World | Tech pyroclastic resonation Pyroclastic Resonation technology | Shadows of the Shroud |
### Defenses
The following buildings improve the Deep Space Citadel's defense capabilities.
| Building | Time | Cost | Upkeep | Effects | Requirements | DLC |
| **Target Uplink Computer** | Time 360 | Alloys 100 | Energy Credits 2 | - +50% Station weapons range - +50% Defense platform weapons range | | |
| **Defense-Grid Supercomputer** | Time 360 | Alloys 150 | Energy Credits 2 | - Upkeep +33% Defense Platform Upkeep - Defense platform cap +8 Defense platform cap | Synchronized Defenses **Synchronized Defenses** | |
| **Ancient Shield Overcharger** | Time 360 | Alloys 100 Minor artifacts 125 | Energy Credits 15 Exotic gases 2 | - Spaceport 1 Station and defense platforms: - Shield +33% Shield hit points (+50% with Archaeo-Engineers) - Shield +33% Shield hardening (+50% with Archaeo-Engineers) | Ancient Shield Overcharger **Ancient Shield Overcharger** | Ancient Relics |
| **Reloading Bay** | Time 360 | Alloys 100 | Energy Credits 2 | - +25% Fire rate - Defense platform cap +2 Defense platform cap | Sovereign GuardianshipCorporate ProtectorateGuardian ClusterGuardian Matrix Sovereign Guardianship Sovereign Guardianship Corporate Protectorate Guardian Cluster Guardian Matrix | Astral Planes |
### Utilities
| Building | Time | Cost | Upkeep | Effects | Requirements | DLC |
| **Listening Post** | Time 360 | Alloys 100 | Energy Credits 2 | - +2 Sensor range - +4 Hyperlane detection range - Detection Array For each 3 Detection Arrays (with Tech unusual senses **Unusual Senses**): - +1 Sensor range - Cloaking detection +1 Detection strength - Unchained Knowledge Astral Studies Network resolution: - +1 Sensor range - +1 Hyperlane detection range | Gravitic Sensors technology | |
| **Yuht Astronomical Interferometer** | Time 360 | Alloys 100 Minor artifacts 125 | Energy Credits 2 | - +7 Sensor range (+10 with Archaeo-Engineers) - +14 Hyperlane detection range (+20 with Archaeo-Engineers) | Yuht Astronomical Interferometer technology | Ancient Relics |
| **Hyperlane Detailer** | Time 180 | - Alloys 150 - Minor artifacts 45 | Energy Credits 5 | - +10% Sublight speed in system (+15% with Archaeo-Engineers) | Unknown Secrets of the Inetian Traders empire modifier | Ancient Relics |
| **Psionic Projector** | Time 180 | Alloys 500 | Energy Credits 3 Zro 1 | Tech psionic aura Generates a Psionic Aura | Yes Agreement with the Shroudwalkers enclave | Shadows of the Shroud |
#### Storm array buildings
| | |
| Cosmic Storms | Available only with the Cosmic Storms DLC enabled. |
Storm array buildings are unlocked by the Storm Manipulation technology and are used to attract or repeal cosmic storms to and from the system. They cannot be constructed if the system already contains the opposite effect on any colony, starbase or Deep Space Citadel.
| Building | Time | Cost | Upkeep | Effects |
| **Storm Attraction Array** | Time 360 | Alloys 100 Rare crystals 25 | Energy Credits 5 Rare crystals 0.75 | - 80% Storm attraction - No rare crystals cost or upkeep if Origin storm chasers Storm Chasers |
| **Storm Repulsion Array** | Time 360 | Alloys 100 Rare crystals 25 | Energy Credits 5 Rare crystals 0.75 | 80% Storm repulsion |


---

<!-- page: Orbital ring | wiki version tag: 4.5 | potentially outdated: false | DLC: Overlord -->
# Orbital ring
| | |
| Overlord | Available only with the Overlord DLC enabled. |
Mammalian orbital ring with shipyard module
An **Orbital Ring** is a megastructure that can be built in orbit of a colonized planet, acting as an additional station in the system and providing additional bonuses for the planet below. Orbital Rings do not require a construction site and are finished in a single stage by the construction ship. Orbital Rings have +100% Fire Rate.
If an Orbital Ring is defeated by a crisis, it will be ruined. The megastructure can only be rebuilt if the planet is controlled, so either the system will have to be reclaimed before the crisis can purge the planet or the planet will have to be terraformed and recolonized.
## Level
Orbital Rings are constructed at level 1 and can be upgraded similarly to starbases without the need for a construction ship. Orbital Rings can be downgraded and at tier 1 can be dismantled, which does not cost any resources.
| Tier | Mechanical cost | Biological cost | Time | Upkeep | Modules | Buildings | Platforms | Health Hull | Armor | Weapons range | Weapons | Utilities | Requirements |
| Orbital ring 1 | - Influence 50 - Alloys 1000 | - Influence 50 - Alloys 500 - Food 1750 | Time 720 | Energy Credits 2 | - Building module slot.pngBuilding module slot - Building module locked slot.pngBuilding module locked slot | Building module locked slot.pngBuilding module locked slot | Defense platform cap 2 | 5000 | 2000 | +100% | - Large - MediumMediumMedium | - Auxiliary - LargeLarge | 1 Orbital Rings technology |
| Orbital ring 2 | - Influence 100 - Alloys 1500 | - Influence 50 - Alloys 750 - Food 2625 | Time 900 | Energy Credits 3 | - Building module slot.pngBuilding module slot - Building module slot.pngBuilding module locked slot | Building module slot.pngBuilding module locked slot | Defense platform cap 4 | 10000 | 4000 | +150% | - LargeLarge - MediumMediumMedium - MediumMediumMedium | - Auxiliary - LargeLarge - LargeLarge | - Star Fortress technology - Planetary Administration Tier II capital or Colony Ascension tier 3 |
| Orbital ring 3 | - Influence 150 - Alloys 2000 | - Influence 150 - Alloys 1000 - Food 3500 | Time 1080 | Energy Credits 4 | - Building module slot.pngBuilding module slot - Building module slot.pngBuilding module slot | Building module slot.pngBuilding module slot | Defense platform cap 6 | 20000 | 10000 | +200% | - LargeLargeLarge - MediumMediumMediumMediumMedium - MediumMediumMediumMedium | - Auxiliary - LargeLargeLarge - LargeLargeLarge | - Engineering research Citadel technology - Planetary Capital Tier III capital or Colony Ascension tier 5 |
## Modules
Depending on its level, an Orbital Ring can support up to 4 modules, which are visible on the Orbital Ring. Each module takes 180 days to construct.
| Module | Time | Cost | Upkeep | Effects | Required technology |
| **Orbital Anchorage** | Time 180 | Alloys 50 | Energy Credits 1 Trade value 4 | - +5 Naval capacity - +3 with Naval Logistics Office building - +3 with Orbital Assembly Complex | | |
| **Orbital Vivarium Tank** | Time 180 | Alloys 50 | Energy Credits 1 | - +50 Vivarium capacity - Time +10% Space fauna growth rate | Gravity Snares technology |
| **Habitation Module** | Time 360 | Alloys 200 Influence 25 | Energy Credits 2 | - Max districts +1 Max district for the colony - Max districts +0.5 with Orbital Assembly Complex | Anti-Gravity Engineering technology |
### Fleet modules
Fleet modules allow the Orbital Ring to construct utility ships as well as either military ships or space fauna. Multiple fleet modules may be constructed to produce multiple ships or space fauna in parallel but only one type of fleet module can be constructed on an orbital ring. Both fleet modules cost 50 alloys, takes 180 days to construct and have an energy upkeep of 1 unit per month. Each fleet module can produce two ships or space fauna at a time instead of one if an Orbital Assembly Complex is constructed on the colony.
| Module | Effects | Requirements |
| **Orbital Shipyard** | - Yes Can produce military ships | |
| **Orbital Beastport** | - Yes Can produce space fauna - +25 Vivarium capacity | Artificial Breeding technology |
### Defenses
Defense modules add additional weapons to the Orbital Ring and increases its Hull and Armor by +20% each. If the colony has an Orbital Assembly Complex, each module also allows the Orbital Ring to construct an additional defense platform. Defense modules take 180 days to construct and their upkeep is 1 Energy as well as the upkeep of the installed weapons.
| Module | Cost | Weapons added | Required technology | DLC |
| **Laser Battery** | Alloys 120 | - Medium Latest laser component - Medium Latest laser component | | |
| **Mass Driver Battery** | Alloys 120 | - Medium Latest mass driver component - Medium Latest mass driver component | | |
| **Particle Launcher Battery** | Alloys 120 | - Guided Latest particle launcher component - Guided Latest particle launcher component | Proton Launchers | |
| **Swarmer Missiles** | Alloys 120 | - Medium Latest swarmer missile component - Medium Latest swarmer missile component | Swarmer Missiles | |
| **Planetary Defense Hangars** | Alloys 120 | Hangar Latest hangar component | Carrier Operations | |
| **Amoeba Flagella Hangars** | Alloys 120 | Slot bg.pngShip part amoeba strike craft 1.pngAmoeba Flagella | Amoeba Breeding Program | |
| **Swarm Strikers Hangars** | Alloys 120 | Slot bg.pngShip part swarm strike craft.pngSwarm Strikers | Swarm Spawning Pools | |
| **Scourge Missiles** | Alloys 120 | Slot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge Missile | 1 Scourge Missiles | |
| **Ancient Cavitation Battery** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation Collapser | Tech archaeo lasers Ancient Cavitation Collapser | Ancient Relics |
| **Ancient Macro Batteries** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro Batteries | Tech archaeo mass drivers Ancient Macro Batteries | Ancient Relics |
| **Ancient Driller Drones Hangars** | - Alloys 120 - Minor artifacts 45 | Slot bg.pngShip part archaeo strike craft.pngAncient Driller Drones | Tech archaeo strike crafts Ancient Driller Drones | Ancient Relics |
| **Zro Launcher Battery** | - Alloys 120 - Zro 100 | Slot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro Launchers | Tech zro launcher Zro Launchers | Shadows of the Shroud |
| **Psionic Bomber Hangars** | - Alloys 120 - Zro 100 | Slot bg.pngShip part psionic bombers.pngPsionic Bombers | Tech psionic bombers Psionic Bombers | Shadows of the Shroud |
## Buildings
In addition to most of the regular starbase buildings, Orbital Rings can construct a set of buildings that typically provide additional bonuses to the colony. All of them take 360 days to build.
| Building | Cost | Upkeep | Planet effects | Requirements |
| **Climate Optimization Stations** | - Alloys 100 - Volatile motes 100 | - Energy Credits 2 - Volatile motes 1 | Food +0.5 Food per 100 Farmer Farmers | Advanced Food Processing |
| **Low Gravity Mega-Refiners** | - Alloys 100 - Volatile motes 100 | - Energy Credits 2 - Volatile motes 1 | Minerals +0.5 Minerals per 100 Miner Miners | Advanced Mineral Purification |
| **Stratospheric Ionization Elements** | - Alloys 100 - Exotic gases 100 | - Energy Credits 2 - Exotic gases 1 | Energy Credits +0.5 Energy per 100 Technician Technicians | 2 Planetary Power Grid |
| **The Giga-Mall** | - Alloys 100 - Rare crystals 100 | - Energy Credits 2 - Rare crystals 1 | - Amenities +100 Amenities per 100 Trader Traders - Trade value +5% Trade from Jobs | Tech interstellar economics Interstellar Economics |
| **Alloy Processing Facilities** | - Alloys 200 - Volatile motes 300 | - Energy Credits 5 - Volatile motes 2 | - Alloys +0.5 Alloys per 100 Metallurgist Metallurgists - Minerals −2 Minerals per 100 Metallurgist Metallurgists - Catalytic ProcessingCatalytic RecyclersOrganic ReprocessingOrganic Retrofitting If Catalytic Processing Catalytic Processing Catalytic Recyclers Organic Reprocessing Organic Retrofitting , replaced by: - Alloys +1.25 Food −3 per 100 Metallurgist Metallurgists | Nano-Separators |
| **Orbital Logistics Systems** | - Alloys 200 - Rare crystals 300 | - Energy Credits 5 - Rare crystals 2 | - Consumer goods +0.5 Consumer Goods per 100 Artisan Artisans - Minerals −1 Minerals per 100 Artisan Artisans - Catalytic ProcessingCatalytic RecyclersOrganic ReprocessingOrganic Retrofitting If Catalytic Processing Catalytic Processing Catalytic Recyclers Organic Reprocessing Organic Retrofitting , replaced by: - Consumer goods +1.25 Food −1.5 per 100 Artisan Artisans | 2 Replicator Kiosks |
| **Orbital Filing System** | - Alloys 200 - Rare crystals 300 | - Energy Credits 2 - Rare crystals 1 | Unity +0.5 Unity per 100 Bureaucrat Bureaucrats | Effective Bureaucracy |
| **Synaptic Relays** | - Alloys 200 - Exotic gases 300 | - Energy Credits 2 - Exotic gases 1 | Unity +0.5 Unity per 100 Synapse Drone Synapse Drones | Clustered Synapses |
| **Orbital Maintenance Drops** | - Alloys 200 - Exotic gases 300 | - Energy Credits 2 - Exotic gases 1 | Amenities +100 Amenities per 100 Maintenance Drone Maintenance Drones | Tech synthetic thought patterns Resource Processing Algorithms |
| **Orbital Garden** | - Alloys 50 - Volatile motes 50 | - Alloys 1 - Exotic gases 1 | - Food +0.5 Food per 100 Farmer Farmers - Text icon seed Non-hostile space fauna are attracted and collect Seed Pods - Feature Owned organic fleets collect Seed Pods if in orbit | Origins gardeners Fruitful Partnership |
| **Orbital Shield Generator** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Shield +25% Station and defense platform shield hit points - Shield +25% Station and defense platform shield hardening | - Tech planetary shield generator Planetary Shields technology - No.pngPlanetary Shield Generator Planetary Shield Generator on the planet |
### Planetary building replacements
The following orbital ring buildings fulfill the same function as certain planet buildings. They have the same requirements to construct and cannot be built if the matching building has been constructed on the planet.
| Building | Cost | Upkeep | Planet effects | Replaced building | Requirements |
| **Orbital Embassy Complex** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Politician +100 Politician jobs - Available envoys +2 Available envoys | - Embassy Complex - Grand Embassy Complex | - 2 Xeno Relations technology - Empire Capital Empire capital |
| **Orbital Stock Exchange** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Trader +400 Trader jobs - Trade value +10% Trade from jobs | Galactic Stock Exchange | - Galactic Markets technology - No.pngPm resort planet.pngResort World Resort World - No.pngPm slave colony.pngThrall-World Thrall-World |
| **Orbital Psi Corps** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Telepath +200 Telepath jobs - Stability +2 Stability | Psi Corps | - Psi Corps tradition - No.pngOrigins endbringers Endbringers - No.pngPm resort planet.pngResort World Resort World - No.pngPm slave colony.pngThrall-World Thrall-World |
| **Noble Estates** | - Alloys 200 - Exotic gases 300 | - Alloys 5 - Exotic gases 2 | - Noble +200 Noble jobs - Housing +200 Housing | Noble Estates | - Aristocratic Elite civic - No.pngPm slave colony.pngThrall-World Thrall-World |
| **Orbital Slave Processing Hub** | - Alloys 200 - Volatile motes 300 | - Alloys 5 - Volatile motes 2 | - +5% Slave pop resource output - −25% Slave political power - −50% Automatic resettlement chance - Mod planet migration all pull Unemployed slaves automatically resettle - Army slave Can recruit Slave Armies | Slave Processing Facility | - Tech neural implants Neural Implants technology - Slavery policy set to Allowed - No.pngPm resort planet.pngResort World Resort World |


---

<!-- page: Orbital stations | wiki version tag: 4.5 | potentially outdated: false | DLC: First Contact -->
# Orbital stations
**Orbital stations** are small space structures that can be built in orbit of celestial objects by construction ships. Most stations cannot be built by Nomadic empires, but logistic ships can build waystations.
Orbital stations cost 100 Minerals if the empire uses a mechanical shipset and 125 Food if the empire uses a biological shipset. Each orbital station has an upkeep of 1 Energy.
Damaged stations start self-repair outside battle, and are repaired faster than starbases.
## Mining stations
Mining stations can be built by settled empires on the following celestial objects to gain their resources as monthly income:
- Energy
- Minerals
- Food
- Trade
- Alloys
- Consumer Goods
- Exotic Gases
- Rare Crystals
- Volatile motes
- Living Metal
- Minor Artifacts (if celestial object had one of the aforementioned deposits)
## Research stations
Research stations can be built by settled empires on the following celestial objects to gain their resources as monthly income:
- Engineering
- Physics
- Society
- Dark Matter
- Zro
- Unity
- Nanites
- Astral Threads
- Minor Artifacts (if celestial object had one of the aforementioned deposits)
## Observation posts
Observation posts can be constructed by settled empires only around the homeworld of a pre-FTL civilization. Having such a station enables diplomacy and espionage of the pre-FTL civilization and will notify the empire of any age advancements.
If the civilization is not aware of aliens, the Observation Post will be able to conduct Passive or Aggressive observation and produce resources that scale with the Infiltration level on the pre-FTL civilization. Both types of observation can trigger various events.
Any Observation Post will slowly increase the Awareness of the pre-FTL civilization. Observation Posts can cloak if the required technology has been researched, canceling this effect.
| Observation | Base effects | Resolution bonus effects | | | Pre-FTL Interference policy |
| Unchained Knowledge Advanced Xenostudies | Galactic Commerce Underdeveloped System Utilization | Exploitation Act |
| **Passive Observation** | - Society research +8 Society research - First Contact +0.5 Observation Insights Progress | Society research +4 Society research | Consumer goods +2 Consumer goods | - Engineering research +4 Engineering research - Physics research +4 Physics research | No Aggressive Interference |
| **Aggressive Observation** | - Society research +10 Society research - First Contact +1 Observation Insights Progress | Society research +6 Society research | Consumer goods +8 Consumer goods | - Engineering research +6 Engineering research - Physics research +6 Physics research | - No Non-Interference - No Subtle Interference |
| | |
| First Contact | Available only with the First Contact DLC enabled. |
If at least one Observation Post is built over the homeworld of a pre-FTL civilization that isn't aware of aliens, the empire will gain the Observation Insights situation.


---

<!-- page: Megastructures | wiki version tag: 4.5 | potentially outdated: false | DLC: BioGenesis, Distant Stars, Grand Archive, Infernals, Nemesis, Overlord, Shadows of the Shroud, The Machine Age -->
# Megastructures
**Megastructures** are colossal constructions. Expensive and time-consuming to build or repair, these remarkable feats of engineering are nonetheless important wonders that provide large bonuses, demonstrating the technological and economic primacy of the builders' empire. They cannot be built in orbit of a celestial object that has an uninvestigated anomaly. All megastructures except Gateways are destroyed if a Star-Eater destroys the system and cannot be restored after.
 Nomadic empires need Wayport or Wayhold stations to build megastructures and can't build habitats, deep space citadels, orbital rings, or any multi-stage megastructure except Quantum Catapult, Arc Furnace, and Ambition-related megastructures. They cannot research the technologies to build other megastructures and even if they researched them before becoming Nomadic they can't build other megastructures.
## Construction
All megastructures require a construction ship for their initial stage; later stages do not. Many megastructures have different visual textures depending on the ship appearance of the empire that built or restored them.
Each stage of a megastructure has a required time to build measured in days. By default, construction progress is equal to 1 per day. The following factors modify this, generally increasing the rate such as progress might be 1.5, 2, or even more per day. Thus, a megastructure stage that requires 3600 days (10 years) can be completed in fewer than 3600 days.
| Megastructure construction speed0 | |
| Source | Effect |
| R contingency core Isolated Contingency Core relic triumph | +300% |
| Master Builders ascension perk | +50% |
| Architectural Renaissance ambition edict | +50% |
| Living Metal Mega-Construction edict | +50% |
| Civic void hive Void Hive civic | +10% |
| *Secrets of the Cybrex* empire modifier | +10% |
| Origins gateway Galactic Doorstep origin | +5% |
## FTL megastructures
FTL megastructures can only be constructed at the edge of a system and allow fleets to traverse to an identical megastructure, greatly easing travel across the galaxy. They work together with the FTL megastructures of another empire unless borders are closed or the empires are at war with each other. FTL megastructures can be constructed in any system which doesn't already have that type of megastructure. They can also be dismantled if the empire has the technology to build them and is at peace. Unlike other megastructures, they can be constructed in the systems of subjects as well.
### Gateways
Real scale of a Gateway
While exploring the galaxy, empires may find abandoned gateways that were once part of a massive, galaxy-spanning network. Gateways always appear spread out from each other. The number of abandoned gateways can be scaled or disabled by galaxy settings but will never be higher than 15. Note that even if gateways are disabled, at least one gateway will exist in the galaxy if any empire has the Galactic Doorstep or Imperial Fiefdom origin.
Once an abandoned gateway is discovered, the **Gateway Activation** technology can be drawn; this technology allows abandoned gateways to be repaired. Repairing an abandoned gateway takes 2 years and costs 6000 energy and 2500 alloys. When a gateway is activated for the first time in the galaxy, another random gateway is also activated along with it.
Gateways allow travel to any other gateway instantly, so long as the borders are open and the destination is not controlled by an enemy empire. As a bypass, Gateways generally act like a hyperlane connection between systems, such that claims can be extended through them, however sectors do not extend through gateways. Dismantling a gateway costs 2500 Energy and takes 1 year.
Once the **Gateway Activation** technology is researched, the **Gateway Construction** technology can appear, which allows new gateways to be constructed. Gateways are constructed in two stages. The first stage requires a construction ship to place the site outside the system's gravity wall. The second stage does not require a construction ship.
| Stage | Time | Mechanical cost | Biological cost |
| **Gateway Site** | 3 years | - Alloys 2500 Alloys - Influence 75 Influence | - Alloys 1250 Alloys - Food 4375 Food - Influence 75 Influence |
| **Gateway** | 5 years | - Alloys 2500 Alloys - Energy Credits 6000 Energy | - Alloys 1250 Alloys - Food 4375 Food - Energy Credits 6000 Energy |
| | |
| Galactic Paragons | Available only with the Galactic Paragons DLC enabled. |
Repairing any gateway has a 20% chance to discover the legendary paragon, Skrand Sharpbeak; this chance increases to 50% on subsequent repairs or if the planet Skravird has been discovered. If the empire has the Galactic Doorstep origin, the chance is 33% for the first gateway and 67% for subsequent gateways or if Skravird has been discovered.
L-Gates
| | |
| Distant Stars | Available only with the Distant Stars DLC enabled. |
 L-gates are a special type of gateway, with a separate network from regular gateways. Instead of jumping from any to any, L-Gates all jump to the Terminal Egress system in the L-Cluster, then from there to any other L-Gate, so long as that system's borders are open or the fleet's owner is at war with the system's owner. L-Gates are opened through a special project, and new L-Gates cannot be constructed.
### Hyper Relays
Real scale of a Hyper Relay
| | |
| Overlord | Available only with the Overlord DLC enabled. |
Hyper Relays can be constructed once the **Hyper Relays** technology is researched and allow ships to jump to Hyper Relays in adjacent systems instead of using the existing hyperlane connections, thereby avoiding having to traverse systems at sublight speeds. They are constructed directly in a single stage. Hyper Relay links are shown on the galaxy map as a thicker hyperlane. Potential (inactive) links are shown as yellow connections on the galaxy map. A link may be inactive because of closed borders, war, or if the Hyper Relay is ruined. Dismantling a Hyper Relay costs 500 Energy and takes 1 year; empires with a
 Scavengers
 Scavengers
 Refurbishment Division
civic gain 50 alloys, and 10 rare crystals.
Constructing a Hyper Relay takes one year and has the following cost:
- 25 Influence
- 100 Rare Crystals
- 500 Alloys if the empire uses a Mechanical shipset
- 250 Alloys and 875 Food if the empire uses a Biological shipset
Hyper Relays can grant additional effects based on edicts and subject specializations. Hyper Relay edicts require the empire's capital system to be part of the network, while the benefits granted by subject specializations require a connection between the overlord's capital and the subject's capital. Subjects do not benefit from their overlord's network effects.
Hyper Relays can be built from the galaxy view, which places them semi-randomly within the system. In systems with wormholes or existing gateways, it is recommended to instead go into the system view to manually place the Hyper Relay near to the wormhole or gateway to better facilitate travel, as Hyper Relays do not connect through wormholes or gateways.
## Habitats
Mammalian habitat central complex
Habitats are colonizable megastructures that can be built in orbit of stars or planets and are finished in a single stage. Each system can only have one habitat. The habitat still requires colonization, but the colony develops twice as fast as on planets. Habitats cannot be built in systems with a ring world, above moons, or above celestial objects with another megastructure. Hovering over the megastructure in the build menu will list in the tooltip the owned systems that offer most districts. Building a habitat requires the Orbital Habitats technology, takes 5 years and costs 200 Influence as well as the following:
- 1500 Alloys if the empire uses a Mechanical shipset
- 750 Alloys and 2625 Food if the empire uses a Biological shipset
The maximum number of districts that a habitat can have is 0.25 per planet or star in the system for each habitat tier. The maximum number for each type of resource district depends on the Energy, Minerals, Research and some other deposits in the system. Each deposit grants (1 + half of its value) districts, rounded down (except Volatile Motes and Exotic Gases which always grant 1).
| Deposit | Districts | Notes |
| Energy Credits Energy | Reactor District | |
| Minerals | Astro-Mining Bay | Includes Arc Furnace mineral deposits, and the smelting mode doesn't matter. |
| Physics research Physics | Zero-G Research District | |
| Society research Society | Zero-G Research District | |
| Engineering research Engineering | Zero-G Research District | |
| Food | *None* | |
| Trade value Trade | *None* | |
| Alloys | *None* | |
| Consumer goods Consumer Goods | *None* | |
| Exotic gases Exotic Gases | Reactor District | Always grants only 1 district. Allows the Exotic Gas Capture specialization. |
| Volatile motes Volatile Motes | Reactor District | Always grants only 1 district. Allows the Volatile Motes Harvesting specialization. |
| Rare crystals Rare Crystals | Astro-Mining Bay | Allows the Rare Crystal Extraction specialization. |
| Zro | Zero-G Research District | |
| Dark matter Dark Matter | Zero-G Research District | |
| Living Metal | Zero-G Research District | |
| Nanites | Zero-G Research District | L-Cluster ones only. Nanite Harvester ones don't add districts. |
| Unity | Zero-G Research District | |
| Minor artifacts Minor Artifacts | Zero-G Research District | Research station deposits use the normal formula. Mining station deposits grant only 1 district. |
| Astral threads Astral Threads | Zero-G Research District | |
Each time a resource district is constructed it creates an orbital on a celestial body with its resource if any is still available, replacing any existing mining or research station. Orbitals are identical in effects and upkeep to mining and research stations but cannot be attacked by fleets. Habitats do not have planetary features with the exception of a few unique habitats. Habitat districts can specialize resource districts into Volatile Motes Harvesting, Exotic Gas Capture and Rare Crystal Extraction if their deposits are present in the system.
Only Gestalt Consciousness, Void Dwellers or empires with the Voidborne ascension perk can construct housing buildings on habitats.
Habitats are shown in one of three tiers in the outliner, depending on the level of the capital building.
| Tier | Building | Mod habitability Habitability | Max districts per major celestial body | MegaCorp Branch Office building slots | Icon pop Required pops | Required technology |
| I | Habitat Administration | 40% | +0.25 | Building module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | 0 | Tech habitat Orbital Habitats |
| II | Habitat Central Control | 50% | +0.5 | Building module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot | 1000 | 2 Habitat Expansion |
| III | Habitat System Contro Habitat System Control | 60% | +0.75 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | 2500 | Advanced Space Habitation |
Habitats can also be obtained in the following ways:
- The Federation's End unique system can randomly spawn, containing two habitats. The system does not require any DLC to spawn but does not contain enough celestial objects to support districts.
- Empires with the Void Dwellers origin start with a habitat and the technology to build more. They also gain the technology to upgrade them as a permanent research option.
- Empires with the Knights of the Toxic God origin start with a habitat in their home system. They also gain the technology to build more as a permanent research option.
- Empires with the Payback origin can gain a unique size 10 habitat called Recovered Asset as one of their two choices following the conclusion of the *The Aftermath of Battle* archaeological site, along with the technology to build more.
- If the First Contact DLC is active, the Ithome cluster has a 25% chance to spawn. The Ithome's Gate system contains 3 habitats. Each habitat has a unique modifier granting it max Habitability and +8 Reactor, Mining or Research districts.
- If the Apocalypse DLC is active, empires created by the Horde breaking up start with the technology to construct habitats. These habitats can be captured by other empires.
- If the Cosmic Storms DLC is active, a habitat can be obtained by completing the *Hold the Line* archaeological site.
Habitat Central Complexes can be ruined by a colossus or crises. If ruined, all orbitals are destroyed.
## Multi-stage megastructures
Humanoid Dyson Sphere under construction
Multi-stage megastructures are constructed in multiple stages that require the technology with the same name before they can be constructed. Empires lacking the technology can make use of a multi-stage megastructure which they conquered from another empire, but they cannot upgrade it before they research the prerequisite technology.
Multi-stage megastructures start with a construction site that provides no benefit. However, each subsequent construction phase brings increasing bonuses, culminating with the end of the megastructure construction.
Only one multi-stage megastructure may be built in each system. Multi-stage megastructures must be built either over an uninhabitable planet or a star. There must not be an anomaly present on the planet or star, but an anomaly on another planet or star in the system does not block construction.
Each empire can build, upgrade, or restore only one multi-stage megastructure at a time. This limit is increased by the following factors:
| Megastructure construction limit0 | |
| Source | Effect |
| Master Builders ascension perk | +1 |
| Architectural Renaissance ambition edict | +1 |
| Strategic Construction Initiative federation perk | +1 |
| Arc Welders origin | +1 |
Most multi-stage megastructures are limited in how many times they may be built. An empire with the Isolated Contingency Core relic can build an additional megastructure of each type. If an empire loses a limited megastructure, it cannot build another of that type. Megastructures obtained through conquest and ruined ones that were found in the galaxy and repaired do not count against this limit. A conquered incomplete megastructure can still be upgraded as long as the new owner has the prerequisite technology.
| Megastructure | Stage | Production | Upkeep | Time | Mechanical cost | Biological cost | Notes | Limit | DLC |
| **Science Nexus** Evt think tank | **Site** | None | Energy Credits −5 | 5 years | Unity 5000 Alloys 5000 | Unity 5000 Alloys 2500 Food 8750 | - Owning a Science Nexus may trigger the Fountain of Youth event chain and one potential outcome upgrades the Science Nexus one more stage | 1 | |
| **Stage I (Hub)** | Research +100 Research Mod country all tech research speed +5% Research Speed | Energy Credits −25 | 10 years | Unity 5000 Alloys 15000 | Unity 5000 Alloys 7500 Food 26250 |
| **Stage II (Research Wings)** | Research +200 Research Mod country all tech research speed +10% Research Speed | Energy Credits −50 | 10 years | Unity 5000 Alloys 15000 | Unity 5000 Alloys 7500 Food 26250 |
| **Stage III (Completed)** | Research +300 Research Mod country all tech research speed +15% Research Speed | Energy Credits −75 | 10 years | Unity 5000 Alloys 15000 | Unity 5000 Alloys 7500 Food 26250 |
| **Stage IV (Groik Nexus)** | Research +350 Research Mod country all tech research speed +15% Research Speed | Energy Credits −100 | Event | Scientist | Scientist |
| | | | | | | | | | |
| **Sentry Array** Evt Sentry Array | **Site** | None | Energy Credits −20 | 5 years | Unity 2500 Alloys 5000 | Unity 2500 Alloys 2500 Food 8750 | - Until finished, the Sentry Array cannot see through nebulae - As no system will have low intel level, a completed Sentry Array will prevent space creatures from respawning - A completed Sentry Array can be obtained by completing the archaeological site in the Ultima Vigilis system | 1 | |
| **Stage I (Sentry Hub)** | 20 Sensor Range Mod add base country intel +10 Base intel level Time −5% Hyperdrive charge time | Energy Credits −40 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage II (Sentry Spire)** | 40 Sensor Range Mod add base country intel +20 Base intel level Time −10% Hyperdrive charge time Intel decryption +1 Codebreaking | Energy Credits −60 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage III (Sentry Aerials)** | 60 Sensor Range Mod add base country intel +30 Base intel level Time −15% Hyperdrive charge time Intel decryption +1 Codebreaking | Energy Credits −80 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage IV (Completed)** | Mod planet sensor range mult Entire Galaxy Sensor Range Mod add base country intel +40 Base intel level Time −20% Hyperdrive charge time Intel decryption +2 Codebreaking | Energy Credits −100 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| | | | | | | | | | |
| **Ring World** Evt Ringworld | **Site** | None | Energy Credits −5 | 5 years | Influence 300 Alloys 5000 | Influence 300 Alloys 2500 Food 8750 | - Cannot be built around a black hole, or in systems with multiple stars or without planets or asteroids - Cannot be built if there are habitable planets or megastructures present - Cannot be built if there is a Consecrated World in the system - All habitable segments feature Mod habitability 100% habitability for all species, can build up to 10 unique districts, and have their own unique designations - Upon completion of the frame, all planets are removed from the system - Multiple segments can be built at the same time if the empire has the capacity to work on more than one megastructure simultaneously - Habitable segments require colonization - Habitable segments can be ruined by a Colossus or crisis | N/A | |
| **Stage I (Frame)** | None | None | 13.3 years | Alloys 10000 | Alloys 5000 Food 17500 |
| **Stage II (1 Segment)** | +1 Habitable Segment | None | 10 years | Alloys 10000 | Alloys 5000 Food 17500 |
| **Stage III (2 Segments)** | +2 Habitable Segments | None | 10 years | Alloys 10000 | Alloys 5000 Food 17500 |
| **Stage IV (3 Segments)** | +3 Habitable Segments | None | 10 years | Alloys 10000 | Alloys 5000 Food 17500 |
| **Stage V (Completed)** | +4 Habitable Segments | None | 10 years | Alloys 10000 | Alloys 5000 Food 17500 |
| | | | | | | | | | |
| **Mega Art Installation** Evt Mega Art Installation | **Site** | None | Energy Credits −5 | 5 years | Unity 2500 Alloys 5000 | Unity 2500 Alloys 2500 Food 8750 | - The final stage requires the Ancient Relics DLC - A ruined Mega Art Installation is repaired to stage 3, and can be upgraded to stage 4 as with the constructed version - However, this costs Unity 3200 and Minor artifacts 2000 instead of the standard cost | 1 | MegaCorp |
| **Stage I (Nascency)** | Unity +100 Unity Amenities +5% Amenities Planetary ascension cost −5% Colony ascension cost | Energy Credits −10 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| **Stage II (Maturity)** | Unity +200 Unity Amenities +10% Amenities Planetary ascension cost −10% Colony ascension cost | Energy Credits −20 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| **Stage III (Completed)** | Unity +300 Unity Amenities +15% Amenities Planetary ascension cost −15% Colony ascension cost | Energy Credits −30 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| **Stage IV (Perfection)** | Unity +400 Unity Amenities +20% Amenities Planetary ascension cost −20% Colony ascension cost | Energy Credits −30 | 10 years | Unity 2500 Minor artifacts 2000 | Unity 2500 Minor artifacts 2000 |
| | | | | | | | | | |
| **Strategic Coordination Center** Evt Strategic Coordination Center | **Site** | None | Energy Credits −5 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 7500 Food 8750 | | 1 | MegaCorp |
| **Stage I (Hull)** | Naval capacity +100 Naval capacity Mod country starbase capacity add +2 Station capacity Defense platform cap +4 Defense Platforms Mod ship speed mult +5% Sublight speed | Energy Credits −25 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| **Stage II (Comms)** | Naval capacity +200 Naval capacity Mod country starbase capacity add +4 Station capacity Defense platform cap +8 Defense Platforms Mod ship speed mult +10% Sublight speed | Energy Credits −50 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| **Stage III (Completed)** | Naval capacity +300 Naval capacity Mod country starbase capacity add +6 Station capacity Defense platform cap +12 Defense Platforms Mod ship speed mult +15% Sublight speed | Energy Credits −75 | 10 years | Unity 2500 Alloys 15000 | Unity 2500 Alloys 7500 Food 26250 |
| | | | | | | | | | |
| **Interstellar Assembly** Evt Interstellar Assembly | **Site** | None | Energy Credits −5 | 5 years | Unity 2500 Alloys 5000 | Unity 2500 Alloys 2500 Food 8750 | - All values stack if multiple Interstellar Assemblies are owned. | 1 | MegaCorp |
| **Stage I (Locus)** | +10% Diplomatic weight Diplomacy opinion +15 Opinion from all empires | Energy Credits −10 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage II (Consul Ring)** | +20% Diplomatic weight Diplomacy opinion +30 Opinion from all empires Available envoys +1 Available envoys Empire sprawl −5% Empire size | Energy Credits −20 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage III (Forum Modules)** | +30% Diplomatic weight Diplomacy opinion +75 Opinion from all empires Available envoys +1 Available envoys Empire sprawl −5% Empire size | Energy Credits −30 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage IV (Completed)** | +40% Diplomatic weight Diplomacy opinion +150 Opinion from all empires Available envoys +2 Available envoys Empire sprawl −10% Empire size | Energy Credits −40 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| | | | | | | | | | |
| **Matter Decompressor** Evt Matter Decompressor | **Site** | None | Energy Credits −5 | 5 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 7500 Food 8750 | - Can only be constructed around black holes - Cannot be built if there are habitable planets or anomalies present - If the black hole has a research station, it is removed when the megastructure is completed | 1 | MegaCorp |
| **Stage I (Anchor)** | Minerals +500 Minerals | Energy Credits −25 | 10 years | Unity 5000 Alloys 25000 | Unity 5000 Alloys 18750 Food 21875 |
| **Stage II (Lensing)** | Minerals +1000 Minerals | Energy Credits −50 | 10 years | Unity 5000 Alloys 12500 | Unity 5000 Alloys 6250 Food 21875 |
| **Stage III (Boring)** | Minerals +1500 Minerals | Energy Credits −75 | 10 years | Unity 5000 Alloys 12500 | Unity 5000 Alloys 6250 Food 21875 |
| **Stage IV (Completed)** | Minerals +2000 Minerals | Energy Credits −100 | 10 years | Unity 5000 Alloys 12500 | Unity 5000 Alloys 6250 Food 21875 |
| | | | | | | | | | |
| **Mega Shipyard** Evt Megashipyard | **Site** | None | Energy Credits −5 | 5 years | Unity 2500 Alloys 3000 | Unity 2500 Alloys 1500 Food 5250 | - All ships start with 100 experience - Can only be built around stars in unary systems - Cannot be built around pulsars, neutron stars or black holes - Repairs docked fleets | 1 | Federations |
| **Stage I (Framework)** | Sb shipyard +5 Shipyard Capacity Mod ship build speed mult +33% Empire Ship Build Speed | Energy Credits −10 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage II (Core)** | Sb shipyard +10 Shipyard Capacity Mod ship build speed mult +66% Empire Ship Build Speed | Energy Credits −20 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| **Stage III (Complete)** | Sb shipyard +20 Shipyard Capacity Mod ship build speed mult +100% Empire Ship Build Speed Sb colossus assembly yard Titan and colossal ship construction | Energy Credits −40 | 5 years | Unity 2500 Alloys 10000 | Unity 2500 Alloys 5000 Food 17500 |
| | | | | | | | | | |
| **Quantum Catapult** Evt quantum catapult | **Site** | None | Energy Credits −25 | 5 years | Influence 300 Alloys 4000 | Influence 300 Alloys 3000 Food 3500 | - Can only be constructed around pulsars and neutron stars (including in binary or trinary systems) - The accuracy of the catapult decreases with distance and is increased by upgrading the megastructure - Catapulted fleets gain +33% Mod ship fire rate mult Fire Rate for 4 months (+50% with Origins slingshot to the stars Slingshot to the Stars origin) - Tech quantum catapult **Quantum Catapult** technology is required to use it, merely controlling it is not enough - Hyper Relays **Hyper Relays** technology is required for the MIA time reduction to apply - If Astral Planes is enabled, the effects of the catapult can be upgraded by the Astral action insight quantum catapult Astral Calibration astral action | N/A | Overlord |
| **Stage I (Single Array)** | Fleet action button quantum catapult Can catapult fleets in the system Mod ship disengagement −10% Missing in Action time Tracking 50 Catapult Spread Unknown 300 Catapult Range | Energy Credits −50 | 5 years | Alloys 3000 | Alloys 1500 Food 5250 |
| **Stage II (Twin Arrays)** | Fleet action button quantum catapult Can catapult fleets in the system Time −25% Catapult windup time Mod ship disengagement −20% Missing in Action time Tracking 35 Catapult Spread Unknown 450 Catapult Range | Energy Credits −60 | 5 years | Alloys 3000 | Alloys 1500 Food 5250 |
| **Stage III (Complete)** | Fleet action button quantum catapult Can catapult fleets in the system Time −50% Catapult windup time Mod ship disengagement −30% Missing in Action time Tracking 25 Catapult Spread Unknown 750 Catapult Range | Energy Credits −75 | 5 years | Alloys 10000 | Alloys 5000 Food 17500 |
| Origins slingshot to the stars **Stage I (Twin Arrays)** | Fleet action button quantum catapult Can catapult fleets in the system Time −30% Catapult windup time Mod ship disengagement −20% Missing in Action time Tracking 35 Catapult Spread Unknown 450 Catapult Range | Energy Credits −30 | 10 years | Alloys 2500 | Alloys 1250 Food 4375 | - Must be restored from the ruined catapult spawned by the Origins slingshot to the stars Slingshot to the Stars origin - Any Origins slingshot to the stars Slingshot to the Stars empire can restore the special catapult without Tech mega engineering **Mega-Engineering**, but requires that technology to improve the catapult - Other empires can restore the special catapult with Tech mega engineering **Mega-Engineering** |
| Origins slingshot to the stars **Stage II (Complete)** | Fleet action button quantum catapult Can catapult fleets in the system Time −60% Catapult windup time Mod ship disengagement −30% Missing in Action time Tracking 25 Catapult Spread Unknown 750 Catapult Range | Energy Credits −50 | 10 years | Alloys 10000 | Alloys 5000 Food 17500 |
| | | | | | | | | | |
| **Arc Furnace** Evt arc crucible | **Stage I (Equatorial Band)** | Minerals +25% Mining Station Output in system Minerals +1 Minerals on every eligible celestial object in system | Energy Credits −20 | 1 year | Unity 500 Alloys 500 | Unity 500 Alloys 250 Food 875 | - Can only be constructed around molten worlds - Cannot be built in systems with a Galactic Crucible - Does not add deposits to stars, astral scars, colonizable planets, and celestial objects with deposits collected by research stations - Hovering over it in the build menu will list in the tooltip the owned systems that will gain most resources - Researching Tech mega engineering **Mega-Engineering** increases the build limit by 2 - Empires with the Arc Welders origin start with a stage I Arc Furnace and can build an additional Arc Furnace above the limit - If there are Trade value Trade deposits in the system they are removed - Once the empire has the technology to build the megastructure, systems display the number of deposits that may be created by an Arc Furnace - The home system of the Ancient Mining Drones has a 25% chance to spawn with a ruined Arc Furnace if the DLC is enabled - Can be dismantled at the cost of Energy Credits 500 Energy per stage as long as the empire has the technology to construct them and is at peace - Upon reaching stage III, the Arc Furnace will gain a selection between operational modes; the effects of these modes are further enhanced at Stage IV. | Mode | Effect (Stage III) | Effect (Stage IV) | Upkeep (Stage III) | Upkeep (Stage IV) | | --- | --- | --- | --- | --- | | File:Overclock arc minerals Minerals | Minerals +4 Minerals Output | Minerals +6 Minerals Output | Energy Credits −60 Energy Upkeep | Energy Credits −75 Energy Upkeep | | File:Overclock arc balanced Balanced | Minerals +4 Minerals Output Alloys +1 Alloys Output | Minerals +4 Minerals Output Alloys +2 Alloys Output | Energy Credits −80 Energy Upkeep | Energy Credits −100 Energy Upkeep | | File:Overclock arc alloys Alloys | Alloys +2 Alloys Output | Alloys +3 Alloys Output | Energy Credits −100 Energy Upkeep | Energy Credits −125 Energy Upkeep | | File:Overclock arc obsessional directive Obsessional Directive | Consumer goods +5 Consumer Goods Output | Consumer goods +7.5 Consumer Goods Output | Energy Credits −90 Energy Upkeep | Energy Credits −112.5 Energy Upkeep | | 3 | The Machine Age |
| **Stage II (Borehole Pumps)** | Minerals +50% Mining Station Output in system Minerals +2 Minerals on every eligible celestial object in system | Energy Credits −40 | 3 years | Unity 1000 Alloys 1000 | Unity 1000 Alloys 500 Food 1750 |
| **Stage III (Mohole Extractors)** | Minerals +75% Mining Station Output in system Minerals +2 Minerals on every eligible celestial object in system Alloys +1 Alloys on every eligible celestial object in system | Energy Credits −80 | 3 years | Unity 2000 Alloys 1500 | Unity 2000 Alloys 750 Food 2625 |
| **Stage IV (Completed)** | Minerals +100% Mining Station Output in system Minerals +2 Minerals on every eligible celestial object in system Alloys +2 Alloys on every eligible celestial object in system | Energy Credits −100 | 3 years | Unity 4000 Alloys 2000 | Unity 4000 Alloys 1000 Food 3500 |
| **Stellar Cannon** Evt dyson gun | **Site** | None | Energy Credits −25 | 5 years | Influence 300 Alloys 4000 | Influence 300 Alloys 3000 Food 3500 | - Can only be constructed around pulsars or neutron stars - Needs 140 days to fire - Using it consumes the empire's entire Energy Credits Energy stockpile - If targeting an owned system, the owner will gain −1000 Diplomacy opinion Opinion and the End Threat (Stop Dyson Gun) casus belli - While being charged, a visual effect will appear in the targeted system that increases in size with megastructure level - If more than 50000 Energy Credits Energy was used to fire, all planets in the system will increase in temperature: - Planet alpine Alpine Worlds become Planet continental Continental Worlds - Planet arctic Arctic Worlds become Planet ocean Ocean Worlds - Planet tundra Tundra Worlds become Planet tropical Tropical Worlds - Planet continental Continental Worlds become Planet arid Arid Worlds - Planet ocean Ocean Worlds become Planet desert Desert Worlds - Planet tropical Tropical Worlds become Planet savannah Savannah Worlds - Barren World Barren Worlds become Planet molten Molten Worlds - Sb defense grid supercomputer Defense-Grid Supercomputer station buildings block 60% of damage to defenses - Planetary Shield Generator buildings block 90% of Devastation and prevent terraforming - If fired at the Elder Voidspawn, the guardian will move 25% faster for 2 years - If fired at a system with a Contingency AI World, the shot will be redirected to another system that's not owned by the Contingency - If fired at a system with an extradimensional portal, the Extradimensional Invaders will gain a new fleet - If fired at a system with the Synthetic Queen's colossus, the first time the shot will do no damage and subsequent times the shot will be redirected to the empire's capital system | N/A | Nomads |
| **Stage II** | Yes Can be fired Mod ship fire rate mult +5% Ship Fire Rate Energy Credits +5000 Energy Storage Damage 1 Ship damage in targeted system per 100 spent energy Devastation +10% Devastation in targeted system when using 10000+ energy | Energy Credits −50 | 5 years | Alloys 3000 | Alloys 1500 Food 5250 |
| **Stage III** | Yes Can be fired Mod ship fire rate mult +10% Ship Fire Rate Energy Credits +10000 Energy Storage Damage 1 Ship damage in targeted system per 50 spent energy Devastation +25% Devastation in targeted system when using 10000+ energy | Energy Credits −60 | 5 years | Alloys 3000 | Alloys 1500 Food 5250 |
| **Stage IV** | Yes Can be fired Mod ship fire rate mult +15% Ship Fire Rate Energy Credits +20000 Energy Storage Damage 1 Ship damage in targeted system per 10 spent energy Devastation +50% Devastation in targeted system when using 10000+ energy | Energy Credits −75 | 5 years | Alloys 10000 | Alloys 5000 Food 17500 |
### Dyson Swarms and Dyson Sphere
How Dyson Spheres are constructed depends on whether the The Machine Age DLC is enabled. Neither megastructure can be constructed in binary or trinary systems or around pulsars, neutron stars or black holes.
- If the DLC is enabled a Dyson Swarm must be constructed first and can be upgraded into a Dyson Sphere. The Dyson Sphere starts from Stage II (Initial), and inherits all effects of the Dyson Swarm.
- If the DLC is not enabled a Dyson Sphere is built from scratch, starting from Construction Site.
- If the Nemesis DLC is enabled, a Dyson Sphere can be further upgraded as part of the Kaleidoscope situation.
| Megastructure | Stage | Production | Upkeep | Time | Mechanical cost | Biological cost | Notes | Limit |
| **Dyson Swarm** Evt dyson swarm | **Stage I (Array)** | Unknown +500% Star Output (×5 extra) | Alloys −5 | 3 years | Unity 1000 Alloys 500 | Unity 1000 Alloys 250 Food 875 | - Can only be built around stars that have a deposit - Hovering over it in the build menu will list in the tooltip the owned systems that will gain the highest bonus - Researching Tech mega engineering **Mega-Engineering** increases the build limit to 5 - Can be dismantled at the cost of Energy Credits 500 Energy per stage as long as the empire has the technology to construct them | 3 |
| **Stage II (Constellation)** | Unknown +1500% Star Output (×15 extra) | Alloys −10 | 3 years | Unity 2500 Alloys 1000 | Unity 2500 Alloys 500 Food 1750 |
| **Stage III (Completed)** | Unknown +3000% Star Output (×30 extra) | Alloys −20 | 3 years | Unity 5000 Alloys 1500 | Unity 5000 Alloys 750 Food 2625 |
| | | | | | | | | | |
| **Dyson Sphere** Evt Dyson Sphere | **Site** | None | Energy Credits −5 | 5 years | Unity 1000 Alloys 5000 | Unity 1000 Alloys 2500 Food 8750 | - Upon completion, all rocky planets and moons in the system turn into frozen or cold barren worlds - Prevents the colonization of planets in the system - Cannot be built in systems with a pre-FTL civilization unless the Pre-FTL Interference policy is set to Aggressive Interference - Cannot be built in systems with an Arc Furnace - Cannot be built if there is a Consecrated World in the system unless it's not terraformed when the megastructure is complete - If the star has a mining station, it is removed when the megastructure is completed - If any planet has the Pm planet from space.pngTerraforming Candidate Terraforming Candidate modifier, it is removed - Once upgraded into a Dyson Sphere, it no longer counts against the Dyson Swarm limit - A ruined Dyson Sphere is always restored to Stage V (Completed) and only requires the Tech mega engineering **Mega-Engineering** technology to restore | 1 |
| **Stage I (Frame)** | None | None | 10 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 5000 Food 17500 |
| **Stage II (Initial)** | Energy Credits +1000 Energy | None | 10 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 5000 Food 17500 |
| **Stage III (Medial)** | Energy Credits +2000 Energy | None | 10 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 5000 Food 17500 |
| **Stage IV (Penultimate)** | Energy Credits +3000 Energy | None | 10 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 5000 Food 17500 |
| **Stage V (Completed)** | Energy Credits +4000 Energy | None | 10 years | Unity 5000 Alloys 10000 | Unity 5000 Alloys 5000 Food 17500 |
| **Stage VI (Wonder Sphere)** | Unity +750 Unity Amenities +30% Amenities | Energy Credits −30 | 1 year | Unity 3000 Rare crystals 2500 | Unity 3000 Rare crystals 2500 |
### Discoverable Ring Worlds
Up to 8 ringworlds can spawn naturally in a game in various states. Damaged segments can be repaired with the **Mega-Engineering** technology for the same cost as finishing a new segment.
- Three in the systems of the Ancient Caretakers fallen empire. The ringworld in the home system has three intact and one ruined section, while the other two ringworlds are completely ruined and require each section to be repaired separately. If the Contingency appears and the Ancient Caretakers awaken to defend the galaxy, they also disappear like the Cybrex once the Contingency is defeated, leaving their systems free for the taking.
- One in a random empty system. It is completely ruined and each section requires repairing. If the Distant Stars DLC is enabled as well, the system has a 50% chance to contain a unique anomaly.
- One in the Sanctuary system. All 4 habitable sections are intact and each contains one pre-FTL civilization, none advanced beyond Steam Age. The system was abandoned by an Enigmatic Observer Fallen Empire but contains automated defense platforms totaling over 50k fleet power.
- One in the Cybrex Alpha system. It requires completing the Cybrex precursor event chain. The ringworld is completely ruined and requires repairs on each section.
- One in the Cybrex Beta system. It is only revealed if the Contingency sterilizes 20% of the galaxy. A short time after the Contingency is defeated, the Cybrex leave the galaxy, leaving the ringworld free for the taking.
- Each empire with the Shattered Ring origin starts in a ringworld system with 1-3 segments depending on the Guaranteed Habitable Worlds game rule. By default, only one empire with the origin can be generated, but force-spawning ignores that limit.
### Ruined megastructures
Ruined Dyson Sphere
Ruined versions of a multi-stage megastructure can be found while exploring the galaxy, with larger galaxies having a chance to spawn more ruined megastructures. Repairing them generally requires only the Mega-Engineering technology. If not yet researched, owning a system with a ruined megastructure also grants a ×20 weight for Mega-Engineering to appear.
While they upgrade from their broken to a fully functional state in one step, they do not count for any achievements. However, they also do not count against any build limit for that particular megastructure either.
| Ruined Megastructure | Time | Mechanical cost | Biological cost | Repair technology | System notes | DLC |
| Dyson sphere ruined Dyson Sphere | 20 years | - Unity 7500 - Alloys 20000 | - Unity 7500 - Alloys 10000 - Food 35000 | Tech mega engineering Mega-Engineering | | |
| Think tank ruined Science Nexus | 13.3 years | - Unity 3200 - Alloys 15000 | - Unity 3200 - Alloys 7500 - Food 26250 | Tech mega engineering Mega-Engineering | | |
| Spy orb ruined Sentry Array | 13.3 years | - Unity 3500 - Alloys 15000 | - Unity 3500 - Alloys 7500 - Food 26250 | Tech mega engineering Mega-Engineering | Contains a Planet nuked Tomb World | |
| Interstellar assembly ruined Interstellar Assembly | 10 years | - Unity 3200 - Alloys 10000 | - Unity 3200 - Alloys 5000 - Food 17500 | Tech mega engineering Mega-Engineering | Contains deposits on most celestial objects | MegaCorp |
| Matter decompressor ruined Matter Decompressor | 13.3 years | - Unity 7500 - Alloys 20000 | - Unity 7500 - Alloys 10000 - Food 35000 | Tech mega engineering Mega-Engineering | | MegaCorp |
| Mega art installation ruined Mega Art Installation | 13.3 years | Unity 3200 - Alloys 20000 | - Unity 3200 - Alloys 10000 Food 35000 | Tech mega engineering Mega-Engineering | Is always a trinary system | MegaCorp |
| Strategic coordination center ruined Strategic Coordination Center | 13.3 years | - Unity 3200 - Alloys 15000 | - Unity 3200 - Alloys 7500 - Food 26250 | Tech mega engineering Mega-Engineering | | MegaCorp |
| Mega shipyard ruined Mega Shipyard | 10 years | - Unity 3200 Alloys 10000 | - Unity 3200 - Alloys 5000 - Food 17500 | Tech mega engineering Mega-Engineering | | Federations |
| Orbital ring ruined Orbital Ring | 2 years | - Influence 50 - Alloys 500 | - Influence 50 - Alloys 250 Food 875 | 1 Orbital Rings | Contains a randomized habitable world which must be colonized to repair the megastructure | Overlord |
| Quantum catapult ruined Quantum Catapult | 10 years | Alloys 10000 | - Alloys 5000 - Food 17500 | Tech mega engineering Mega-Engineering Tech quantum catapult Quantum Catapult | - Is always a pulsar system - A variant that does not have tech requirements and costs 4 times less is found adjacent to the homeworlds of empire with the Origins slingshot to the stars Slingshot to the Stars origin | Overlord |
| Orbital arc furnace destroyed Hyper Relay | 6 months | - Energy Credits 500 - Rare crystals 100 - Alloys 500 | - Energy Credits 500 - Rare crystals 100 - Alloys 250 - Food 875 | Hyper Relays | Found in the home system of the Yuht Empire precursors | Overlord |
| Orbital arc furnace destroyed Arc Furnace | 2 years | - Unity 2000 - Alloys 3000 | - Unity 2000 - Alloys 3000 | Arc Furnace | Can be generated in the Ancient Mining Drones home system in addition to a random system | The Machine Age |
## Grand Archive
A Grand Archive
| | |
| Grand Archive | Available only with the Grand Archive DLC enabled. |
A Grand Archive requires the Galactic Archivism technology and can only be constructed over uninhabitable planets. It is constructed in one stage and has a base upkeep of 10 Energy. The Grand Archive enables turning specimens into exhibits and increases Vivarium Capacity by +250. If communications with the Curator Order have been established, shortly after the megastructure is completed, the empire will receive +10 Opinion with them. Empires with the Treasure Hunters origin or a
civic will also gain a moderate amount of scaled Unity when the megastructure is completed. The Grand Archive takes 1800 days to build and costs the following resources:
- 1000 Alloys if the empire uses a Mechanical shipset
- 500 Alloys and 500 Food if the empire uses a Biological shipset
- Both costs are reduced by −25% if the empire has the a
If the starbase of the system housing the Grand Archive is dismantled, the megastructure is removed. The empire will be refunded 500 Alloys and all space fauna above the Vivarium Capacity is culled.
An empire can only have one Grand Archive. If a subject with a Grand Archive is integrated while the empire already has one, the subject's megastructure is removed. If a system housing a Grand Archive is conquered, the megastructure is destroyed and all space fauna above the Vivarium Capacity is released. The empire that conquered the system will steal one specimen from each category, or two if it has the Barbaric Despoilers civic. If Ancient Relics is installed, it will also receive 100 Minor Artifacts.
 Nomadic empires cannot build this megastructure and instead unlock an arkship module that has the same functionality.
## Shroud Seal
A Shroud Seal
| | |
| Shadows of the Shroud | Available only with the Shadows of the Shroud DLC enabled. |
Constructing a Shroud Seal requires the Psionic Suppression technology, costs 500 Alloys and 100 Zro and takes 3 years. Every Shroud Seal reduces the intensity of Psionic Auras by 10 each day in the system and by 1 each day in adjacent systems and reduces the fire rate of weapons unlocked through the Psionics tech tree by half. The megastructure has an upkeep of 5 Energy per month. If an empire has the The Dreamer relic each Shroud Seal will also produce +25 Unity and +10 Naval Capacity and their range will be increased to affect systems two hyperlanes away. AI empires who have a founder species with the Psionic or Latent Psionic trait will always dismantle Shroud Seals.
The first time an empire completes a Shroud Seal after establishing communications with the Shroudwalkers enclave it will lose −5 Opinion with them.
The system of the Mindwardens enclave always contains a Shroud Seal. If the Mindwardens raid an empire, they will place a Shroud Seal on the attacked system.
The first time an empire that has the Psionic Aura technology captures a system with a Shroud Seal it will remove the megastructure and unlock the Psionic Suppression policy.
If the Cosmic Storms DLC is also installed, a Shroud Seal makes Shroud Storms 75% less likely to spawn in the empire's borders.
## Ambition megastructures
Certain megastructures serve as focal points of specific ambitions. These megastructures act as important aspects of their progression and are generally unusable if conquered by empires who are not following them.
### Aetherophasic Engine
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
The Aetherophasic Engine is a megastructure that appears inside every empire that reaches the final level of the Galactic Nemesis ambition. If the empire is settled, the megastructure will appear in the capital system. If the empire is Nomadic, the megastructure requires a waystation to have the Aetherophasic Anchor module and the megastructure will appear in that system.
Each stage of the megastructure requires gargantuan amounts of dark matter as well as 10 years to upgrade. If the system is conquered by another empire, the megastructure is ruined and can be repaired if the original empire reclaims it. Empires that reached the final ambition level and lost their Aetherophasic Engine but conquer another one have the option to take control of the new megastructure.
| Stage | Energy Credits | Minerals | Naval capacity | Diplomacy opinion | Dark matter Cost | Reward if conquered (No.pngNemesis level 5 Galactic Nemesis Level 5) | Reward if conquered (Nemesis level 5 Galactic Nemesis Level 5) | Effects |
| I | +100 | +250 | +200 | 0 | 0 | - Influence 200 Influence - Alloys 5000 Alloys | Dark matter 10000 Dark matter | None |
| II | +200 | +500 | +300 | 0 | 20000 | - Influence 300 Influence - Alloys 7500 Alloys | Dark matter 15000 Dark matter | Entering the Shroud displays a new set of messages |
| III | +400 | +1000 | +400 | −1000 | 30000 | - Influence 400 Influence - Alloys 10000 Alloys | Dark matter 20000 Dark matter | - Within 1-2 years, 5% of the owned systems will be invaded by shroud avatars |
| IV | +800 | +2000 | +500 | −1000 | 40000 | - Influence 600 Influence - Alloys 15000 Alloys | Dark matter 30000 Dark matter | - Within 1-2 years, 10% of the owned systems will be invaded by shroud avatars - Up to 600 pops with the Psionic psionic trait die - Up to 2 leaders with the Leader trait bg psionics.pngLeader trait psionic leader.pngPsychic psychic trait die |
| V | — | — | — | — | 50000 | — | — | - Game victory - The galaxy is destroyed |
The Aetherophasic Engine visually resembles a Dyson Sphere megastructure, the sole difference apart from output is generating system-wide shockwave distortions that are purely cosmetic as the Engine is upgraded.
### Synaptic Lathe
The Synaptic Lathe UI
| | |
| The Machine Age | Available only with the The Machine Age DLC enabled. |
Constructing a Synaptic Lathe requires the Scalable Reservoir Computing technology, which is unlocked by the first level of the Cosmogenesis ambition. Only one Synaptic Lathe can be constructed. Constructing the megastructure takes 2400 days and requires 300 Influence and the following:
- 15000 Alloys if the empire uses a Mechanical shipset
- 7500 Alloys and 26250 Food if the empire uses a Biological shipset
The Synaptic Lathe has many functions normally found only on colonies. It has Stability, Housing, Amenities, Pops, a designation and ascension tier. It also has an Efficiency value, which is increased by 5% for each pop. Low Stability cannot create revolts but still affects job output. The Synaptic Lathe has its own set of buildings and districts, and its appearance changes as the capital building is upgraded.
All pops in a Synaptic Lathe have the Neural Chip job. Pops cannot grow on a Synaptic Lathe but they can be resettled even if the empire policy does not otherwise allow it. Pops in the Synaptic Lathe are purged over time regardless of species rights; the rate of the purge scales with the population of the Lathe. If the population drops to zero, the owner gets an event to either refill the Lathe with 100 pops, or let it break. The last pop cannot be resettled. Pops with the Virtual trait do not generate resources when placed in a Synaptic Lathe.
The Synaptic Lathe has no defenses and immediately surrenders if an enemy fleet enters orbit. The megastructure will be disabled if the occupying empire does not have the Cosmogenesis ascension perk. If the system is completely occupied, the megastructure is destroyed. The occupying empire will get the option to resettle half of the pops to the capital, gain 500-1000000 Research and −75 Decaying Opinion with every non-fallen empire, or do nothing. Empires with the Cosmogenesis ascension perk can choose to keep the megastructure instead.
If the empire accepts the Keepers of Knowledge's demand to renounce the ambition path, the Synaptic Lathe is destroyed and another one cannot be constructed.
### Behemoth megastructures
Behemoth Egg in a nebula system
| | |
| BioGenesis | Available only with the BioGenesis DLC enabled. |
Behemoth megastructures are available at the first level of the Behemoth Fury ambition and are used to create Behemoths. Hatching them requires the second ambition level.
| Megastructure | Construction cost | Hatching cost | Hatchling |
| **Behemoth Egg** | - Food 50000 - Influence 300 - Time 10 years | - Food 100000 - Influence 150 - Time 10 years | Class I Behemoth |
| **Behemoth Chrysalis (class II)** | Fully fed class I Behemoth | - Food 75000 - Time 3 years | Class II Behemoth |
| **Behemoth Chrysalis (class III)** | Fully fed class II Behemoth | - Food 125000 - Time 3 years | Class III Behemoth |
| **Behemoth Egg (strengthened)** | - Food 10000 - Time 2 months - Time 1 year cooldown | - Food 90000 - Time 2 years | Class I Behemoth |
| **Behemoth Egg (rapid)** | - Food 10000 - Time 2 months - Time 6 months cooldown | - Food 10000 - Time 6 months | Size 32 fleet (ship size depends on the Egg Development policy) |
| **Behemoth Egg (large)** | - Food 10000 - Time 2 months - Time 1 year cooldown | - Food 40000 - Time 1 year | Size 96 fleet (ship size depends on the Egg Development policy) |
Behemoth Egg megastructures are destroyed if an enraged Behemoth reaches them.
### Galactic Crucible
A Galactic Crucible
| | |
| Infernals | Available only with the Infernals DLC enabled. |
The Galactic Crucible is a megastructure that can be constructed by empires who reach the first level of the Galactic Hyperthermia ambition, either by completing the initial special project or having the Red Giant origin and finishing the Red Giant Expansion situation one way or another. It must be built in a single star system which does not have colonies or an Arc Furnace and where the star is not a Pulsar, Neutron Star or Black Hole. An empire can only build one Galactic Crucible.
| Stage | Effects | Cost | Time | Notes |
| **Galactic Crucible Frame** | | - Alloys 2500 - Entropy crystals 500 | 2 years | |
| **Galactic Crucible Chassis** | Naval capacity +150 Naval Capacity | Entropy crystals 5000 | 10 years | |
| **Galactic Crucible Core** | Naval capacity +225 Naval Capacity | Entropy crystals 7500 | 10 years | |
| **Galactic Crucible Hub** | Naval capacity +300 Naval Capacity | Entropy crystals 12500 | 10 years | Requires completing the Designated Firestorm special project and is mutually-exclusive with Galactic Crucible Institute |
| **Galactic Crucible** | Naval capacity +375 Naval Capacity | Entropy crystals 15000 | 10 years | Requires completing the Designated Firestorm special project and is mutually-exclusive with Galactic Crucible Institute |
| **Galactic Crucible Institute** | Alloys +350 Alloys | Entropy crystals 15000 | 10 years | Requires completing the Unforeseen Correlation special project and is mutually-exclusive with Galactic Crucible Hub |
If the empire has the Galactic Hyperthermia ascension perk and reached the second ambition level, starting with the Galactic Crucible Chassis stage the megastructure will have a second tab called Overclocking, which has the following modes:
| Mode | Effect | Upkeep |
| Overclock gc default None | Entropy crystals +5 Crystallized Entropy | Alloys −10 Alloys |
| Overclock gc high Overcharged | −20 Days Conduit Construction Time | Entropy crystals −50 Crystallized Entropy |
| Overclock gc eco Production | Entropy crystals +50 Crystallized Entropy | Alloys −45 Alloys |
| Overclock gc war Coordination Center | +20% Home Territory Fire Rate No Does not build Conduits | Energy Credits −35 Energy |
If an empire with a Thermophile founder species conquers a system with a Galactic Crucible, it will receive 150-100000 Unity.
If at the end of a war, a Galactic Crucible is in the borders of an empire that didn't build it, the new owner will receive the option to either destroy the megastructure or turn it into a Galactic Crucible Institute. Destroying the megastructure will award 700-30000 Alloys, 700-2000000 Unity and 250-5000 Dark Matter.


---

<!-- page: Arkship | wiki version tag: 4.5 | potentially outdated: false | DLC: First Contact, Grand Archive, Lithoids, Nomads, The Machine Age -->
# Arkship
| | |
| Nomads | Available only with the Nomads DLC enabled. |
Tier III civilian arkship
**Arkships** are mobile megastructures which serve as hybrid ships and colonies for Nomadic empires. They can only be constructed by another arkship once the technology with the same name has been researched. All of them contain a colony with 40% Habitability, allow the empire to take one contract, can build ships, repair docked ships, and can have modules installed similar to a starbase as well as systems. All arkships have 100 Sublight Speed and 5 Evasion and start with 1000 Pops. They are automatically upgraded with the latest researched technologies and use mechanical components even if the empire uses a biological shipset.
Each arkship can have two leaders assigned: a governor and a captain. The governor can be any class and is assigned either from the Colony screen or the Ship Controls tab, where they are the leader on the left. The captain can only be a Commander or Scientist and is assigned from the Ship screen or the Ship Controls tab, where they are the leader on the right. Note that leader traits are only applied to the position they are assigned: a leader with ship bonuses (i.e. Sublight Speed, Survey Speed, Fire Rate) will not apply these bonuses to the arkship when assigned as a governor.
Settled empires can construct an arkship through the Embark decision, but it will either turn the empire fully Nomadic or have the arkship be created as a subject. It is not possible to own both settled colonies and arkships as the same empire.
Selecting an arkship on the map will bring the ship actions menu and allow moving the ark. The colony can be selected from the outliner but both menus include a button to switch between them.
| | |
| First Contact | Available only with the First Contact DLC enabled. |
Arkships cannot cloak but can have Detection Strength.
## Arkship warfare
What happens when an arkship is defeated depends on who defeated it.
- If the arkship is defeated by an empire capable of diplomacy, it will remain disabled until the war ends, at which point it will be handled according to the casus belli
- If the arkship is defeated by a
 empire, it is destroyed and spawns a special project that gives 1000-4000 Alloys depending on arkship tier
- If the arkship is defeated by a crisis, it is destroyed
- If the arkship is defeated by spaceborne aliens, it will escape to the nearest system without hostiles with minimal hull
- If the arkship is defeated by another Nomadic empire during a total war, the victor will take control of the arkship
## Orders
Arkship harvesting resources from a planet
Arkships can perform the following orders, which can also be automated:
- **Survey** gives detailed information about a celestial object, namely deposits, habitability, planet modifiers, planetary features, and discoveries. It requires a leader assigned to the arkship. This order receives bonuses from Survey Speed modifiers.
- **Deep Scan** costs 500 Operational Reserves and 90 days, includes the effects of Survey, and has a 15% chance to gain resources, 25% chance to discover new deposits, 7% chance to discover an anomaly and 3% chance to discover an archaeological site. It requires a leader assigned to the arkship and either a tier 2 arkship, an Advanced Sensor Array module, or a Subspace Imaging Array spinal mount. If a new deposit is uncovered, any Resource Depletion modifier is immediately removed. The order can be performed multiple times on the same celestial body but each successive use lowers the chances of finding anything. This order receives bonuses from Survey Speed modifiers. Habitable planets can also be deep scanned if the renowned paragon Sero the Younger is assigned to the arkship.
- A spinal mount ability, which requires the arkship to have a spinal mount. All these orders receive bonuses from Arkship Action Speed modifiers.
 - **Subspace Image System** costs 10000 Operational Reserves, needs 120 for every celestial object in the system, and requires a Subspace Imaging Array. It can be done once every 5 years and only once per system. It performs a Deep Scan on the entire system where the chance to uncover a resource cache or deposits are increased to 30% each and has a 2.5% chance to create a new hyperlane to the nearest unconnected system or a wormhole if the system doesn't already have one. Hyperlanes cannot be created towards the Corrupted Avatar system or a choke point system. The chance to create a wormhole is increased to 50% if done in the Sol system.
 - **Exodus Jump** costs 10000 Operational Reserves and 60 days and requires an Exodus Jump Coordinator. The empire will have to place a target in the galaxy and the arkship and all owned ships in the system are sent to either the target or a random system within its scatter radius. Accuracy decreases with distance from the arkship. Ships that jumped gain +33% Fire Rate for 4 months. In both the origin and the destination system, all fleets and stations will receive 10000 Damage and all worlds will receive 33% Devastation. If the system was owned by an empire, this will give −300 Opinion.
 - **Stellar Ignition** costs 5000 Operational Reserves and 500 Dark Matter and takes 180 days. It can only be done every 5 years and only once per celestial object. It can target either Gas Giants or stars as long as they don't have an anomaly. Both options will give the system −5% Maximum Habitability for all species. If used on a star, it gives it a deposit of 5 Energy if it already has such a deposit, otherwise 3 Physics. If used on a Gas Giant, it turns it into a protostar with a deposit of 10 Energy and 20 Physics but removes all moons. If used on Jupiter, Europa will survive and become a Tropical World with no blockers and the Dark Matter Monolith planetary feature.
During space battles, arkships can also be manually moved.
| | |
| Lithoids | Available only with the Lithoids DLC enabled. |
If the empire has the Terravore civic, arkships can be ordered to start the Consume World situation by right-clicking on a habitable planet and selecting the option from there.
| | |
| The Machine Age | Available only with the The Machine Age DLC enabled. |
If the Empire has the Unbridled Consumption tradition, arkships can be ordered to start the Extract Nanites situation by right-clicking on a habitable planet and selecting the option from there. Doing this inside the borders of another empire gives a decaying −100 Opinion, which decreases twice faster if the system owner adopted the Nanotech tradition tree.
### Resource orders
Arkships have three tiers orders that can be used to harvest resources from uninhabitable planets, asteroids, and gas giants, as long as they do not have an anomaly. Using these orders on celestial objects with deposits within the borders of another empire that have deposits on them gives an Opinion penalty unless the system has a harvest contract. Resource orders receive bonuses from Arkship Action Speed modifiers. Ship automation options have additional settings for resource orders.
After any of these orders is used, the celestial object will gain the Resource Depletion modifier, which prevents any of these orders from being used on it again and also reduces the resources produced by mining stations by −75%. Resource deposits from such objects will appear yellow on the map.
The orders can be performed from the ship controls, in which case if the system map is open every celestial object will display the resources that will be harvested. The order can also be performed from the right-click menu on the galaxy map, in which case it will be queued to every celestial object in the system in the order of resource value and the tooltip will display the total resources that will be harvested.
| Order | Duration | Cost | Efficiency | Resource Depletion | Opinion from system owner | Other effects | Requirements (any) |
| Arkship harvest resources **Harvest Resources** | 90 days | free | 100% | 20 years | −75 | | |
| Arkship strip mine **Planetary Strip Mining** | 180 days | Operational reserves 500 | 250% | 50 years | −150 | Celestial object shrinks if large enough | Arkship mining array Planetary Engineering Lab module Tech arkship planetary refinery Planetrary Reprocessor spinal mount Yes Tier 2 Arkship |
| Arkship reprocess planet **Planetary Reprocessing** | 720 days | Operational reserves 5000 | 600% | 200 years | −300 | If used on a gas giant it shrinks it If used on a planet or gas giant small enough it becomes a Shattered World Gives the celestial object a deposit of 3 Minerals and 1 Alloys | Tech arkship planetary refinery Planetary Reprocessor spinal mount |
Resources obtained depend on the class of the celestial object as well as what resource deposits it has and their quantity. Research and Trade cannot be harvested and Research does not increase the amount of resource harvested.
| Celestial object | Base resources |
| Planet asteroid Asteroid | Minerals Volatile motes Volatile Motes |
| Planet asteroid Ice Asteroid | Energy Credits Energy Exotic gases Exotic Gases |
| Planet asteroid Crystalline Asteroid | Rare crystals Rare Crystals |
| Planet gas giant Gas Giant | Exotic gases Exotic Gases |
| Barren World | Minerals |
| Planet barren Broken World | Minerals Alloys |
| Planet frozen Frozen World | Rare crystals Rare Crystals |
| Planet molten Molten World | Volatile motes Volatile Motes |
| Planet toxic Toxic World | Exotic gases Exotic Gases |
| Planet shroud Shrouded World | Zro |
| Planet toxic Nanite World | Nanites |
| Planet barren Shattered World | Minerals Alloys |
| Planet asteroid Junk Moon | Alloys |
| Deposit size | Deposit resources | Celestial object resources |
| 0 or unsurveyed | 0 | 25/50 |
| 1 | 50 | 25/50 |
| 2 | 75 | 75/150 |
| 3 | 150 | 150/300 |
| 4 | 250 | 250/500 |
| 5 | 375 | 375/750 |
| | |
| Grand Archive | Available only with the Grand Archive DLC enabled. |
If an asteroid does not have any resources and cannot be harvested, it's because it's a cutholoid.
## Tiers and types
There are three tiers and three types of arkships.
- Civilian Arkships give the empire an additional +2500 Operational Reserves Capacity, gain +5% Resources from Harvest Actions per tier and use the same default names as colony ships
- Scientific Arkships gain +1 Sensor Range and Hyperlane Detection Range and +5% Survey Speed and Deep Scan Success Chance per tier and use the same default names as science ships
- Military Arkships gain +5% Fire Rate and Weapons Range per tier and use the same default names as juggernauts
| Tier | Mechanical cost | Biological cost | Time | Systems | Modules | Spinal mount | Hull | Armor | Shields | Operational reserve capacity | Districts | Weapon slots | Resources if settling | Required technology |
| I | - Influence 500 - Alloys 10000 | - Influence 500 - Alloys 5000 - Food 17500 | Time 720 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module locked slot | Health 2500 | Armor 1250 | Shield 1250 | Operational reserves +5000 | 9 | - Hangar 2 - Point defense 4 - Medium 4 if Military Arkship | - Minerals 1000 - Alloys 1000 | - Tech civilian arkship.pngTech military arkship.pngTech science arkship Civilian / Military / Scientific Arkships - Tech arkship construction Arkship Construction |
| II | - Influence 250 - Alloys 5000 | - Influence 250 - Alloys 5000 | Time 900 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module locked slot.pngBuilding module locked slot | Building module locked slot | Health 5000 | Armor 2500 | Shield 2500 | Operational reserves +7500 | 18 | - Hangar 4 - Point defense 8 - Medium 4 if Military Arkship - Large 4 if Military Arkship | - Minerals 1500 - Alloys 1500 | 2 Arkship Engineering |
| III | - Influence 250 - Alloys 5000 | - Influence 250 - Alloys 5000 | Time 1080 | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | Building module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot.pngBuilding module slot | Building module slot | Health 10000 | Armor 5000 | Shield 5000 | Operational reserves +10000 | 27 | - Hangar 6 - Point defense 16 - Large 8 if Military Arkship | - Minerals 2000 - Alloys 2000 | 3 Arkship Mastery |
## Systems
Depending on its tier an arkship can support up to 12 systems.
### Aura emitters
Aura emitters give a bonus to all allies ships in the system or a penalty to each enemy ship. Each system can only be built once.
| Building | Cost | Upkeep | Effects | Requirements | DLC |
| **Hyperlane Registrar** | - Alloys 100 - Time 360 | Operational reserves 2 | Affects allied ships - −20% Hyper Jump Charge Time - −20% Hyper Jump Cooldown - +20% Combat Disengagement Chance | Tech interstellar economics Interstellar Economics technology | |
| **Quantum Destabilizer** | - Alloys 500 - Time 180 | | Ship part aura quantum destabilizer Arkship gains a Quantum Destabilizer Mod ship fire rate mult −10% Hostiles Fire Rate component | Titans technology | Apocalypse |
| **Shield Dampener** | - Alloys 500 - Time 180 | | Ship part aura shield dampener Arkship gains a Shield Dampener Mod ship shield hp mult −20% Hostiles Shield Hit Points component | Titans technology | Apocalypse |
| **Subspace Snare** | - Alloys 500 - Time 180 | | Ship part aura snare Arkship gains a Subspace Snare - +100% Hostiles Emergency FTL Jump Cooldown - −20% Hostiles Combat Disengagement Chance component | Titans technology | Apocalypse |
| **ECM Emitters** | - Alloys 500 - Time 180 | | Ship part aura pd penetration Arkship gains an ECM Emitters - −30% Hostiles Point Defense Damage - −30% Hostiles Point Defense Firing Rate component | Tech juggernaut Juggernaut technology | Federations |
| **Munitions Plant** | - Alloys 500 - Time 180 | | Ship part aura bombardment Arkship gains a Munitions Plant Damage +30% Allied Orbital Bombardment Damage component | Tech juggernaut Juggernaut technology | Federations |
| **Strike Command** | - Alloys 500 - Time 180 | | Ship part aura strike craft Arkship gains a Strike Command - +20% Allied Strike Craft Damage - +20% Allied Strike Craft Speed component | Tech juggernaut Juggernaut technology | Federations |
| **Subspace Amplifier** | - Alloys 500 - Time 180 | | Ship part aura hyperlane Arkship gains a Subspace Amplifier - −40% Allied Hyper Jump Charge Time - −40% Allied Hyper Jump Cooldown - −40% Allied Jump Drive Cooldown component | Tech juggernaut Juggernaut technology | Federations |
| **Target Acquisition Array** | - Alloys 500 - Time 180 | | Ship part aura range Arkship gains a Target Acquisition Array Mod ship damage mult +40% Ship Weapons Range component | Tech juggernaut Juggernaut technology | Federations |
| **Offspring Outlook** | - Alloys 100 - Rare crystals 45 - Time 180 | Operational reserves 2 | - +65% Accuracy in system - +65% Evasion in system - +65% Fire rate in system - +65% Sublight speed in system - No Does not stack with Offspring ship auras | Origins progenitor hive Progenitor Hive | Overlord |
| **Growth Chamber** | - Food 250 - Exotic gases 45 - Time 180 | | Time +3 Monthly Growth Progress in system | 2 Advanced Growth Chamber technology | BioGenesis |
### Colony support
All colony support systems take a year to be built.
| Building | Cost | Upkeep | Effects | Unique | Required technology |
| **Expanded Cultivation Decks** | - Alloys 100 - Exotic gases 100 | - Operational reserves 2 - Exotic gases 1 | Farmer +100 Farmer Jobs | No | Tech hydroponics Hydroponics Farming |
| **Harvest Processing Arrays** | Alloys 100 | Operational reserves 2 | +200 Astro-Harvester Jobs | No | 3 Mineral Cutting Beams |
| **Climate Optimization Controls** | - Alloys 100 - Volatile motes 100 | - Operational reserves 2 - Volatile motes 1 | Food +0.5 Food per 100 Farmer Farmers | Yes | Advanced Food Processing |
| **External Logistics System** | - Alloys 100 - Rare crystals 100 | - Operational reserves 2 - Rare crystals 1 | - Amenities +100 Amenities per 100 Trader Traders - Trade value +5% Trade from Jobs | Yes | Tech interstellar economics Interstellar Economics |
| **Superconductive Counduits** | - Alloys 100 - Exotic gases 100 | - Operational reserves 2 - Exotic gases 1 | Operational reserves +0.5 Operational Reserves per 100 Technician Technicians | Yes | 2 Planetary Power Grid |
| **Administrative Coordination Center** | - Alloys 200 - Rare crystals 300 | - Operational reserves 2 - Rare crystals 1 | Unity +0.5 Unity per 100 Bureaucrat Bureaucrats | Yes | Effective Bureaucracy |
| **Synapse Relays** | - Alloys 200 - Exotic gases 300 | - Operational reserves 2 - Exotic gases 1 | Unity +0.5 Unity per 100 Synapse Drone Synapse Drones | Yes | Clustered Synapses |
| **Maintenance Hub** | - Alloys 200 - Exotic gases 300 | - Operational reserves 2 - Exotic gases 1 | Unity +0.5 Unity per 100 Maintenance Drone Maintenance Drones | Yes | Tech synthetic thought patterns Resource Processing Algorithms |
| **High-Energy Forges** | - Alloys 200 - Volatile motes 300 | - Operational reserves 5 - Volatile motes 2 | - Alloys +0.5 Alloys per 100 Metallurgist Metallurgists - Operational reserves −2 Operational Reserves per 100 Metallurgist Metallurgists - Catalytic ProcessingCatalytic RecyclersOrganic ReprocessingOrganic Retrofitting If Catalytic Processing Catalytic Processing Catalytic Recyclers Organic Reprocessing Organic Retrofitting , replaced by: - Alloys +1.25 Food −3 per 100 Metallurgist Metallurgists | Yes | Nano-Separators |
| **Industrial Assemblies** | - Alloys 200 - Rare crystals 300 | - Operational reserves 5 - Rare crystals 2 | - Consumer goods +0.5 Consumer Goods per 100 Artisan Artisans - Operational reserves −1 Operational Reserves per 100 Artisan Artisans - Catalytic ProcessingCatalytic RecyclersOrganic ReprocessingOrganic Retrofitting If Catalytic Processing Catalytic Processing Catalytic Recyclers Organic Reprocessing Organic Retrofitting , replaced by: - Consumer goods +1.25 Food −1.5 per 100 Artisan Artisans | Yes | 2 Replicator Kiosks |
| **Deep Space Black Site** | - Alloys 100 - Volatile motes 100 | - Operational reserves 2 - Volatile motes 1 | - Unity +1 Unity - +25% System Governing Ethics Attraction - +2 System Stability | Yes | Tech living state The Living State |
#### Colony building replacements
The following systems fulfill the same function as certain colony buildings. They have the same requirements to construct and cannot be built if the matching building has been constructed on the colony. Each system can only be built once.
| Building | Cost | Upkeep | Effects | Replaced building | Requirements |
| **Embassy Complex** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Politician +100 Politician jobs - Available envoys +2 Available envoys | - Embassy Complex - Grand Embassy Complex | - 2 Xeno Relations technology - Empire Capital Empire capital |
| **Stock Exchange** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Trader +400 Trader jobs - Trade value +10% Trade from jobs | Galactic Stock Exchange | Galactic Markets technology |
| **Psi Corps** | - Alloys 200 - Rare crystals 300 | - Alloys 5 - Rare crystals 2 | - Telepath +200 Telepath jobs - Stability +2 Stability | Psi Corps | - Psi Corps tradition - No.pngOrigins endbringers Endbringers |
| **Noble Estates** | - Alloys 200 - Exotic gases 300 | - Alloys 5 - Exotic gases 2 | - Noble +200 Noble jobs - Housing +200 Housing | Noble Estates | Aristocratic Elite civic |
| **Slave Processing Hub** | - Alloys 200 - Volatile motes 300 | - Alloys 5 - Volatile motes 2 | - +5% Slave pop resource output - −25% Slave political power - −50% Automatic resettlement chance - Mod planet migration all pull Unemployed slaves automatically resettle - Army slave Can recruit Slave Armies | Slave Processing Facility | - Tech neural implants Neural Implants technology - Slavery policy set to Allowed |
### Defenses
| Building | Cost | Upkeep | Effects | Limit | Requirements | DLC |
| **Shield Amplifier** | - Alloys 200 - Rare crystals 300 - Time 360 | - Alloys 5 - Rare crystals 2 | - Shield +25% Shield Hit Points - Shield +25% Shield Hardening | 1 | - Tech planetary shield generator Planetary Shields technology - No.pngPlanetary Shield Generator Planetary Shield Generator on the colony | |
| **Armor Plating** | - Alloys 250 - Time 180 | Same as component | Large +3 Utility Slots equipped with standard armor components | 0 | | |
| **Shield Arrays** | - Alloys 65 - Exotic gases 45 - Time 180 | Same as component | Large +3 Utility Slots equipped with standard shield components | 0 | | |
| **Psionic Shields** | - Alloys 150 - Zro 75 - Time 180 | Same as component | Large +3 Utility Slots equipped with psionic shield components | 0 | Tech psionic shield Psionic Shields technology | |
| **Crystal-Infused Plating** | - Rare crystals 3 - Time 180 | Same as component | Large +3 Utility Slots equipped with plating components | 0 | 1.pngTech crystal armor 2 Any plating component technology | |
| **Armor Hardening** | - Rare crystals 20 - Time 180 | Same as component | - +3 Reactive Armor components - 2 Upgrades to Living Reactive Armor if empire has the technology | 2 | 1 Armor Hardening technology | |
| **Shield Hardening** | - Exotic gases 20 - Time 180 | Same as component | - +3 Shield Hardener components - 2 Upgrades to Advanced Shield Hardener if empire has the technology | 2 | 1 Shield Hardening technology | |
| **Ancient Pulse Armor** | - Alloys 340 - Minor artifacts 100 - Time 180 | Same as component | Large +3 Utility Slots equipped with pulse armor components | 0 | Tech archaeoarmor Ancient Pulse Armor technology | Ancient Relics |
| **Ancient Suspension Field** | - Alloys 225 - Minor artifacts 75 - Time 180 | Same as component | Large +3 Utility Slots equipped with suspension field shield components | 0 | Tech archaeoshield Ancient Suspension Field technology | Ancient Relics |
| **Ancient Shield Overcharger** | - Alloys 100 - Minor artifacts 125 - Time 360 | - Operational reserves 15 - Exotic gases 2 | - Shield +33% Shield Hit Points (+50% with Archaeo-Engineers) - Shield +33% Shield Hardening (+50% with Archaeo-Engineers) | 1 | Sb archaeo overcharger Ancient Shield Overcharger technology | Ancient Relics |
| **Regenerative Armor Plating** | - Living Metal 265 - Time 180 | Same as component | Large +3 Utility Slots equipped with regenerative armor components | 0 | Galvanic SynthesisBiometallic CartelGalvanic SymbiosisGalvanic Retrofitting Galvanic Synthesis Galvanic Synthesis Biometallic Cartel Galvanic Symbiosis Galvanic Retrofitting civic | Infernals |
### Naval support
Each naval support system can only be built once.
| Building | Cost | Upkeep | Effects | Requirements |
| **Fleet Academy** | - Alloys 100 - Time 360 | Operational reserves 2 | +100 Ship Starting Experience | - Tech interstellar fleet traditions Interstellar Fleet Traditions technology - No.pngGestalt consciousness Gestalt Consciousness |
| **Battle Simulators** | - Alloys 100 - Time 360 | Operational reserves 2 | +100 Ship Starting Experience | - Tech interstellar fleet traditions Interstellar Fleet Traditions technology - Gestalt consciousness Gestalt Consciousness |
| **Irassian Naval Yards** | - Alloys 100 - Minor artifacts 125 - Time 360 | Operational reserves 2 | - +2 Build Queue Capacity (+3 with Archaeo-Engineers) - +20% Ship Build Speed (+30% with Archaeo-Engineers) | Sb irassian naval yards Irassian Naval Yards technology |
### Utilities
| Building | Cost | Upkeep | Effects | Limit | Requirements | DLC |
| **Resource Silos** | - Alloys 100 - Time 180 | | - Operational reserves +500 Operational Reserve Capacity - +5000 Resource Storage Capacity - +5000 with Tech construction templates **Construction Templates** (+10000 total) | 1 | | |
| **Listening Post** | - Alloys 100 - Time 180 | Operational reserves 2 | - +2 Sensor range - +4 Hyperlane detection range - With Unchained Knowledge Astral Studies Network resolution: - +1 Sensor range - +1 Hyperlane detection range - With Tech unusual senses **Unusual Senses**, for each 3 Detection Array Detection Arrays: - +1 Sensor range - Cloaking detection +1 Detection strength | 1 | Gravitic Sensors technology | |
| **Afterburners** | - Alloys 10 - Time 180 | Operational reserves 2 | - +3 Afterburners components - 2 Upgrades to Advanced Afterburners if empire has the technology | 2 | 1 Afterburners technology | |
| **Yuht Astronomical Interferometer** | - Alloys 100 - Minor artifacts 125 - Time 360 | Operational reserves 2 | - +7 Sensor Range (+10 with Archaeo-Engineers) - +14 Hyperlane Detection Range (+20 with Archaeo-Engineers) | 1 | Sb yuht detection array Yuht Astronomical Interferometer technology | Ancient Relics |
| **Detection Array** | - Alloys 100 - Time 180 | Operational reserves 1 | Cloaking detection +1 Detection Strength | 0 | Detection Array technology | First Contact |
| **Dark Matter Resonance Chamber** | - Alloys 500 - Dark matter 25 - Time 360 | - Operational reserves 5 - Dark matter 0.25 | Cloaking detection +1 Detection Strength per 3 Detection Arrays | 1 | - Detection Array module - Dark Matter Detection technology | First Contact |
## Modules
Depending on its tier an arkship can support up to 6 modules, which are visible on the arkship. The same module can be constructed multiple times. Every module takes 6 months to build except Grand Archive which takes 5 years.
### Naval support
Naval support modules are mutually-exclusive with each other. Each one also gives +50 Soldier jobs if Ordnance Engineering has the Shipwright Quarter specialization.
| Building | Cost | Upkeep | Effects | Required technology | DLC |
| **Engineering Bay** | Alloys 100 | Operational reserves 2 | - +1 Build Queue Capacity - +15% Megastructure Build Speed | | |
| **Beastport** | Alloys 100 | Operational reserves 2 | - +1 Build Queue Capacity - +30 Vivarium Max Capacity - Yes Can build space fauna - No Cannot build military ships | Artificial Breeding | Grand Archive |
### Energy weapons
The modules have the same upkeep as the installed components. Each one also gives +50 Soldier jobs if Ordnance Engineering has the Laser Capacitors specialization.
| Building | Cost | Effects | Required technology | DLC |
| **Laser Battery** | - Alloys 100 - Rare crystals 45 | - Medium Latest laser component - Medium Latest laser component - Medium Latest laser component | | |
| **Particle Launcher Battery** | - Alloys 500 - Exotic gases 250 | - Guided Latest particle launcher component - Guided Latest particle launcher component - Guided Latest particle launcher component - Guided Latest particle launcher component | Proton Launchers | |
| **Arc Emitters Mount** | - Alloys 300 - Rare crystals 150 | Extra large Latest arc emitter component | Arc Emitters | |
| **Energy Lance Mount** | - Alloys 300 - Rare crystals 150 | Extra large Latest lance component | Particle Lances | |
| **Ancient Cavitation Battery** | - Alloys 250 - Minor artifacts 75 | Slot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation Collapser | Tech archaeo lasers Ancient Cavitation Collapser | Ancient Relics |
| **Zro Launcher Battery** | - Alloys 825 - Zro 250 | Slot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro Launchers | Tech zro launcher Zro Launchers | Shadows of the Shroud |
| **Psionic Lightning Battery** | - Alloys 175 - Zro 25 | Slot bg.pngShip part psionic lightning.pngPsionic LightningSlot bg.pngShip part psionic lightning.pngPsionic Lightning | Tech psionic lightning Psionic Lightning | Shadows of the Shroud |
### Missile weapons
The modules have the same upkeep as the installed components. Each one also gives +50 Soldier jobs if Ordnance Engineering has the Missile Silos specialization.
| Building | Cost | Effects | Required technology | DLC |
| **Missile Battery** | - Alloys 65 - Volatile motes 45 | - Small Latest missile component - Small Latest missile component - Small Latest missile component - Small Latest missile component - Small Latest missile component | | |
| **Swarmer Missiles** | - Alloys 120 - Volatile motes 65 | - Medium Latest swarmer missile component - Medium Latest swarmer missile component - Medium Latest swarmer missile component - Medium Latest swarmer missile component | Swarmer Missiles | |
| **Scourge Missiles** | - Alloys 150 - Exotic gases 45 | Slot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge Missile | 1 Scourge Missiles |
| **Ancient Nano-Missile Cloud Launcher** | - Alloys 250 - Minor artifacts 150 | Slot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud LauncherSlot bg.pngShip part archaeo missiles.pngAncient Nano-Missile Cloud Launcher | Tech archaeo missiles Ancient Nano-Missile Cloud Launcher | Ancient Relics |
### Point defense weapons
The modules have the same upkeep as the installed components.
| Building | Cost | Effects | Required technology | DLC |
| **Flak Battery** | Alloys 85 | - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component - Point defense Latest flak component | | |
| **Point Defense Battery** | Alloys 85 | - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component - Point defense Latest point defense component | | |
| **Ancient Defensive Web Slinger** | - Alloys 100 - Minor artifacts 400 | Slot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web SlingerSlot bg.pngShip part archaeo point defence.pngAncient Defensive Web Slinger | Tech archaeo point defence Ancient Defensive Web Slinger | Ancient Relics |
### Projectile weapons
The modules have the same upkeep as the installed components. Each one also gives +50 Soldier jobs if Ordnance Engineering has the Ammunition Lines specialization.
| Building | Cost | Effects | Required technology | DLC |
| **Mass Driver Battery** | - Alloys 100 - Volatile motes 45 | - Medium Latest mass driver component - Medium Latest mass driver component - Medium Latest mass driver component - Medium Latest mass driver component | | |
| **Kinetic Battery** | - Alloys 175 - Volatile motes 150 | - Large Latest kinetic battery component - Large Latest kinetic battery component | Kinetic Battery | |
| **Mass Accelerators** | - Alloys 300 - Volatile motes 150 | Extra large Latest mass accelerator component | 1 Mega Cannon | |
| **Ancient Macro Batteries** | - Alloys 250 - Minor artifacts 75 | Slot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro Batteries | Tech archaeo mass drivers Ancient Macro Batteries | Ancient Relics |
| **Ancient Saturator Artillery** | - Alloys 825 - Minor artifacts 125 | Slot bg.pngShip part archaeo mass accelerator.pngAncient Saturator Artillery | Tech archaeo mass accelerator Ancient Saturator Artillery | Ancient Relics |
| **Reshaping Projectile Accelerator** | - Volatile motes 350 - Living Metal 500 | Slot bg.pngShip part lm accelerator.pngReshaping Projectile AcceleratorSlot bg.pngShip part lm accelerator.pngReshaping Projectile Accelerator | Kinetic Artillery | Infernals |
### Strike craft
The modules have the same upkeep as the installed components. Each one also gives +50 Soldier jobs if Ordnance Engineering has the Flight Decks specialization.
| Building | Cost | Added components | Required technology | DLC |
| **Hangar Bays** | - Alloys 250 - Exotic gases 45 | - Hangar Latest hangar component - Hangar Latest hangar component | Carrier Operations | |
| **Amoeba Flagella Hangars** | Alloys 120 | Slot bg.pngShip part amoeba strike craft 1.pngAmoeba FlagellaSlot bg.pngShip part amoeba strike craft 1.pngAmoeba Flagella | Amoeba Breeding Program | |
| **Swarm Strikers Hangars** | - Alloys 85 - Exotic gases 45 | Slot bg.pngShip part swarm strike craft.pngSwarm StrikersSlot bg.pngShip part swarm strike craft.pngSwarm Strikers | Swarm Spawning Pools | |
| **Ancient Driller Drones Hangars** | - Alloys 250 - Minor artifacts 75 | Slot bg.pngShip part archaeo strike craft.pngAncient Driller DronesSlot bg.pngShip part archaeo strike craft.pngAncient Driller Drones | Tech archaeo strike crafts Ancient Driller Drones | Ancient Relics |
| **Psionic Bomber Hangars** | - Alloys 550 - Zro 25 | Slot bg.pngShip part psionic bombers.pngPsionic BombersSlot bg.pngShip part psionic bombers.pngPsionic Bombers | Tech psionic bombers Psionic Bombers | Shadows of the Shroud |
### Utilities
| Building | Cost | Upkeep | Effects | Requirements | DLC |
| **Docking Bay** | Alloys 50 | - Operational reserves 1 - Trade value 4 | - Naval capacity +5 Naval Capacity - Time +10% Waystation Resource Transfer Rate | | |
| **Advanced Sensor Array** | - Alloys 100 - Rare crystals 25 | Operational reserves 2 | - +1 Sensor Range - +1 Ship Hyperlane Deterction Range - +15% Survey Speed - Arkship deep scan Unlocks the Deep Scan arkship order | Gravitic Sensors technology | |
| **Habitation Module** | - Alloys 200 - Exotic gases 25 - Influence 25 | - Operational reserves 2 - Exotic gases 1 | - Max districts +1 Max Districts - +5% Habitability | Anti-Gravity Engineering technology | |
| **Planetary Engineering Lab** | - Alloys 100 - Volatile motes 25 | Operational reserves 2 | - Unknown +5% Resources from Harvesting Actions - Arkship strip mine Unlocks the Planetary Strip Mining arkship order | Tech planetary engineering Planetary Engineering | |
| **Grand Archive** | - Alloys 500 - Volatile motes 100 | Operational reserves 10 | - +250 Vivarium Capacity - Trade cat specimens Allows turning specimens into exhibits | Galactic Archivism | Grand Archive |
| **Voidlure Array** | Alloys 100 | Operational reserves 2 | - +50 Vivarium Capacity - Feature Every 5 years can lure space fauna by right-clicking on a system - Feature Hovering over the constructed building will show remaining time - Feature Attracted space fauna will be pacified for the first 12 months even if their species wasn't pacified - Unknown Crystalline Entities require a pulsar - Unknown Space Amoeba require a nebula - Unknown Tiyanki require a Gas Giant in the system - Unknown Voidworms require a black hole - Unknown Cutholoids require an asteroid | Domestication tradition tree finished | Grand Archive |
## Spinal mount
Planetary Reprocessor spinal mount in use
The spinal mount is only available to tier III arkships and are visible on the arkship. They take 5 years to construct.
| Building | Cost | Upkeep | Effects | Required technology |
| **Capital Shipyard** | - Alloys 5000 - Unity 500 - Volatile motes 500 | - Operational reserves 5 - Volatile motes 2 | - +4 Build Queue Capacity - +50% Ship Build Speed - +50% Infrastructure Build Speed - +100 Ship Starting Experience - Apocalypse Titan construction enabled - Apocalypse Colossus construction enabled - Federations Juggernaut construction enabled - Nemesis Star-Eater construction enabled - The Machine Age Paradox Titan construction enabled - BioGenesis Cryptic Stinger construction enabled | 3 Arkship Mastery |
| **Devastator Cannon** | - Alloys 5000 - Unity 500 - Rare crystals 500 | - Operational reserves 5 - Rare crystals 1 | Ship part arkship devastator Arkship gains the Devastator Cannon component | - 3 Arkship Mastery - Tech military arkship Military Arkship |
| **Exodus Jump Coordinator** | - Alloys 5000 - Influence 250 - Rare crystals 500 | - Operational reserves 10 - Rare crystals 2 | Arkship exodus jump order Unlocks the Exodus Jump arkship order | Tech arkship exodus jump Exodus Jump Coordinator |
| **Planetary Reprocessor** | - Alloys 5000 - Unity 500 - Volatile motes 500 | - Operational reserves 5 - Volatile motes 1 | - Unknown +25% Resources from Harvesting Actions - Arkship reprocess planet Unlocks the Planetary Reprocessing arkship order | Tech arkship planetary refinery Planetary Reprocessor |
| **Stellar Engine** | - Alloys 5000 - Influence 250 - Exotic gases 500 | - Operational reserves 5 - Exotic gases 1 | Arkship stellar ignition Unlocks the Stellar Ignition arkship order | Tech arkship stellar igniter Stellar Engine |
| **Subspace Imaging Array** | - Alloys 5000 - Unity 500 - Exotic gases 500 | - Operational reserves 5 - Exotic gases 1 | - Intel +5 Base Intel Level - +3 Sensor Range - +6 Ship Hyperlane Detection Range - Tracking +15 Tracking - Cloaking detection +6 Detection Strength - Arkship deep scan Unlocks the Deep Scan arkship order - Arkship subspace image Unlocks the Subspace Image System arkship order | Tech arkship system scanner Subspace Imaging Array |


---

<!-- page: Waystation | wiki version tag: 4.5 | potentially outdated: false | DLC: Ancient Relics, Nomads -->
# Waystation
| | |
| Nomads | Available only with the Nomads DLC enabled. |
A **waystation** is a structure that allows Nomadic empires to exert influence over a system, analogous to starbases used by settled empires. Each system can only have one waystation and must be fully surveyed before the waystation can be built. Building a waystation takes a year and costs 100 Influence and either 250 Alloys if the empire uses a mechanical shipset or 125 Alloys and 438 Food if the empire uses a biological shipset. Upgrading a waystation has the same time and cost except for Influence which is halved. The number of waystations that an empire can support without penalty is determined by the Station Capacity.
If the system is owned by another empire, it requires at least High Intel on the system and building the waystation will give a −30 Opinion penalty for each waystation as well as the Demarcation casus belli. The Opinion penalty can be reduced by half if the waystation can cloak. Both penalties can be removed if the empires have a Wayline Pact, are in the same Federation, have the same overlord, one empire is the other's subject, or both empires are part of the Galactic Imperium and one of them is the Galactic Emperor. The Build Waystation contract will remove both the penalties and the High Intel requirement but only for the system where the contract was placed.
If two waystations are built in systems that are connected by a hyperlane or bypass, they will form a Wayline. Waystations initially appear as separate entries in the outlines but once they are part of a Wayline, the Wayline will appear in the outliner while the waystations will be removed but become visible when clicking on the Wayline they're part of. Waylines also allow nomadic empires to build megastructures in the system. Only the empire owning the waystations can benefit from a Wayline, but if two empires have a Wayline Pact, both of them will receive the benefits.
Unlike starbases, a waystation cannot repair docked fleets unless it has a Repair Bay module and if a waystation is defeated, it is destroyed instead of captured.
If the empire becomes settled, waystations in owned systems are removed while waystations in unowned systems are turned into outposts.
## Level
Mammalian Wayhold
A waystation is auto-fitted with the latest components as soon as they are available to the empire. This is done automatically and has no additional cost for the empire - as such, this also does not affect a waystation's level upgrade cost.
The weapon slots are fitted with the most effective kinetic and energy weapons (though not necessarily by equal division). The utility slots are divided equally between shield and armor components (auto-fitting does not add hull components here), while the auxiliary slot uses standard auto-fitting of a shield capacitor or auxiliary fire-control (whatever is available in order of priority).
**Note:** The table lists the *base* properties of each waystation level. The actual values themselves will differ due to one's progress in-game (technology, tradition, and etc.), existing modifiers (if any) as well as installed modules.
| | Level | Upkeep | Modules | Mod country resource max add Stockpile capacity | Health Hull | Armor | Utilities | Collection efficiency | Can build megastructures in system | Required technology |
| 1 | **Waystation** | - Operational reserves 1 - Trade value 2 | Building module slot.pngBuilding module slot.pngBuilding module locked slot Building module locked slot.pngBuilding module locked slot.pngBuilding module locked slot | 500 | 5000 | 2000 | LargeLarge | −25% | No | |
| 2 | **Wayport** | - Operational reserves 2 - Trade value 4 | Building module slot.pngBuilding module slot.pngBuilding module slot Building module slot.pngBuilding module locked slot.pngBuilding module locked slot | 1000 | 10000 | 5000 | LargeLargeLarge | | Yes | 2 Improved Wayline Logistics |
| 3 | **Wayhold** | - Operational reserves 4 - Trade value 8 | Building module slot.pngBuilding module slot.pngBuilding module slot Building module slot.pngBuilding module slot.pngBuilding module slot | 2500 | 20000 | 10000 | LargeLargeLargeLarge | +25% | Yes | 3 Advanced Wayline Logistics |
## Modules
Depending on its level, a waystation can support up to 6 modules, which are visible on the waystation. The waystation will be described in the outliner depending on the majority module type. Each module takes 180 days to construct.
### Economic support
Economic support modules can only be constructed if the system has at least one deposit with the required resource. With the exception of Resource Silos and defense modules, every module can only be built once. They gain a bonus if the empire has the Joyous Enlightenment or Middle Path modifier and the waystation is part of a wayline and in case of Middle Path, the bonus is reduced by half unless the system had one of the origin special projects.
| Module | Cost | Upkeep | Effects | Wayline Pact effects | Origins sacred path Joyous Enlightenment bonus | Requirements | DLC |
| **Resource Silos** | Alloys 50 | | - Operational reserves +500 Operational Reserve Capacity - +500 Empire Stockpile Capacity - +5000 Waystation Stockpile Capacity - +5000 with Tech construction templates **Construction Templates** (+10000 total) | +500 Empire Stockpile Capacity Mod country resource max add +500 with Tech construction templates **Construction Templates** (+1000 total) | | | |
| **Mining Array** | Alloys 100 | Trade value 2 | - Minerals Collects Minerals from deposits - Food Collects Food from deposits - Alloys Collects Alloys from deposits - Consumer goods Collects Consumer Goods from deposits - Minerals +500 Minerals Stockpile Capacity | Removes the −25% mining station output penalty on mineral/food/alloy/consumer goods deposits in the system | Minerals +10 Minerals | | |
| **Solar Array** | Alloys 100 | Trade value 2 | - Energy Credits Collects Energy from deposits - Energy Credits +500 Energy Stockpile Capacity | Removes the −25% mining station output penalty on energy deposits in the system | Energy Credits +10 Energy | | |
| **Research Observatory** | Alloys 100 | Trade value 2 | - Research Collects Research from deposits - Research +1% Research Sharing from Agreements - Engineering research +375 Engineering Stockpile Capacity - Physics research +375 Physics Stockpile Capacity - Society research +375 Society Stockpile Capacity - Pre ftl map icon Can interact with pre-FTL civilizations in the system | Research +1% Research Sharing from Agreements Removes the −25% research station output penalty in the system | - Engineering research +4 Engineering if system has a deposit - Physics research +4 Physics if system has a deposit - Society research +4 Society if system has a deposit | | |
| **Processing Bay** | Alloys 100 | Trade value 2 | - Exotic gases Collects Exotic Gases from deposits - Rare crystals Collects Rare Crystals from deposits - Volatile motes Collects Volatile Motes from deposits | Removes the −25% mining station output penalty on exotic gas/rare crystals/volatile motes deposits in the system | - Exotic gases +4 Exotic Gases if system has a deposit - Rare crystals +4 Rare Crystals if system has a deposit - Volatile motes +4 Volatile Motes if system has a deposit | | |
| **Tribute Vault** | Alloys 150 | Trade value 4 | - Yes Collects tribute from subjects in the system - +500 Waystation Stockpile Capacity - +250 Waystation Stockpile Capacity if Origins heirs of the khan Heirs of the Khan - +250 Waystation Stockpile Capacity if Void Reavers - +250 Waystation Stockpile Capacity if subject is a Diplomacy issatrapy Satrapy - Unknown +1% Monthly Tribute Collected - Unknown +4% Monthly Tribute Collected if Origins heirs of the khan Heirs of the Khan - Unknown +1.50% Monthly Tribute Collected if Void Reavers - Unknown +2.50% Monthly Tribute Collected if subject is a Diplomacy issatrapy Satrapy - Trade cat loyalty −0.5 Monthly Loyalty from Subject Empire | None | | Trade cat loyalty Subject colony in system | |
| **Hydroponics Bay** | Alloys 50 | Operational reserves 1 | - Food +10 Food - Food +500 Food Stockpile Capacity | None | Food +10 Food | Tech hydroponics Hydroponics Farming technology | |
| **Trade Hub** | Alloys 100 | | - Trade value +375 Trade Stockpile Capacity - Diplomacy commercial pact +1% Commercial Pact Effectiveness | Diplomacy commercial pact +1% Commercial Pact Effectiveness | Trade value +10 Trade | Tech space trading Space Trading technology | |
| **Nebula Refinery** | Alloys 100 | Trade value 2 | - Minerals +10 Minerals - Exotic gases +1 Exotic Gases - Minerals +5% Minerals from Mining Stations in Wayline - \*not functional as of patch 4.4.6 | Minerals +5% Minerals from Mining Stations in Wayline \*not functional as of patch 4.4.6 | Exotic gases +1 Exotic Gases | - 1 Zero-G Refineries technology - System hazards icon System is inside a nebula | |
| **Logistics Hub** | Alloys 50 | Trade value 10 | - Naval capacity +1 Logistic Ship Capacity - Yes +1% Collects stockpiled resources from Waystations in Wayline | None | | - 3 Advanced Wayline Logistics technology - Yes Only one per 10 Starbase Capacity | |
| **Stellar Observatory** | Alloys 100 | Trade value 2 | - Physics research +5% Physics from Mining Stations in Wayline if system hasn't a pulsar or neutron Star - Engineering research +5% Engineering from Mining Stations in Wayline if system has a pulsar or neutron Star - \*not functional as of patch 4.4.6 - Physics research +1 Physics if system is unary - Physics research +3 Physics if system is binary - Physics research +5 Physics if system is trinary - Physics research +10 Physics if system has a black hole - Engineering research +5 Engineering if system has a pulsar, neutron star or black hole - Dark matter +1 Dark Matter if system has a black hole and empire has the Dark Matter Drawing - Exotic gases +5 Exotic Gases if star is Viridescent Lightbringer - Volatile motes +5 Volatile Motes if star is Viridescent Lightbringer - Astral threads +5 Astral Threads if star is Astral Star | - Physics research +5% Physics from Mining Stations in Wayline if system hasn't a pulsar or neutron Star - Engineering research +5% Engineering from Mining Stations in Wayline if system has a pulsar or neutron Star - \*not functional as of patch 4.4.6 | Unknown +2 Resources produced by module | Subspace Sensors technology | |
| **Dimensional Shrine** | Alloys 100 | Trade value 2 | Unity +10 Unity | None | Unity +10 Unity | - Dimensional WorshipDimensional Enterprise Dimensional Worship Dimensional Worship Dimensional Enterprise - Yes System has either: - Wormhole map icon Wormhole - L-gate map icon L-Gate - Astral rift map icon Astral Rift - Planet astralscar Astral Scar | Astral Planes |
| **Nanite Hub** | Alloys 100 | | - Nanites Collects Nanites from deposits - Nanites +500 Nanites Stockpile Capacity - Nanites +0.1 Nanites deposit on every planet, moon and asteroid | Removes the −25% mining station output penalty on nanite deposits in the system | | Nanotech tradition tree | The Machine Age |
| **Pyroclastic Resonator** | Alloys 100 | Exotic gases 1 | - Energy Credits +10 Energy - Energy Credits +5 Energy per Molten World | None | | Tech pyroclastic resonation Pyroclastic Resonation technology | Shadows of the Shroud |
### Naval support
| Module | Cost | Upkeep | Effects | Wayline Pact effects | Requirements | DLC |
| **Repair Bay** | Alloys 50 | Trade value 2 | Mod ship hull regen Enables repairing ships | +5% Ship build speed on starbases along the wayline | 2 Improved Wayline Logistics technology | |
| **Cordyceptic Reanimation Facility** | Alloys 50 | Trade value 2 | - Menu icon fleet manager Creates a fleet every 5 years: - If built in Tiyun Ori or Tiyana Vek: - 8 large and 8 small Tiyanki Space Whales - If built in Amor Alveo: - 12 large and 6 small Space Amoeba | None | - Cordyceptic Drones - Must be built in either: - Tiyana Vek - Tiyun Ori - Amor Alveo | Necroids |
| **Growth Chamber** | - Food 200 - Exotic gases 50 | - Food 10 - Exotic gases 2 | - Time +2 Docked ship growth progress rate - +100% Docked ship upkeep | None | 1 Growth Chamber technology | BioGenesis |
### Utilities
| Module | Cost | Upkeep | Effects | Wayline Pact effects | Requirements | DLC |
| **Aetherophasic Anchor** | - Alloys 100 - Dark matter 500 | Trade value 2 | - Nemesis level 5 Creates the Aetherophasic Engine megastructure at ambition level 5 - Yes Can be safely dismantled after the megastructure is placed | None | - Galactic Nemesis - No Megastructure in system | Nemesis |
| **Cloaking Field Generator** | Alloys 50 | Trade value 2 | - Auxiliary +1 Cloaking Field Generator - Diplomacy opinion −50% Opinion penalty from unlicensed waystations | None | - Basic Cloaking Fields technology - No Void Reavers | First Contact |
| **Interstellar Recruitment Office** | Alloys 50 | Trade value 2 | - +1 External Recruitable Leaders per Class - +10% Leader Experience Gain - Unknown +200% Chance to be contacted by a Renowned Paragon | −5% Leader cost | - Xeno-Linguistics technology - Yes Only one can be built | Galactic Paragons |
| **Voidlure** | Alloys 100 | Trade value 2 | - +25 Vivarium capacity - Feature Attracts the selected space fauna in 5 years - Feature Hovering over the constructed building will show remaining time - Feature Attracted space fauna will be pacified for the first 12 months - Unknown Crystalline Entities require a pulsar - Unknown Space Amoeba require a nebula - Unknown Tiyanki require a Gas Giant in the system - Unknown Voidworms require a black hole - Unknown Cutholoids require an asteroid | None | - Yes Either: - Domestication tradition tree finished - Origins primal calling Primal Calling | Grand Archive |
| **Psionic Projector** | Alloys 50 | - Trade value 2 - Zro 1 | Tech psionic aura Generates a Psionic Aura unless system owner emits one too | Envoy +5% Attunement gain from envoys | Tech aura resonation Aura Resonation technology | Shadows of the Shroud |
| **Gravitational Centrifuge** | Alloys 100 | Trade value 2 | Entropy crystals +10 Yearly Crystallized Entropy | None | - Galactic Hyperthermia - Yes System has a Black Hole or multiple stars | Infernals |
### Enclave
The following modules require an agreement with an enclave and/or the enclave's presence in the system. They gain a bonus if the Advanced Xenostudies resolution (3) is passed or if the empire has the Joyous Enlightenment or Middle Path modifier and the waystation is part of a wayline and in case of Middle Path the bonus is reduced by half unless the system had one of the origin special projects.
| Module | Cost | Upkeep | Effects | Wayline Pact effects | Unchained Knowledge Advanced Xenostudies bonus | Origins sacred path Joyous Enlightenment or Middle Path bonus | Requirements | DLC |
| **Curator Think Tank** | Alloys 100 | Trade value 2 | Research +5 Research | - +5% Rare tech research speed - Unknown +5% Rare tech draw chance | Research +5 Research | Research +10 Research | - Agreement with Curator enclave - System has a Curator station | - Leviathans - Distant Stars - Grand Archive |
| **Art College** | Alloys 100 | Trade value 2 | Unity +10 Unity | Unity −5% Tradition cost | Unity +10 Unity | Unity +10 Unity | - Agreement with Artisan enclave - System has an Artisan station | Leviathans |
| **Trader Proxy Office** | Alloys 100 | Trade value 2 | −5% Market fee | - If enclave is XuraCorp: - Exotic gases +5% Exotic Gases from mining stations - Exotic gases +10% Exotic Gases from jobs for settled empires - If enclave is Muutagan Merchant Guild: - Rare crystals +5% Rare Crystals from mining stations - Rare crystals +10% Rare Crystals from jobs for settled empires - If enclave is Riggan Commerce Exchange: - Volatile motes +5% Volatile Motes from mining stations - Volatile motes +10% Volatile Motes from jobs for settled empires | Trade value +5 Trade | - If enclave is XuraCorp: - Exotic gases +3 Exotic Gases - If enclave is Muutagan Merchant Guild: - Rare crystals +3 Rare Crystals - If enclave is Riggan Commerce Exchange: - Volatile motes +3 Volatile Motes | - System has a Trader enclave - Yes Galactic Market access - No.pngGestalt consciousness Gestalt Consciousness | Leviathans |
| **Salvage Works** | Alloys 100 | Trade value 2 | - −20% Docked ship upkeep - +20% Docked ship hull repair speed - +20% Docked ship armor repair speed | - +5% Ship build speed on starbases along the wayline - +5% Ship hull repair speed - +5% Ship armor repair speed | Alloys +5 Alloys | Alloys +10 Alloys | - Agreement with Salvager enclave - System has the Salvager enclave | Overlord |
### Precursor
| | |
| Ancient Relics | Available only with the Ancient Relics DLC enabled. |
The following modules can only be constructed after completing the special project to delve into the secrets of one of the precursors and researching a unique technology. Precursor modules gain a bonus with the Archaeo-Engineers ascension perk.
| Module | Cost | Upkeep | Effects | Archaeo-Engineers bonus | Requirements |
| **Cybrex Mining Hub** | - Alloys 100 - Minor artifacts 50 | Trade value 2 | +100% Waystation collection efficiency | - +25% Waystation collection efficiency - Diplomacy waystation +25% Mining station output from Wayline Pacts | Cybrex Mining Hub technology |
| **Yuht Astronomical Interferometer** | - Alloys 100 - Minor artifacts 125 | Trade value 2 | - +7 Sensor range - +14 Hyperlane detection range | - +3 Sensor range - +6 Hyperlane detection range | Yuht Astronomical Interferometer technology |
| **Zroni Storm Caster** | - Alloys 100 - Minor artifacts 125 - Zro 100 | - Operational reserves 20 - Zro 1 | - Shield +50% Shield hit points in system - Armor 100% Armour nullification in system - −50% Sublight speed in system - Tracking −30% Accuracy in system - −30% Fire rate in system - No Cannot see inside this system without a ship or station present | Damage −10% Daily hull to enemy ships | Zroni Storm Caster technology |
| **Hyperlane Detailer** | - Alloys 150 - Minor artifacts 45 | Trade value 2 | +10% Sublight speed in system | +5% Sublight speed in system | Unknown Secrets of the Inetian Traders empire modifier |
### Defenses
Defense modules add additional weapons to the waystation and increases its Hull and Armor by +10% each, or 50% if empire has the Embracing Chaos modifier. Defense modules take 180 days to construct and their upkeep is 1 Trade as well as the upkeep of the installed weapons. Defense modules can only be constructed by empires that have the Void Reavers civic or Embracing Chaos modifier although empires with the Flight Schools or Star Liner Academy civic can also build Hangar Bays. Multiple defense modules of the same type can be built.
| Module | Cost | Weapons added | Required technology | DLC |
| **Laser Battery** | Alloys 150 | - Medium Latest laser component - Medium Latest laser component | | |
| **Mass Driver Battery** | Alloys 150 | - Medium Latest mass driver component - Medium Latest mass driver component | | |
| **Particle Launcher Battery** | Alloys 150 | - Guided Latest particle launcher component - Guided Latest particle launcher component | Proton Launchers | |
| **Swarmer Missiles** | Alloys 150 | - Medium Latest swarmer missile component - Medium Latest swarmer missile component | Swarmer Missiles | |
| **Hangar Bays** | Alloys 150 | Hangar Latest hangar component | Carrier Operations | |
| **Amoeba Flagella Hangars** | Alloys 150 | Slot bg.pngShip part amoeba strike craft 1.pngAmoeba Flagella | Amoeba Breeding Program | |
| **Swarm Strikers Hangars** | Alloys 150 | Slot bg.pngShip part swarm strike craft.pngSwarm Strikers | Swarm Spawning Pools | |
| **Scourge Missiles** | Alloys 150 | Slot bg.pngShip part scourge missile.pngScourge MissileSlot bg.pngShip part scourge missile.pngScourge Missile | 1 Scourge Missiles | |
| **Ancient Cavitation Battery** | - Alloys 150 - Minor artifacts 45 | Slot bg.pngShip part archaeo laser.pngAncient Cavitation CollapserSlot bg.pngShip part archaeo laser.pngAncient Cavitation Collapser | Tech archaeo lasers Ancient Cavitation Collapser | Ancient Relics |
| **Ancient Macro Batteries** | - Alloys 150 - Minor artifacts 45 | Slot bg.pngShip part archaeo mass driver.pngAncient Macro BatteriesSlot bg.pngShip part archaeo mass driver.pngAncient Macro Batteries | Tech archaeo mass drivers Ancient Macro Batteries | Ancient Relics |
| **Ancient Driller Drones Hangars** | - Alloys 150 - Minor artifacts 45 | Slot bg.pngShip part archaeo strike craft.pngAncient Driller Drones | Tech archaeo strike crafts Ancient Driller Drones | Ancient Relics |
| **Zro Launcher Battery** | - Alloys 150 - Zro 100 | Slot bg.pngShip part zro launchers.pngZro LaunchersSlot bg.pngShip part zro launchers.pngZro Launchers | Tech zro launcher Zro Launchers | Shadows of the Shroud |
| **Psionic Bomber Hangars** | - Alloys 150 - Zro 100 | Slot bg.pngShip part psionic bombers.pngPsionic Bombers | Tech psionic bombers Psionic Bombers | Shadows of the Shroud |
### Piracy
Piracy modules can only be constructed by empires that have the Void Reavers civic.
| Module | Cost | Upkeep | Effects | Requirements | DLC |
| **Reaver Stronghold** | Alloys 1500 | Trade value 50 | - Yes Double chance of stealing resources when using Plundering bombardment stance - Unknown +1.5% System production stolen by Pirate Hideout modules - Hangar +1 Hangar Slot - Damage −30% Damage Reduction (−90% in empire has the Embracing Chaos modifier) - Health +25% Hull Points (+75% in empire has the Embracing Chaos modifier) - +25% Fire Rate (+75% in empire has the Embracing Chaos modifier) - Fleet cloaked −6 Cloaking Strength | One per empire | |
| **Pirate Hideout** | Alloys 150 | Trade value 8 | - Unknown Steals 1.5% of system's production - Hangar +1 Hangar Slot - Diplomacy opinion −25 Opinion each month with system owner if waystation is not cloaked | Yes System is colonized | |
| **Concealment Field** | Alloys 150 | Trade value 2 | - Auxiliary +1 Cloaking Field Generator - Diplomacy opinion −50% Opinion penalty from unlicensed waystations | Basic Cloaking Fields technology | First Contact |


---

<!-- page: Contracts | wiki version tag: 4.5 | potentially outdated: false | DLC: Nomads -->
# Contracts
| | |
| Nomads | Available only with the Nomads DLC enabled. |
**Contracts** can be issued by settled empires that have completed first contact with at least one Nomadic empire who can accept the said contract. To issue a contract, right-click on a star system on the galaxy map while nothing is being selected. The contract selection menu will also display all nomadic empires that can take the selected contract. Once issued, the payment will be removed from the empire storage. A contract can be removed at any point as long as no empire accepted it to recover the resources and it can also be canceled at any point to recover the resources if the empire that accepted it does not complete it within 20 years. Existing contracts are also removed if their initial requirements are no longer met or the settled empire has been conquered.
Once issued, contracts are visible on the galaxy map. They are removed in 5 years unless at least one empire accepts the contract. Any Nomadic empire that isn't at war with the settled empire can accept the contract as long as it has more arkships than accepted contracts and this will add the contract to the situation log. Multiple Nomadic empires can accept the same contract but once an empire completes it, the contract will be removed from all other empires that accepted it. A contract can be abandoned at any point after accepting it but this will gives a decaying Opinion penalty.
, targeted by a Declare Crisis resolution or subjects with Limited Diplomacy terms of agreement cannot issue or accept contracts. Nomadic empires with the Inward Perfection civic also cannot accept contracts. AI empires will only issue contracts if there is a Nomadic empire they have Neutral or better relation level.
Completing contracts will grant the Nomadic empire increasing amounts of progress towards all empire focuses, as well as a +10% bonus to future contract rewards, up to a maximum of +4000%.
A single Nomadic empire can only have one contract of each contract type accepted at any given time (E.g. you can't accept a Harvest Energy contract if you already have a Harvest Energy contract accepted).
## Resource contracts
| Contract | Trade value Cost | Base Reward | Diplomacy opinion Penalty if canceled | Details | System requirements |
| **Harvest** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires harvesting the selected resource from every celestial body in the system that has any - Resources harvested are automatically transferred to the settled empire - Resources harvested in the contract system do not cause Diplomacy opinion Opinion penalties - Only resources the settled empire can use can be selected - If nomadic empire has the Origins forever cruise Forever Cruise origin, the contract adds situation progress towards Crew | Yes Owned or neutral |
| **Remote Energy Modeling** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires finishing a special project that requires 1000 Physics research Physics Research - System owner gains 700-2000 Energy Credits Energy - 25% chance an Energy Credits Energy deposit in the system is increased by 1 - 60% chance an Energy Credits Energy deposit in the system is increased by 3 - 15% chance an Energy Credits Energy deposit in the system is increased by 5 | Yes Owned Energy Credits Energy deposit |
| **Remote Mineral Assessment** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires finishing a special project that requires 1000 Engineering research Engineering Research - System owner gains 700-2000 Minerals - 25% chance a Minerals deposit in the system is increased by 1 - 60% chance a Minerals deposit in the system is increased by 3 - 15% chance a Minerals deposit in the system is increased by 5 | Yes Owned Minerals deposit |
| **Remote Food Evaluation** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires finishing a special project that requires 1000 Society research Society Research - System owner gains 700-2000 Food - 25% chance a Food deposit in the system is increased by 1 - 60% chance a Food deposit in the system is increased by 3 - 15% chance a Food deposit in the system is increased by 5 | Yes Owned Food deposit |
| **Clear Blockers** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires finishing a special project that needs 30 days and an arkship - Removes all natural blockers in the system - Can only be accepted by empires that researched the Tech planetary engineering Planetary Engineering technology | Yes Owned Tile Blocker Natural blocker |
| **Stellar Ignition** | 1000 | Diplomacy trust 10 Diplomacy opinion 100 Trade value 5000 | −125 | - Requires using the Stellar Ignition order on a gas giant in the system - Can only be accepted in an arkship has the Arkship stellar igniter Stellar Engine spinal mount | Yes Owned Planet gas giant Gas giant |
## Diplomacy contracts
| Contract | Trade value Cost | Base Reward | Diplomacy opinion Penalty if canceled | Details | System requirements |
| **Sightseeing Tour** | 1000 | Diplomacy trust 10 Diplomacy opinion 100 Trade value 2500 | −125 | - Requires first entering the system with an arkship, then taking the arkship to a system 3-5 hyperlanes away, then returning - Destination system will have a Black Hole, Neutron Star or Pulsar if any is available - A Colony in the contract system will gain +10 Job Efficiency for Pop cat ruler Elites and +5% Resource Output from Pop cat specialist Specialists for 2 years - If nomadic empire has the Origins forever cruise Forever Cruise origin, the contract adds situation progress towards Passengers | Yes Owned No Had the contract within 2 years |
| **Colony Startup** | 500 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 1250 | −125 | - Requires finishing a special project that needs 180 days and an arkship - Can only be done once per colony - Youngest colony in system gains for 10 years +50% Mod planet building build speed mult Infrastructure Build Speed and −25% Mod planet building cost mult Building Cost - If arkship is Civilian, every 100 Colonist Colonists will also produce +1 Consumer goods Consumer Goods and +100 Amenities - If arkship is Military, every 100 Colonist Colonists will also produce +1 Alloys - If arkship is Scientific, every 100 Colonist Colonists will also produce +1 Research | Colony younger than 10 years |
| **Diplomatic Support** | 500 | Diplomacy trust 10 Diplomacy opinion 100 Trade value 2500 Unity 500 | −75 | - Requires sending an arkship to the contract system and then the client's capital system - Client and target will gain +125 Diplomacy opinion Opinion with each other - Cannot be accepted if system is owned by a rival or enemy | Empire Capital Empire capital No.pngDiplomacy rivalry Rival owner No.pngDiplomacy war War owner No Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct owner No Fallen empire owner |
| **Espionage Support** | 500-2000 | Diplomacy trust 10 Diplomacy opinion 100 Trade value 2500 | −125 | - If system owner has 1-3 colonies, requires finishing 1 special project that needs 30 days and an arkship - If system owner has 4-7 colonies, requires finishing 2 special projects that need 30 days and an arkship - If system owner has 8-13 colonies, requires finishing 3 special projects that need 30 days and an arkship - If system owner has 14+ colonies, requires finishing 4 special projects that need 30 days and an arkship - Settled empire gains 10 Intel on the system owner per completed special project - Automatically completes a first contact between the nomadic empire and the target | Spy network Spy Network on owner |
### Prisoner Disposal
Prisoner Disposal is a special Diplomacy contract that costs 500 Trade and is available in systems that have Criminal jobs. If the contract is completed, it gives +5 Trust, +50 Opinion, +1250 Trade, and as many pops as Criminal jobs were present in the system while the settled empire will lose all pops with Criminal jobs in the system. If the contract is abandoned, it gives −75 Opinion.
Completing the contract requires entering the contract system with an arkship. Afterwards the Nomadic empire will receive the following options:
- Empires that have the Slavery policy set to Allowed can avoid all the penalties.
- Free the prisoners. This will give one of the following modifiers for 5 years:
 - 50% chance to gain the **Criminals of the Loose** modifier. Chance is increased to 75% if the settled empire is Xenophobe, has the Barbaric Despoilers, Criminal Heritage or Void Reavers civic, or has the Nihilistic Acquisition ascension perk.
 - +15 Minimum Crime
 - +25% Crime
 - +500 Criminal Jobs
 - −10 Stability
 - 50% chance to gain the **Reformed Convicts on Board**. Chance is increased to 66% if the settled empire is Authoritarian or Xenophile, 90% if it has the Civil Education civic, and 95% in case of both.
 - +5% Society from Jobs
 - +15% Resources from Traders
 - +5% Crime
- Keep the prisoners. This gives the arkship the **Criminals on Board** modifier for 10 years, giving the following penalties:
 - +5 Minimum Crime
 - +10% Crime
 - +300 Criminal Jobs
 - −3 Stability
- Drop off the prisoners. This gives the arkship the **Criminals on Board** modifier for 10 years, unlock the Drop Off Prisoners order when right-clicking on a settled empire's colony, and delay the contract's completion until the prisoners are removed. Once the order is given and the arkship reaches the world, it will lose the modifier and transfer the modifier and all alien pops with Criminal jobs from the arkship to the colony. The colony will gain the modifier for 10 years unless it is a Penal Colony, Thrall-World or Synaptic Lathe. The chance for the colony owner to find out depends on the nomadic empire's Encryption and the colony owner's Codebreaking. If the colony owner finds out, it will give −75 Opinion. If the colony owner is the one who issued the contract, the penalty will be doubled and the contract will be removed with no rewards instead of being completed.
## Military contracts
Empires with the Hired Guns or Asset Protection Specialists civics receive 50% more Trade from military contracts and gain additional combat bonuses while taking one of these contracts.
| Contract | Trade value Cost | Base Reward | Diplomacy opinion Penalty if canceled | Details | System requirements |
| **Pest Control** | 1500 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 3750 | −75 | - Requires killing the space fauna in the contract system - Automatically removed if someone else kills the space fauna in the system - AI empires will never accept the contract if they don't have a fleet with higher Fleet Power | Yes Space fauna |
| **Raid Planet** | 5000 | Diplomacy trust 15 Diplomacy opinion 150 Trade value 12500 | −175 | - Requires bombing any colony in the system until it has 30 Devastation - While the contract is taken, the nomadic empire and the target will be at war with the Raid Contract CB - AI empires will never accept the contract if target has Superior or Overwhelming fleet power - Cannot be accepted if system is owned by overlord, subject, ally, federation memeber or NAP member - Cannot be accepted if there is a Diplomacy truce Truce with system owner - Cannot be accepted if Orbital Bombardment policy is set to Selective | Yes Colony of an empire at peace |
| **Join Wars** | 10000 | Diplomacy trust 15 Diplomacy opinion 150 Trade value 12500 | No | - Joins all of the settled empire's wars and completes instantly - Cannot be accepted if settled empire is at war with overlord, subject, ally, federation memeber or NAP member - Cannot be accepted if settled empire is at war with an empire at truce with | Yes Owned Diplomacy war At war |
## Science contracts
| Contract | Trade value Cost | Base Reward | Diplomacy opinion Penalty if canceled | Details | System requirements |
| **Remote Engineering Research** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 1750 Engineering research 350 | −75 | - Requires finishing a special project that requires variable Engineering research Engineering Research - Settled empire gains 18 months worth of Engineering research Engineering Research, clamped between 350-100000 | Yes Owned |
| **Remote Physics Research** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 1750 Physics research 350 | −75 | - Requires finishing a special project that requires variable Physics research Physics Research - Settled empire gains 18 months worth of Physics research Physics Research, clamped between 350-100000 | Yes Owned |
| **Remote Society Research** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 1750 Society research 350 | −75 | - Requires finishing a special project that requires variable Society research Society Research - Settled empire gains 18 months worth of Society research Society Research, clamped between 350-100000 | Yes Owned |
| **Scan Debris** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 Engineering research 1000 | −75 | - Requires finishing a special project that needs 90 days and a science ship - Settled empire unlocks the technologies from the debris - Automatically removed if debris special project expires | Yes Debris |
| **Deep Scan** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires performing a Arkship deep scan Deep Scan on every celestial object in the system - Can only be accepted by empires with an arkship that can perform a Arkship deep scan Deep Scan | Yes Owned or neutral |
| **Build Waystation** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 2500 | −75 | - Requires building a waystation in the system - Removes the Intel requirements to build waystations in the contract system - Constructed waystation will not cause Diplomacy opinion Opinion penalties or give casus belli - Automatically removed if another empire builds a waystation in the system | Yes Owned No.pngSpaceport 1 Waystation |
| **Megastructure Support** | 1000 | Diplomacy trust 5 Diplomacy opinion 50 Trade value 6250 Engineering research 1000 | −75 | - Requires finishing a special project that needs 30 days and an arkship - Gives the settled empire +250% Mod megastructure build speed Megastructure Build Speed for a year | Fleet order button build megastructure Building or upgrading a megastructure |
## Forever Cruise contracts
Every year empires with the Forever Cruise origin have a chance to receive a special contract. Only 3 of these contracts can be present at a time. All contracts require completing a special project that requires bringing the arkship to a certain system and waiting 6 months. These contracts cannot appear if the Passenger Satisfaction situation progressed completely in either direction and in that case, all accepted contracts are also canceled.
- **Passenger** contracts reward 2500 Trade and push the Passenger Satisfaction situation towards passengers if completed and towards crew if canceled
- **Crew** contracts reward either 6 months' worth of Energy or 10 Intel and push the Passenger Satisfaction situation towards crew if completed and towards passengers if canceled
## Usurper Activity
Empires with the Heirs of the Khan origin start with an additional contract called Usurper Activity and have a 12.5% chance to receive another one every 100-300 days. If the contract is accepted, a weak armed station will appear in the system and the contract is to destroy it. Completing the contract for the first time gives 1000 Trade. Subsequent contracts will instead reduce the fleet power of future hunter fleets. In addition the following technologies can be researched from debris from the first contract:
- Railguns
- Shields
- Plasteel Materials
- Gravitic Sensors
- Regenerative Hull Tissue
## Nominate System for CFL Tournament
Nominate System for CFL Tournament is a contract that can only be issued after asking the Champion's Forge Live! enclave to host a venue. Unlike other contracts, Nominate System for CFL Tournament can be issued by both settled and nomadic empires. For settled empires the targeted system must be owned, while for nomadic empires the targeted system must have a waystation.
Once the contract is issued, the Champion's Forge Live! arkship will move to the system and the tournament will take place in the system, allowing its environmental effects to affect all participating fleets. Only one empire can issue this contract every 20 years.
## The Eternal Chorus
The Eternal Chorus is a special contract that has a 2% chance to appear every 3-5 years. The contract requires traveling to a Black Hole system and finishing a special project that needs an arkship and 90 days. After entering the system, a Crystal Lattice will appear inside.
Completing the contract gives a choice between 100-1000 Trade, 350-100000 Society Research and giving a scientist 200 experience and the Erudition trait or gaining 150-100000 Unity.
After the contract is completed, the next time an arkship enters a Black Hole system, the empire will gain 350-100000 Society Research and 150-100000 Unity.
