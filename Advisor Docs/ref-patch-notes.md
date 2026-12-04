# Stellaris 4.5.2 Reference Library — Official patch notes 4.0 through 4.5.2 (authoritative for changes)

Cleaned copies of Stellaris wiki pages (snapshot fetched 2026-10-18, pinned to game version 4.5.2). Each page begins with an HTML comment giving its wiki version tag and whether it is flagged potentially outdated. Pages tagged below 4.5 may predate the latest patch: cross-check numbers against `01-version-changes-4.0-to-4.5.2` and the `ref-patch-notes` bundle. Tables keep the wiki layout (cells separated by |); icon names may appear as words before values.

Pages in this file: patch-4-0, patch-4-0-x, patch-4-1, patch-4-1-x, patch-4-2, patch-4-2-x, patch-4-3, patch-4-3-x, patch-4-4, patch-4-4-x, patch-4-5, patch-4-5-x


---

<!-- page: Patch 4.0 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.0
 Grand Archive
**Patch 4.0**, aka "Phoenix", was released on 2025-05-05[[1]](#cite_note-1) with the checksum *1ae3*. The patch was released alongside the BioGenesis expansion. (**note**: patch 4.0 was never released to the public instead making patch 4.0.1 the first in the 4.0.X branch)
## BioGenesis Features
- Overhauled Genetic Ascension
 - Choose from three Ascension paths: Cloning, Purity, or Mutation
 - Evolve your empire's government into one of 18 enhanced authorities
 - Customize your genetic ascension by blending Purity, Cloning, and Mutation traditions
- Biological Ships
 - Command living fleets that evolve alongside your empire
 - Replaces the classic Corvettes, Frigates, Destroyers, Carriers, and Battleships with Maulers, Weavers, Harbingers, and Stingers
 - Customize these ships for specialized roles, from close range brawlers to support vessels, each capable of empowering allies and weakening foes
 - Two new biological shipsets, Spinovore and Shellcraft
- Player Crisis Path - Behemoth Fury
 - Let them fight! Breed an unstoppable biological monster and unleash it on an unsuspecting galaxy.
- Three New Origins
 - Evolutionary Predators: Push the boundaries of Species Traits by unlocking and combining unique phenotype abilities to craft the ultimate adaptive empire.
 - Starlit Citadel: Solve the mystery of your empire’s biological attackers while boosting hyperlane choke-point strategies with early access to the Deep Space Citadel megastructure.
 - Wilderness: Begin as a sapient planetary ecosystem, a living gestalt of countless lifeforms united in harmony, seeking to spread its consciousness to the stars.
- Hive Fallen Empire
 - Encounter a new Fallen Empire, a fractured hive mind struggling to awake between its three splintered personalities.
 - Fielding mighty Dark Matter Biological Ships, see if you can research some debris before one of the fragments awakens, absorbing the others.
- Eight New Civics
 - Genetic Identification
 - Crowdsourcing
 - Civil Education
 - Stalwart Network
 - Familiar Face
 - Aerospace Adaptation
 - Shared Genetics
 - Bodysnatchers
- Deep Space Citadel Megastructure
 - A versatile new defensive station capable of holding off powerful enemy fleets at any system.
- 12 new Species Portraits
 - Evolving and changing with levels and leader roles
- Phenotype Species Traits
 - 16 new traits based on the abilities of the species
- Disconnected Drone Policies
 - Maintain Hive-Mind drones in your regular, individualist empires
- Spinovore and Shellcraft City Set and Diplomatic Room
- Wilderness-themed City Set, Diplomatic Room, and Advisor Voice
- New Music
- 65 new planet and terraforming events
- Hive Mind authority and most civics are now unlocked by BioGenesis in addition to Utopia
## 4.0 ‘Phoenix’ Features
- Planetary Economy rework
 - Planets produce and consume resources through Jobs.
 - Districts provide Jobs based on their development.
 - District Specializations dictate what Job types are provided by Districts and what buildings may be built.
 - Buildings typically modify the output of the Jobs.
 - The Ruler Stratum has been renamed the Elite Stratum, to better differentiate them from the actual Empire Ruler
- Pop Groups & Workforce
 - Pops are now grouped together based on Species, Strata, Ethics, and Faction.
 - 100, allowing more granular manipulation of Pops by various systems.
 - Pops produce Workforce that fills up Jobs.
 - A Civilian stratum has been added to represent the masses that do not generally contribute to the empire’s military economy.
- Pop growth reworked
 - All Pop Groups on a planet have simultaneous growth every month following the existing Logistic Growth formulas.
 - Underrepresented pops are no longer given population growth bonuses.
 - Fractional growth is not retained from month to month - if a Pop Group would have fractional growth, it has a chance to gain 1 pop that month based on that fraction.
 - All migration is now handled through the auto-migration system rather than push and pull that previously affected pop growth.
 - The minimum growth for small colonies has been removed. Early colonization will be reliant on migration from the empire capital.
 - Migration pacts now apply to auto-migration.
- Empire Focuses and Timelines
 - The Empire Timeline keeps track of important milestones of a playthrough, available in a tab in the Situation log view.
 - Empire Focus Tasks introduces short and medium-term goals for players to strive for, and offers an alternative way of unlocking key technologies.
 - Empires can choose between Conquest, Exploration, and Development as their primary Empire Focus, affecting what type of tasks are drawn.
 - Completing Tasks provides progress towards Guaranteed Technology unlocks that are considered critical for that playstyle.
 - Task completion is retroactive and will award progress if drawn.
 - Tasks may be discarded for a small cost in Unity.
- Trade revamped into a standard resource
 - Trade is now used as the Market currency.
 - The Trade Routes system has been removed.
 - Trade Production and Policies are now available to Gestalt’s through Logistics Drones
 - Traditions, buildings and districts that previously affected maintenance drones now affect logistics drones
 - Ships now have logistical upkeep paid by Trade
 - Based on whether they are docked (free), friendly space (reduced), neutral space (normal), or hostile space (expensive).
 - Larger ships have higher upkeep.
 - Juggernauts do not have logistical upkeep, and reduce the logistical upkeep costs for ships in their system by 75%.
 - Planets now have logistical upkeep paid by Trade based on their local resource deficits.
 - Local deficit costs vary based on the base market value of the resources.
 - Trade Policies can set how much of your Net trade after logistics upkeep is converted into other resources.
 - Added galaxy setup sliders for Fleet Upkeep Logistics Costs and Planetary Deficit Logistics Costs.
- Branch Office Refresh
 - All Branch office buildings have been reworked to provide more interesting jobs to their host planet, increase local trade value, and their output now scales with branch office value.
 - Branch office buildings are now all planet unique. The amount of building slots remains unchanged.
 - Branch offices can now be opened on other corporate empires.
 - All buildings now have an influence cost, doubled when building on another corporate empire.
 - Most Corporate Civics now buff a specific branch office building, increasing its trade value bonuses and adding jobs to their capital planet.
 - Added new branch office buildings: the Industrial Subsidiary and the Private Security Company.
 - Criminal Syndicates can now establish commercial pacts, replacing their criminal buildings with the regular version. Regular buildings still provide a crime floor to the host planet if they are owned by a criminal empire.
- Databank Game Library
 - The main help button now displays the Databank where you can explore brief articles on many in-game concepts.
 - With this effort, many aspects of the game’s UI have been filled with concepts, helping new players understand core mechanics.
 - Clicking an underlined link in the UI of a concept that’s in the Databank opens that article and filters other related articles.
 - The full external wiki is still accessible from a button in the Databank. Clicking it on the Databank start page opens the wiki start page. If a Databank article is selected, that article is opened in the wiki.
- 10 new Mammalian Portraits added to the base game
- The Hard Reset Origin added to Synthetic Dawn
 - Play as soldier Cyborgs, recently disconnected from your Driven Assimilator Overlord
## Improvements
- Colonization flow has been improved.
 - You can now pre-select a colony designation and turn on planet automation before colonizing a planet, which will apply when the planet has finished colonizing.
 - Colonization now completes when 100 colonists have grown or migrated to the new planet.
- Significant improvements have been made to the Species UI.
 - One template per species can be set as the default template for that species, and other subspecies can be set to integrate over time into that default template.
 - The trait selection UI when creating a new template has been improved.
 - The special project window pops up and can be started immediately after creating a new template if desired. It is no longer absolutely necessary as you can use integration to slowly convert your existing pops.
- The Habitable Worlds slider in game setup now has a 'Rare' setting. There will still be a handful of habitable worlds in the galaxy, mostly from special events and guaranteed habitable worlds. Normalized initializer spawn odds to use a handful of scripted variables.
- Added galaxy precursor selection to game setup.
- As it no longer creates hybrids and thus no longer contributes to the inevitable decay of society (and framerate), removed the Xeno-compatibility toggle from Galaxy Settings.
- Added the Solarpunk City Set for all owners of the First Contact DLC
- Added the "Venerable Scientist" (Mandarin Language) Voice Advisor
- Added a Galaxy Settings slider for Cosmic Storm Devastation Intensity
- Added sliders for Fleet Upkeep Logistics Costs and Planetary Deficit Logistics Costs.
- Leader Adjustments:
 - As part of our game pacing and interruption reduction pass, leaders now gain trait selection moments on even levels rather than every level.
 - The Under One Rule Luminary still gains leader traits every level.
 - Leader positions now have a significantly greater effect on what traits will appear when they level up and gain a new skill.
 - Increased the base number of leader traits to pick from on level up by 1. This is intended to reduce the chance of getting exclusively poor trait options without devaluing other sources of leader trait picks too much.
 - Added an "Auto Select Leader Traits by Default" option to game settings, which defaults to Off. On game start or if you switch to an empire, it will toggle the setting on the Leaders tab to your selection. In Coop empires, this override only applies when the primary player of the country joins it. Changing the setting mid-game will not have any effect unless you switch countries.
 - Leader positions now have a significantly greater effect on what traits will appear when they level up and gain a new skill.
 - Adjective leader trait names reverted, for example Inquisitor to Inquisitive
- Significant improvements have been made to Message and Notification settings, providing you much more control over how you receive them.
 - Updated the default message settings
 - Revised strategic resource messages and added toast notifications
 - Changed trader events into notifications with unique icons. Added sound effect.
 - Anomaly discoveries now appear in a toast rather than popping up in the center of the screen.
 - Patron Newsletter event was changed into a notification
 - Terraforming Candidate Discovered Event is now a notification
 - Order Restored event is now a notification
 - Governing Ethic Shift event has been turned into a toast
 - Faction Formed Events now appear as toasts following the first event
 - Added additional event options to Corrupt Administration event and turned it into a notification
 - Changed Inter-Dimensional trade increases event into a notification
 - Changed Storm Spotted alert sound to something less intrusive
- Early Game Event Adjustments:
 - Added unique event options and rewards based on ethics when settling your First Colony
 - Added unique event options and localization for New Life Discovered events
 - Reduced the frequency of the Rise of the Manifesti event chain
 - Added missing reward to fanatic materialist for Comet Sighted event
 - The Betrayal event has been revamped to include multiple options
 - Adjusted mass extinction event chain localization and picture
 - The Radical Cult event can now be forgiven and not chased around the galaxy
 - Buffed the cultist battleship to make it a more worthy reward
 - Reduced spammy First Contact events
- Ironman mode is no longer required to earn most Stellaris achievements. An unmodified game checksum remains a requirement, and the use of any debug commands blocks them.
 - The "Victorious" achievement has been changed to "Win the game through any victory condition in Ironman mode."
 - Open Beta Note: Pop related achievements have not yet been updated.
- Transport ships can now use cloaking
- Improved readability for event Covenant Formed
- The low habitability popup now clearly highlights the negative effects
- Several changes to the starbase UI to improve game flow and overall interaction
- Reworked Starbase window to harmonize naming and tooltips
- The Targeted Gene Expressions technology now allows you to remove species traits that Vocational Genomics can auto-mod into
- Assimilation and Subspecies Integration now happens monthly instead of annually.
 - The number of pops assimilated each month is increased by modifiers that increase pops auto-modded per month
- The Overtuned origin now benefits from the +2 trait points from the Gene Tailoring tech in empire creation
- The Gorthikan Alliance now has the Gene Mentorship and Fleeting Excellence traits instead of Artificial Intelligence
- Renamed the Frozen climate to Cold to prevent confusion with Frozen worlds
- Added more potential random empire names to Hive Minds
- Reordered origins so that newer origins are shown first
- You can now surrender to the "Domination" wargoal of the Awakened Fallen Empires and immediately become a subject.
- Added the two new Society technologies Federation Code and Existential Campaigns
- Added the Celestial Orrery system
- You are 4x as attractive as you were before.
## Balance
- Replaced all sources of organic pop assembly with new bonus pop growth modifier, increasing planetary growth instead of a single species
- Fallen Empire and Cosmogenesis Escort ships now have the same evasion value of 50
- Changed Curator Insight cost to scale with empire size
- Ascension Perks:
 - Eternal Vigilance: Unlocks a new decision letting you automatically build defense platforms across all your starbasescan. Also it can be acquired early if you complete the Unyielding Tradition Tree.
 - Archaeoengineers: Increased the reduction in minor artifacts cost for ship components from 10 to 20%
 - Colossus Project: Now also gives -15% war exhaustion gain and -5% country ship upkeep
 - Interstellar Dominion: Now also gives -50% empire size from systems
 - Transcendant Learning: Now also reduces leader upkeep by 15%
 - One Vision (nerf): Removed the -10% pop amenities usage
 - Shared Destiny: Now also gives -20% Subject Specialist Conversion Time
 - Enigmatic Engineering: Now has a very low chance to let you roll Fallen Empire building technologies.
 - Executive Vigor: Now also gives +15% council agenda speed
 - Juggernauts now have 6 shipyards, up from 2
- Adjusted Anomaly spawn rates to improve the pacing of the early game.
- Both Guardian and Fallen Empire techs have had their base cost increased from 50K to 60K and 70K respectively
- Added more variance to whether or not prescripted systems will or will not appear in a given game. (They won't all appear in every single game anymore.)
- Priests from the Imperial Cult Civic now also scale from effective leader, effective councilor and effective ruler level modifiers
- Upgrading the Payback warship now uses starbase tech instead of ship tech
- The Orbital Speed Demon traits (Bioadaptability, Limited Regeneration and Social Pheromones) have been buffed.
 - Bioadaptability now gives +30% Habitability Floor, -5% Amenities Usage and +5% Logistic Growth Speed instead of +5% Habitability.
 - Limited Regeneration now gives +15% Army Damage, +10% Leader Lifespan, -5% Amenities Usage and +5% Logistic Growth Speed instead of +10% Army Damage and +10 Years Leader Lifespan
 - Social Pheromones now gives -15% Housing Usage, -10% Amenities Usage and +5% Logistic Growth Speed
- Roughly halved the cost to modify species
- Rebalanced Species traits from Genetic Ascension
 - Delicious/Felsic - now improve the job efficiency of Livestock jobs
 - Natural Machinist - improves job efficiency of metallurgist and artisan jobs by +25%
 - Nerve Stapled - now improves job efficiency by 15% and reduces empire size from pops by 15%
 - Vat-Grown - now improves Bonus Pop Growth +33% and reduces required housing and amenities by 10%
 - Erudite - now gives +30% job efficiency to Researcher jobs, -1 maximum leader negative traits and -10% leader upkeep
 - Fertile - now gives +30% Pop Logistic Growth Speed, -10% housing usage and +10% happiness
 - Robust - now gives +30% Habitability, +5% job efficiency and +50 years leader lifespan
- Tweaked the balance of the Leviathan traits:
 - Drake-Scaled - now gives +100% army health and 0.5 alloys per 100 pops
 - Polymelic - now gives +0.10 bonus pop growth per 100 pops
 - Voidling - now gives +80% minimum habitability and replaces food or mineral upkeep with energy
- Increased the output of the Dyson Sphere VI from 500 unity to 750
- Replaced all modifiers that gave extra pops upon colonization with appropriate effects
- The Cloning technology now unlocks Clone Vats
- Knights of the Toxic God:
 - The habitat now starts with 800 Pops, with a corresponding number of pops removed from the homeworld
 - The Order’s Demesne district has been converted into a District Specialisation
 - Buildings that gave Soldier jobs now give Knight jobs on the Knight Habitat
 - Squires are now an uncapped job and replace Civilians on the Knight Habitat
 - Squires now increase the job efficiency of Knights
 - Various knight quest rewards now also increase the number of knights from the Order’s Keep
- Restrictions on combinations of civics and origins have been relaxed.
- Updated deficit situations to modify job efficiency instead of raw resource output of jobs
- Max Buildings Slots from technologies have been replaced with appropriate modifiers and rewards
- The Zroni Storm Caster now nullifies armors instead of shields, and makes shields 50% more effective.
- Habitability now affects job efficiency not resources from jobs
- Pops will now automatically migrate to planets with 20% habitability or higher instead of 40% or higher.
- Nerve Stapled now reduces empire size from pops
- Mercenary Adjustments:
 - Investing in a Mercenary enclave costs food instead of energy if you or they use biological ships.
 - Mercenary enclaves no longer reward you with free ships
 - The jackpot payout from Mercenary enclaves now gives more research points.
 - Mercenary Enclaves now have higher base resource income
- Fallen empire reinforcement fleets can now sometimes spawn titans or titan-equivalents
- Overtuned now only requires 1 Ascension Perk before it can pick Biomorphosis (Previously Engineered Evolution)
- Tweaked the minor artifact rewards from dig to make them more significant.
- Tiyanki energy siphons now grant a small amount of shields that are regenerated when they attack.
- The Deep Sea Diver job is now a worker strata job
- The draw weights for sensor technologies are now also increased by Subterfuge traditions and the presence of nebulae
- Once the War in Heaven is over the League of Non-Aligned Powers will find it a lot harder to stay together, as their common goal is gone.
- Arcane Deciphering can now reward all the non-unique Fallen Empire buildings.
- Removed the Transgenesis technologies, instead their effects can be directly access via the Genetic Tradition Tree Finisher
- Harvesting the DNA of Leviathans no longer requires the Gene Tailoring technology
- The Salvager can now sell Frigates and can now sell regular ships of the technology level of any of the their contacts instead of the technology level of the purchaser
- The Grand Herald dig site is now more common and can now use titan models for all non-biological shipsets that have been added since the release of Federations
## AI
- Fixed Prethoryn Scourge incorrectly calculating target priority for non-edible pops.
- Imported some AI weights for starbases from the modding community - Credit to SirBlackAxe
- The AI will now attempt to use the Extort Favors espionage operation on empires at the top of the GalCom
- AIs will now consider their closeness to the Awakened Empires when deciding if they should join in the War in Heaven
## UI/UX
- The system fleet icon tooltip now shows the total of the fleets' military power in the system
- Anomaly discoveries now appear in a toast rather than popping up in the center of the screen.
- Added an Assign Leader button to the leaders screen that lists available positions.
- Fixed it not being possible to build starbases in systems with non-central stars from the galaxy view (when a construction ship is selected).
- Added a message setting button in event popup windows.
- Hid details that aren't relevant for all species in the galaxy when the Galaxy tab is selected in the Species view.
- Updated the message settings screen to give more space for the message list.
- Changed auto-unpause on the message settings screen from a spinner to a checkbox.
- Adjusted centering of text and icons in toast windows. If a toast with custom description has no icon associated with the custom description, the description will now fill the entire lower section of the toast.
- Adjusted research top bar dropdown to look more balanced, using the same settings as the strategic resource dropdown.
- Clicking the toast/alert for unlocked empire focus progression reward will now open the relevant progression reward panel.
- Renamed the Leader Pool "Recruitable Leaders" in both the UI and events
- Renamed the Planet Summary tab to Surface
- Renamed the Population tab to Economy
- Renamed Government tab to Overview in outliner
- The low habitability popup now clearly highlights the negative effects
- Several changes to the starbase UI to improve game flow and overall interaction


---

<!-- page: Patch 4.0.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.0.X
 Grand Archive
**Patch 4.0.X** are all patches beginning with 4.0.
## 4.0
*Main article: Patch 4.0*
## 4.0.2
Patch 4.0.2 was released on 2025-05-05[[1]](#cite_note-1) with the checksum *c7fe*.
## 4.0.3
Patch 4.0.3 was released on 2025-05-06[[2]](#cite_note-2) with the checksum *3b8a*.
### Features
- Monthly change in Biomass is now shown in the resource bar for Wilderness empires.
### Balance
- Logistic Drones now provide a small amount of amenities
- The Faculty of Archaeostudies now gives minor artifacts from biology/archaeo-engineer jobs if you have the Archaeoengineers AP
- Buffed Prosperity traditions
- Significantly buffed the scientist expertise traits
- Wilderness and Nascent Stage are now incompatible
- Nerfed spawning and assembly specializations for hive and machine worlds
- Rebalanced Natural Neural Network - reduced the research generated, but significantly reduced the additional upkeep
- Correctly put soldier job efficiency modifier on the Military Academy, not the Fortress
- The chance to get the cultist's flagship is now 20% instead of 100%
- Districts for Wilderness Empires now cost 50 Biomass
- The expand planet decision for Wilderness now costs 5×(Planet Size)^2 Biomass and 50 Influence
- Reduced the extra society research from zookeepers
- Civilian ethic outputs have been adjusted
- State Academy now has a planet cap of 3
- Betharian Districts now produce 2 Minerals and 6 Energy by default, rather than just Energy.
### AI
- Gave the AI a helper event so they don't leave their starting shattered ring segments uncolonised
- The AI now values buildings that modify production more.
## 4.0.4
Patch 4.0.4 was released on 2025-05-07[[3]](#cite_note-3) with the checksum *6a76*.
### Balance
- The default Eternal Vigilance policy will now only spawn defensive platforms in orbit of upgraded starbases
- Amenities Updates:
 - Logistics drones now produce additional amenities if Instinctive Synchronization is taken
 - Luxury Housing, Drone Storage, and Hive Warrens grant 1500 housing and 2500 amenities.
 - Paradise Domes, Upgraded Drone Storage, and Expanded Warrens grant 3000 housing and 5000 amenities.
 - Communal Housing grants 2000 housing and 3000 amenities.
 - Utopian Communal Housing grants 4000 housing and 6000 amenities.
 - 100 Entertainers now give 1250 Amenities instead of 1000.
 - The Entertainment Forum is again an upgrade to the Holo-Theaters, and grants 400 Entertainer jobs.
- Reverted many of the leader changes:
 - Leaders once again gain traits at every level.
 - The number of trait picks per level has been set back to 2 by default.
 - Low level traits that were merged and buffed remain so.
- It automates:
 - Automation buildings upkeep now only scales their upkeep with districts they automate: 8/10 for rural districts, 10/12 for city districts - buildings no longer factor into its upkeep.
 - Automation tooltip now mentions the scaling upkeep
 - Automation buildings are now associated with Assembly Patterns and Construction Templates technologies
 - It automates...even for hives.
- Gestalt Machine Empires can now turn off Migration Controls.
- Maintenance Drones now auto-migrate like the Denizens that they are.
### UI
- The Build District icon is now more clearly labelled.
- Made some adjustments to the Planet UI to hopefully make it clearer when you can build District Specializations.
- The Build Queue will now automatically start opened in the Surface or Management tabs of the Planet View if there is something in the Queue.
- Clearing a blocker will open the Build Queue if it is closed.
- Fixed the diplomatic window showing the city elements based on the ship set instead of the selected city set.
- Fixed some modifiers from jobs being unlocalized in tooltips.
- Fixed being able to disable event messages if their default settings haven't changed.
- The pop totals in the job strata tooltip are now consistent with the strata UI.
- Fixed missing information in tooltips for why you can't upgrade buildings.
## 4.0.5
Patch 4.0.5 was released on 2025-05-08[[4]](#cite_note-4) with the checksum *408d*.
### Improvement
- Converting a planet into a hive world or machine world now preserves the generator, mining and farming jobs. Known Issue: The special districts on these planets do not swap names or icons to rural districts.
- Void Dwellers, Aquatics and Cave Dwellers now grant their robots the relevant trait when they invent robots
- Updated multiple Databank articles, such as Buildings, Jobs, Housing, and Resettlement
- FE buildings have been made available to Wilderness empires (under the same restrictions as normal), and have received an additional biomass cost.
- The fallen materialist's Master Archive now grants additional research options
- The spiritualist fallen empire's shrine now offers improved shroud communing
- Font of Knowledge now includes all of the 4.0 research buildings
### Balance
- Reduced the biomass cost for planetary expansion for wilderness by roughly 50%
- Xenophobic Individualist Machines start with an Alloy Foundry instead of a Medical Center
- Void Dwellers now start with up to 3 hydroponics farms depending on food requirements
- Further tweaks to the ethics effects of civilians:
 - Reduced the happiness for xenophobes and pop upkeep for xenophiles by 50%
 - Increased the amenities for pacifists by 10x
 - Doubled the trade for egalitarians.
- Habitats now have a Solar Farming Bay specialisation for their Reactor districts, this gives farmer jobs, turning the district into a hybrid energy/food producer.
- Knights OP:
 - Halved the number of knight jobs from most sources
 - Squires no longer grant the stability of soldiers
 - Reduced the Bonus Pop Growth from the Lover's Pox
- Reduced the Stability from Memorialist job swaps
- Updated Scientist Expertise traits
- Assault armies now cost food instead of minerals for empires with biological ships
- The life support system on the Crashed Slaver Ship for Broken Shackles has been discovered to be working, granting +30% habitability
- Increased the Strategic Resource cost of Fallen Empire buildings from 100 to 300.
- Increased the amount of Trader Jobs from the Galactic Commerce Hub and the Interstellar Commerce Nexus from 100/200 to 600/1200
- Reduced the Dimensional Fabricator output from +5/+2 strategic resources to +4/+1
- The Shrinkspace Depot and the Extra-Dimensional depot now grant +500/1000 minor artifact storage capacity
- The Molecular Revitalization Institute and the Bioregeneration Institute now grant fewer jobs, from 400/600 Medical Workers to 200/300 Medical Workers.
- The Robot Manufacturing Nexus and the Robot Quantum Production Hub now grant fewer jobs, from 200/500 Roboticists to 150/300 Roboticists.
- The Quantum Innovation Nexus and the Transcendental Innovation Department now grant fewer jobs, from 400/400 of each researcher type to 200/400 of each researcher type. Politician jobs have been removed.
- Curator Councilors no longer grant nigh infinite amounts of trade production
- Synthetic Fertility pops now die off much slower
### UI
- Changes to modifiers are now mirrored in the UI immediately, even when paused
- Re-added pop decline alert.
- Improvements to the Build District tooltip
 - Now tells you it will Build a District if you can afford it and click on it
 - The modifier tooltip on a district will now also account for the modifiers coming from the district specialization.
## 4.0.6
Patch 4.0.6 was released on 2025-05-09[[5]](#cite_note-5) with the checksum *aa83*.
## 4.0.7
Patch 4.0.7 was released on 2025-05-13[[6]](#cite_note-6) with the checksum *7822*.
### Balance
- Refitting a DSC no longer costs unity
- Reduced the amount of Research added to Civilians from the State Academy and Center of Guidance by 33%
- Added a Consumer Good Upkeep to Civilians from the Autochthon Monument, their upgrades, and their MegaCorp variants
- Added a Minerals Upkeep to Maintenance Drones from the Simulation Site, their upgrades, and their Hive Mind variants
- Added a Consumer Good Upkeep to Civilians from the Ministry of Culture
- Added a Consumer Good Upkeep to Civilians from the Strengthened Government modifiers from Under One Rule
- Added a minor Consumer Good Upkeep to the Trickle Up Economics Tradition
- Eternal Vigilance now fills out your Defense Platform capacity to 50% instead of fully
### UI
- 1 decimal for consistency
- Clicking top bar resource a second time now always closes the market view
- Fixed recommended DLC staying visible after exiting the empire selection view
## 4.0.8
Patch 4.0.8 was released on 2025-05-13[[7]](#cite_note-7) with the checksum *5983*.
## 4.0.9
Patch 4.0.9 was released on 2025-05-13[[8]](#cite_note-8) with the checksum *a854*.
## 4.0.10
Patch 4.0.10 was released on 2025-05-15[[9]](#cite_note-9) with the checksum *10cb*.
### Improvements
- Bloomed Biomass is now prioritized if unqueueing a Building that costs Biomass on Gaia worlds.
- Cleaned up Terraforming options for Wilderness empires if they did not start with that planet type to avoid the painful game loop of colonizing a terrible world so that you could then pay in energy to improve it.
- Candidates that are not the primary species of an empire now have a reduced chance of being elected in Non-Xenophilic, and under the proper circumstances, non-Selective Kinship Empires.
### Balance
- Augmentation Bazaars grant access to Augmentation Merchants which combine the benefits of Merchants and Executives in one
- Hyperlane Breach Points and Hyperspace Slipstreams technologies now also increase the number of pops that can move each month due to Automatic Resettlement by +25%
- Doubled the effect Transit Hubs have on Automatic Resettlement to +200%.
### UI
- Significantly improved Pop Job's production tooltip and details panel
- Buildings in the Planet UI do not escape their frames anymore.
- Updated the size of the Districts backgrounds, so their sizes and their padding are evenly distributed.
- Updated the District Cap Background size and also the district slots padding.
- Added more padding and even margins for the Planet UI.
- Updated the look of Planet Production and Planet Deficit section of the Planet UI.
- When opening the leaders view, the Available Positions window will now always start closed.
## 4.0.11
Patch 4.0.11 was released on 2025-05-20[[10]](#cite_note-10) with the checksum *3f89*.
### Balance
- Increased the number of Bio-Trophy jobs provided by most sources
- Added the Creativity Exhibition Vault as an equivalent for the Auto-Curating Vault for Rogue Servitors
- Machine Intelligences no longer give a growth penalty to organic pops
- District specialisations that add unity jobs no longer give coordinator jobs for Rogue Servitors instead they give Bio-Trophy jobs
- Bio-Trophies now increase the Job Efficiency for Complex Drones instead of their resource output
- Rogue Servitors no longer start with an additional 2000 drones
- Rogue Servitors now start with 2000 Bio-Trophies instead of 500
- Rogue Servitors now have access to the Sanctuary Enclave district specialisation, granting a large number of bio-trophy jobs
### UI
- Notification Icons shan't be blurry no more
- Added more visible habitability information in the planet view.
## 4.0.12
Patch 4.0.12 was released on 2025-05-21[[11]](#cite_note-11) with the checksum *5823*.
## 4.0.13
Patch 4.0.13 was released on 2025-05-22[[12]](#cite_note-12) with the checksum *9024*.
### Improvements
- Behemoth Fury is now available to Wilderness Empires.
- Improved tooltips for the following civics:
 - Functional Architecture/Constructobot
 - Environmentalist
 - Astro-mining Drones
 - Maintenance Protocols
 - Ascensionists
 - Augmentation Bazaars
 - Brand Loyalty
 - Death Cults
 - Dimensional Worship
### Balance
- Mutagenic Habitability now counts all planet types as ideal for upgrading Gaiaseeders
- Dramatically increased the draw chance for the Mineral Purification, Global Energy Management and Food Processing technologies
- Rebalanced the Pleasure Seeker civics to transform Civilians into Hedonists
- Logistic Drones are now Complex Drones not Menial Drones
## 4.0.14
Patch 4.0.14 was released on 2025-05-27[[13]](#cite_note-13) with the checksum *1056*.
### Balance
- Fixed Hollow Bones being 1/10 as impactful as it should be. Stay away from big planets birds.
- Incubators modifiers will now be a bit more granular and not go from 30% bonus to -10% growth with 40 pops.
- Colony Auto-designation now better takes Urban districts into account for flipping to the various Urban-related designations. (We still recommend picking the one you want though. This was mostly intended for the AI)
- Gestalt empires can now build trade modules on starbases
- Non-gestalt empires can now build solar panels on starbases
- Added Logistic traditions for gestalt empires
- Split Enforcers and Telepaths
- Refactored the psionic pop output from telepaths to be on the psi corp building instead
- Introduced Job Efficiency for Psionic Pops modifier where appropriate
- Added Job Efficiency for Mechanical and Machine Pops modifier and implemented where appropriate
- Added Job Efficiency for Cyborg Pops modifier and implemented where appropriate
- Added Job Efficiency for Organic Pops modifier and implemented where appropriate
- Empire and Planet Limits for Fallen Empire Buildings now have the following rules:
 - If you stole the plans through artifact diving or were gifted them by the Hive FE: Empire/Planet Limit = number of times you rolled the building, capped at 3
 - If you got the tech through Enigmatic Engineering: Empire Limit: Uncapped, Planet Limit = 3
 - If you have Cosmogenesis: Empire Limit: Uncapped, Planet Limit = 6
 - If you’re a Fallen Empire: Empire/Planet Limit: Uncapped
 - Note: It is our intention to replace this with a system that turns Fallen Empire building techs into Repeatable Technologies that base the maximum number of how many you can have be tied to the number of times you have researched it. This is likely to be in 4.1, though may sneak into a late 4.0 patch.
### UI
- Reintroduced the Build District and Clear Blocker button in the District Details side panel.
- Planetary Habitability and Devastation should no longer overlap
- The column for number of pops in the species view should now correctly display larger numbers of pops without forcing a new line
- Added a tooltip to make the inability of building on an occupied planet clearer
- Improved Zone replacement popup
### AI
Note: These changes are just the start, we have more significant changes planned for upcoming patches. In the meantime, we recommend turning difficulty scaling off if you are finding higher difficulty settings far too easy.
- AI empires will focus a bit more on Industry and Alloys.
- AI empires value capital building upgrades more.
- AI empires are more likely to build Anchorages if their naval capacity usage is high.
- Adjusted the bonuses AI empires receive on higher difficulties. AI empires will now also gain bonuses to automatic resettlement on higher difficulties.
## 4.0.15
Patch 4.0.15 was released on 2025-06-04[[14]](#cite_note-14) with the checksum *8ae6*.
### Improvement
- When a species is modified the new version will now automatically be the default
- Updated Job Efficiency modifiers from Purity, Cloning and Mutation traditions to only affect Organic pops (this includes lithoids)
- Technologies that when researched upset Fallen Empires are now marked as dangerous.
- Limiting the pop housing multiplier to never completely remove the housing needs. Added the define MIN\_MODIFIER\_MULT that allows modders to tweak the minimum value as needed.
- The Synthetic Fertility origin has received a little bit of love. The situation now shows the months until the end of the situation, and the situation progress is now representative of the actual steady progress. At the end of the situation the exact pops amount is now also uploaded, instead of losing the last few.
### Balance
- Wilderness Empires that finish the Domination Tradition Tree now have access to the Hegemony Federation Type
- The Psionic Storm is slightly less mystical as it should no longer convert black holes back into real stars, The Great Wound is too mighty for a mere storm.
- You can no longer smuggle out Biomass from Wilderness Empires
- Technologies that grant Fallen Empire buildings now grant +1 to the empire limit of that building. In addition, these technologies are now repeatable. The technologies that unlock the upgraded versions of the Fallen Empire buildings increase the empire limit of the base version, but the upgraded buildings count towards the limit.
- Having the Cosmogenesis Perk that grants access to Fallen Empire Buildings multiplies your empire limit for those buildings by 3.
- Fallen Empire buildings that Fallen Empires start with are generally slightly more powerful than those that can be constructed and do not count towards empire limits.
- Effects that grant access to Fallen Empire buildings, e.g. dumpster diving in minor artifacts, now grant you one level of the relevant technology.
- Gestalt empires can now access Fallen Empire trade buildings
- Rare Fallen Empire technologies are now correctly affected by all modifiers to draw weight of rare technologies.
- The draw chance for Fallen Empire buildings from Enigmatic Engineering has been decreased from 3.75% to 1.5%.
- There is now no limit to the number of times you can research Fallen Empire buildings with Enigmatic Engineering.
- Removed technology requirements for basic City District Specializations. An upgraded capital building is still required for the second Specialization.
### AI
- Significant adjustments to AI priorities.
- The AI can now sell Energy for Trade.
- The AI is more willing to build Districts, and double down on District Specializations. (Or similar Specializations, like Physics and General Research might go together.)
- The AI will no longer feel content with itself if it has 10000 Pops.
- Job Output modifiers for AIs on Captain difficulty and higher have been changed to Workforce bonuses. Their jobs will now consume more resources than before, but the difficulty bonus now affects all outputs of their jobs, not just resources.
- AI (and Planetary Automation) will now prefer to build inside District Specializations than in free building slots.
### UI
- Add tooltips to Focus Card rewards
- Fix an empty cost string in the Change Focus confirm popup
- Add a pulsing glow to the district pip about to be built when hovering the build district button
## 4.0.16
Patch 4.0.16 was a hotfix patch released on 2025-06-05[[15]](#cite_note-15) with the checksum *05ae*.
- Bugfix: Wilderness Empires will no longer destroy themselves when spending biomass
- Bugfix: Virtuality will not delete unemployed pops on colonization
## 4.0.17
Patch 4.0.17 was released on 2025-06-11[[16]](#cite_note-16) with the checksum *b786*.
### Improvement
- The Hive Fallen Empire ships are now available for Biological Ship Empires if you progress down the Cosmogenesis Crisis Path.
- Changes to ecumenopoleis, ring-, nanite-, hive-, and machine worlds:
 - District specialisations now visually swap to the appropriate art and district names for easier differentiation.
 - Secondary districts now have double the jobs of the primary districts.
- Reverted the most recent changes to fallen empire building limitations. We'll be looking at a better solution for a future patch.
- Further Improved the Behemoth Fury endings
- Added the Voidspawn Myocardius relic awarded to whomever manages to take down the Elder Voidspawn
- Starbase Capacity tooltip now shows the number of owned systems contributing to Starbase Capacity.
- Habitation districts on knight's habitats now swap to the Order's Demesne.
- The host now gets a tooltip in Multiplayer on the Start Game button with a list of players that are holding up the game
### Balance
- Wilderness Empires no longer have to consolidate 2500 biomass on a planet to build a Grand Archive
- Secondary districts on hive worlds and machine worlds should now support targeted research specialisations
- Wilderness empires now start with a Heartgrove specialisation instead of a Threadway specialisation
- The event A Complete Collection will now only take one pop, avoiding depopulating entire planets.
- AI empires will be more likely to declare a Cosmogenesis empire a crisis as they develop more Infinity Theses
- The Synaptic Lathe will now ask for a refill if it drops below 50 pops instead of letting itself drop all the way to 0.
 - The Lathe had a "stable state" hack that stopped the purge below 40(00) pops to prevent it from decolonizing before - this has been removed as it should no longer be necessary. Burn those pops if you want science.
- The Control Fragment now waits 2 decades before getting upset about your borders. Expand away!
- Fallen Empire biological ships now equip the reactors of one size category larger, this also applies to Cosmogenesis biological ships.
- Resource Consolidation origin needs to have the ability to make more machine (or nanite) worlds to unlock the full potential of their machine world (this includes the doubled jobs in the above patch note)
- Updated weights for techs that unlock rural district specializations
- Doubled the resettlement attractiveness of the Trium Atmospheric Deodorizer(tm).
### UI
- The "Save As New Design" popup now updates the Save button immediately when you edit the name.
- Fixed ship designer not updating the design name when you change it to the currently saved name.
- Improve Buildings tooltips modifiers handling
- Colony naming will now more often use custom names for the default value (colonizing Mars will propose Mars as the default colony name)
- Fixed some planetary modifier icons that were low resolution
- Fixed some modifiers not appearing in the empire size tooltip.
## 4.0.18
Patch 4.0.18 was a hotfix patch released on 2025-06-11[[17]](#cite_note-17) with the checksum *fdf3*.
- Balance: Reverted all fallen empire building limitation changes from 4.0
- Stability: Two more potential OOS fixes
## 4.0.19
Patch 4.0.19 was a hotfix patch released on 2025-06-12[[18]](#cite_note-18) with the checksum *51ef*.
- Improvement: Habitats once again can build Archives in their habitation districts
- Stability: Fixed issue with loading savegames crashing or freezing the game.
## 4.0.20
Patch 4.0.20 was a hotfix patch released on 2025-06-13[[19]](#cite_note-19) with the checksum *a73a*.
- Stability: Fixed a remaining issue with loading savegames crashing or freezing the game.
## 4.0.21
Patch 4.0.21 was released on 2025-06-17[[20]](#cite_note-20) with the checksum *bb43*.
### Improvement
- Storm Aftermath events will no longer happen in systems where you are constructing megastructures. Meaning that it will no longer randomly spawn an anomaly under your dyson swarm that was 99% done.
- Save game transfer speed is now increased in multiplayer by default. If you encounter difficulties in transferring saves, the host can change to using the former transfer mode through settings.
### Balance
- Necrophage fixes/buffs:
 - Pops with the Necrophage trait can now grow (slowly) even if there are pops being Necrophaged on their planet.
 - Reduced the Pop Growth Speed penalty on the Necrophage trait from -75% to -50%.
 - Necrophages begin with more of their prepatent species (and fewer of their Necrophage species).
 - Necrophages (and other empires that have multiple species present) should no longer sometimes start with unemployment.
- The Resettlement Prohibited policy now grants +100% Automatic Migration. (In other words, banning manual resettlement increases automatic resettlement.)
- Empires with biological ships can now access repeatable technologies for explosive weapon damage and fire rate
- Machine Worlds now always have their maximum number of jobs.
- Resource Consolidation now starts with fewer Generator and Mining Districts, due to these districts providing 600 jobs each.
- Resource Consolidation no longer has the Malfunctioning Replicator Bay blocker
### UI
- The Colonize planet button can now be accessed on the management tab as well as the surface tab
## 4.0.22
Patch 4.0.22 was released on 2025-08-21[[21]](#cite_note-21) with the checksum *b03b*.
### Improvement
- Significant quality of life and system changes to Wilderness empires.
 - To prevent issues with biomass not being available on planets due to construction, all Wilderness jobs are now automatically worked without requiring biomass. These jobs are worked by your primary species.
 - Jobs for Wilderness are now also properly represented instead of being worked by a single pop with massive workforce bonuses, you now see exactly how the job is worked, and the sliders are also now usable to customize how much of each job will be worked.
 - These changes are intended to prevent situations where some jobs would go unworked, make Wilderness less bug-prone, and are intended to give you more control over your economy in deficit situations.
- Grown pops now spawn in a default stratum and job (like “Civilian”) instead of being unemployed their parents' stratum
- Planetary Automation no longer actively tries to keep some civilians around.
- Improved planet modifier tooltips so they display a better source than "From Buildings”
- The Technological Ascendancy AP now unlocks research policies allowing you to increase the draw weight for technology categories
- Added Research Restriction policies, allowing you to massively reduce the chance of drawing dangerous technologies (for example if you want to use automated research without researching these technologies).
 - Added the Refactored Restrictions to the Ethical Guideline Refactoring GalCom resolution, which increases the draw chance for dangerous and rare technologies.
 - Added demands to the Technologist faction pertaining to Research Restriction policies.
 - Being humiliated by the Materialist Fallen Empire while undertaking Cosmogenesis will lock you into the “Restrictions Imposed” policy for up to 10 years, significantly decreasing the chance of drawing Cosmogenesis-related technologies.
- Updated modifiers that affected the cost or upkeep of both buildings and districts to instead affect planetary infrastructure cost or upkeep (which includes buildings, districts and district specializations).
### Balance
- The Arc Furnace no longer decreases in Mineral output as it increases Alloy output. The stages are now: 1m, 2m, 2m+1a, 2m+2a.
- Updated the broadside stingers to correctly follow the 24-36-48 small slot-equivalency for their weapon slots. The youngest stage now has more medium slots but fewer large slots, while the adult and elder stages only have large slots.
- The Cipher Mauler has given up two of its small weapon slots in exchange for two point defense slots
- 20% of the habitability ceiling reductions from Shattered Ring blockers have been moved to the more easily cleared Ancient Rubble blockers.
- Shattered Ring Origin now starts with two additional Scrap Mining districts.
- Various guardian space critter factions will now ignore ftl inhibitors.
- The diplomacy tradition "The Federation" now also gives 25% progress in the Federation Code technology
- The Holo-Museums acquired from the Curator enclave now swap Entertainers (or Evaluators) to Curators (or Curator Drones). These jobs produce Unity and Amenities, with each Holo-Museum adding additional job upkeep and output. Holo-Museums can now be constructed in research and resort specializations. Finally, these buildings are improved by the Archaeo-Engineers AP.
- Galactic Curator civics also swap Entertainers (or Evaluators) to Curators (or Curator Drones)
- Substantially increased the base Command Limit of fleets and most sources of Command Limit. We know you were going to doomstack those fleets anyway.
- The Charismatic and Repugnant traits (and their robotic, cybernetic and overtuned equivalents) now additionally provide job efficiency modifiers for elite strata and bio-trophy jobs. Go forth and pamper the galaxy's most adorable creatures!
- Decreased amenities granted by housing buildings
- Reactor Boosters now give a percentage boost to reactor output.
- Later growth stages of biological ships now have an inherent reactor output percentage boost.
- Rebalanced trade policies for regular empires.
 - Wealth Creation: 50% Trade, 50% Energy.
 - Consumer Benefits: 50% Trade, 25% Consumer Goods, 25% Conversion Tax.
 - Marketplace of Ideas: 50% Trade, 25% Unity, 25% Conversion Tax.
 - Trade League: 50% Trade, 15% Energy, 15% Consumer Goods, 15% Unity, 5% Conversion Tax.
 - Holy Covenant: 50% Trade, 37.5% Unity, 12.5% Conversion Tax.
 - Mutual Aid: 25% Trade, 20% Energy, 20% Minerals, 20% Food, 15% Unity.
- Strategic Resource and planetary special feature balancing:
 - Assorted planetary features that gave rare crystals or exotic gases from technicians now apply to miners or farmers respectively
 - Added new District Specializations for strategic resources and some special features:
 - Rare Crystal Extraction district specialization to Mining Districts
 - Volatile Motes Harvesting district specialization to Generator Districts
 - Exotic Gas Capture district specialization to Agricultural Districts
 - Central Spire district specialization for the Urban Districts of certain Relic Worlds
 - The industrial sector planetary feature on relic worlds now gives +6 farming district capacity
 - The Betharian Processing district specialization now gives additional miner jobs to the mining districts.
 - Reduced the strategic resources production of industrial jobs from refineries, chemical plants and crystal plants.
 - Reduced the strategic resources production of industrial jobs from ancient refineries.
 - Increased the minor artifact cost of the ancient refinery.
 - Increased strategic resource cost and upkeep for several research buildings.
 - Further adjustments on strategic resource balancing.
 - Refinery buildings now add +0.25 strategic resource income to industrial jobs at the cost of 1.25 minerals or 2 food.
 - Mote Harvesters, Gas Extractors and Crystal Mines now give +0.5 strategic resource income to rural jobs instead of +1.
 - The Nanite Transmuter and Dimensional Replicator have had their outputs and upkeep roughly doubled.
- Logistics Drones now give a base output of 6 trade and 500 amenities per 100 jobs (was 4 trade and 250 amenities) however they now have an upkeep of 2 energy (for machine empires) or 2 minerals (for hive empires)
- Increased both the base job weight for Logistics Drones and the job weight when a planet is low in amenities.
- Significantly increased the base amenity production of the Deployment Post (the capital building for newly colonised planets by machine intelligences)
- Relic world dense ruins now give -25% district capacity instead of -6 district capacity.
- Some more polish for the Resort World
- Nanotech research facilities now have a planet cap of 6.
- Nanotech researcher job swaps now have innate nanite upkeep.
- Nanotech research facilities now only affect engineering jobs.
- The Situation Progress awarded for Evolutionary Predator Empires when they discover alien genetic material in events now increased the situation progress by 5%, 10% and, 20% rather than static values.
- Slavery Updates for non-Slaver Guild empires: Unemployed Slaves intentionally do not demote into Civilians, but remain as Unemployed pops in the Worker stratum. They do not gain additional happiness penalties beyond those they already have due to being enslaved. Unemployed Slaves can now auto-migrate without requiring a Slave Processing or Transit Hub building. Slaves in Domestic Servitude will continue to take Servant jobs instead of becoming unemployed, but will not auto-migrate.
- Increased the thresholds for "Rising Unemployment" events. Unemployed Slaves do not contribute to "Rising Unemployment" events. (They're not upset at not being forced into the mines.)
- Added Coastal Hamlets district specialization for empires that are both Anglers and Agrarian Idyll. These give Angler, Pearl Diver and Trader jobs (50 jobs of each type) and accept both Agriculture and Urban buildings. The starting Aquaculture district specialization is replaced with this if you have Agrarian Idyll.
- Subterranean Urbanization district specialization now grants 75 miner and 75 trader jobs per district (up from 50 of each)
- Aquaculture district specialization now grants 75 angler and 75 pearl diver jobs per district (was 100 anglers)
- Agrarian Villages district specialization now grants 75 farmers and 75 traders jobs per district (up from 50 of each) all cases
- Harmonised triggers for draw weights for farming technologies
- Halved the benefits from mutagenic spas/lubrication basins civics and doubled the penalties.
- Increased job weight for genomic researchers
- Knights of the Toxic God balancing:
 - Knight Jobs now receive a 15% base upkeep increase everytime they unlock a quest reward that increases their base unity or research output
 - The impact of knight jobs on the speed of the Quest situation has been reduced from 0.5 to 0.2
 - Squire jobs now also grant a slight increase to the upkeep of Knight jobs
- The Environmental Integration tradition now gives a maximum habitability of 175% for species with the Mutagenic Habitability trait by default.
- Mutation Authorities now allow all Organic species to reach a maximum habitability of 175%.
- Mutation Authorities combined with the Environmental Integration tradition now allow all Organic species to reach a maximum habitability of 250%.
- Halved the effects of Species Genetic Purity for the following: Job Efficiency (Eugenic Hierarchy), Happiness (Phenotypical Autonomy), Trade (Organic Syndicate), Unity (Purity Paradigm), Leader Lifespan and XP Gain (Biotic Dominion and Phenotypical Autonomy), Council Agenda Speed (Eugenic Hierarchy).
- Increased the Trade per 100 Pops from the Spare Organs trait for Organ Usury to 0.5
- Basic Cloaking Field Generator no longer require exotic gases
- Advanced Cloaking Fields technology now requires access to exotic gases
### AI
- The AI should no longer occasionally just decide to stop building anything and wait for the sweet release of death.
- Reduced the AI's love of hydroponic farms and other static job resource production buildings, and commercial nexuses.
- AI is more likely to build Engineering, Physics, or Society Research modifying buildings if they have a specialization focusing on that research branch on the planet.
- AI Shattered Ring empires will now actually clear their blockers to make use of their other habitable segments. They also favor the techs that are prerequisites for their shattered ring blockers.
- AI Shattered Ring empires will wait a bit longer and space out their colonization of the other segments.
- AI now has a better opinion of housing buildings and will not blow them up as often.
- AI (and automatic tech selection in general) now more strongly favors techs that unlock District Specializations.
- Reduced the "stickiness" of trade and urban designations on planets
- The AI now has a greater preference for Cruisers and Battleships.
- Adjusted AI priorities regarding research and trade targets.
- The AI is no longer quite as gung-ho about Defense Privatization.
- AI will no longer spam amenity buildings if it doesn't actually need them.
- AI will no longer mix unity or trade district specializations with research or industrial specializations.
- AI will now re-evaluate planet designations once per year.
- Relaxed some restrictions regarding the AI building "flat job" buildings like Research Labs and Foundries.
- The AI will now only build Research Specialization buildings on planets likely to have those types of researchers, but are more likely to do so than before.
- The AI will only build more than two Strongholds on planets with a Fortress District Specialization.
- AI Void Dwellers will now correctly budget alloys towards building Districts.
- Fixed a bug where the AI would order fleets to follow one another, resulting in no fleet movement at all
- AIs now have distinct advanced and endgame economic plans that focus largely on Research, Naval Capacity, and whatever it is they use to build ships.
- The AI is less enthusiastic about building Storm related buildings.
- Fixed Reanimators and Bio-repurposing custom debris
- Reworked how the AI calculates shipyards, if all their shipyards get occupied during a war they will attempt to build a new one when next building a starbase.
### UI
- Update Deposits when a blocker is cleared while Planet view is open
- Centered the army icons to be in the middle on background
- Habitability and Dig site no longer overlap each other in the Planet UI.
- Pop amount in the Current Population does not overlap other elements when it has more than 2 digits anymore in Planet UI.
- Pop Count of Pop Group in the Ressettlement Window does not overlap when it has more than 4 digits.
- New icon for strange wormhole
- Introduced min/max pitch settings for Ship model preview: It will no longer do sharp and unpredictable turns when turning the ship model around.
- Pop Strata with no possible unemployment (like Civilians) hide the Unemployment values in collapsed planet jobs view
- Improved District tooltips:
 - Hovering a district now shows the scaled and separated modifiers
 - Hovering the build button shows the values for a single district (this is what you'll gain)
- Instead of being essentially omnipresent, the orange briefcase in the outliner now indicates that you have 500 or more Civilians + Unemployed pops on the planet. (100+ Unemployed pops should still override it with the red briefcase.)
- Added alert settings to the settings menu.
- Removed "Filter by Type" from message settings.
- Fixed situation alerts showing the wrong severity based on current stage.
- Abbreviate big faction pop numbers
- Automation Building building asset won't leave its frame anymore
- Fixed the description of entries in the situation log sometimes being empty
- Building Assets are now centered instead of being anchored to the top right corner.
- Improve tooltip for using a bypass when unable to do so
- Fix Armies tooltip missing the actual upkeep and only showing its details
- Fix overlap in Outliner's army entries
- All District Backgrounds assets now share the same height
- Fixed some inconsistent highlighting in tooltips of the topbar
- Large species selection buttons in the species list will no work even when hovering over some other tooltip triggering UI element inside the button.
- Reduced modifier calculations on ships
- Fixed some inconsistent highlighting in tooltips of the topbar
- Fix Prev/Next Planet and Move Capital buttons not always updating correctly in the Planet view
## 4.0.23
Patch 4.0.23 was released on 2025-08-28[[22]](#cite_note-22) with the checksum *8868*.
### Balance
- Ion Cannon reactors now have more power output. Auto-designed ones should now be less likely to run out of power for the main armament.
- Auto-modding traits will now scale to 100% efficiency even if a pop group is assigned to multiple jobs.


---

<!-- page: Patch 4.1 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.1
 Grand Archive
**Patch 4.1**, aka "Lyra", was released on 2025-09-22[[1]](#cite_note-1) with the checksum *f220*. The patch was released alongside the Shadows of the Shroud expansion.
## Shadows of the Shroud features
- Overhauled Psionic Ascension
 - Like the other Ascension Paths, Psionic Ascension has now been elevated with an Ascension Situation that explores the impact Ascension has on your Empire. Your moral and ethical decisions will influence your attunement to the domains of the Shroud, culminating in your first delve as you Breach the Shroud.
 - Track your exploration of the Shroud in the new Shroud Panel, which will show your current attunement to the domains of the Shroud and provide means to influence your spiritual travels. Attuning to a domain grants Accords, and the local Patron may offer you a Covenant: Power for a price.
 - The Shroud contains 4 Major Patrons, 8 Minor Patrons, and 2 Great Patrons, though not all can be encountered in a single playthrough.
 - Encounter new events when "Delving" into the Shroud, including 4 new Psionic technologies for ship components.
 - A new path through the Shroud where you reject Covenants to forge your own way, beholden to no Patron.
 - An overhauled End of the Cycle
- Psionic Auras
 - The power of the Shroud can influence corporeal reality through Psionic Auras. These manifestations of the strength of your attuned domain or Patron spread outward from your colonies but can be countered by the Shroud Seals of the Mindwarden Enclave.
- 3 New Origins
 - Shroud-Forged: The guidance of a Shroud entity comes with a cost. The entity known as the Animator of Clay has taken a special interest in this Machine Intelligence civilization.
 - Mindwardens: Freedom is meaningless without sovereignty of thought. Carry on the fight of your ancestors by defending the galaxy from psionic threats.
 - Endbringers: IT IS NOT YET YOUR TIME. BUT IT COULD BE.
- 6 New Civics
 - Entropy Drinkers
 - Secret Societies
 - Superstitious Beliefs
 - Experimental Sentencing
 - Tankbound
 - Chosen
- Expanded events when delving in the Shroud
 - Plus 80+ additional new galactic anomalies and events (unrelated to the Shroud)
- 8 New Paragon leaders
- 2 New Relics
- Mindwarden Enclave & Shroud Seals
- New Shroudwalker Enclave interactions
- Proxy Wars introduced
- Hive Minds and Machine empires can now Psionically ascend
- Advanced Psionic Governments
- 13 New portraits
- Psionic shipset
- Mindwarden shipset
- Advisor Voice
- 4 New Music tracks by Andreas Waldetoft
## 4.1 'Lyra' Features
### Features
- Significant improvements to the Planet UI based on player feedback.
 - The Planet UI now makes better use of horizontal space available even at our lowest resolutions.
 - City Set and Environments have been re-exported at higher resolution to reduce blurriness.
 - Surface Tab:
 - Build Queue is always visible.
 - More information in the Planet Summary, including the Planetary Decisions button
 - Multiple buildings can be sequentially added to the build queue from the same building specialization
 - New District Specialization icons
 - Management Tab:
 - Added Monthly Pop Summary including Growth, Migration, and Assembly information
 - Pie charts are back!
 - Reworked the Current Population information to show more and clearer information about your pop groups. Pops are now sorted by Species, Strata, and then Group.
 - Economy Tab:
 - Added Workforce Summary providing more easily accessible information
 - Pie charts are back!
 - Improved Tooltips for jobs, which now show the total production and upkeep of all pops working that job (instead of just showing the pop-based production and output).
 - Holding ALT will show estimates for 100 Pops working that job in these tooltips, allowing for better job-to-job comparisons.
 - Armies Tab:
 - Recruitment is now part of the main window.
 - Holdings:
 - Mostly just arrangement changes.
### Balance
- The Fallen Shipyard planetary feature now gives 1 miner per 25 pops, not 1 per 4 pops.
- The Ship Junkyard planetary modifier now gives 0.5 alloys and 0.5 engineering research per 100 miners instead of 1 of each.
- Combining Planetscapers and Arc Welders will only spawn blockers that block a single district.
- Planetscapers will now spawn two different blockers on your homeworld.
- Slaver Guilds and Indentured Assets now provide Job Efficiency for Slaves. These civics no longer enslave a percentage of your population. We intend on revisiting them in a future update to find a better way to fulfill their fantasy.
- Leaders governing planets and sectors now gain 10 XP whenever planetary infrastructure (districts, district specializations, or buildings) are constructed. If a planet has a local governor and a sector governor, the local planetary governor will take priority.
- Rural support district specializations that add trade upkeep to farmers, miners and technicians, now scale greater on ringworlds, since ringworld districts have as many jobs.
- Necromancers now produce Society and Engineering research instead of Physics and Society research.
- Removed automation from Telepath jobs - you cannot automate telepathy effectively
- Planetary Ascension cost reduction is now capped at 90%.
- Reduced the initial power of Resource Consolidation, but allowed the origin to ignore the tech requirements for the Machine Worlds AP.
- Buffed the Dread Encampment to provide additional research production (and upkeep) to Necromancers.
- The Computation Core Focus policies now affect job efficiency for selected jobs instead of planetary production of selected resources.
- Hive Sensorium Sites now require the Cultural Heritage technology. Hive Minds can now research this technology.
- Cultural Heritage technology now requires Planetary Unification instead of being a starting tech.
- Heritage Site technology is now Tier 2 instead of Tier 1.
- Hypercomms Forum technology is now more expensive.
- Voidworm special project cost reduced from 5000 to 1500 Society
- Extended the special project to rescue your swallowed Scientist from Cutholoids by 2x
- “Destroy the Asteroid” Special Project for Cutholoids completes much faster, once your fleets are in position.
- Riftworld Origin now gains +10% Physics Research on colonies in systems with Astral Rifts
### UI
- Gestalts and Robots can now have their migration controlled
- Large species selection buttons in the species list will now work even when hovering over some other tooltip triggering UI element inside the button.
- Updated city sets and environments to higher-resolution versions with standardized 800×400 px layers.
- Fix Last Month Growth of species or strata sometimes being incorrect
- Improve Growth tooltips at the species level
- Improve production and tooltip display of job types triggered static modifiers
- Improve the tooltip when hovering the name of a job in planet view
- Fix a bunch of resources display discrepancies in the holding tab
- Improve District Specialization requirement tooltips
- Empire creation
 - Portrait and portrait categories are now greyed out if not compatible with the current empire design
 - Improved clarity for tooltips related to Trait incompatibility
 - Species type traits (Machine, Organic, Lithoid...) automatically update the trait list and no longer require manual action
### AI
- The AI should now build defensive platforms in orbit of deep space citadels.
- Improved AI behaviour for agendas granted by ascension paths


---

<!-- page: Patch 4.1.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.1.X
 Grand Archive
**Patch 4.1.X** are all patches beginning with 4.1.
## 4.1
*Main article: Patch 4.1*
## 4.1.1
Patch 4.1.1 was released on 2025-09-23[[1]](#cite_note-1) with the checksum *e6fd*.
## 4.1.2
Patch 4.1.2 was released only as an open beta on 2025-09-25[[2]](#cite_note-2) and never as a live patch.
## 4.1.3
Patch 4.1.3 was released initially as an open beta on 2025-09-25[[3]](#cite_note-3) and then as a full patch on 2025-09-26[[4]](#cite_note-4) with the checksum *b2d8*.
## 4.1.5
Patch 4.1.5 was released on 2025-10-08[[5]](#cite_note-5) with the checksum *e30c*.
### Improvements
- Removed district specializations from showing that you must not have the Wilderness origin.
- Added subtitles for secondary districts on Hive Worlds, Machine Worlds, Ring Worlds and Ecus.
- Added a Sol variant for Mindwardens.
-
- The Celestial Orrery system is now more likely to spawn.
- Modifiers from the Capital Productivity technologies should no longer be listed multiple times.
- Fledgling Dragons can now be hatched at a space fauna hatchery.
- Active accords for Endbringers empires now unlock Psionic ship components.
- Prevent AIs from taking the Mindwardens origin.
- Harmonized Mindwarden name lists
### Balance
- Shroud Seals now give -50% fire rate to Psionic Weapons in their system.
- Buffed Tooth of the Eater with psionic components
- Create and Abolish special world designations (such as Resort or Thrall World) now take 180 days, giving you the opportunity to cancel the abolish decision before it happens if you selected it by accident.
- Death Priests now only gain +3 unity per 100 jobs if a sizeable percentage of your population is sacrificed.
- Resource Consolidation blockers are now more severe.
- Wilderness Empires will no longer be offered the Tomb World Adaptation since they can only end up on tomb worlds in very rare scenarios and it's mostly a dead tech.
- Civilian ships (such as science ships or construction ships) now automatically upgrade to psionic shields correctly.
- Gestalt empires can now research psionic cloaking devices if you have both Shadows of the Shroud and First Contact.
- The Aura of Whisperers now impacts cloaking strength.
- The secondary districts on the initial machine world for Resource Consolidation now have lower costs and upkeep before the world is finished.
- The Prototype Machinery blocker on the initial machine world for resource consolidation now costs 2500 alloys to remove.
- Shroud-Touched Regions now produce more Zro so you no longer start with a deficit.
- The Pierce the Shroud decision will no longer remove rare deposits.
- The Shroud-Forged origin now provides additional trait picks and points for the Shroud-Forged pops, allowing them to be robo-modded without removing any traits.
- Fully embracing the Shroud-Forged now sets them to be your primary species.
- Reduced the effectiveness of the Composer of Strands blockers and reworked their bonuses.
- The decision to add Shrouded Vegetation now takes a year to enact and can only be enacted a limited number of times per colony, scaling with planet size.
- Shroudshaper governors now provide telepath jobs scaling with their level, not the number of pops present.
- Death Cult and Superstitious Beliefs no longer block each other.
- Fortune Tellers now produce far less trade.
- The Realm of Madness event now gives insight on Zro Distillation tech.
- Teeth of the Eater covenant fleet now scales the number of ships on the time of the game.
- Shroud Observators and Extra-Dimensional Research Units from the Shroud-Forged origins are now job swaps for Biology Subroutine and Physics Subroutine jobs respectively. This means that they now fully benefit from modifiers affecting those jobs.
- Intensification: This Covenant Power for End of the Cycle is now on a 10 year cooldown instead of being on a one-time use.
- Tankbound civics now apply the following modifier: Upkeep from Jobs: -25%
### UI
- Stopped showing unavailable ships in the naval capacity ship size limit tooltip.
- Resettlement window shows integer jobs amounts instead of floats.
- Calling reward text now fits in every language
## 4.1.6
Patch 4.1.6 was released on 2025-10-20[[6]](#cite_note-6) with the checksum *c67e*.
### Improvement
- Teeth of the Eater fleets now move to merge with already existing ones on spawn, to prevent clogging.
- Added tooltips to the Great Awakening tradition to clarify Psionic Assimilation living standard.
- Adds tooltips to Automation Building for Tankbound when the Building will not automate certain jobs
### Balance
- Disciple of the Cradle leader trait no longer removes job output as governor and now adds trust cap as councilor.
### AI
- The AI is now less likely to bankrupt itself through the use of Eternal Vigilance.
## 4.1.7
Patch 4.1.7 was released on 2025-11-03[[7]](#cite_note-7) with the checksum *6486*.
### Improvement
- AI exterminator empires with the chosen civic will not pick the Cradle of Souls as their patron.
- Updated the Broken Shackles Origin Tooltip to mention that you need to explore the Crashed Slaver Ship dig site before unlocking City District Specializations.
- Added the Visionary job swap for politicians, which combines Science Directors and Merchants
### Balance
- Changed the Cradle of Souls chosen trait to give +30%/+15% Political Power as Planet / Sector governor instead of +750%/+500%.
- The Cybernetic and Cyber Commando traits now allow species to live on machine worlds, even outside of a driven assimilator.
- The Opus core world for the Hard Reset origin is now size 25.
- The Extradimensional Experimentation planetary decision now has the Data-Driven Theorem Facility increase physicist output and give them zro upkeep.
- Cybernetic Creed empires with Civil Education no longer start with a massive consumer goods deficit.
### AI
- The AI will now correctly build and upgrade Orbital Rings instead of usually leaving them empty. They will also no longer be absolutely obsessed with creating Hatcheries or Beastports out of them, even if they're literally unable to build those.


---

<!-- page: Patch 4.2 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.2
 Grand Archive
**4.2**, aka "Corvus", was released on 2025-11-25[[1]](#cite_note-1) with the checksum *7874*. The patch was released alongside the Infernals species pack. (**note**: patch 4.2.0 was never released to the public instead making patch 4.2.1 the first in the 4.2.X branch).
## Infernals Features
- Infernal species portraits
- Infernal ship set
- New Crisis Path: Galactic Hyperthermia
- Two new Origins
 - Cosmic Dawn
 - Red Giant
- Four new Civics
 - Scorched World Heralds
 - Planet Forgers
 - Fire Cult
 - Galvanic Symbiosis
- New Species Traits
 - Thermophile
 - Unbreakable Resolve
 - Shell Slag
 - Pyroclastic Channeling
 - Crucible Community
 - Ductile
 - Volcanic Habitability
- Volcanic Worlds added
- New Colossus Weapon
- Two new Relics
- Five new Grand Archive collectibles
- New Techs and Buildings
- New Events and Anomalies
- New Achievements
## Balance
- Augmentation Bazaars can now select cybernetic traits in empire creation.
- Clone Army: The Clone Soldier trait now adds a 25% increase to food and mineral pop upkeep. That modifier is increased to 30% for ascended clones and reduced to 10% for fertile clones. Clone vats max pop assembly has been reduced from 25 to 20, and the building now has a small food upkeep.
- Knights of the Toxic God: Reduced quest progress from Knight Jobs. Luminous Blades no longer negates alloy upkeep for knights and instead grants +1 Admiral Level. Choosing not to kill the Toxic Entity now grants you the ability to terraform toxic candidates. The Upkeep of the Dimensional Manipulation Device has been increased. The basic output of knights has been reduced by 1 unity and 1 of each research type. Quest rewards have been similarly modified.
- Life Seeded: Planet has improved rare resource features.
- Overtuned: Overtuned traits now also slightly reduce pop growth, between 1.5% to 5% depending on trait potency. Pre-Planned growth instead adds a 15% pop food/mineral/alloys upkeep.
- Subterranean: Reduced the Pop growth/assembly penalty from the cave-dweller trait from 20 to 10%. All planets now get +2 max districts.
- Synthetic Fertility: The Identity repository output has been decreased by 25%, while its upkeep has been increased by 20%.
- The Summon Dimensional Fleet Astral Action now summons Astral Cruisers and Astral Escorts equal to twice the number of Rifts you have explored.
- Ecumenopolises no longer provide bonuses to pop growth.
- Gaia Worlds now provide +15% pop growth.
## UI
- Ascension UI in Planet view will now show correct values
- Show Empire Base resources on production tooltip of capitals other than the player's
- Fix various broken unemployment text icons


---

<!-- page: Patch 4.2.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.2.X
 Grand Archive
**Patch 4.2.X** are all patches beginning with 4.2.
## 4.2
*Main article: Patch 4.2*
## 4.2.2
Patch 4.2.2 was released on 2025-11-27[[1]](#cite_note-1) with the checksum *5a3e*.
## 4.2.3
Patch 4.2.3 was released on 2025-12-04[[2]](#cite_note-2) with the checksum *f58a*.
### Improvement
- Thermophiles can pick the Ocean Paradise Origin
- Thermophiles can pick the Aquatic Trait
- Thermophiles can pick the Agrarian Trait
- Thermophiles can pick the Agrarian Idyll Civic
- Thermophiles can pick the Anglers Civic
- Adds conditions to get alloys when you extort a Spiritualist Thermophile faction.
- Pyromanic Instinct blocks "friendly" Civics and Origins
- Rogue Servitor empires now receive an additional Alloys income when having an Infernal subspecies (instead of food)
### Balance
- Reduced Infernal Livestock output from base 1.5 down to 1 Alloy
- Adjusted cost of the "Distribute Living Metal" decision from 500LM to 700LM
- Adjusted "Thermal Engineer" councilor (replaced "Research Cost (Engineering) -1%" with "Research Station Output +4%")
- Adjusted "Pyromanic Priest" councilor (Job Consumer Goods upkeep from -3% to -2%)
- Adjusted "Galvanic Symbiosis" planetary refund modifier from 1 to 0.75
- Crisis Path: Adjusted Entropy Conduit ship stats (+2000 Hull +1000 Armor +2000 Shield)
- Crisis Path: Adjusted "Entropy Harnessing" edict (Energy Credits from Technicians from -1 to -2.5, Entropy from Technicians from 0.5 to 0.4)
- Crisis Path: Terraforming with a “Volcanic Forge” now counts for the crisis objective “Create Volcanic Worlds”
- Crisis Path: Colonies buffed by Entropy Conduits now produce more unity
- Crisis Path: Upgrading Ember Ships does not require alloys anymore
- Crisis Path: Stars stellarformed by Entropy Conduits now gain additional deposits
- Crisis Path: Machine Intelligence can now pick the ascension perk
- Crisis Path: The amount of required systems for the “Critical Mass” is now shown in the UI (current systems + needed systems)
- Crisis Path: Cost of the "Life Seeding" decision changed from 1000 Energy to 2500 Entropy Crystals
- Crisis Path: The UI now shows the current amount of owned systems for the “Critical Mass” perk
- Crisis Path: Conduits now ignore systems with a Dyson Sphere/Swarm or Quantum Catapult
- Adjusted alloy upkeep of Spawning Drones from 2.5 to 2
- Adjusted Infernal Livestock output from 1 to 0.75 alloys
## 4.2.4
Patch 4.2.4 was released on 2025-12-11[[3]](#cite_note-3) with the checksum *7a03*.
### Balance
- +25% volcanic world habitability for machine climate preference traits to match their minimum habitability value on Volcanic worlds.
- Replaced Food output for some specimens with one quarter as Alloy output bonus for Infernals.
- Slightly lower Unity and Research rewards for several events in the Red Giant and Cosmic Dawn Origins.
### UI
- Shows the 25% Minimum Habitability on Volcanic worlds for Mechanical and Machine pops


---

<!-- page: Patch 4.3 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.3
 Grand Archive
**Patch 4.3**, aka "Cetus", was released on 2026-03-17[[1]](#cite_note-1) with the checksum *2984*.
## Improvement
- Added the possibility to hotjoin while other players are hotjoining.
- Added Refugee Attraction mechanics:
 - Refactored how Refugees are calculated, they are now more likely to flee to countries ruled by their own species if available and they will pick planets in a smarter manner.
 - Added Refugee Attraction, now Civics like Free Haven will make more refugees show up, while allowing Slavery will reduce the likelihood that people will seek refuge in your empire.
- After a review of Unemployment mechanics, we felt that they did not add significantly to the game.
 - All unemployed pops now demote to Civilian (or Maintenance Drone, as appropriate) at the end of the month.
 - Removed the "Rising Unemployment" event chain.
 - Living Standards have been adjusted.
 - All living standards now include information for Slaves, just in case you find some way to get them unusual and unexpected standards like Utopian Abundance.
 - Happiness penalties on lower living standards now apply to Civilians.
 - Removed Demotion Time bonuses as they’re no longer relevant.
 - Resettlement costs are now the same across all strata. (Since demotion is now immediate at the end of the month, this prevents an undesired element of micromanagement where you would want to fire any pops you wanted to resettle.)
- Improved grammar for French, German, and Spanish translations of empire names for certain randomized empires.
- Reverted the materialist empire being forced to use Cybernetic portraits if you own The Machine Age
- Renamed Mercantile and Unyielding traditions to Commerce and Fortification to match the naming structure of all other traditions.
- Job automation is now moved from district to planet. This means that “Technician Automation” will apply to all technician jobs on a planet instead of only jobs granted from the Generator District.
- Field Modulation, Eco Simulation, and Geothermal Fracking technologies are now marked as Gateway technologies for Rural District Specialization.
- Improvement "Scorched World Heralds" civics now mention that diplomacy with other Thermophiles is possible
- Option text for Rogue Servitors discovering alien life is tonally appropriate
- First Robot timeline event blocked for machine species
- When multiple End Game Crises are active in galaxy settings, End Game Crises are now allowed to spawn 25 years after another crisis has spawned instead of being blocked while there is an active crisis.
- Improved grammar for French, German, and Spanish translations of empire names for certain randomized empires.
## Balance
- Ship and Fleet Rebalancing:
 - Ship Naval Capacity usage has changed significantly.
 - Corvettes: 5
 - Frigates: 8
 - Destroyers: 10
 - Cruisers: 20
 - Battleships: 40
 - Titans and Bio-Titans: 80
 - Juggernauts and Colossi: 100
 - Maulers: 4/6/8
 - Weavers: 8/12/16
 - Harbingers: 16/24/32
 - Stingers: 32/48/64
 - Most ships (including Space Fauna and Event Ships) in general have 5x the Naval Capacity usage they used to.
 - Nanite Swarmers are size 1
 - Increased base and modified Vivarium capacity to work with new numbers
 - Galactic Nemesis Marauding ships have 20% less naval capacity usage than their size would normally require. (Corvettes: 4, Destroyers: 8, Cruisers: 16)
 - Increased base Naval Capacity to 50.
 - Rebalanced Naval Capacity techs
 - Titan class weapons now deal area-of-effect damage if they successfully hit their target:
 - Perdition Beams now deal damage to enemy ships within a certain range of the target.
 - Ion Cannons deal less Collateral Damage (at a shorter range) than Titan Perdition Beams.
 - Added Ion Cannon Collateral Damage to Starfire Cannons.
 - Armor and Shields have been rebalanced, and now higher tiers also add a small amount of Armor or Shield Hardening as appropriate.
 - These grant (tier - 1)% Armor or Shield Hardening
 - Higher tier Ship and Component costs and upkeep have generally been increased.
 - Increased the costs to build larger and higher tier ship sections and ship components. This includes the Fallen Empire ships from Cosmogenesis.
 - Crystal Hull plating now also grants flat damage reduction.
 - Crystal-Infused Plating:
 - S: 50 Hull, -1 Damage
 - M: 150 Hull, -2 Damage
 - L: 450 Hull, -3 Damage
 - Crystal-Forged Plating:
 - S: 100 Hull, -2 Damage
 - M: 300 Hull, -3 Damage
 - L: 900 Hull, -4 Damage
 - Increased the power usage of Torpedoes and Energy Torpedoes on standard ships
 - Frigates are now faster and sturdier, moving at Destroyer speed instead of Cruiser, have +1 Utility and Aux Slot, and use Destroyer sized reactors
 - Base Hull for ships have been adjusted.
 - The multiplicative damage bonus Torpedoes and Torpedo-like weapons gain has been reduced to 20% of their former values because ship sizes are 5x larger. (Effectively no change.) The maximum bonus has been increased.
 - Increased Federation and GDF fleet sizes to match new systems.
 - Increased bonus from Galactic Mobilization to match new systems.
 - Added nanite upkeep for nanotech ships.
 - Space Fauna now have 10% Armor and Shield Hardening per rarity tier for each tier above Common
 - Crisis Changes:
 - Reduced the power of the Prethoryn, Contingency, Extradimensionals, Great Khan, Diadochi, Tempest, and Dessanu fleets by approximately a third.
 - Reduced the power of Awakened Fallen Empires and Cetana's fleets by roughly half.
 - Reduced difficulty based scaling on the Grey Tempest and Khan. Roaming Tempest fleets may not always have a Mothership on lower difficulties. (Garrison fleets are unchanged.)
 - Note that since player power has decreased by a larger percentage, this will make these Crises a much greater challenge than pre-4.3.
 - Increased many sources of Command Limit and Naval Capacity.
 - Galactic Force Projection, War Games (Supremacy Traditions), and Better Glandular Stimulation (Behemoth Fury Crisis Perk) now grant Command Limit multipliers instead of flat values.
 - Reduced the minimum fleet power necessary to trigger the fight with the ambushing Cutholoid to 600. It'll be a tough fight and you'll probably lose some ships, but usually win.
 - Torpedo Combat Computers (and Bio Combat Computers or Fauna Neurochips) have been renamed to Siege Combat Computers, and also add +50% / +65% / +80% / +100% damage vs. Starbases and Bombardment Damage.
 - No bioships use Siege Combat Computers, as Mauler mandibles already do a fine job of eating Starbases.
 - The Dimensional Fleet Astral Action has been adjusted to the reduced general fleet sizes.
 - Summons a number of Escorts equal to the number of Astral Rifts you have explored, and Cruisers equal to half that number, rounded down.
 - Bubbles (and misnamed variants) no longer uses up Naval Capacity
 - Anchorages now give +5 Naval Capacity, +3 with a Naval Logistics Office.
 - Anchorages now have Trade Upkeep equal to the Naval Capacity they are providing.
 - Soldiers are now Specialist (or Complex Drone) jobs with 1 Alloy upkeep.
 - Adjusted costs of Starbase, Orbital Ring, Deep Space Citadel, and Defense Platforms.
- Economic Rebalancing:
 - Many sources of Unity production have been reduced.
 - Increased base Unity production of empires from 5 to 10.
 - Many traits that reduced Housing usage have been rebalanced.
 - Colony Designations now universally add Job Efficiency to their appropriate Jobs.
 - Planetary Ascension now increases the Designation effect by 10% per tier instead of 25%.
 - Many sources of Empire Size modifiers have been reduced.
 - The base amount of Empire Size generated by pops has been halved.
 - Especially things that reduce Empire Size from Pops down to 0.
 - The base amount of Empire Size generated by colonies has been increased to 20.
 - Effects and modifiers that granted jobs per pop have been replaced with static job numbers.
 - Reduced most job-based sources of research, but also reduced tech costs by half. This indirectly improves space-based deposits.
 - Slightly improved mineral deposits on Asteroids and energy deposits of many stars.
 - Many buildings and modifiers that increased job output have been reduced.
 - Most stability bonuses have been reduced to one half to one third of their previous values.
 - The intention of this change is to make Stability generally more important and harder to pin at 100, and make things like +1 or +2 Stability effects more valuable.
 - Most job efficiency modifiers have been reduced.
 - Some production modifiers have been turned into job efficiency modifiers.
 - Ascension situations now progress slower.
 - Exception: Endbringers. Tick-tock.
 - More strategic resource production has been moved to the strategic resource producing district specializations. Significantly reduced the amount given for free by the strategic resource deposits without the specialization.
 - Special planetary deposits are now 4x more common.
 - Made some unique planetary features more interesting.
 - Subsidy Edicts now grant +20% or 10% Efficiency and +0.5 Trade Upkeep
 - Automation Building Changes:
 - Assembly Patterns and Construction Templates are now Tier 2 and 4 technologies.
 - Automation Buildings are now job specific, and no longer increase their upkeep based on district count.
 - Automated Worker or Simple Drone Jobs increase their upkeep by 4 Energy per 100 jobs.
 - Automated Specialist or Complex Drone Jobs increase their upkeep by 8 Energy per 100 jobs.
 - Automated Elite Jobs increase their upkeep by 12 Energy per 100 jobs.
 - Fallen Empire Buildings:
 - Are now Planet Limit 1 and automate 25% or 50% of relevant Specialist jobs or 75% or 100% of relevant Worker jobs. These are the only sources of Specialist automation in the new economic system.
 - Exceptions:
 - Dimensional Replicator now produces 10 of each Strategic Resource, Dimensional Fabricator now produces 25 of each Strategic Resource and 5 of each Rare Resource
 - Sky Dome / Empyrean Dome, Shrinkspace Depot / Extra-Dimensional Depot functionality remains the same.
 - Adjusted costs, upkeep, and build times of Fallen Empire buildings.
 - Fallen Empires now gain +100% Automated Workforce Efficiency
 - Awakened Empires gain an additional +500% Automated Workforce Efficiency
 - Polytechnic Mentors now grant Miners engineering research. The bonuses they grant have been reduced to +0.1.
- Ethics:
 - Authoritarian:
 - Worker Production bonus is now Worker Job Efficiency.
 - Egalitarian
 - Reduced the Faction Production bonus from Egalitarian ethics to +15% / +30%.
 - Specialist Production bonus is now Specialist Job Efficiency.
 - Pacifist
 - Reduced Empire Size from Pops bonus to -10%/-20%.
- The Corporate Authority now has +1 Envoy instead of +1 External Leader Pool.
- Player Crisis Balancing:
 - Adjusted Crisis Currency Gains across the board. Cosmogenesis and Behemoths should be a bit slower to progress than before. Nemesis will be slower to progress passively through vassal control, but faster through direct destruction.
 - Crisis Perks that give Economic Bonuses now also give slight upkeep increases where appropriate.
 - Cosmogenesis Difficulty Rework: Fallen Empires will now directly oppose your experiments, culminating in Total War at stage 5. If the Materialist empire is around, there will be several warnings as well as a safer, alternative path.
- Cybernetics changes:
 - Cybernetic Traits no longer have energy upkeep.
 - The Cybernetic and Limited Cybernetic traits now swap half of the base food (or equivalent) upkeep for energy upkeep.
 - Added two new positive Cyborg species traits for pop growth and bureaucrat output.
 - The Metabolic Reprocessing now also gives robot assembly from Augmentor jobs and organic assembly from Roboticist jobs.
 - The Integrated Anatomy no longer gives +1 organic species trait pick but instead +1 robot species trait point and +1 robot species trait pick.
 - Robot pops should no longer be penalized by reduction to non cyborg pop happiness.
 - Cyber Hives now receive temporary buffs (+3 skill level, +25% xp gain) to their Nodes as well as planets (+15% job productivity and -7.5% job upkeep) when assimilating new cyborgs into the collective. Devouring Swarms receive these bonuses upon purging pops instead.
 - Driven Assimilators now unlock additional effects on their cyborg traits for their ruler (-35% cyborg upkeep and +15% complex drone productivity) and governors (+20% replicator output).
 - Augmentors now produce 1.75 engineering research, up from 1.5, as well as 1.75 society research. The driven assimilator variant now provides 3 pop assembly, from 2. (The regular variant instead grants robot assembly, as mentioned above).
 - The society research output of genomic researchers and spawning drones (after completing genetic ascension) from 4.5 to 3.5 to bring them in line with this.
 - The Augmentation Bazaars building from the civic of the same name now counts as an Augmentation Center for the purposes of the Cybernetic ascension situation.
 - The Branching Out modifier from the Cyberization situation now gives +10% Trader Job Efficiency.
 - Hive minds which encounter genetic defects during cyberization can now choose a cyberisation policy.
 - Dry/Wet/Cold Climate mod traits for Cybernetic species are now habitability traits that allow reaching up to 125% Habitability.
- Biomorphosis changes:
 - Switched Optimized Neurology (Purity flex 1) and Heightened Attributes (Purity flex 2).
 - Switched Biochemical Composure/Regenerative Cloning (Cloning flex 2) and Artifical Population (Cloning flex 3).
 - Removed Organic Job Efficiency bonuses from Somatic Subversiveness (Mutation flex 2) and Artificial Population.
 - Optimized Neurology now gives -1 Leader Maximum Negative Traits instead of +1 Effective Leader Level
 - Somatic Subversiveness now grants an additional +1 Effective Leader Level.
 - Artificial Population now provides -10% Empire Size from Vat Grown pops
 - -10% Empire Size from Pops from Heightened Attributes moved to Imperfection Remediation.
- All non-Endbringer psionic corporate empires now unlock the Psionic Offices branch office building. The building has been reworked to now provide:
- 200 Empathic Marketer jobs. (Previously it added Telepath jobs if the host empire was psionic)
- Crime (if the branch office owner is a criminal syndicate).
- Only the Board of Psychics advanced authority gains +2% Aura Effectiveness.
- Base income of 5 unity (was 10 energy).
- +0.05 Trade from Traders to the planet (was +0.15 trade from Telepaths).
- Hidden modifier: Increases the chance the AI empires which host the building to take Psionic Ascension by +10% per building.
- Empathic Marketers are jobs that count as Traders for most purposes, but provide less Trade output in exchange for increasing the chance to draw psionic technologies. They also produce a small additional amount of unity if the host empire has undergone psionic ascension.
- Technocracy changes:
 - Technocracy now provides +1 Scientist Cap, but -1 Official Cap and explains that the additional starting Scientist is the governor of your homeworld.
 - Technocracy's council position no longer reduces Researcher upkeep, instead it provides cross-disciplinary research output to Researchers (with a corresponding increase in upkeep).
- Having a Zro deficit now grants:
 - -75% Psionic Pop Job Efficiency
 - +50% Shroud Delve Cost or Cooldown (depending on if you have Utopia or Shadows of the Shroud)
 - -50% Psionic Weapons damage
 - A 2% chance each month to suffer a Shroud Incursion. If you suffer a Shroud Incursion, another one cannot spawn for two years.
- Shroud-Forged now register as psionic pops for the has\_psionic\_species\_trait check.
- Imperial Legion armies are no longer limited
- Tankbound:
 - The -25% upkeep from Tankbound civics now applies to Automated Workforce instead of all jobs.
 - Infernal Tankbounds now begin with three additional Generator districts. Other Tankbound empires will now convert one less Farm into a Generator.
 - Removed the 30% automated workforce penalty that Tankbound started with. They no longer begin with insights on Assembly Patterns as it is no longer needed to negate this penalty. Assembly Patterns and Construction Templates now give Tankbound +10% Automation Efficiency.
 - Tankbound Production Overseers now generate 2 Engineering Research instead of Unity, and grant +2% efficiency and +200 Amenities. They are only granted by Urban districts (or as Clerk swaps).
- Habitats:
 - Habitat dwellers can now build rare crystal extraction specializations in their mining districts and both exotic gas and volatile mote extraction specializations in reactor districts.
 - Habitat capital buildings now provide hunter seeker drones for both machine intelligences and hive minds. They no longer provide logistics drones for machine intelligences.
- Reworked Oppressive Autocracy to swap Enforcers (and Telepaths) into the Elite strata instead of granting them a special exception as Specialists.
- The Specialist Training tradition now grants +2% Specialist Job Efficiency per Planetary Governor level.
- Rebalanced several of the Luminary leader traits.
 - Pious Ascetic now scales from +0.25 to +0.1 Society research from bureaucrats (was +0.5 to +2)
 - High King now scales from +10% to +30% Job Efficiency for Elites (was Resources from Jobs)
 - Enlightened Ruler now scales from -2.5% to -10% Job Upkeep (was -5% to -20%)
- Adjusted many Planetary Automation scripts.
 - Known Issue: We are aware that Planetary Automation is not building enough Districts.
- Specimens:
 - Specimens that grant Stability now grant +1 Stability per rarity level.
 - Increased the rarity level of the Spirit of the Unshackled specimen to Exceptional.
 - The Manifesti Social Commentary Piece specimen now increases Faction Output. (Reduces Deviancy by a small amount for Gestalts.)
- Adjusted the amount of utility slots on the Deep Space Citadel, from 8 per tier to 6 per tier.
- The Unifier leader trait now provides +15% unity output and no longer scales with leader level.
- Synthetic Fertility:
 - Synthetic Fertility no longer starts with Administrative AI, Self-Aware Logic and Sapient AI technologies researched. Instead, they receive Administrative AI with some progress at game start, and each of these tech now increases the output of the Identity repository.
 - To make up for this the base output of the repository has been reduced, but the total output with all technologies researched will be slightly higher than before.
 - The origin now also comes with +15% Computing research speed and increased draw chance for the aforementioned technologies.
 - The rate at which pops die out has been halved (from 30/month to 15/month).
 - Synthetic Fertility now starts with Powered Exoskeletons
- Redesigned Mutagenic Spas to be less exploitable and to better match the theme of the civics::
 - Mutagenic Spas no longer scale with the number of districts and provide pop growth or assembly.
 - The civic now grants the governor of a planet with a Mutagenis Spa the Substance Abuser trait.
 - The building now provides -10% to both the Habitability Ceiling and Floor of the planet they are constructed on, provide 200 jobs and +3 effective leader level for the governor of the planet, if they are a substance abuser.
 - The jobs increase the job efficiency of ruler strata (or equivalent) and provide amenities.
 - Rogue Servitors gain a special variant of Mutagenic Spas for their Bio-Trophies instead of the normal Machine Lubrication Basins.
 - Non-corporate Spa Attendants now produce 500 Amenities (was 100). Corporate Spa Attendants now provide 2 trade. Spa Attendants for Worker Coop buff the Union Stewards.
 - Mutagenic Spa Councilors now increase the number of spa attendant jobs, this effect is amplified if they are a substance abuser.
 - Mutagenic Spas can now be placed in research or unity district specializations
- Increased the bonuses from Food Processing, Mineral Purification, and Energy Grid buildings.
- Experimental Sentencing changes:
 - Experimentation Chambers now provide a static number of experiment engineer jobs, and a scaling number of test subject jobs (depending on building tier). The number of test subject jobs is increased by 50% on Penal Colonies.
 - Rebalanced the amount of research experiment engineers produce per crime on the planet. The bug in which the modifiers considered the uncapped crime on the colony has also been fixed.
 - Consumer goods upkeep of experiment engineers now also increases with crime.
 - Orderlies no longer reduce housing requirements on the planet.
 - Orderlies now increase the job efficiency of experiment engineers and test subjects not their output.
- Halved the effects on workers and slaves of the Ruthless Developer trait.
- Reduced happiness from Social Welfare.
- Reduced unity from civilians under Social Welfare.
- Starbase buildings and modules:
 - Starbase building Offworld Trading Company now grants +4 trade per Trade Hub module (was +2 Trade).
 - Starbase building Hyperlane Registrar now grants +2 Trade per Trade Hub module (was a non-scaling +2 Trade) and adds the Subspace Amplifier aura to the Starbase (-40% Hyperlane and Jump Drive cooldown/change time).
 - Increased the costs of starbase modules that add additional weapons.
 - Starbase modules that add additional weapons no longer increase the defense platform cap of the starbase.
- Adopting partial virtuality by undergoing Synthetic ascension as an organic, lithoid or infernal species no longer grants -90% housing.
- The Computation Core Focus policies now grant +2.5% job efficiency per 100 roboticists or identity designers instead of +0.5% per 100 civilians.
- Adjusted scaling of event spawned pirate fleets to be more reasonable for 4.3 numbers.
- Mercenary and Mindwarden Enclaves now require 100 Naval Capacity in the fleet.
- The Crisis Beacon espionage operation now looks for larger fleets than before.
- Reduced Capital Productivity techs to +5% efficiency per tier from +10% per tier.
- Adjusted ship sizes for Cosmogenesis bioships and hive FE bioships
- Distribute Living Metal decision now costs 250 Living Metal (was 700), but grants +10% Infrastructure Build Speed and -10% Infrastructure Cost and Upkeep for 5 years (was +10% Infrastructure Build Speed and -20% Job Upkeep for 5 years).
- Decreased the research (and upkeep) on rural jobs provided Natural Neural Network
- Aptitude Tradition Changes:
 - Aptitude Adoption effects are unchanged. (+1 Leader Trait option, Leadership Conditioning Agenda)
 - Leadership Conditioning agenda now grants 5% Leader XP when started, and 20% upon completion. (Was 10% / 10%.)
 - The Empire Needs You: Now -25% Leader Cost and +1 Recruitable Leaders per Class
 - Psychological Profiling: Now Leader Maximum Negative Traits -1 and +1 Leader Capacity for each class.
 - Healthcare Program: Now +10% Leader Lifespan and -25% Leader Upkeep.
 - Specialist Training: Now grants +2% Specialist Job Efficiency per Planetary Governor level.
 - Champions of the Empire: Now +1 Effective Leader Skill Level.
 - Aptitude Finisher is now +1 Leader Starting Traits. (Previously part of Champions of the Empire.)
- The Appropriation tradition now also grants +25% Auto Resettlement Chance. (And has an appropriate flavor swap for Egalitarians)
- Trickle Up Economics now increases trade from living standards.
- Slaves in the Slave Market now cost Trade rather than Energy.
- Cybernetic Creed:
 - Cybernetic Creeds can now be Egalitarian.
 - Cybernetic Creed Spiritualist Factions no longer care about robots.
 - Augmentations of the Fellowship now gives +10% Job Eff to Metallurgists, Artisans and Bureaucrats.
 - Augmentations of the Templars now gives +10% Job Eff to Soldiers and Bureaucrats, and +10% to both Army Damage and Health.
 - Augmentations of the Choir now gives +10% Job Eff to Researchers and Bureaucrats.
 - Augmentations of the Commune now gives +10% Job Eff to Workers and Bureaucrats.
 - Ritualistic Implants now gives +5% Job Eff to Metallurgists, Engineers, Bureaucrats, Soldiers and Workers, and +5% Army Damage.
 - Cybernetic Creed traits are no longer locked to Spiritualist ethics.
 - When combined with Media Conglomerate, the United Creeds will continue to produce Unity instead of Trade.
 - Cybernetic Creed Factions now also produces either Minerals, Alloys, Consumer Goods or Engineering Research. The unified Creeds produce additional Unity.
 - Cybernetic Creed Advanced authorities now have differentiated modifiers.
- Mindwardens:
 - Rejecting Psionic Heresy allows Mindwardens access to the Shroud Inoculation living standard.
- Distinguished Admiralty now grants +20% Command Limit instead of a flat amount.
- Increased Naval Cap Repeatable tech to 20.
- Crisis Updates:
 - Adjusted End Game Crisis power relative to difficulty setting.
 - Tuned crisis strength scaling when allowing All end game crisis to spawn.
 - Reduced chances of Cetana spawning while another crisis is active.
 - The initial Unbidden fleet is now stronger to help them survive unfortunate spawn choices.
- Aristocratic Elite now also grants +10% Elite Job Efficiency and +10% Leader Upkeep.
- Police State now also grants +10% Enforcer Job Efficiency.
 - The Chief of Secret Police council position changed from 5% Governing Ethics Attraction per level to 2% Governing Ethics Attraction and 1% Enforcer Job Efficiency per level.
- Lithoid Empires start with one more Mining district
- Martial Law (setting a Commander as the Governor of a planet or sector) now also directly increases Stability on any planet they're controlling - not just if it's their home planet.
- Changed the scaling of Imperious Architecture
- Increased the maximum damage scaling for weapons that increase damage based on target ship size.
- Reduced the effect that Councilor skill levels has on Agenda speed.
- Loyalty Circuits has been replaced by Compliance Filters as an auto-modding trait. This means that Augmentation Bazaars can pick it on game start as well.
- The augmentation center now provided 400 jobs for Driven Assimilators
- Augmentor jobs for regular empires now provide flat bonus pop growth, not a multiplier to existing pop growth.
- Significantly changed the Eater of Worlds Covenant Powers and Auras
 - The Doom power for the Eater of Worlds no longer immediately starts a war.
 - The Aura Intensification of the Eater of Worlds no longer summons ships from nothing.
 - The Aura Intensification of the Eater of Worlds now increments your Doom Intensity.
 - The Doom power now manifests the Doom of the Eater fleet.
 - Between 3 and 6 Intensity, this fleet only has Teeth (escorts).
 - Between 6 and 12 Intensity, this fleet has Teeth (escorts) and Fangs (cruisers).
 - At 12 or higher Intensity, this fleet has Teeth (escorts), Fangs (cruisers) and Tusks (Battleships).
 - Intensity is capped at 50.
 - The number of ships depends on Doom Intensity.
 - Manifesting a new fleet will instantly dismiss any current fleet.
 - The fleet will appear in orbit of any planet with a Sanctum of the Eater (or if one doesn't exist, your capital).
- Voidworms will be less likely to attack a planet with fewer than 1000 pops.
- Necrophage Origin:
 - Necrophage Chambers of Elevation now block pop growth for necrophage species.
 - Necrophyte Apprentice jobs now boost the pop growth of non-necrophage species on the same planet by a small amount.
 - These changes mean that the pop growth weirdness of the origin should be gone and planets with Necrophyte Apprentices should retain a high rate of growth of the secondary species, with the once per decade rituals mass converting pops to the primary species.
 - When playing a hive-minded necrophage, the force spawned pre-ftl empires are no longer hive-minded.
- Entropy Drinkers civics
 - Replaced the scaling empire-wide energy credit production from Entropy Drinkers civics with "Energy Credits per 100 Psionic Pops: +0.5"
 - Entropy Drinkers councilors now give +3% Leader XP per level.
 - Taking any non-Psionic ascension path now blocks you from reforming into Entropy Drinkers, since starting with the civic locks you into psionic ascension.
- Chosen civics now give +10% Unity at 1,000 attunement points (was 50%)
- Modifiers for rural jobs from Storm Relief Centers have been halved.
- Scrapping robots during an alloy deficit now gives 1 alloy per pop instead of 100 alloys per pop.
- Regular empires can no longer psionically awaken robots.
- A mysterious ghost district no longer sometimes appears in the UI for the Synaptic Lathe.
- The Interloper in pre-ftl Shattered Ring systems can now be removed.
- Fixed resettlement costs being inconsistent.
- Some slaves no longer benefit from job efficiency bonuses twice.
- Fixed the tooltips for Battle Thrall slavery and Military Service to clarify that slaves need to be Battle Thralls to be soldiers.
- The rampaging trees no longer continue to kill everyone after they have in fact been defeated.
- "Scorched World Heralds" cannot longer grant Full Citizenship or Residence status to conquered non-Thermophile pops
- Reduced the number of Utility slots on Starbases and Deep Space Citadels.
- Deep Space Citadels now have the Hull and Armor matching normal Starholds, Star Fortresses, and Citadels, plus innate shields equal to their armor.
- Ground Combat Changes:
 - Generally reduced the Army Count and effects that grant extra Defensive Armies.
 - Many weapon and defensive technologies now also improve army health or damage. Subdermal Stimulation increases Army Morale.
 - Powered Exoskeletons now grants a higher bonus to Army Damage. Replaced Worker Production bonus with a larger bonus to Worker and Simple Drone Job Efficiency.
 - Integrated Cybernetics now also grants bonuses to Army Damage and Health.
 - Psionic Theory now also grants a reduction to Army Morale Damage Taken.
- Slightly increased Orbital Bombardment Damage.
- Removed Gestation Worlds. Instead Cybernetic traditions now grant access to Augmentation Centers for Driven Assimilators, providing Augmentor Drones. These jobs provide Amenities and Organic Pop Growth for Cyborgs.
- Branch Offices now cost trade to establish instead of energy.
- Imperious Architecture/Synaptic Extensions now grants additional housing and jobs to capital buildings, scaling with the tier of the capital.
- Volcanic Worlds are now less common than other habitable planet classes.
- Replaced the increased naval capacity for artificial ships for Beastmaster empires with increased cost and upkeep.
- Reduced the power of Pirate Fleets
- Driven Assimilators now start with 2,000 cyborg pops instead of 1,000. However, they start with 1,000 fewer machine pops.
- The Animator of Clay's interaction that spawns pops for Shroud-Forged Empires now only spawns pops on planets with a Shroud-Touched Region or a Zroni Equilibrator. The cost has also been changed from a flat 500 Zro to 250 Zro per colony targeted.
- Eternal Vigilance once again no longer creates free defense platforms. Added +20% home territory ship fire rate.
 - Rationale: In the current environment, the free defense platforms were too strong. The AP also created an undesirable trap for players that were not ready for the economic impact the upkeep of a huge number of defense platforms would create.
- Reduced the scaling on Primal Calling stance modifiers by a factor of 5 to match the increase in vivarium capacity.
- The Integrated Weaponry, Delicate Frames, Juiced Power, Hollow Bones and Cyber Commando traits now affect job efficiency for Solder jobs.
- Fortune Tellers no longer produce extra trade.
- The Machine Intelligence Ruler now grants -1% Empire Size from Pops and +500 Amenities on each Colony per Level. (Was -3% Empire Size from Pops per Level)
- Buffed Museum Curators slightly. Also added the Historic Reenactor job swap when combined with Warrior Culture.
- The energy cost and upkeep of private colony ships has been replaced with trade.
- Nerfed Replication Hub and Spawning Nest district specializations
- Additional balance pass on origins (separate feature branch from other balancing):
 - The Survivor Species trait (from the Post-Apocalyptic Origin) now also grants a reduction to housing and amenities usage.
 - The Colonial Spirit modifier (from the Lost Colony Origin) now also grants 10% pop growth (pop assembly as appropriate)
 - The Storm Chaser origin can no longer build storm shelters, but will instead benefit from their effects through their capital buildings as soon as they research the related technologies.
 - Storm Chasers now also get -15% devastations from storms and -10% ship damage in storms
 - Storm Shelters are now slightly more effective, negating 30/45% of economic penalties instead of 25/40%
 - Storm negation technology now reduces negative effects on ships by 45% per tier instead of 50% (thus capping at 90% protection in most cases)
 - Slingshot to the Stars now also provides -15% cost reduction for outposts (This does not apply to Influence costs)
- Bureaucrat jobs (and equivalents) now produce slightly more unity.
- Rebalanced Thermotechnic Mentors:
 - They no longer add additional output to other jobs anymore, but produce their own instead. This output scales with the amount of employed jobs per 100 pops, being capped at 4000 jobs per category.
 - They no longer count as "Bureaucrats" anymore, but are their own job category now (important for job modifiers).
 - Council position "Thermal Engineer" now reduces the upkeep of "Thermotechnic Mentors" by 2%
- Obsessional Directive now grants +15% Artisan Drone Job Efficiency, and increased Consumer Goods storage. The Commodities Consolidation situation now grants Artisan Drone Job Efficiency and adds Unity production to Artisans (instead of all Unity).
- The Subterranean Contact Zone now provides job swaps for traders or logistic drones.
- Removed inappropriate researcher jobs from planetary features which provided them.
- Readjusted bonuses from Genesis Guides civics
 - Halved the modifiers from the Genesis Preserves
 - Added an on action to remove the Preserves if you reform your government
 - Reduced rewards from colonising from 500 Unity and 25 Influence to 250 Unity and 5 Influence
 - Reduced rewards from uplifting from 1000 unity to 250 Unity and 5 Influence
 - Ensured that a Genesis Preserve is created only if one does not already exist.
 - Unity from Jobs modifier from the Genesis Monument is decreased to 10% if you don't have the civic
 - Updated various checks to check for all variants of the civic instead of just the version for regular individualist empires
 - Set the strata for newly spawned pre-sapients to actually be pre-sapient instead of No Category
- The Nano-Corpses deposit now yields alloys, not rare crystals.
- The Mountain in the Sky deposit from the Gravity Storm has been rebalanced, but allows construction of a unique district specialization.
- The Aquaculture district specialization now provides 50 jobs of each type, not 75.
- Anglers no longer produce additional food.
- Anglers and Pearl Divers are now swapped on wet worlds, regardless of district specializations.
- Factions have 50% reduced output during the first ten years of the game (when factions normally do not exist).
- Parliamentary System now grants +20% Faction Output but has +50% disapproval for unmet demands.
- Media Conglomerate now gives early access to factions, but replaces faction unity output with trade output.
- Civics that provide politician job swaps (Technocracy, Merchant Guilds, Exalted Priesthood) now provide additional jobs to relevant buildings.
- Overtuned origin no longer has early access to genetic ascension.
- The bonus pop growth and amenities provided by Genomic Researcher jobs from selecting Cloning traditions and choices during Biomorphosis have been moved to the Genomic Research Facility building. The amount of amenities granted has been increased to 500.
- Rebalanced all council positions that gave flat resources to jobs.
- Dark Consortium Civic now has a beefier Dark Matter Deposit on game start.
- Pass on Edicts. Many now affect Efficiency.
- Knights are now considered Soldiers instead of Bureaucrats and Researchers.
- Strong, Very Strong, and Weak traits now also affect Soldier efficiency.
- Adjusted effects of Commander and Scientist governors.
- Battle Thralls now get a bonus to Soldier efficiency.
- Disruptors now start with 50% shield and armor bypass at tier 1 which increases to 80% at Psionic Disruptors. They now also deal +25% damage against shields.
- Increased Unity production and Consumer Goods upkeep of Politicians.
- Commander Starting Level civics: Swapped Commander XP Gain for Commander Upkeep Reduction on Distinguished Admiralty. Added Commander Upkeep Reduction to Warbots and Strength of Legions.
- Machine Capital Buildings (tier 2 or higher) now also add Coordinator jobs.
- Reduced the power of the council positions for Chosen civics.
- Clustered Capacity (Virtuality) now gives +75% Virtual Pop Job Eff and -10% per Colony. (Was +175%, -25% per Colony)
- Rebalanced many species traits
 - Erudite
 - +30% Researcher job efficiency -> +20% Researcher job efficiency
 - Rationale: Number too big
 - Fertile:
 - +30% Pop Growth Speed -> +20% Pop Growth Speed
 - Rationale: Number too big
 - Vat Grown:
 - +33% Organic Pop Assembly -> +25% Organic Pop Assembly
 - Rationale: Number too big
 - Existential Iteroparity
 - +30% Pop Growth Speed -> +20% Pop Growth Speed
 - Rationale: Number too big
 - Numistic Administration:
 - +33% Trader job efficiency -> +25% Trader job efficiency
 - Rationale: Number too big
 - Dark Matter Engines
 - +40% job efficiency -> +20% job efficiency
 - Rationale: Number too big
 - Upkeep per 100 Pops: 0.02 Dark Matter -> 0.03 Dark Matter
 - Rationale: Makes the cost matter more
 - Living Metal Augmentations
 - Upkeep per 100 Pops: 0.01 Living Metal -> 0.03 Living Metal
 - Rationale: Makes the cost matter more
 - Biomimetic Assembly:
 - +50% Replicator job efficiency -> +20% Replicator job efficiency
 - Rationale: Number too big
 - Matrix Trading
 - +50% Trade job efficiency -> +20% Trade job efficiency
 - Rationale: Number too big
 - Upkeep per 100 Pops: 0.01 Rare Crystals -> 0.02 Rare Crystals
 - Rationale: Makes the cost matter more
 - Mote-Powered Tools
 - Upkeep per 100 Pops: 0.01 Volatile Motes -> 0.02 Volatile Motes
 - Rationale: Makes the cost matter more
 - Exotic Fuel Consumption
 - +10% job efficiency -> +10% Specialist & Complex Drone job efficiency
 - Rationale: General nerf and harmonisation with the next trait
 - Upkeep per 100 Pops: 0.04 Exotic Gases -> 0.05 Exotic Gases
 - Rationale: Makes the cost matter more
 - Volatile Mote Reactor
 - +30% Habitability -> +10% Worker & Menial Drone job efficiency
 - Rationale: General nerf and harmonisation with the previous trait
 - Upkeep per 100 Pops: 0.02 Volatile Motes -> 0.05 Volatile Motes
 - Rationale: Makes the cost matter more and harmonisation with the previous trait
 - Rare Crystal Exterior
 - +20% Metallurgist job efficiency -> +30% Habitability
 - Rationale: Flavour text makes this more appropriate for habitability
 - Upkeep per 100 Pops: 0.02 Rare Crystals -> 0.05 Rare Crystals
 - Rationale: Makes the cost matter more and harmonisation with the previous traits
- The Arcology Project and districts on Ecumenopoleis now cost alloys instead of minerals
- Dictatorial Cybervision now grants a flat Cyborg job efficiency bonus and scaling Stability for Enforcers.
- Physiological Transcendency now gives +2 Unity per 100 Politician jobs instead of +3 Unity per 100 Elite pops.
- Dictatorial Cybervision and Homogenous Submission now give Governing Ethics Attraction instead of Authoritarian ethics attraction.
## AI
- AI empires will now prefer to have three or fewer underdeveloped colonies before colonizing the next one. (Underdeveloped is defined as having under 1000 pops.)
## UI
- Added Text Processing to ethic tooltips.
- Fixed planet modifiers not updating correctly in the colonization view.
- Fixed planet modifier icons in Expansion Planner not updating correctly in some cases.
- Fixed the overlap of Dig Sites and Devastation components in Planet UI.
- When using Observer mode, Mercenary Enclaves no longer appear in the regular empire list, they're at the end classified as "Minors"
- Unemployment information in the central bar of the planet view has been replaced with information on planet Denizens (Civilians or Maintenance Drones)


---

<!-- page: Patch 4.3.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.3.X
 Grand Archive
**Patch 4.3.X** are all patches beginning with 4.3.
## 4.3
*Main article: Patch 4.3*
## 4.3.1
Patch 4.3.1 was released on 2026-03-19[[1]](#cite_note-1) with the checksum *f646*.
### Improvement
- The Resume button on the launcher will no longer load incompatible saves, potentially ruining them. It will instead send you to the Main Menu.
- Updated save compatibility to show the incompatible save icon for all pre-4.3 save games.
## 4.3.2
Patch 4.3.2 was released on 2026-03-24[[2]](#cite_note-2) with checksum *171a*.
### Improvement
- Fleets are now willing to fight further from the center of the system. Especially noticeable if fighting stationary targets at the edge of the system
### Balance
- The Grand Fleet achievement now needs 500 fleet size instead of 120
- Halved the Empire Size penalty from colonies for Wilderness
- Reduced the Empire Size penalty from colonies for Sovereign Guardianship civics by 25%
- Ritualistic Implants now also give a bonus to Artisan Job Efficiency.
- You no longer get a popup offering the Galactic Archivism technology the first time you acquire a specimen. Instead, the technology has an increased weight based on the number of specimens you have acquired, as well as if you have a deal with the Curators active.
## 4.3.3
Patch 4.3.3 was released on 2026-03-31[[3]](#cite_note-3) with checksum *456f*.
### Improvement
- Added Naval Capacity and Command Limit sliders to Advanced Galaxy Settings.
 - These range from x0.5 to x5.0 and are multiplicative with all other modifiers in the game. (Warning: Increasing Naval Capacity will have late-game performance and balance implications. Changing Command Limit will have balance implications.)
 - The Naval Capacity slider does not change the Naval Capacity hard cap of 9999 or Command Limit hard cap of 1000.
### Balance
- Increased the bonus on a number of buildings that provided 5% efficiency bonuses to 10%.
 - Affected Buildings: Slave Processing Facility, Orbital Slave Processing Hub, Administrative Complex and its many variants, Data-Driven Theorem Facility, Distributed Design Center, and Metallurgical Research Lab.
- The Cyborg version of Learning Algorithm now grants +1 effective leader skill level instead of +1 councilor level.
- Vaults of Knowledge now grants +1 leader trait pick. The Memory Vaults building no longer provides unity, but instead grants +1% Monthly Unity per Destiny trait. Its energy upkeep now also scales with Destiny traits.
- Planned Polymorphism bonus has been reduced from 15 to 10%.
- Soldiers, Battle Thralls, and Warrior Drones now provide the same Naval Cap (4) for the same upkeep (1 alloy).
 - The Thrall World modifier now also reduces Alloy Upkeep of Soldier Jobs (i.e. Battle Thralls) by 25%.
- The Lavafalls planetary modifier now provides 0.2 alloys per 100 thermoforger instead of 0.02.
- The Evaluator job has been added to the list of Influential Jobs.
- Increased the Lifespan bonus from the Luminary trait from Under One Rule from +40 to +60, so they are more likely to survive to Ascension.
- Weakened Voidworms on Civilian and Cadet difficulty.
- Empire-designed Space Fauna defensive components are now scaled to be 80% of Bio-ship components.
 - Space Fauna Crystalline Plating now also includes the damage reduction effect. Increased their hull modifiers to match the standard variants. The Space Fauna XL variant gives even more of both.
 - These are massive buffs and may require additional balancing if we overshot the mark, considering Space Fauna gain additional bonuses from rarity.
 - Removed some mutations from Frenzied Voidworms (on all difficulties) due to these changes.
### AI
- Fixed the AI's tendency to send fleets into much stronger forces.
- Edited AI economic plans and budgets to work better with the 4.3 ruleset.
- Improved AI weighting and decision-making around Urban Districts.
- AI now realizes that Wilderness Harmonic Cores and Singing Cliffs produce Unity, Moltguts produce Alloys, and Threadways produce Trade.
- The AI will no longer infinitely build three Strongholds on a planet, only to immediately destroy them and start building them again.
- Fixed an issue where ships using the Swarm or Siege combat computers would repeatedly break off their attack runs and return to fleet formation when engaging enemies with significantly longer weapon ranges. Swarm and Siege ships now correctly pursue and maintain close-range combat even when the enemy fleet is maneuvering at long range.
- Ships actively engaged with an enemy vessel no longer disengage simply because the enemy fleet flagship has repositioned during the fight. A ship will now only break off its attack if it has drifted far from the specific target it is engaging, rather than reacting to unrelated fleet-level movement elsewhere in the battle.
## 4.3.4
Patch 4.3.4 was released on 2026-04-16[[4]](#cite_note-4) with checksum *5f74*.
### Balance
- Added a cap of 10 years (in defines) for how long a fleet can go MIA. (Exceptions: Phased or Eaten fleets, and those exploring Astral Rifts.)
- Disruptor weapons now also reduce Regeneration Effectiveness on hit for 10 days.
 - T1: -20% Shield, -10% Armor/Hull Regen.
 - T2: -35% Shield, -20% Armor/Hull Regen.
 - T3: -50% Shield, -30% Armor/Hull Regen.
 - Psionic: -35% Shield Regen, -20% Fire Rate, but remains on the anti-fire-rate channel so will stack with other disruptors.
- Increased Exotic Gas production of Advanced Bio-Reactor to 0.1 from 0.05.
- Increased Ministry of Production and Production Center Alloy and Consumer Goods bonus to 0.2 from 0.1.
- Faculty of Archaeostudies:
 - Biologists on a Relic World now produce +0.25 Minor Artifacts (was +0.1)
 - Archaeo-Engineering AP now increases Biologist Minor Artifact Production by +0.15 (was +0.05)
 - Increased Minor Artifact storage cap to 2000 (was 1000) and the Archaeo-Engineering bonus to 3000 (was 2000)
 - Reduced Building Upkeep to 8 Energy from 10 Energy
 - Corrected tooltip that has been very wrong for a very long time
- Astral Siphon:
 - Increased Astral Siphon thread production to +0.2, +0.35, and +0.50 (was +0.1, +0.2, +0.3).
 - Reduced Astral Siphon Physics bonus to +0.2, +0.35, and +0.50 (was +0.25/+0.5/+0.75)
 - Reduced additional upkeep to +1/+1.5/+2 CG or +2/+3/+4 E/M for Gestalts. (Was +1/+2/+4, +2/+4/+8, and +2.5/+5/+10)
 - Increased thread storage to +200, +400, +600 (was +100, +200, +300).
- Reduced the fleet power of Voidworms to be more accurate to their capabilities. (Especially if you use Point Defense against them.)
- High tier habitat capitals can now gain +1 habitat district per major body. Corrected tooltips.
### AI
- Updated AI alloy and food budgets to better handle new Starbase costs.
- Adjusted AI food budget so bio-ship empires will rebuild their fleets if they recently lost a war.
- Adjusted AI influence budgets so they'll be less prone to immediately allocate their entire influence stockpile to changing vassalization contract terms if they become an Overlord.
## 4.3.5
Patch 4.3.5 was released on 2026-04-29[[5]](#cite_note-5) with checksum *df6e*.
### Feature
- Added Stellaris: Season 10 Unlock Portrait: Vipra the Vapor. It can be found under Necroids if you purchase Stellaris: Season 10.
### Improvement
- Added a new feature to the Seddom system.
## 4.3.6
Patch 4.3.6 was released on 2026-05-11[[6]](#cite_note-6) with checksum *6ccb*.
### Feature
- The Utopia, Synthetic Dawn, Humanoids Species Pack, and most elements of the Galaxy Edition Upgrade have been rolled into the base game.
 - Utopia contains:
 - Megastructures, Habitats, Ascension Perks, Indoctrination, Advanced Slavery, Hive Mind empires, Fanatic Purifiers, and more.
 - Synthetic Dawn contains:
 - Machine Intelligence empires, Machine Rebellions, Machine Fallen Empire, 7 machine portraits, and more.
 - Humanoids contains:
 - 10 humanoid portraits, the Master Artificers, Pleasure Seekers, and Pompous Purists civics, the Clone Army origin, the humanoid shipset, and more.
- A Behemothkin portrait has been added to Reptilians if you are logged in with a Paradox Account.
- Added a Portrait Substitution option in Accessibility settings.
 - When Arachnophobia Mode is enabled, spider-like portraits are replaced with alternative artwork on your client only, with no effect on other players in multiplayer.
 - Arachnophilia Mode does the opposite, replacing non-spiders with spider-like portraits.
## 4.3.7
Patch 4.3.7 was released on 2026-05-11[[7]](#cite_note-7) with checksum *4f3c*.
- The DLC ownership check has been made backward compatible for any mod that happens to still include them.


---

<!-- page: Patch 4.4 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.4
 Grand Archive
**4.4**, aka "Pegasus", was released on 2026-06-15[[1]](#cite_note-1) with the checksum *8e23*. The patch was released alongside the Nomads expansion. (**note**: patch 4.4.0 was never released to the public instead making patch 4.4.1 the first in the 4.4.X branch).
## Nomads Features​
- Nomadic Empires introduced
 - Arkships
 - Massive mobile capitals that replace homeworlds entirely. Serve as colonies, shipyards, and warships simultaneously, with three specialization classes (Military, Scientific, Civilian) that can be upgraded through three tiers and customized with modules, systems, and late-game Spinal Mounts.
 - Waylines & Waystations
 - Construct Waystations to harvest resources from systems without claiming them. Adjacent Waystations automatically link into Waylines that propagate trade and modifier bonuses. Wayline Pacts allow two Nomadic empires to share each other's network benefits.
 - Contracts
 - Settled empires can issue task-driven Contracts (Military, Science, Resource, Diplomacy) for Nomadic empires to fulfill. Completing Contracts earns Trade, improves Opinion and Trust, and unlocks deeper diplomatic options including Wayline Pacts.
 - Settling and Embarking
 - After completing the Adaptability or Versatility tradition, Nomadic empires can Settle on an empty planet, with options to settle partially or fully and leave the remainder as a subject. Settled empires can Embark onto Arkships through a mirrored process, converting their starbases into Waystations.
- New Ambition path: Defender of the Galaxy
 - Transforms the Defender of the Galaxy Ascension Perk into a full five-level Ambition path. Progress by cooperating with other empires, assuming Galactic Custodianship, and forming the Galactic Defense Force. Unlocks the Paladin Initiative and unique hero ships commanded by promoted admirals. Win condition: defeat two end-game Crises and abdicate your Custodianship.
- Stellar Cannon Megastructure
 - A purely offensive Megastructure requiring a neutron star or pulsar, buildable without an Ascension Perk. Fires your entire energy stockpile at a target system after a 140-day charge, dealing ship damage and colony devastation (10%/25%/50% at each tier). Shots over 50,000 energy also shift all planets in the system one step up the dryness scale.
- Nomadic Enclave: Champions Forge Live!
 - A roving gladiatorial enclave that hosts fleet combat tournaments every twenty years across the galaxy, with weight classes scaling from early- to late-game fleet sizes. Winners hold the Trophy relic until the next tournament. Also offers services including combat intelligence on rivals, tournament venue selection, and introductions to Nomadic Paragons.
- New Nomadic Origins
 - Voidfarers
 - The general-purpose Nomadic origin. Provides a flexible, unscripted start with no overriding narrative obligation, suited to players who want to define their own nomadic path from the ground up.
 - Heirs of the Khan
 - Begin as survivors of a Khan's assassination, hunted by escalating Marauder bounty fleets. Complete unique military Contracts to weaken your hunters. Survive and potentially claim the throne yourself!
 - The Sacred Path
 - A Spiritualist origin built around surveying a series of sacred sites scattered across the galaxy by your ancestors. Each site presents a distinct choice about faith and history.
 - Forever Cruise
 - Two species share a single Arkship: a working Crew and a leisure-seeking Passenger class. Balance the Passenger Satisfaction situation to avoid Planetfall on one extreme and Mutiny on the other.
 - We’ve also added a special “Hospitality Servitors” variant of the Rogue Servitors civic, where the Passengers are even more demanding and maintaining the cruise is more difficult.
- New Paragons
 - Orun Veyth, the Revenant
 - A scarred admiral who lost everything to a purge and has been settling the debt ever since.
 - Ashar, the Wandering Sage
 - She held a seat at a royal court for decades, then walked away from it because the stars had more to teach her.
 - Sero the Younger, the Naturalist
 - He left a prestigious Grand Archive to study living things instead of dead ones.
 - Unit Solace, the Caregiver
 - A synthetic father who chose exile over abandoning his fragile son when his people synthetically ascended.
 - Th'aal Hask'Guron, the Champion
 - A warrior of considerable size and considerable joy, who treats every battlefield like a hunting ground and your Arkship like a trophy hall.
 - Seralune, the Lost Princess
 - She boards your Arkship with nothing but polite manners and the feeling she has been somewhere before. Follow where she points.
- New Nomad Civics
 - Caravan Masters
 - Every Waystation is a marketplace, every contract a relationship, and every relationship a potential profit margin.
 - Void Reavers
 - Not all who wander are lost, some are just waiting for you to let your guard down. Siphon resources from colonies in systems where your Waystations lurk, or skip the subtlety and plunder planets directly with the Plundering bombardment stance. Yarr!
 - Star Seekers
 - Life between destinations is its own destination. Gather resources as you travel, then burn through your stockpiles in a galaxy-spanning festival that grounds one Arkship and celebrates everything your people have seen.
 - Flight Schools
 - The best pilots in the galaxy didn't grow up with a planet to land on.
 - Deep Sleep
 - Not every passenger needs to be awake for the journey. Manage your population through the long transits between stars, keeping only the hands you need on deck.
- New Species Traits
 - Photoadaptive/Solar Celled
 - Recursive Learners/Structural Awareness
 - Reaver
 - Grants Commanders the Plunderer trait
 - Terraphobic
 - Interconnected
- New Music tracks by Andreas Waldetoft and Batzorig Vaanchig
- 8 new achievements
## 4.4 Free Patch Features
### Feature
- The Paradox Launcher now automatically disables your mods on major version updates.
 - To re-enable your mods after they have been updated for the patch, change the ‘DLC only’ play list back to your associated mod list. Your preferred mod list will then stick through the major version.
 - Attempting to resume an incompatible save will now divert you to the main menu instead of loading it.
 - The launcher should now show a warning if there has been a major patch since your last saved game
- Joining & Leaving wars in progress
 - Empires that are not the primary participant in a war may now attempt to enter an ongoing war by negotiating with the leader of the side they want to join, or leave an ongoing war by negotiating with the leader of the opposition. These can be found as terms in trade negotiations.
 - Leaving a war creates a truce, and negatively affects your former ally’s opinion of your empire due to your treachery.
 - An opponent may be reluctant to let you get off easily if they feel that they’re winning the war, or if they particularly dislike you.
- Empires whose colonies are all occupied now suffer escalating consequences. Each month while fully occupied, they gain a stacking Hopeless War modifier worth +5% War Exhaustion gain, and their wars accumulate +1% Attrition per month, which can take them past the normal 100% cap. Both effects vanish the moment any colony is liberated. AI secondary participants with all colonies occupied also gain increasing desire to seek a separate peace.
 - This will generally only be relevant when an empire has allies in a war, or is in multiple wars with split occupation.
- To further celebrate our 10th Anniversary: We have added a background selector to the Graphics settings screen, allowing players to choose which animated main menu background is displayed, including all DLC frontends, Latest Release, and Random options.
### Improvement
- Automated jobs now have their own workforce limit slider, letting you directly cap how many of a job's slots are filled by automation.
- Finished the removal of Unemployment begun with 4.3.0.
 - When a pop loses their job, they now immediately fall to their stratum's fallback category (Citizen, Maintenance Drone, etc.) rather than passing through a temporary unemployed tier.
- Reworked Nascent Stage pops to work more similarly to sub-species integration, with approximately 1/60th of the pops growing into their base species each month (on colonies that are at least 60 months old). This should result in Nascent Stage being more reliable and less error-prone.
- Improved how pops compete for jobs combining basic job weights and how efficient they actually are at them, so a more suitable pop will now properly displace one already holding a position. (i.e. Slaves and shackled robots will tend to displace free organics from worker tier jobs, intelligent pops will take more research positions, etc.)
- Higher-stratum jobs turn over more slowly - Workers and Simple Drones may reshuffle every 3 months, Specialists and Complex Drones every 7, and Elites every 13 - so an out-of-place pop won't be kicked out immediately but will eventually be displaced by a better fit.
- Gestalt pops have a weaker attachment to their current jobs overall.
- On underpopulated planets, pops tend to fill jobs proportionally between all the capped jobs they are eligible for, though bonuses to job efficiency (such as from the colony designation or traits) could heavily skew this towards certain jobs. They will still tend to prefer higher stratum jobs when possible.
- Prioritized jobs ignore this proportional fill, but lower strata jobs may still be bypassed in favor of higher weight ones.
- Pops should no longer take deficits into account for job prioritization, as this caused extremely erratic monthly behavior on underpopulated planets.
- Event option tooltips for ethic drift effects in the Costume Culture, Roots Reclaimed, and Fans No More First Contact events, and the Broken Shackles origin homecoming option, now show a single summary line instead of one entry per affected pop group.
- The System Initialiser selector now hides systems you are not eligible for (for example, KotG Sol if you do not have the KotG origin).
- You can now use Tab and Ctrl-Tab on the Starbase tab to advance to the next or previous owned Starbase. (This advances through upgraded Starbases, skipping Outposts.)
- It is now possible to queue the return order. Useful when issuing commands for the logistic ship and then you want it to return to the arkship to drop off the stockpile.
- Added a slider to set the amount of randomized nomadic empires that is spawned during galaxy generation.
- When building megastructures that are meant to be located outside of the gravity well, the eligible space will be highlighted in green instead of marking ineligible space in red.
- the kill\_country console command now accepts an optional ID parameter
- Choosing a Megastructure from the fleet order button moves the camera to the constructor's system
- Habitats and Ringworlds now explicitly state that they have artificial climates.
- Colonize button on planets will now be disabled ( with a tooltip explaining the reason ) if there is already a scheduled colonization action for that planet. Previously players would still get blocked, but it took more steps to realize that you have already ordered a colonization ship.
- Added message for mission completion.
- Orders to construct megastructures will no longer be automatically canceled by issuing some other order. Player will need to explicitly click cancel orders button to avoid unintended cancellation and loss of progress.
- Fleets are now willing to fight further from the center of the system. Especially noticeable if fighting stationary targets at the edge of the system.
- Fleets that return to or are built at a Juggernaut or Arkship now automatically follow it.
- The Megastructures UI now shows the top 10 recommended systems for Arc Furnaces, Dyson Swarms, and Habitats when hovering over each megastructure type.
### Balance
- Orbital Rings can now be dismantled.
- Abandon colony cost decreased from 200 to 50 influence.
- Planet designation bonuses have been noticeably increased across the board. (10% -> 15%, 5% -> 10%)
- Some key technologies related to Ascension Paths will now have higher chances to appear if you're on that Path.
- Added Interlink faction for Democratic Interlink cyborg pops
- Void Dweller empires can now be selected as Advanced Start empires.
- Updated Orbital Ring armor values.
- Merged the Titan Assembly Yards and Colossal Assembly Yards starbase buildings into a single Capital Assembly Yards building. Unlocks with any capital ship technology, costs 1250 alloys / 25 energy upkeep, and grants +2 Shipyard Capacity.
- All species trait slave\_cost resources changed from energy to trade.
- Updated the spawning conditions for mining and research deposits in galaxy generation.
- Added a Fallen Empire Strength galaxy setup slider (0.25x to 5.0x); Fallen and Awakened Empire fleets now scale with it and with difficulty, gain rare titans and colossi, and Awakened Empire fleet count now reacts to the strongest empire in the galaxy.
- The Civil Exclusion agenda now also grants Slave Workforce as part of the finisher effect.
- The Black Hole Observatory has been replaced with the Stellar Observatory. This can be built in all star systems, but the output depends on the system star type.
- Branch office influence cost is now capped to 1000.
- The energy cost to establish a branch office has been converted to trade. This cost no longer scales with distance.
- Having Low Economic Intel on an Empire now gives you visibility on deposits in the empire's space.
- Intel on Systems no longer gives Intel on Colonies.
- The Expel Corporation War Goal now provides you with trade instead of energy for each branch office destroyed.
- Astrometeorology civics now give +50% Stellar Observatory output.
- Scientists can now obtain the Engineer trait.
- Commanders can now obtain the Roamer trait.
 - The Roamer trait now provides +10% Sublight Speed as a base effect, +10% Survey Speed for Scientists, and +5 Evasion for Commanders.
- Grand Archives can now be built around non-habitable planets.
- 3
- Commander traits that grant resources when ships are killed (Material Liberator, Crusader, Shipbreaker, Plunderer) now have larger rewards and scale by the destroyed ship's used naval capacity instead of a flat per-kill amount.
### UI
- Situation Log UI improvements, including categorization of entries and new interface looks
- Starbase module and building tooltips now show equipped component stats
- Ship details panel now shows full weapon and strike craft stats in component slot tooltips
- Expansion planner sort buttons now display district type names instead of resource names.
- Fixed too large leader tooltip hitbox in Paragon recruitment and conversation event windows.
- Build queue tooltips for Shipyards now show ship class icon and design name
- Megastructure UI overhaul and art pass
- Fixed misleading tooltip for outpost influence cost when it is capped.
- Hid leaders from Combat UI
- The Planet View UI now shows districts that are being built as part of the overview where the built, unused and blocker ones are to give a more accurate overview of the situation
- Inactive triggered Auras will now be hidden from the component tooltip of the shipview
- Rename and move some steps in the Empire Creation menu
- Add a scrollbar to Empire Creator's planet class description
- Transport fleets docked at a starbase without a docked ship upkeep modifier no longer show a "Ready to land troops" tooltip.
- "Research Projects in System" in right-click menu for construction ships is now shown if multiple construction ships are selected.
- Renamed "Civilian Ships" to "Utility Ships"
- Policy groups that have been unlocked but not yet initialized are no longer shown in the policies view.
- Tooltips can now update their text while locked in position.
- Removed the "Auto Track Log Entries" button from the event window (mods may re-enable it).
- Improved concept tooltips for starbase building and module unlocks.
### AI
- AI now treats unity as a real production target across all three plan stages, research can scale 40% higher in advanced (2500 -> 3500 cap), and endgame alloys drop from a 2300 ceiling to 1300 so that the trillions-of-research endgame research numbers can actually outcompete alloys for build slots/pops.
- The AI now steers building construction toward building sets that match each planet's designation for tighter, better-specialized worlds.
- The "underdeveloped planet limit" that was supposed to prevent AI overextension is more effective. Instead of only applying in the first 15 years and then only against bad planets, it now softly discourages colonization of any world once the empire already has too many undeveloped colonies.
- Empires that are still small will now expand more aggressively, so they more reliably claim their homeworld's guaranteed habitables and nearby good worlds before settling into build-up mode.
- AI resettlement now moves pops from overpopulated worlds to underpopulated ones regardless of how those planets got that way, rather than only emptying out worlds with terrible habitability. New colonies should grow faster and veteran worlds should stagnate less.
- On well-developed planets (2500+ pops), the AI is now more likely to round out its rural districts so it unlocks the building slots they provide. It still won't waste slots on a district whose specialization zones aren't available yet, so early-game behavior is unchanged.
- Fixed an issue where optional subplans (like pop count and strategic resource targets) were still required to complete a plan, which stalled the AI on one economic tier for long periods; they now behave as true stretch goals
- Added a new intermediate economic plan between the basic and advanced tiers, so AI empires experience a smaller jump in expected income (energy, minerals, alloys, research, etc.) as they graduate out of the early game.
- Fixed a bug where the AI's consumer goods scaling production check looked at the food stockpile instead of the consumer goods stockpile, sometimes causing the AI to over-build or under-build CG production.
- The AI now proactively tears down and rebuilds urban zones that don't match a planet's designation - for example, a col\_foundry world will swap out a generic zone\_industrial for zone\_foundry to double-specialize into its designation. Swaps apply a per-building penalty for each existing building that doesn't carry over through the new zone's included\_building\_sets, require a larger affinity margin when the slot is already specialized to prevent churn between near-equivalent candidates, and must clear a minimum-benefit floor so the construction cost is justified by the economic delta. Planets already rich in matched buildings stay put; planets with mismatched buildings restructure.
- Colony designation affinity (the ai\_building\_set\_affinity on colony types) now biases AI zone selection in addition to building selection. A designation that prefers the "foundry" building set will now also weight foundry-themed zones more heavily during construction planning.
- Nanotech Worlds: Fixed AI empires getting stuck after converting planets to Nanotech Worlds. The AI now prioritizes nanolabs, nanotech cauldrons, and nanite transmuters on pc\_nanotech colonies instead of leaving rural districts unspecialized.
- The AI will now reactively build storage boosting buildings when any tangible resource is above 90% capacity.
- Increased AI weights for taking Ascension Paths. Added Spiritualist and Materialist AI weight synergies for Psionic and Cybernetic Ascension.
- AI empires that have taken the Synthetic Evolution AP will now always be able to take tech\_synthetic\_workers (even if they don't normally use robots).
- AI empires are much more likely to take Ascension Perks and their associated Tradition Trees.
- The AI now sometimes uses buildings that provide a static number of jobs, like Alloy Foundries or Civilian Industries.
- The AI no longer rigs their Hydroponic Farms with explosives, ready to blow in the off chance that their economy starts doing too well.
- Reduced the fleet power upgrade threshold the AI requires before they will upgrade ships from +30% to +10%.
- AI will no longer want to build army types that fail the "allow" trigger on all colonies.
- AI can now build armies that cost resources other than minerals or food.


---

<!-- page: Patch 4.4.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.4.X
 Grand Archive
**Patch 4.4.X** are all patches beginning with 4.4.
## 4.4
*Main article: Patch 4.4*
## 4.4.2
Patch 4.4.2 was released on 2026-06-16[[1]](#cite_note-1) with the checksum *42fe*.
### Balance
- Reduced the rate of the Forever Cruise situation speed on all difficulties.
 - Significantly reduced the amount that the situation increases based on game difficulty. (These are further reduced from last night’s Open Beta release.)
 - Doubled the grace period after completing a crew or passenger contract - it will now pause progress in the passenger satisfaction situation for 24 months.
 - More comprehensive changes will be coming in this weekend's Open Beta for the patch planned for next week.
## 4.4.3
Patch 4.4.3 was released on 2026-06-17[[2]](#cite_note-2) with the checksum *0a3d*.
## 4.4.4
Patch 4.4.4 was released on 2026-06-24[[3]](#cite_note-3) with the checksum *5505*.
### Feature
- The Baol Life Seeding decision can now be enacted on artificial worlds and structures, and grants a unique deposit carrying over some of the bonus of a Gaia world
### Improvement
- AI will now consider abandoning a contract after 20 years have passed since they have accepted it.
- Idle Arkships and Logistic ships will notify the player about having completed the waystation/wayline stockpile collection.
- Added Logistics Hub indicator in the galaxy map.
- Arkship and Logistic harvest and strip mine orders issued on a whole solar system now target higher-value planets first instead of simply the nearest.
- Automated science ships that temporarily run out of reachable tasks now stay automated and resume when new work appears, instead of cancelling automation.
- Arkship random names in empire creation now use namelists for ships, not planets.
- Fleets will continue repairing and upgrading while following the moving arkship within the system.
- Fleets will continue following the arkship after having completed its upgrades.
- Improved the randomization of nomadic empires in galaxy generation, so they no longer take up the bulk of the advanced AI empire slots.
- Following ships will start charging its FTL drive without waiting for the target to complete its hyperlane jump.
- Becoming nomadic now embarks assault armies on the planet instead of destroying them.
### Balance
- Further reduced the effects that higher difficulties have on Forever Cruise progress.
- Deep Sleep civics can no longer be combined with the Synthetic Fertility origin to avoid breaking their starting situation and the identity repository.
- Rebalanced Arkship habitability from species traits.
- Arkship now have an inherent 40% habitability, matching that of habitats.
- Arkship Living Space Module grants +5% habitability in addition to the +1 district slot, but has an Exotic Gas cost and upkeep.
- Reduced the size bonus damage from the Vanguard and Knight Paladin subclasses.
- Adjusted the starting conditions of Forever Cruise and upkeep of Passengers to not start you in massive deficits. Generally speaking, there are now fewer Specialist Crew jobs present and Passengers (except for Bio-Trophy Passengers) have reduced Consumer Goods upkeep.
- Made the Forever Cruise center situation stage longer
- Added a Passenger Satisfaction penalty for abandoning Forever Cruise contracts
- The Doomsday modifier you get for successfully embarking now grants +60% habitability
- Increased offspring ship limits.
- Nomad strategic-resource harvesting reworked. Researching a resource's mining technology now grants a +50% harvesting yield for that resource (Volatile Motes, Exotic Gases, Rare Crystals, Living Metal), replacing the previous penalty for lacking the technology. This means that the bonus from the technology now applies to resources inherent to the planet class instead of only those from deposits.
- Tribute Vault and Pirate Hideout waystation modules now add their resources to the waystation's stockpile instead of silently adding them to the empire stockpile.
### AI
- AI will no longer accept unreachable contracts and will abandon contracts that become unreachable.
- Fixed AI empires not properly using Deep Sleep mechanics.
- Fixed nomadic AI empires not merging their armies into a single transport fleet.
- Fixed AI not selecting hostile, domineering, threatened or imperious attitudes if either country is nomadic.
- Fixed AI counting their existing armies twice when calculating how many armies to build.
### UI/UX
- Eager Explorers, Privatized Exploration, Stargazers, and Exploration Protocols are now marked as a Challenging Civic on the empire creation screen.
- Ship automation buttons are now disabled, with an explanatory tooltip, for ships that cannot use Hyperlane travel.
- The diplomacy window dynamically resizes width as you move between options
- Selection box remains in the correct section after building a System or Spinal Mount
- Improved concept tooltips for starbase building and module unlocks.
- Fix waystation stockpile max capacity rounded to thousands
- Removed a duplicate Ascension Perks header in the perk picker.
- The starbase module list now keeps its scroll position when advancing through slots.
- Fixed the Situation Log selection jumping back to the first entry when scrolling.
- Fixed the position of the remove-contract button.
- Waystation UI now shows income to two decimal places.
- Waystations that are collecting excessive resources now have more room to display their icons in the system map.
### Audio
- Stellaris Complete Soundtrack updated with Nomads tracks and album artwork.
- Correct sound now plays when arkships are attacked.
## 4.4.5
Patch 4.4.5 was released on 2026-07-07[[4]](#cite_note-4) with the checksum *2f57*.
### Feature
- Added a Resource Abundance slider in galaxy settings.
 - This slider ranges from “Scarce” to x5 in 0.25 increments, where x1 is approximately the resource abundance of v4.3 and x5 is essentially 4.4’s “resources everywhere”.
 - The default is x2. We do recognize that this is a little confusing, but it gives you more control of getting it where you want.
- Added Waystation Voidlure modules
- Added Arkship Voidlure Array module that allows you to right-click on a system to lure space fauna.
- Fleet automation menus now offer per-action options.
 - Nomad Arkships and Logistic Ships can fine-tune Harvest, Strip Mine, and Deep Scan automation, including whether to Harvest unsurveyed, depositless, waystation, friendly, or hostile-owned worlds, and whether to rescan when Deep Scanning.
 - Fleet automation settings can be saved as the default for a ship type and applied to all ships of that type at once, and each fleet remembers the settings it was last given.
 - Construction Automation now has options for Mining Stations, Research Stations, Observation Posts and Special Projects.
 - Added the Explore automation order to Arkships. Note: Arkships with the Explore order will attempt to navigate to Points of Interest if possible.
### Improvement
- Space Fauna now disable waystations instead of destroying them. They will be re-enabled once the fauna leaves or is destroyed.
- Added a fallback event for the CFL if the tournament goes on for more than 3 years, this will ensure that you don't end up with fleets that can never repair
- Details map mode now toggles between 3 states: Normal -> Detailed -> Hidden -> Normal.
- Clarified the map mode tooltips.
- Logistic Ship automation now defaults to on for Harvest Resources and off for Waystation collection.
- The game will now recalculate species rights on loading a save game.
- Upgrading fleet will reissue upgrade order if one got interrupted because of the mobile starbase jumping away to another system.
- Hive Mind Forever Cruise empires with machine passengers can research machine assembly technologies to upgrade their passengers
- Regular Forever Cruise empires with machine passengers start with the Robot Assembly Plants building
- Completed Archaeological Sites and Astral Rifts will now be hidden in a non detailed galaxy map mode.
- Added new event options to the Forever Cruise situation stage events, allowing players to accept temporary economic penalties to affect the situation's direction.
### Balance
- Operational Reserves Changes:
 - Operational Reserves now track Energy and Minerals 1:1 (previously 3:1).
 - Maximum Operational Reserves now scale with the number and tier of owned Arkships (base 15,000, plus 5,000 / 7,500 / 10,000 per Tier I / II / III Arkship) instead of a fixed cap.
 - Civilian Arkships grant an additional 2,500 Operational Reserve capacity per Tier.
 - Resource Silos, Fallen Empire Resource Silos, Arkship Resource Silos, and Waystation Logistics Silos now raise a Nomadic empire's maximum Operational Reserves.
 - Added a Critical stage to the Operational Reserves track with severe research, Unity, and Alloy penalties; the Festival, Conserve, and Burn approaches now gate on reserve stage rather than fixed thresholds.
 - The Critical Operational Reserves stage now also penalizes the populations the reserves sustain: Lithoid pops lose Happiness, pop growth, and Job Efficiency, and Mechanical and Machine pops lose Job Efficiency.
- Wanderlust now gives some of its bonuses immediately, and the second half after completing 4 categories, not all of them. Category bonuses and progression remain unchanged.
- Rewards from the Arkship Readiness Checklist now last 20 years.
- Rebalanced the Ranger Paladin trait.
- Reduced the opinion penalties empires hold against Nomadic Empires for strip-mining, reprocessing planets, and Exodus Jumps, and made these penalties decay more quickly.
- Nomadic Primal Calling now starts with a Voidlure Array equipped on the Arkship
- Removed the nomadic tradition swap for Domestication tradition finisher
- Rebalanced the Passenger Satisfaction situation for Forever Cruise to allow staying in the middle stage longer
- The Champion's forge now waits 20 years before firing instead of 10, this should give the galaxy a bit longer to find each other before all getting introduced at the tournament.
- Star Seeker Celebrations now provide +100% all Job Efficiency, +100% Resources from Jobs, +100% Pop Growth Speed, and -75% Diplomatic Weight from Economy.
- Arkship District Specializations that increase weapon damage (Laser Capacitors, Flight Decks, Ammunition Lines, or Missile Silos) now also add +0.15 strategic resource upkeep to Soldiers.
- Species with Mutagenic Habitability living on Arkships will now gain 50% habitability (like Regular Arkship Habitability and Habitat Auto-modded habitability) instead of 30%
- Rogue Servitor Forever Cruise Passengers now provide an additional +1% Complex Drone Job Efficiency on top of the base Gestalt bonus.
### AI
- Fixed AI being disabled after a resync in MP.
- The AI will now once again assign leaders to sector capitals as well as newly built arkships.
- Fixed AI not handling events if they don't have an idle science ship with a leader.
### UI/UX​
- The Operational Reserves situation now shows its capacity breakdown and stored/total readout in the Situation Log instead of an empty Finisher Effects panel.
- The Operational Reserves topbar tooltip now shows a predicted monthly change with per-resource Energy and Minerals contributions, each with a resource icon and coloured +/- value, and a Hold-ALT hint to expand the produced/consumed breakdown.
- When enabling nomads in empire creation, the civilian arkship is now selected by default.
- Arkships no longer show false clearable-blocker icons in the outliner.
- Fixed incorrect Arkship button texts in the planet view.
- Anomaly window now also shows the name of the anomaly
- Fixed a target visibility bug when switching between situation log entries.
- Fix Remove Contract button hover hitbox in Situation Log
- Science Ships, Construction Ships, and Nomad fleets now share one automation settings window, with options nested under each action in a scrollable list.
- The automation settings window now groups actions into collapsible categories, with Survey nested under Exploration so you can automate exploring with or without surveying, and adds a Reset button that restores a fleet's default automation settings.
- In species trait tooltips in empire creation, the portrait requirements are now listed in the correct order.
- Fixed too large hitboxes for overclocking buttons.
## 4.4.6
Patch 4.4.6 was released on 2026-07-08[[5]](#cite_note-5) with the checksum *fdde*.


---

<!-- page: Patch 4.5 | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.5
 Grand Archive
**Patch 4.5**, aka "Cygnus", was released on 2026-09-22[[1]](#cite_note-1) with the checksum *8697*.
## Feature
- Pop groups are no longer divided by Ethics or Factions, instead each pop group will have a given percentage that belongs to each faction or ethic as appropriate. This means that:
 - THIS IS A BREAKING CHANGE AND WILL NOT PRESERVE SAVE GAME COMPATIBILITY.
 - Ethics and factions are now shown on the pop group entries in the planetary management UI, with tooltips showing the attraction to ethics and factions. Verbose tooltips are enabled by holding Alt, to show a breakdown of all modifiers for these attractions.
 - Pops shift ethics and factions more frequently
 - Pop group faction conversion happens more frequently
 - Ethic attraction now impacts faction growth
 - Simplify factions randomization logic
 - Updated Cyberization policies to account for the changes to pop groups and ethics. The Limited Cybernetic species trait has been removed, instead if the Limited Cyberization policy is in effect, Cybernetic Spiritualist pops do not benefit from Cybernetic Job Efficiency. The Limited Cyborg leader trait still functions as previously. This will also decrease the Approval penalty from regular spiritualist factions from the demand The Flesh is Strong.
- Unlocked Knights of the Toxic God for nomads
- Added policies to provide better control over the auto-designer for both players and AI:
 - Added a Fleet Doctrine policy with six doctrines that determine the tactical roles each ship class is designed to fill, affecting automated ship designs and ship-designer auto-complete.
 - Added Weapon Preference and Defense Preference policies that steer automated ship designs and technology research.
 - Added Starbase Weapon Preference and Starbase Defense Preference policies so station loadouts can diverge from the fleet.
- Federations can now enact laws to grant members free, automatic Commercial Pacts (and, with the Nomads DLC, Wayline Pacts) or Research Agreements. Each law is unavailable to the federation type that already grants the benefit through its perk (Trade League / Research Cooperative).
 - Trade League federations now provide free, automatic Commercial Pacts between all member empires.
 - Trade League federations now also provide free, automatic Wayline Pacts between all members. (Requires Nomads)
- Fleet automation menus now offer per-action options. Nomad Arkships and Logistic Ships can fine-tune Harvest, Strip Mine, and Deep Scan automation, including whether to target unsurveyed, depositless, waystation, friendly, or hostile-owned worlds, and whether to rescan.
 - Fleet automation settings can be saved as the default for a ship type and applied to all ships of that type at once, and each fleet remembers the settings it was last given.
- Cosmogenesis is now available for Nomads
- Added a nomad compatible version of Storm Chasers
 - Storm Attraction is now fully functional for mobile arkships
- Empires now have more control over their colors:
 - Added a toggle and selectors in empire creation so you can select your map border and fill colours independently of your flag color.
 - Ship Color can now be selected independently from flag colors in Empire Creation.
 - Color swatches in the species creator's flag editor and ship-set selector now show the name of the selected color on hover.
- Flag emblems are now correctly centered within the Empire's Flag hexagon frame
## Improvement
- Regular Empires can now cancel accepted contracts after 20 years, with a notification sent to the operator.
- The Dyson Swarm "best systems" list will now always show a variety of systems with different resources, so if you have a dozen physics deposits, they won't hide all of your energy systems. All "best systems" finders now show up to 12 systems.
- Added new event options to the Forever Cruise situation stage events, allowing players to accept temporary economic penalties to affect the situation's direction.
- Starbase, Orbital Ring, and Waystation weapon modules are now weapon-type-specific (lasers, mass drivers, swarmer missiles, particle launchers, psionic torpedoes, scourge missiles, and several strike-craft hangars), each gated by the matching weapon technology and automatically upgrading to your latest tier.
- The Starbase Weapon Preference policy now includes Explosive and Strike Craft options, and automated station designs build the weapon modules matching the chosen preference.
- Nomad empires can now benefit from the Composer of Strands, Whisperers in the Void, and End of the Cycle Greatest Patron accords, with Arkship-appropriate rewards.
- Adaptive Evolution approach effect will be displayed as an active situation effect instead of just in the tooltip over the approach selection button.
- Overall pass to faction and ethic attractions, improving behaviors for small pop groups and concurrent factions
- Promoting or suppressing a faction has an impact on its attraction
- Factions with the same ethics can be promoted and suppressed separately
- When the Shroud consumes a world, the Zro deposit left behind scales with the population lost.
## Balance
- Strike craft and missile defensive modifiers now also affect strike craft and missiles launched from starbases and defense platforms.
- Hive minds which encounter genetic defects during cyberization can now choose a cyberisation policy.
- Scientific Arkships now have +5% Deep Scanning Success Chance per Tier
- Your Trade Policy now converts the trade value gained from Commercial Pacts and Branch Offices, just like the rest of your trade value (previously this trade was not run through your policy).
- The "The Collective Self" technology now grants +1 Envoy.
- The "Federation Code" technology now reduces Diplomacy influence upkeep by 25%.
- Increased base knights upkeep by .15 alloys and .15 consumer goods
- Increased soldier alloy upkeep for arkship military zones by 0.1
- Rogue Servitor Forever Cruise Passengers now provide an additional +1% Complex Drone Job Efficiency on top of the base Gestalt bonus.
- Consecrate World changes:
 - Consecrate World can now be declared on a curated set of worlds tied to your empire's origin and traits (such as Gaia and relic worlds, and origin-specific worlds like toxic, shrouded, rift, or arc-furnace worlds).
 - Reworked the Consecrated Worlds reward — consecrating worlds now grants a deterministic, empire-wide bonus to Unity, Amenities, and Spiritualist Ethics Attraction that scales with the number of Consecrated Worlds (+10% / +20% / +40% at 1 / 2 / 3), replacing the previous randomized per-world outcome.
- The Paladin Ship now has a dedicated combat computer with Line tactics, giving it proper combat positioning while staying directable in combat, instead of ignoring attackers and holding position.
- The Stellar Cannon is now a Tier 3 tech, and requires Wormhole Stabilization and UV Lasers.
- The Cradle of Souls maximum-intensity aura surge has been reworked. It no longer builds defence platforms; instead every empire with systems in the aura gains Trust and a chance at a Favor, subjects gain Loyalty, Federation members gain Cohesion, and the patron's own colonies gain a crime or deviancy reducing "Cradle's Serenity". The passive starbase fire-rate bonus is removed.
- The Instrument and Cradle Chosen psionic leader traits now grant applicable bonuses to Gestalt and Nomad empires instead of slave-workforce, faction, and friendly-territory bonuses they could not use.
- All ships and cloned space fauna that have a mineral cost can no longer be built if your Operational Reserves are critical
- The Synthetic Awareness luminary trait now grants +15% Job Efficiency for Mechanical and Machine Pops instead of +25% Resources from Jobs.
- Each faction now gains attraction in empires holding the secondary ethic it is associated with
- Pops no longer favor their current faction when evaluating which faction to join
- Pops of another species can now join the Supremacists, at a reduced attraction
- A faction losing its potential members is now destroyed after a delay instead of immediately
- Progressive, Prosperity and Totalitarian attraction now depends on citizenship rights instead of the Pop's species
- The Dimensional Manipulator now grants a fixed number of 5 districts instead of a 33%
- Pop Growth from Hedonists now requires the Colony to have free Housing and Amenities, and is lost entirely while the empire has a Consumer Goods deficit.
- Hedonists now produce Unity and consume a small amount of Consumer Goods regardless of their Living Standard, where previously the Unity came only from Decadent Lifestyle.
- Pleasure Seekers empires now begin with a Civilian Industries building instead of Holo-Theatres.
- Offspring bio-ships now use the same Naval Capacity as the bio-ships they are grown from.
- The Calling of Arms now asks for a total Naval Capacity in line with current ship sizes, rather than a target reachable with a handful of Corvettes.
- Autocannons, Disruptors and other short-ranged weapons are no longer equippable on Starbases, Orbital Rings or Deep Space Citadels.
- Trade deposits now increase the resources gained from harvesting a planet.
- Deep Scanning is less likely to uncover Minor Artifacts if Minor Artifacts have already been found in the system. Shoutout to Composer of Strands for abusing this.
- Reduced the arkship harvesting and action modifiers provided by harvester jobs.
- Reduced the weapon damage each Ordnance Engineering weapon zone grants per soldier job from 5% to 1%.
- Cybernetic pops now gain 10% Job Efficiency. (This should restore them to a previous level of efficiency that was originally caused by a bug that was fixed. On review, we have decided to grant them the previously unintended bonus, but now on purpose.) The Limited Cyberization penalty for hive drones doubles to match.
- The Cybernetic Luminary leader experience penalty is reduced from 25% to 10%.
- Pops ethics change is accelerated, by increasing a lot the frequency of change and marginally diminishing the size of the changes.
- Pops faction fill is much slower by default, the ethic attraction factor increased to give agency over that and allow for faster change
- Pops now leave a faction as soon as it becomes invalid or exceeds its eligible Pops, instead of waiting for the monthly update
- Biomorphosis now takes about half as long to complete, bringing it in line with the other ascension paths.
- *Champions Forge Live will now spawn after the Galactic Community has been formed to ensure communications do not spread too quickly*
- *Biological ships are no longer affected by energy deficits.*
- *Biological ships are now affected by food deficits.*
## AI
- AI empires adopt a fleet doctrine and weapon/defense preferences matching their personality.
- Auto-generated ship designs are now fully regenerated the day after a new technology is researched, allowing them to adopt newly unlocked weapons and switch weapon families.
- AI empires research weapon technologies matching their preferred weapon type more eagerly.
- AI empires research armor or shield technologies in line with their defensive preference.
- Sneak-attacker empires are more likely to research cloaking technology.
- The AI no longer selects battleship, ember, or Stinger XL sections before it has a usable XL weapon.
- The Stinger artillery section is no longer unconditionally preferred over its line section.
- AI empires now fit psionic shields when they can afford the zro, instead of always avoiding them.
- A shortage of one rare or strategic resource no longer blocks the AI from using weapons and components that rely on other rare resources.
- AI empires with stealth fleet doctrines now correctly install cloaking devices on auto-designed ships.
- Psionic shields are no longer equipped on stealth ships that lack psionic cloaking.
- Fixed AI not handling events if they don't have an idle science ship with a leader.
- Fixed AI not declaring war if their naval capacity is too high.
- AI empires will no longer fire the Stellar Cannon into the territory of empires they are at peace with (unless recently insulted), and will now prioritize static targets like upgraded starbases and defense platforms when at war.
- Fleet composition is now driven by the empire's active fleet doctrine and weapon preference, replacing the previous fixed personality- and civic-based ship ratios.
- Crisis and ascension hulls are now favored in fleet composition once unlocked.
- Nomad AI no longer builds a redundant Logistics Hub on nearly every Waystation. The build check now looks at the whole connected wayline network for remote collection instead of only directly neighboring systems, so the AI builds at most one hub per network and stops paying stacked upkeep for hubs that did nothing.
- The AI will no longer spam unspecialized districts. The first district of a type is never penalized, and it will consider all available district specializations in case they dramatically change the production of the district. This was most visible on Nomadic Arkships, where Habitation Districts cost Alloys but provided only Housing until specialized - but it spent all of its Alloys on Habitation Districts and could no longer afford the Specialization that would make it beneficial.
- Housing, amenity and crime needs no longer outweigh every production candidate for the AI.
- AI colonies now aim for a small Housing and Amenity surplus instead of trying to break exactly even.
- The AI will build pop growth buildings on a colony regardless of how much spare Housing it has, since automigration will move the pops somewhere useful.
- The AI will no longer hoard Unity if it can afford a new Tradition.
- Nomad AI now recognizes the strategic resources it gathers through harvesting. Previously it assumed it had no income of these resources and refused to build most military and advanced Arkship districts and buildings. It will now build them when its strategic resources stockpile can sustain the upkeep, and hold off when stockpiles run low.
- Improved Nomad AI Waystation placement. It now steers its network toward high value destinations such as inhabited worlds, resource rich systems and gateways, and favors extending long connected lines instead of scattering disconnected stubs. It also develops the Waystations it already owns before founding new low value ones, while still grabbing genuinely high value systems before rivals can.
- Nomad AI now builds new Arkships and upgrades them. Arkship construction was being starved of the single per week megastructure build slot by Waystation construction and now has its own slot. Tier upgrades were never triggered for mobile Arkships and now fire once the enabling technology is researched, spending the resources the AI budget already reserved for them.
- Nomad AI now develops secondary Arkship districts such as Reactor Arrays and Ordnance instead of building almost only Habitation Districts.
- Nomad AI no longer locks Influence and Alloys into the Arkship construction budget after it has built its full complement of Arkships, so the reservation releases at the cap instead of permanently starving the empire's Influence for decisions.
- Nomad AI now correctly saves for Arkship tier upgrades and the Exodus Jump module. These reservations never applied, which was preventing the AI from upgrading its Arkships even with a large Alloy surplus. It also no longer sets aside for the tier 2 and tier 3 upgrade at the same time, since it can only buy one of them. The Exodus Jump reservation is now made only when the empire has the technology and owns an Arkship with a free spinal mount slot, and is released once the module can no longer be built.
- Nomadic AI empires will no longer excavate Archaeological Sites in player owned space, even if you have a Research Agreement. (Note: If they were excavating a site before you claim the system, they will not abort the excavation. They were there first.) This does not prevent player Nomads with a Research Agreement or Archivism traditions from doing so.
- The AI will no longer upgrade and destroy Gene Clinics in a loop because that specific Gene Clinic is increasing stability and amenities to the point where they think they no longer need it.
- Nomad AI empires now upgrade an Arkship they already own before building another one. Previously they saved for a new Arkship while an upgrade they could afford went unbought.
- Nomad AI empires now set aside resources for the districts and buildings of every Arkship they own, instead of budgeting as though they had one.
- Nomad AI empires no longer stall their economic plan because they hold energy and minerals as Operational Reserves rather than as a stockpile.
- Fixed the alloy production hint for tier 2 Coordinated Fulfillment Centers being lower than intended.
- Automatically generated defense platform designs no longer use autocannons, disruptors, psionic disruptors or mining lasers. Unlike the corresponding change to starbases, these can still be manually equipped in the ship designer.
- Joining and Leaving War changes:
 - AI empires are considerably less willing to join ongoing wars. They now weigh the size of the war, whether they are already fighting other wars, whether they have any quarrel with the opposing war leader, and how they feel about the empire that is asking.
 - When deciding whether or not to join a war, an empire's opinion of each side is now averaged across that side rather than summed, so a war is no longer more tempting to join just because there are many empires in it.
 - Bribing a reluctant empire into a war costs substantially more, and each reason they would rather stay out raises the price further. Empires are more easily talked into defending than into attacking.
 - AI empires no longer offer to join wars they do not actually want to fight.
 - Coalitions against a galactic crisis are unaffected by the new reluctance, and still form as readily as before.
- AI Empires now choose megastructure overclock modes based on designer supplied weights.
- AI economic plans no longer consider themselves complete based on scaling-only resource targets that were never actually counted, which could leave an empire stalled on an early economic tier indefinitely.
- AI empires are less likely to leave Urban Expansion districts on Urban World colonies and now prefer specializing them into Commercial Nexus instead.
- AI empires no longer construct the Institute, Supercomputer, or advanced production center buildings on colonies without a matching research or industrial district.
- AI should no longer build superfluous colony ships
- AI empires can no longer end up with no economic plan at all. An empire that outgrows every plan now keeps the last one, instead of stopping construction entirely.
- AI empires no longer pour everything into one resource while a different resource holds their economic plan back.
- Bioship empires now have a food target at every stage of their economic plan, so they keep growing food production through the mid-game, similar to how regular empires have an ever-growing thirst for alloys.
- AI empires now settle on a small surplus above each income target, instead of dipping in and out of deficit around it. They also act on a mineral or energy shortage while they still have a stockpile to recover with, and buy a resource on the market before it runs out rather than after.
- AI empires no longer overbuild Strongholds and starve themselves of the alloys they need to fill their fleet capacity. Naval capacity is now weighed against everything else they could build, and against how much capacity a building actually provides.
- AI empires now regularly revisit a colony's designation as it develops, so a world that has specialized towards research becomes a Research World instead of keeping the designation it was given early on.
## UI/UX
- Waystations now show the amount of resources collected every month.
- Improved Waystation stockpile tooltips.
- Overlapping list boxes are now properly centered
- Policies are now grouped into collapsible categories (Military, Diplomacy, Economy, Research, Society), with a traffic-light header on each category indicating whether all, some, or none of its policies can currently be changed.
 - Added a button to collapse or expand all policy categories at once.
 - Military policies can now be reviewed and changed from the Fleet Manager, and research policies from the Technology view.
- Science Ships, Construction Ships, and Nomad fleets now share one automation settings window, with options nested under each action in a scrollable list.
 - The automation settings window now groups actions into collapsible categories, and adds a Reset button that restores a fleet's default automation settings.
- Hints nomad players that they can excavate owned dig sites if they have the Frontier Archaeology tradition
- Building slots are highlighted when they are selected
- Fixed too large hitboxes for overclocking buttons.
- In species trait tooltips in empire creation, the portrait requirements are now listed in the correct order.
- Fixed the Open Orbital Ring button being hardcoded in planet\_view.gui
- Notification Icons fix, general centralization
- Fixed Contract notification toasts (accepted, completed, abandoned, failed) showing a redundant empire name and a stray line break in their titles.
- Fixed the Technologist faction's "AI Allowed" demand description being cut off; it now reads as a complete sentence.
- Pop group entries now display every faction of the empire, graying out the ones the group cannot join
- New faction tooltips explaining membership, attraction, join conditions and why a Pop Group cannot join
- Clarified the ethic and faction membership recap wording
- Reorder guiding ethic tooltip to always display the secondary ethic after
- Subject agreement terms no longer show empty category headers.
- Fixed the Decisions tooltip on the planet view.
- The fleet upgrade icon is no longer hidden in fleet summary entries when many fleets are listed.
- Volcanic Planets now showcase correct sky assets
- The Outliner now has options to group Arkship components together or break them out separately into Arkship Colonies, Arkship Controls, and Arkship Fleets.
- The Empire Timeline background now changes to match your empire's current focus.
- Origin entries on the Empire Timeline now show your empire's origin icon, at every zoom level.
- The empire origin's name now also appears at the medium zoom level.
- The empire origin on the timeline now shrinks to the smallest zoom level like other entries.
- Fixed a dotted line that wasn't showing at one of the timeline zoom levels.
- Added missing authority tooltip in several UIs.
- Fixed missing tooltip for ethic icon in some leader portraits.
- Gestalt nodes no longer carry a separate name, and are renamed by their title alone.
- Trade actions with a negotiated value now show that value on the offer and on the ongoing deal, and a trade action that cannot currently be offered stays visible with an explanation instead of disappearing.
- The trade acceptance breakdown now lists a trade agreement even when it comes to zero, and names the reasons behind any acceptance bonus.
- Further polish on the policy pop ups in the Research and Fleet Management UIs
- We now notify you when another empire joins or leaves a war you are fighting in, including which side they joined. Clicking the notification opens the war overview.
- Megastructure effects are now grouped and labelled by what they apply to, separating empire wide effects from effects on the solar system and on the megastructure itself.
- Fixed layout issues in the Form Federation and Change Federation Type windows.
- Factions now display their average attraction and its breakdown in their size tooltip
- Faction and ethic entries now show their monthly supporter change, with a per colony breakdown
- Reworked the empire ethics header and tooltips to match the faction ones
- New icons for faction approval, support, supporters and attraction, and new ethics modifier icons
- Improved hitboxes for the factions tab entries
- Downgrading a starbase now asks for confirmation first.
- Fixed the supporters icon overlapping the size value in the Factions view.
- Enforced Nemma Slavery Planet Modifier now shows correct icon
- Ban Buttons on MP now have bespoke icons
- The contract offer and contract completion windows now use the same reward heading.
## Audio
- Portrait/Paragon remastering - consistent well-balanced volume, all stereo, consistent reverb, minor quality issues fixed.
- Events - Volume made consistent and well-balanced.
- Archaeology / Special Events - Volume made consistent and well-balanced.
- Advisors - Volume made consistent and well-balanced.
- Audio credits updated from First Contact through Nomads.
- Replaced 16 missing Machine Age portrait and Galactic Paragons voice files and corrected their volume.


---

<!-- page: Patch 4.5.X | wiki version tag:  | potentially outdated:  | DLC: none listed -->
# Patch 4.5.X
 Grand Archive
**Patch 4.5.X** are all patches beginning with 4.5.
## 4.5
*Main article: Patch 4.5*
## 4.5.1
Patch 4.5.1 was released on 2026-09-24[[1]](#cite_note-1) with the checksum *358e*.
### Balance
- A Synaptic Lathe built by nomads in another empire's system no longer changes ownership to the owner of the Starbase.
 - Note: This is a quality of life balance change. In a future patch we are likely to give the owner of a system with a Synaptic Lathe some means to deal with it.
## 4.5.2
Patch 4.5.2 was released on 2026-10-06[[2]](#cite_note-2) with the checksum *9776*.
### Feature
- Nomadic Knights of the Toxic God who tame or slay the Toxic God can now use their Arkships to Detoxify Toxic Terraforming Candidates into habitable worlds.
- Split the defense platforms into their own weapon/defense preference policies. Removed the starbase strike craft weapon preference policy following this as it was no longer needed.
- Added the Weapon Preferences (Arkships) policy for nomadic empires. It sets the point defense of all Arkships and the Military Arkship Armaments.
- Added the Defense Preferences (Waystations) policy for nomadic empires
- The starting Fleet Doctrine, Weapon Preferences and Defense Preferences policies are now randomized, weighted towards the empire's default preferences
- The Job Efficiency from Specialist Training now displays the correct source in the tooltip.
- Logistic Ships now show Waystations in the Megastructure Build Menu alongside their dedicated Build Waystation Button for consistency with Arkships.
- Renamed the Envoy capacity modifier to be less confusing.
- Fire Cult combination jobs now appear for any empire that meets the same conditions as the base job, such as owning a Citadel of Faith or a Galactic Stock Exchange.
- Without Shadows of the Shroud, forming and advancing a Covenant now tells you what your Telepaths gain.
### Balance
- The Conserve approach for Operational Reserves now gives -50% Specialist Job Efficiency, instead of -50% output for Bureaucrats and Researchers.
- Armor now costs the same energy and alloy upkeep as a shield of the same tier, down from double.
- Maulers are now slightly slower.
- The Franchising Civic can now ignore Opinion, Trust, and Embassy requirements for proposing Subjugation.
- The Pilot Project bonuses now only apply to Cyborg Pops.
- The Pilot Project bonuses now give +15% to Elites, +7.5% to Specialists, +10% to Workers and +5% to all.
- A Cyborg leader who still bears Ritualistic Implants spreads the creed instead. Rulers speed up Council Agendas, councilors raise Spiritualist Ethics Attraction, and governors increase Unity output.
- Fire Cult now grants Job Efficiency to Fire Dancers instead of Unity output, and it scales with the Habitability of each Pop Group rather than the planet average.
- Experiment Engineers produce 1 of each research type instead of 2, with their upkeep halved to match. Crime now raises their Job Efficiency rather than scaling research and upkeep in separate steps.
- For Gestalt empires, the Covenant with the Cradle of Souls now gives Unity from Psionic Pops, instead of a percentage bonus to Telepath Unity.
- Telepaths under the Covenant with the Whisperers in the Void now give 1 of each Research per rank, down from 1.5.
### AI
- Logistic Ships dropoff automation now does a monthly check of how full the ship's stockpile is, instead of using a step function
- The AI now values the Aquatic trait on species that use the Wet Climate Mods planet preference
### UI/UX
- Renamed the weapon and defense preference policies to Weapon Preferences and Defense Preferences, with the Fleets, Starbases, Defense Platforms, Arkships or Waystations they apply to in parentheses, so they appear together
- The Military Policies window opened from the Fleet Manager is now as tall as the Fleet Manager and wider, so the full policy names fit
- The Military Policies and Research Policies windows now sort their policies alphabetically, the same as the Policies view
- Marauder and Fallen Empire Flags are now different to the normal empire flag on Game Setup
- The Fire Cult civic tooltip now lists its job replacements under a single Fire Cult Priesthood entry.
- The Shroud tab no longer opens itself after you breach the Shroud or start as a Shroudwalker Apprentice.
