# Stellaris 4.5.2 Reference Library — Diplomacy, relations/opinion, federations, galactic community, subjects, intelligence, AI personalities

Cleaned copies of Stellaris wiki pages (snapshot fetched 2026-10-18, pinned to game version 4.5.2). Each page begins with an HTML comment giving its wiki version tag and whether it is flagged potentially outdated. Pages tagged below 4.5 may predate the latest patch: cross-check numbers against `01-version-changes-4.0-to-4.5.2` and the `ref-patch-notes` bundle. Tables keep the wiki layout (cells separated by |); icon names may appear as words before values.

Pages in this file: diplomacy, relations, federation, galactic-community, subject-empire, intelligence, ai-personalities


---

<!-- page: Diplomacy | wiki version tag: 4.4 | potentially outdated: true | DLC: none listed -->
# Diplomacy
*For the Diplomacy tradition tree, see Traditions page.*
Diplomacy between plantoids and arthropoids
**Diplomacy** comprises the actions and agreements that empires can take with and against each other. Most diplomatic actions and agreements are mutually beneficial.
Empires with the Pompous Purists civic can send but not receive diplomatic propositions. This includes border access, so whether an empire has borders open or close towards them is decided solely by the Initial Border Status policy. It also means that if two empires have the civic they cannot conduct diplomacy with each other. Overlords can send propositions to subjects with the civic.
## Envoys
 Envoys are minor leaders that can be assigned to perform various diplomatic tasks. Once an envoy is assigned to a task, it cannot be reassigned again for a year. Envoys can be assigned to the following tasks:
- Improve Relations with another empire, which grants +0.25 opinion per month to and from the target empire (up to +150) and removes the embassy requirement for certain diplomatic actions
- Harm Relations with another empire, which grants −0.5 opinion per month to and from the target empire (up to −150) and removes the relation requirement for negative diplomatic actions
- First contact, which establishes communications
- Build a Spy Network, which increases infiltration in another empire over time and allows for operations to be conducted
Each Empire starts with 2 Envoys by default and can gain additional ones in the following ways:
| Available envoys 0 | |
| Source | Effect |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait pawn.pngLeader trait overlay councilor.pngEntourage Entourage III Councilor Trait | +3 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait pawn.pngLeader trait overlay councilor.pngEntourage Entourage II Councilor Trait | +2 |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait spymaster.pngLeader trait overlay councilor.pngShadow Broker Shadow Broker Destiny Trait | +2 |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait master diplomat.pngLeader trait overlay councilor.pngMaster Diplomat Master Diplomat Destiny Trait | +2 |
| The cradle of souls Cradle of Souls Accord of Trust (passive accord) | +2 |
| Fanatic xenophile Fanatic Xenophile ethic | +2 |
| Diplomatic Corps civic | +2 |
| Public Relations Specialists civic | +2 |
| Familiar Face civic | +2 |
| Diplomatic Protocols | +2 |
| Shared Destiny ascension perk | +2 |
| Grand Embassy Complex building | +2 |
| Orbital Embassy Complex orbital ring building | +2 |
| Tech interstellar assembly Interstellar Assembly (Stage IV) | +2 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait pawn.pngLeader trait overlay councilor.pngEntourage Entourage I Councilor Trait | +1 |
| Corporate authority | +1 |
| Corporate authority swap (Transcendent Corporate) | +1 |
| Xenophile ethic | +1 |
| Origins broken shackles Broken Shackles origin | +1 |
| Pompous Purists civic | +1 |
| Secret Societies civic | +1 |
| Influential Cartel civic | +1 |
| Delegated Functions civic | +1 |
| Spyware Directives | +1 |
| Galactic Sovereign / Corporate Sovereign civic | +1 |
| Embassy Complex building | +1 |
| Sanctum of the Whisperers building | +1 |
| The cradle of souls Cradle of Souls Gift of the Cradle empire modifier | +1 |
| Politics tradition tree adopted | +1 |
| Enmity tradition tree finished | +1 |
| The Federation tradition | +1 |
| Universal Compatibility tradition | +1 |
| Double Agents tradition | +1 |
| Autonomous Agents technology | +1 |
| Tech collective self Embodied Dynamism technology | +1 |
| Tech interstellar assembly Interstellar Assembly (Stage II) | +1 |
| Federation perk president envoy Federal Envoys - Federation default Galactic Union president (Level 2) - Federation trade Trade League president (Level 2) - Federation hegemony Hegemony president (Level 2) - Federation military Martial Alliance president (Level 3) - Federation research Research Cooperative president (Level 4) president perk | +1 |
| Diplomatic Grants edict | +1 |
| Bureau of Espionage Individualist Bureau of Espionage Auth hive mind Observation Instinct Auth machine intelligence Covert Analysis Algorithm edict | +1 |
| Origins under one rule Open Society Under One Rule empire modifier | +1 |
| Windswept Planet Reconverted Leader empire modifier | +1 |
| Alien TopographyCompact LivingTech predatory tactics.pngSatisfying InsultsXeno-Aesthetics Society insight technology (each) | +0.5 |
| Atmospheric Orbital MechanicsNew NumbersTech trinary computing.pngTech unusual senses Physics insight technology (each) | +0.25 |
| Tech lost building methods.pngSupreme AlloyTech temple of transportation.pngTech ordered retreat Engineering insight technology (each) | +0.25 |
| Inward Perfection civic | −1 |
| Leader trait bg negative.pngLeader trait unfriendly.pngLeader trait overlay councilor.pngBlunt Blunt Luminary Trait | −1 |
## Trust
| Trust cap source | Trust cap |
| Base | **50** |
| Varies by agreement | **75** or **100** |
| Direct Diplomacy tradition | +50 |
| Universal Compatibility tradition | +50 with Auth machine intelligence |
| Federation default Galactic Union member (level 5) Per Official official assigned to federation | +5 |
| Trust growth modifier source | Trust growth |
| Direct Diplomacy tradition | +33% |
| Federation default Galactic Union member (level 3) Per Official official assigned to federation | +5% |
| Minor artifacts *Management Insights* application | +10% |
| Menu icon edicts *Master's Teachings: Diplomatic Trust* edict | +100% |
Empires which engage in friendly diplomacy build ** trust** over time. Each point of trust adds +1 opinion and +0.5 intel cap. The default trust cap is **50**. Certain diplomatic agreements increase this cap, with only the highest amount applying. Conversely, many diplomatic agreements require a certain amount of trust or relation level to be proposed.
Trust changes monthly based on the current diplomatic relationship between two empires. Most diplomatic agreements have a small amount of trust growth, while rivalry and war quickly decay any trust at −2 per month. If there are no active sources of trust growth, trust decays by −0.25 each month.
Modifiers for trust growth and trust cap can be found in the tables to the right.
## Threat
Empires that conquer or subjugate other empires generate **threat**. This represents other nearby empire's concerns and fears of being conquered next. Each empire has a threat rating at every other empire, and as it increases, the empire gains a stacking negative opinion modifier towards the aggressor empire, while becoming increasingly friendly with a stacking positive opinion modifier towards other empires that isn't also threatening. This makes empires with mutual threat more willing to form an alliance against an aggressive conqueror or crisis.
Threat is generated by:
- Conquest:
 - 2 Conquered a system
 - 4 Conquered an upgraded starbase
 - 8 Conquered a colony
 - ×0.75 if wargoal is Claim
 - ×0.67 if wargoal is Counterattack
- 0.5 Vassalize war victory or status quo with new empire created
- 0.25 Make Tributary or Make Subsidiary war victory or status quo with new empire created
- 0.1 Impose Ideology war victory or status quo with new empire created
- 0.5 Take Galatron war victory
- 0.5 Bring Into Fold war victory
- 0.5 Establish Hegemony war victory
- 0.5 Impounding Assets war victory
- 0.5 Bring Into Fold war victory
- 2 Prethoryn Scourge or Contingency conquered a colony
- 2 Unbidden, Aberrant, Vehement or Synth Queen destroyed a colony
- 1000 Upgraded an Aetherophasic Engine to stage 2
- 10 Destroy a star system by Star-Eater
- 3 Use World Cracker, Global Pacifier, Neutron Sweep, Divine Enforcer, Nanobot Diffuser, Deluge Machine, Toxifier or Devolving Beam on a colony belonging to another empire
- 1 Use World Cracker or Toxifier on a non-colony planet belonging to another empire
Once threat is generated, all empires gain their threat rating towards the threatening empire, with the following factors:
- Multiplied by *Threat concern* factor of AI personalities
- ×0 if same Federation with threatening empire
- ×0.5 if Non-Aggression Pact with threatening empire
- ×0.1 to ×2 from relative power to threatening empire
- ×0 to ×1, x1 - 0.01 per 1 border distance to threatening empire
- ×0.75 to ×1.25, x1 - 0.002 per 1 point of opinion towards threatening empire
Threat decays 0.25 per month, and there are no other ways to lower threat.
## Favors
Favors can only be obtained through events and have two purposes. First, an empire can call upon Favors to add another empire's Diplomatic Weight to theirs (+10% per favor) when voting on Resolutions in the Galactic Community as long as the other empire is not already voting the same way. This does not decrease the other empire's diplomatic weight for the vote. Second, Favors increase the acceptance rate of certain diplomatic agreements or federation laws by +5 for each Favor. An empire can owe another empire up to 10 Favors.
Multiple empires can call upon Favors from the same target empire and one empire can simultaneously call upon Favors from multiple target empires.
## Diplomatic actions and agreements
Diplomatic actions are divided into two types: simple actions, which happen as soon as an empire selects one, and agreements, which require the recipient to agree to it. Many actions have a 10-year cooldown between uses. Human players have 6 months to respond to a diplomatic request before it is automatically declined.
Most diplomatic agreements require a certain level of either trust or relations between the two empires. Additionally, there must be an established embassy or the proposer must have the Diplomatic Networking tradition. Most diplomatic agreements add a minimum intel cap and provide greater details on related types of intelligence.
### Border access
Every empire can have its borders opened or closed towards any other empire it finished a first contact with it. If borders are open the other empire's ships can enter the empire borders. If borders are closed the other empire's ships can enter the empire borders and if the borders are being closed while the other empire's ships are within borders they will all go MIA. If borders are closed towards an empire, it will bring a −25% Opinion penalty. The starting access after a first contact is completed depends on the Initial Border Status policy.
Borders cannot be closed towards empires at Truce with and they cannot be open towards Rivals (in case of both, the Truce takes precedence). Subjects will always have open borders to and from their overlord and fellow subjects. Certain Galactic Community resolutions also force all members to open their borders towards each other. Until first contact is completed borders are always open.
Cloaked ships can enter the borders of empires with closed borders.
### Agreements
Agreements require the recipient empire to agree to it, affect both empires, and can be ended by either empire at any point. If the recipient is an AI empire the UI will show whether the agreement will be accepted or refused although the exact reasons require at least Medium Intel on Diplomacy.
Agreements are only possible between empires that are at peace with each other and neither empire declared the other a Rival. And if an empire is a subject it can only have agreements with empires that aren't its overlord if the terms of agreement do not include Limited Diplomacy.
| Agreement | Effects | Min intel cap | Trust cap | Trust growth | Upkeep | Inward Perfection | Diplomacy federation | Requirements |
| Diplomatic embassy Embassy | - Envoys Envoy action improving relations improve relations 3 time faster - Intel +20 Intel cap from diplomatic sources - Enables most other agreements without other requirements | Intel 0 | Trust cap **50** | Trust growth +0.1 | | Yes | Yes | |
| Diplomacy non aggression pact Non-Aggression Pact | - Empires can't declare war on each other - Breaking the agreement starts a Diplomacy truce Truce - Breaking the agreement gives a decaying −25 Diplomacy opinion Opinion | Intel 20 | Trust cap 75 | Trust growth +0.5 | Influence 0.25 | Yes | No | - Neutral Diplomacy opinion relations or Diplomacy trust 10 trust - Diplomatic embassy Embassy or proposer is Envoy action improving relations Improving Relations - No.pngDiplomacy isprotectorate Protectorate - No.pngOrigins heirs of the khan The Horde |
| Diplomacy commercial pact Commercial Pact | - Both empires gain 10% of the other's Trade value Trade without losing any - Reveals Relative Economical Power if not already known - Gives Intel level high High Intel on colonies and Intel level mid Medium Intel on systems - Breaking the agreement starts a Diplomacy truce Truce - Breaking the agreement gives a decaying −25 Diplomacy opinion Opinion | Intel 20 | Trust cap **50** | Trust growth +0.25 | Influence 0.25 | No | No | - Positive Diplomacy opinion relations or Diplomacy trust 20 trust - Either - Diplomatic embassy Embassy - Proposer has Diplomatic Networking tradition - Proposer has Universal Transactions ascension perk - No.pngOrigins heirs of the khan The Horde |
| Diplomacy research agreement Research Agreement | - +25% Research Speed for technologies researched by the other empire - Reveals Relative Technological Power if not already known - Excavation rewards of Nomad toggle Nomadic empires inside borders are shared - Excavations of Nomad toggle Nomadic empires inside borders cause no penalties - Breaking the agreement gives a decaying −25 Diplomacy opinion Opinion | Intel 30 | Trust cap **50** | Trust growth +0.1 | Influence 0.25 | No | Depends on laws | - Positive Diplomacy opinion relations or Diplomacy trust 20 trust - Diplomatic embassy Embassy or proposer has Diplomatic Networking tradition - No.pngOrigins heirs of the khan The Horde |
| Diplomacy migration pact Migration Treaty | - Pops from either empire can grow or be used in colony ships - Breaking the agreement gives a decaying −15 Diplomacy opinion Opinion | Intel 30 | Trust cap **50** | Trust growth +0.25 | Influence 0.25 | No | Depends on laws | - Positive Diplomacy opinion relations or Diplomacy trust 20 trust - Diplomatic embassy Embassy or proposer has Diplomatic Networking tradition - Neither empire is Gestalt consciousness Gestalt Consciousness or Barbaric Despoilers - Proposer is not Pompous Purists - No.pngOrigins heirs of the khan The Horde |
| Diplomacy defensive pact Defensive Pact | - Empires join each other's defensive wars - Empires gain +20 Diplomacy opinion Opinion with each other - Reveals Relative Fleet Power if not already known - Can only be broken while at peace - Breaking the agreement starts a Diplomacy truce Truce - Breaking the agreement gives a decaying −100 Diplomacy opinion Opinion | Intel 40 | Trust cap 100 | Trust growth +0.75 | Influence 1 | No | No | - Positive Diplomacy opinion relations or Diplomacy trust 20 trust - Diplomatic embassy Embassy or proposer has Diplomatic Networking tradition - Both empires are at peace - No.pngOrigins heirs of the khan The Horde |
| Diplomacy waystation Wayline Pact | - No Diplomacy opinion Opinion penalty from waystations inside borders - If both empires are Nomad toggle Nomadic their waylines will use bonuses together - Gives Intel level high High Intel on systems - Breaking the agreement gives a decaying −15 Diplomacy opinion Opinion | Intel 20 | Trust cap **50** | Trust growth +0.25 | Influence 0.25 | No | Yes | - Nomad toggle Nomadic - Neutral Diplomacy opinion relations or Diplomacy trust 10 trust - Diplomatic embassy Embassy or proposer is Envoy action improving relations Improving Relations - Adjacent waystations if both empires are Nomad toggle Nomadic - No.pngOrigins heirs of the khan The Horde |
### General diplomacy
| Agreement | Effects | Requirements | DLC |
| Diplomacy guarantee Guarantee Independence | - Proposer joins recipient's defensive wars - Recipient gains Diplomacy opinion +10 opinion towards proposer - Intel **20** Minimum intel cap - Trust growth +0.25 Trust growth - Monthly influence −0.25 Monthly influence upkeep for proposer - Revoking the guarantee creates a 10-years Diplomacy truce Truce from the proposer - Revoking the guarantee gives −15 Diplomacy opinion Opinion | - **Both** - Neutral or better relations or Diplomacy trust 10 trust - Embassy or proposer is Envoy action improving relations with recipient - Not at war with each other - Independent - Not in a Diplomacy federation - Not Inward Perfection - No Diplomacy defensive pact Defensive Pact | |
| Diplomacy rivalry Rivalry | - Initiator gains: - Monthly influence +0.5 Monthly influence - Automatic Diplomacy closed borders against recipient except during a truce - Diplomacy status casus belli holder *Animosity* casus belli against recipient - −20% Claim influence cost against recipient - Mutual Diplomacy opinion −100 opinion and Trust growth −2 trust growth - Can only be ended after 10 years | - **Initiator** is not Inward Perfection - Either: - Terrible relations - Initiator is Envoy action harming relations - Initiator is at war with recipient - Either has Supremacist supremacist diplomatic stance - Either has Antagonistic antagonistic diplomatic stance - Either is fallen empire unless initiator is a Diplomacy isvassal subject - Recipient has declared initiator a Diplomacy rivalry rival | |
| Envoy action improving relations Improve Relations | - Diplomacy opinion +0.25 Opinion monthly, up to +100 max - Requires an assigned Envoy envoy - If the envoy is recalled or reassigned, Diplomacy opinion decays by −1 monthly to **0** | - **Initiator** - Not at war or Envoy action harming relations with recipient - Has an available envoy to assign | |
| Envoy action harming relations Harm Relations | - Diplomacy opinion −0.5 Opinion monthly, up to −100 max - Requires an assigned Envoy envoy - If the envoy is recalled or reassigned, Diplomacy opinion decays by +1 monthly to **0** | - **Initiator** - Not at war or Envoy action improving relations with recipient - Has an available envoy to assign |
| Spy network Build Spy Network | - Builds a Spy Network in recipient - Requires an assigned Envoy envoy | - **Initiator** - Not already building a spy network in recipient - Has an available envoy to assign | |
| Menu icon claims Make Claims | Switches to the Claims interface. | **Initiator** is allowed to make claims | |
| Diplomacy war Declare War | - Enters the Wargoals menu to declare a war - Mutual Diplomacy opinion −50 opinion and Trust growth −2 trust growth while at war | - **Initiator** - Is not at war with recipient - Does not have a Diplomacy truce, pact, or federation with recipient - Does not have any branch offices on recipient's planets | |
| Insult | - Recipient gains decaying Diplomacy opinion −200 opinion towards sender - With the Satisfying Insults technology, instead: - Recipient gains −300 Diplomacy opinion Opinion towards sender - Sender gains +50 Influence (5 years cooldown) | - Either: - Tense or worse relations - Sender is Envoy action harming relations - Sender is at war with recipient - Recipient or sender is fallen empire | |
| Diplomacy seize council seat Add to Imperial Council | Adds recipient to the Imperial Council at a cost of Influence 100 influence | - **Initiator** - Is the Galactic Emperor - Has Influence 100 influence - **Recipient** is a member of the GalacticEmpire mainButton Galactic Imperium - *By Appointment* Imperial Council resolution is enacted - There is an empty seat on the Imperial Council | Nemesis |
| Diplomacy seize council seat Kick from Imperial Council | Removes recipient from the Imperial Council at a cost of Influence 100 influence | - **Initiator** - Is the Galactic Emperor - Has Influence 100 influence - **Recipient** is a member of the Imperial Council - *By Appointment* Imperial Council resolution is enacted | Nemesis |
| Diplomacy galactic empire Join the Galactic Imperium | Proposer joins the GalacticEmpire mainButton Galactic Imperium | - **Initiator** is not a member of the Galactic Imperium - **Recipient** is the Galactic Emperor | Nemesis |
| Diplomacy war Start Proxy War | Enters the Wargoals menu to declare a proxy war | - **Both** - Finished first contact with the same third empire - **Initiator** - Secret SocietiesInfluential Cartel Secret Societies Secret Societies Influential Cartel civic or finished the Subterfuge tradition tree - Diplomacy trust 70 trust or Spy network 60 infiltration - **Recipient** - Not Fanatic xenophobe Fanatic Xenophobe - Not Barbaric Despoilers - Not Criminal Heritage - Not Driven Assimilator - Not Bodysnatcher - Not Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct | Shadows of the Shroud |
### Subject empire diplomacy
*See also: Subject empire*
Subject empires have certain obligations to their overlord, based on their agreement terms. Subject empires can be blocked from engaging in most diplomacy by the agreement term *Limited Diplomacy*. Even without that agreement term, most other diplomatic actions and agreements are blocked for subjects. Subjects have +25 opinion and +0.25 trust growth with their overlord. Additionally, subjects have an additional diplomatic factor, ** loyalty**, which determines whether they will engage in trade or other diplomacy with their overlord.
Diplomatic subjugation, whether demanded or asked for, requires both parties to be independent and at peace. Additionally, the potential subject cannot be the Galactic Custodian or Galactic Emperor, nor have been declared a crisis. Awakened Empires can always propose subjugation.
| Agreement | Effects | Requirements |
| Diplomacy hasvassal Propose Subjugation | Enters the terms menu to propose becoming overlord of recipient | - **Proposer** - Not Diplomacy guarantee guaranteeing recipient's independence - Must be GalacticEmpire mainButton Galactic Imperium member if the recipient is - Embassy or has Diplomatic Networking tradition - **Both** - Excellent relations or Diplomacy trust 50 trust - Independent and at peace |
| Diplomacy isvassal Ask to be their Subject | Enters the terms menu to propose becoming subject of recipient | - **Proposer** - Not asking another empire already - Not Pompous Purists - Embassy or has Diplomatic Networking tradition - **Both** - Excellent relations or Diplomacy trust 50 trust - Independent and at peace - Must be GalacticEmpire mainButton Galactic Imperium member if the other is - Not in a federation, federation allows separate treaties, or in the same federation |
| Diplomacy isvassal Ask to be Released | Grants independence to the subject and sets a 10-year Truce | **Proposer** is Diplomacy isvassal subject of recipient |
| Diplomacy secret fealty Propose Secret Fealty | Proposer gains Diplomacy status casus belli holder *Allegiance War* casus belli against recipient's overlord | - **Proposer** - Not a Diplomacy isvassal subject - Not Diplomacy hasvassal overlord of recipient - Embassy or has Diplomatic Networking tradition - **Proposer** - Is a Diplomacy isvassal subject - Has not lost *Allegiance War* war in last 5 years - **Both** - Excellent relations or Diplomacy trust 50 trust |
Diplomatic actions
| Action | Effects | Requirements |
| Diplomacy hasvassal Release Subject | Grants independence to the subject and sets a 10-year Truce | **Initiator** is Diplomacy hasvassal overlord of recipient |
| Diplomacy being integrated Integrate Subject | Integrates the subject into the overlord empire. | - **Initiator** - Diplomacy hasvassal Overlord of recipient for at least 10 years - Has *Integration Permitted* agreement term with recipient - Not currently Diplomacy being integrated integrating a subject |
| Diplomacy being integrated Cancel Integration | Stops current integration | **Initiator** is Diplomacy being integrated integrating recipient |
| Diplomacy support independence Support Independence | - Proposer joins recipient if they declare an Diplomacy status casus belli holder *Independence War* - Adds proposer's power for *relative power of subjects* opinion modifier | - **Proposer** - Not Inward Perfection - Not Diplomacy hasvassal overlord of recipient - Embassy or is Envoy action improving relations with recipient - **Recipient** is a Diplomacy isvassal subject - **Both** - Neutral or better relations or Diplomacy trust 10 trust |
| Diplomacy support independence Cancel Support Independence | Ends Diplomacy support independence of recipient | **Proposer** is Diplomacy support independence supporting independence of recipient |
| Diplomacy secret fealty Pledge Secret Fealty | Recipient gains Diplomacy status casus belli holder *Allegiance War* casus belli against proposer's overlord | - **Proposer** - Is a Diplomacy isvassal subject - Has not lost *Allegiance War* war in last 5 years - Embassy or has Diplomatic Networking tradition - **Recipient** - Not a Diplomacy isvassal subject - Not Diplomacy hasvassal overlord of proposer - **Both** - Excellent relations or Diplomacy trust 50 trust |
| Diplomacy secret fealty End Secret Fealty | Ends secret fealty status with recipient | **Proposer** has pledged or received secret fealty with the recipient |
### Federation diplomacy
*See also: Federation*
Federations are multi-faceted and multi-lateral agreements between two or more empires to provide mutual defense and other benefits to the members of the federation.
Agreements between federations members or between federation members and other empires depend in part on the current laws of the federation. Federation members cannot sign guarantee independence, support independence, non-aggression pacts, or defensive pacts with any empire. Members can sign research agreements, commercial pacts, and migration treaties with each other or other empires unless the federation's laws prevent them from doing so.
By default, joining a federation requires the unanimous approval of all current members of that federation, whether an empire petitions for membership or a current member invites another empire to join. With the Federations DLC, it is possible to change that requirement to be a majority vote or be decided by the federation president alone. Joining or leaving a federation requires the federation and the potential member to be at peace. Members of the Galactic Imperium cannot join or associate with federations.
 Inward Perfection empires cannot join a federation diplomatically; they can be forced in with the *Establish Hegemony* casus belli or if their overlord joins a federation with the *Yes* Can Subjects Join law; they can be federation associates, however.
 Federation members have +50 opinion, 100 trust cap, and +1 trust growth with each other; they must also pay −1 influence in diplomatic upkeep. Federation associates have +10 opinion, 100 trust cap, and +0.5 trust growth with members of the associated federation.
| Agreement | Effect | Federation vote | Requirements |
| Diplomacy federation Form Federation | Creates federation with recipient | None | - **Proposer** has The Federation tradition - **Both** - Not in a Diplomacy federation Federation - Not a Diplomacy isvassal subject - Excellent relations or Diplomacy trust 30 trust - Embassy or proposer has Diplomatic Networking tradition |
| Diplomacy federation Invite to Federation | Invites recipient to join the Federation | By Invite Members law | - **Proposer** is a Diplomacy federation Federation member - **Recipient** - Not in a Diplomacy federation Federation - Independent or Diplomacy isvassal subject of proposer - **Both** - Excellent relations or Diplomacy trust 30 trust - Embassy or proposer has Diplomatic Networking tradition | |
| Diplomacy federation Ask to join Federation | Requests to join an already existing Federation | By Invite Members law | - **Proposer** - Not in a Diplomacy federation Federation - Independent or Diplomacy isvassal subject of recipient - **Recipient** is a Diplomacy federation Federation member - **Both** - Excellent relations or Diplomacy trust 30 trust - Embassy or proposer has Diplomatic Networking tradition |
| Diplomacy federation Kick from Federation | - Starts a vote to kick the member from the Federation - Recipient gains decaying Diplomacy opinion −100 opinion of proposer - Gains decaying Diplomacy opinion −200 opinion of federation members if kicked | By Kick Members law | - **Both** members of same Diplomacy federation Federation - **Proposer** is not Diplomacy isvassal subject of recipient - At least three members in Federation |
| Diplomacy federation Ask to leave Federation | - Requests to leave the Federation - Refusing grants the Diplomacy status casus belli holder *Secession* casus belli and a decaying Diplomacy opinion −45 opinion. | President only | - **Proposer** is Federation hegemony Hegemony member - **Recipient** is Federation hegemony Hegemony president |
| Diplomatic embassy Offer Association Status | The empire and the federation will not be able to declare war upon each other. | Unanimous | - **Proposer** is a Diplomacy federation Federation member - **Recipient** is not in a Diplomacy federation Federation - **Both** - Positive or better relations or Diplomacy trust 20 trust - Embassy or proposer has Diplomatic Networking tradition |
| Diplomatic embassy Request Association Status | The empire and the federation will not be able to declare war upon each other. | Unanimous | - **Proposer** is not in a Diplomacy federation Federation - **Recipient** is a Diplomacy federation Federation member - **Both** - Positive or better relations or Diplomacy trust 20 trust - Embassy or proposer has Diplomatic Networking tradition |
Diplomatic actions
| Action | Effect | Federation vote | Requirements |
| Diplomacy federation Leave Federation | - Leaves the Federation - Creates a truce between the federation and former member - Federation members gain decaying Diplomacy opinion −200 opinion with former member | None | - **Initiator** - Not a Diplomacy isvassal subject - Not Federation hegemony Hegemony member |
| Diplomatic embassy Revoke Association Status | - Creates a truce between the federation and former associate - Recipient gains decaying Diplomacy opinion −25 opinion with federation members if association status is revoked | Majority | - **Proposer** is a Diplomacy federation Federation member - **Recipient** is a Diplomatic embassy Federation associate |
| Diplomatic embassy End Association Status | - Creates a truce between the federation and former associate - Federation members gain decaying Diplomacy opinion −25 opinion with former associate | None | **Proposer** is a Diplomatic embassy Federation associate |
## Acceptance
The acceptance of diplomatic agreements by computer empires is determined by multiple factors.
| Agreement | Attitude | | | Relative power icon Relative power of proposer | | Scaling per | | | Other factors |
| Friendly | Receptive/Cordial/Protective | Neutral/Wary | Overwhelming | Superior | Shared Rival | 10 Opinion | Distance |
| Diplomatic embassy Embassy | +100 | +40 | −25 | +20 | +10 | +40 | +5 | −0.5 | +60 per shared Defensive Pact |
| Diplomacy non aggression pact Non-Aggression Pact | +100 | +50 | **0** | +100 | +50 | +50 | +2 | −1 | −30 per existing Non-Aggression Pact |
| Diplomacy commercial pact Commercial Pact | +100 | +50 | **0** | **0** | **0** | **0** | +4 | −1 | +1 per given Trade Value −30 per existing Commercial Pact |
| Diplomacy research agreement Research Agreement | +100 | +50 | **0** | **0** | **0** | **0** | +4 | −1 | +0.5 per tech either empire doesn't have −30 per existing Research Agreement |
| Diplomacy migration pact Migration Treaty | +10 | **0** | **0** | **0** | **0** | **0** | +5 | −1 | +10 Loyal attitude |
| Diplomacy defensive pact Defensive Pact | +50 | +20 | −50 | +20 | +10 | +30 | +2 | −1 | +30 per shared Defensive Pact −50 per existing Defensive Pact |
| Diplomacy federation Federation | +30 | **0** | −50 | +20 | +10 | +10 | +1 | −1 | +100 Federation Associate +30 Crisis −30 different War Philosophy policy |
| Diplomacy hasvassal Demand Subjugation | +20 | **0** | −20 | +100 | +50 | **0** | **0** | −0.5 | −100 below 50 Trust −0.25 per pop |
### Personality
The most specific factor that determines an empire's acceptance rate is its AI personality.
| AI personality | Agreement | | | | | Federation | | | | | | Mod country trade attractiveness Trade Willingness |
| Diplomacy non aggression pact | Diplomacy defensive pact | Diplomacy research agreement | Diplomacy commercial pact | Diplomacy migration pact | Federation default | Federation trade | Federation military | Federation research | Federation spiritualist | Federation hegemony |
| Decadent Hierarchy | +20 | −10 | **0** | **0** | −100 | −30 | −30 | −30 | −30 | −30 | −10 | 90% |
| Democratic Crusaders | **0** | +20 | **0** | **0** | **0** | +10 | **0** | +10 | **0** | **0** | −50 | 90% |
| Erudite Explorers | +5 | +5 | +50 | +10 | **0** | **0** | **0** | **0** | +10 | −10 | **0** | 90% |
| Evangelizing Zealots | **0** | **0** | −20 | −20 | **0** | −20 | −20 | −10 | −20 | +20 | −20 | 75% |
| Federation Builders | +25 | +25 | +15 | +15 | +10 | +20 | +10 | +10 | +10 | +10 | +10 | 95% |
| Harmonious Collective | +20 | **0** | +10 | +10 | −10 | **0** | **0** | **0** | **0** | **0** | **0** | 90% |
| Hegemonic Imperialists | −10 | +10 | −10 | −10 | −50 | −20 | −20 | −10 | −20 | −20 | **0** | 80% |
| Honorbound Warriors | −100 | +20 | **0** | −20 | **0** | −10 | −20 | **0** | −20 | −20 | −10 | 70% |
| Migratory Flock | +20 | **0** | +20 | +20 | +100 | +20 | +20 | +10 | +20 | −20 | +10 | 110% |
| Peaceful Traders | +20 | **0** | +10 | +20 | +20 | +10 | +20 | −10 | +10 | −10 | +10 | **100%** |
| Ruthless Capitalists | −10 | **0** | +10 | +20 | **0** | −10 | +10 | −10 | −10 | −10 | −10 | **100%** |
| Slaving Despots | −20 | **0** | **0** | **0** | −100 | −10 | −10 | −10 | −10 | −10 | **0** | 80% |
| Spiritual Seekers | +20 | +10 | +10 | +10 | +20 | +10 | +10 | +10 | −10 | +10 | +10 | 90% |
| Xenophobic Isolationists | +20 | −20 | −20 | −20 | −100 | −50 | −50 | −50 | −50 | −50 | −50 | 50% |
| Fanatical Befrienders | +50 | +50 | +50 | +50 | +50 | +50 | +30 | +30 | +30 | +30 | +30 | **100%** |
| Auth hive mind Cooperative Multitude | +15 | +15 | +10 | **0** | No | **0** | **0** | **0** | **0** | **0** | **0** | 95% |
| Auth hive mind Hive Mind | −10 | −10 | **0** | **0** | No | −50 | −100 | −30 | −50 | −50 | −50 | 70% |
| Auth mutualistic intelligence Harmonic Wilderness | +15 | +15 | +10 | **0** | No | **0** | **0** | **0** | **0** | **0** | **0** | 95% |
| Auth machine intelligence Machine Intelligence | **0** | **0** | **0** | **0** | No | −30 | −100 | −20 | −20 | −100 | −30 | 80% |
| Rogue Servitor Rogue Servitors | **0** | **0** | **0** | **0** | No | **0** | **0** | **0** | **0** | −100 | +10 | 90% |
| Driven Assimilator Driven Assimilators | **0** | **0** | **0** | **0** | No | −50 | −50 | −50 | −50 | −100 | −50 | 50% |
| Determined Exterminator Determined Exterminators | **0** | **0** | **0** | **0** | No | No | No | No | No | No | No | **100%** |
| Fanatic Purifiers Fanatical Purifiers | **0** | **0** | **0** | **0** | No | No | No | No | No | No | No | 50% |
| Scorched World HeraldsPyromanic Instinct Blazing Devastators | **0** | **0** | **0** | **0** | No | No | No | No | No | No | No | 25% |
| Galactic Nemesis Crisis Aspirant | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | 50% |
| Galactic Hyperthermia Thermarchy | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | 50% |
| Imperial Liege Indolent Overlord | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | **0** | 50% |
| Origins slavers Benevolent Corporation | +20 | −10 | +10 | +50 | +10 | **0** | **0** | **0** | **0** | **0** | **0** | 75% |
## Trade deals
Trade deals are instant or monthly transfers of resources or other assets between two empires. Deals that transfer monthly resources last between 10 and 30 years; once the AI fills their stockpile, long-term contracts become only viable option. It is possible to break long-term trade contracts if not enough resources are stockpiled, but this causes an opinion penalty. Diplomatic trades often can yield better deals than the market. The AI will never accept mixed long-term/instant trades. The value the AI places on a particular resource in a deal is largely based on how much of YOUR economy is devoted to producing that resource - shifting your economy to focus on a particular resource will cause all of the AI empires to value it less in deals. Although Gestalt Consciousness empires have no use for consumer goods or Zro, they are still willing to trade for them.
Trading requires a neutral or positive attitude between the two empires. Empires holding a negative attitude will accept only gifts (giving them resources without them giving anything in return). Fallen empires only trade if they are patronizing or enigmatic towards the proposing empire and will never trade strategic resources. Resources cannot be traded between overlords and subjects if the terms of agreement include contribution or subsidies in that resource.
 Trade willingness shows how much an empire is open to trading with other empires and is dependent on their AI personality. The lower their trade willingness is, the more favorable a trade deal has to be for them to see it as fair. Empires with less than 75% trade willingness will never make offers.
In addition to resources, the following things can be traded diplomatically:
- Communications: Valued based on the number of new contacts. Does not include Enclaves. Fallen Empires always refuse.
- Active Sensor Link: Valued based on distance, neighboring empires being more interested. Allows the empire receiving the link to see everything the granting empire can see. Only available as a timed deal. Fallen Empires always refuse.
- Transfer System: Available only towards neighbors during peacetime, it is the most valued trade option and can be used to offer to cede one of your star systems, usually non-preferred planets that are too expensive to terraform or adapt pops to, or as a way to ease opinion penalty of claims or border tension. The AI will always refuse to trade away their own systems, and will not accept systems that contain colonized Holy Worlds or border the Militant Isolationists.
- Join War: Enters the war on the side of the target. Pacifist empires always refuse to join wars if an attacker asks them. Fallen empires and empires too far away always refuse to join wars. If an empire proposes to join another empire's war the other empire will always accept and how valuable the trade is depends on the current warscore. Cannot be used to join wars against empires with a Non-Aggression Pact or Truce. If accepted and the warring empires haven't established communications they will do so.
- Allow to Leave War: Only available towards the enemy war leader and only if not war leader. If accepted the empire will leave the war. Acceptance depends on the current warscore.
- Specimens: Valued by selling cost x1.3, or twice more if they don't have a specimen from that category.
- Transfer Leader: Only available to and from empires with the Tactical Algorithms civic or from a tier 2 specialized subject to the overlord. Valued based on the leader's abilities. Requires both empires to have the same authority if Gestalt Consciousness. Maximum one Leader per trade.
### Subject trade deals
Subject empires have additional trading options with their overlord:
- Borrow Fleet: Gives the subject temporary control a fleet. Valued based on how much of the total fleet power the fleets represent.
- Pledge Loyalty: Only available from a subject towards the overlord as a timed trade deal; if the subject has 150 opinion or better towards the overlord, it gives +2.5 loyalty monthly, otherwise +1.5 monthly.
- Share Empire Data: Adds +20 intel from the giver to the recipient; can be given by the overlord if they have 80 or less intel on the subject; can be given by the subject if they have 40 or less intel on the overlord.
- Loyalty: Only available from a subject towards its overlord, each point of loyalty will increase trade acceptance by 1. Loyalty can be used even if the value would become negative, up to −100.
Specialist subjects have additional, unique trade options which extend their bonuses to the overlord, usually at the cost of their own:
#### Timed trade actions
Timed trade action provide modifiers for the overlord at the expense of negative modifiers for the subject.
| Subject type | Trade cat action Trade action | Effect | Overlord | Subject | Multiplied by tier |
| Specialist subject bulwark Bulwark | Bulwark Prefabs | - Defense platform build cost Defense Platform build cost - Upkeep Defense Platform upkeep | −25%/−50%/−75% | +25%/+50%/+75% | Yes |
| Prospectorium | Prospectorium Techniques | Volatile motes.pngExotic gases.pngRare crystals Monthly strategic resources | +5%/+10%/+15% | −5%/−10%/−15% | Yes |
| Specialist subject scholarium Scholarium | Scholarium Processors | Research station output | +20%/+30%/+40% | −10%/−15%/−20% | Yes |
| Scholarium Hypotheses | Mod num tech alternatives add Research alternatives | +1 | −1 | No |
#### Technology sharing
Technology sharing trade actions are instant trade actions that give specialist technologies as research options to the overlord.
| Subject type | Trade cat action Trade action | Effect |
| Specialist subject bulwark Bulwark | Bulwark Technology | - Researched Bulwark technologies given as options to Overlord --- - Subject gets *Bulwark Technology Sharing* modifier for Time 1 year: - Engineering research −10% Engineering research if sharing: StarholdStar FortressEngineering researchTech modular engineering - Physics research −10% Physics research if sharing: Tech planetary shield generator |
| Prospectorium | Prospectorium Technology | - Researched Prospectorium technologies given as options to Overlord --- - Subject gets *Prospectorium Technology Sharing* modifier for Time 1 year: - Engineering research −10% Engineering research if sharing: Exotic Gas ExtractionTech mine rare crystals.pngLiving Metal - Physics research −10% Physics research if sharing: Tech volatile motes.pngDark Matter Drawing - Society research −10% Society research if sharing: Tech mine zro - Subject pays Menu icon strategic resource 100 strategic resources by technology shared |
### Trade acceptance
The trade acceptance number shows how much the other empire favors a deal. A trade acceptance lower than 1 means that the other empire sees the deal as disadvantageous for them and will always refuse it. A trade acceptance of 1 means that AI empire sees the deal as fair and will always accept it. A trade acceptance higher than 1 means that the other empire sees the deal as advantageous for them and will give a temporary bonus to their opinion, up to a limit of +100.
## Attitude
Each empire will have a specific attitude towards other empires dictated by their AI personality, diplomatic interactions and the relative power of both empires.
| Attitude | Trade & agreements | Prefer peace | Other Effects | Requirements | Description |
| **Neutral** | Yes | Yes | none | none below | *This Empire does not consider us relevant to their interests.* |
| **Wary** | Yes | Yes | none | inferior relative power and shared border | *This Empire maintains a cautious attitude towards us.* |
| **Receptive** | Yes | Yes | more inclined to accept diplomatic pacts | diplomatic AI personalities | *This Empire is interested in closer relations with us.* |
| **Cordial** | Yes | Yes | more inclined to accept diplomatic pacts | high opinion | *This Empire is amenable to peaceful coexistence and trading with us.* |
| **Friendly** | Yes | Yes | more inclined to accept diplomatic pacts and join a federation | high opinion and successful past diplomacy | *This Empire views us as a friend and may be willing to form an alliance with us.* |
| **Protective** | Yes | Yes | more inclined to accept diplomatic pacts and may propose subjugation | high opinion and superior relative power | *This Empire believes that we are weak and need their protection.* |
| **Suspicious** | No | Yes | none | low opinion | *This Empire views us with suspicion and mistrust.* |
| **Rival** | No | Yes | none | rival with low opinion | *This Empire views us as their rival.* |
| **Hostile** | No | No | none | very low opinion | *This Empire views us as their enemy. They are likely to attack us if they think they can win.* |
| **Domineering** | No | No | only uses the Subjugation Casus Belli | low opinion and Subjugator AI | *This Empire believes that we would make a fine vassal.* |
| **Threatened** | No | No | none | 50 or higher threat rating | *This Empire views us as a threatening menace.* |
| **Overlord** | Yes | Yes | none | overlord | *This Empire is our overlord.* |
| **Loyal** | Yes | Yes | none | subject with positive loyalty | *This subject is loyal to us.* |
| **Disloyal** | No | No | considers the relative power of other subjects as well | subject with negative loyalty | *This subject resents its subservience to us.* |
| **Dismissive** | No | Yes | none | Fallen Empire | *This Fallen Empire considers us largely beneath their notice.* |
| **Patronizing** | Yes | Yes | may bestow gifts | Fallen Empire with high opinion | *This Fallen Empire views us as errant children in need of their guidance. They may deign to bestow gifts of technology, resources or ships on us.* |
| **Angry** | No | No | will send a demand which will grant them Casus Belli if refused | Fallen Empire with low opinion | *We have angered this Fallen Empire with our actions, and they may declare war to punish us.* |
| **Arrogant** | No | Yes | no effect | distant Awakened Empire | *This Awakened Empire views us with dismissive arrogance.* |
| **Imperious** | No | Yes | will propose subjugation | neighbor Awakened Empire | *This Awakened Empire views us as a future subject. They are likely to demand we surrender our independence.* |
| **Belligerent** | No | No | none | Awakened Empire with low opinion | *This Awakened Empire views us as a target of conquest. They are likely to attack us.* |
| **Custodial** | Yes | Yes | accepts joining a Federation | Guardian Awakened Empires | *This Awakened Empire believes that it needs to protect us from the crisis currently threatening the galaxy. They are likely to attempt to ally us.* |
| **Enigmatic** | Yes | Yes | opinion is hidden and has no impact | Ancient Caretakers | *This Fallen Empire is an ancient artificial intelligence that behaves in a strange and unpredictable manner. We do not know what to expect from it.* |
| **Berserk** | No | No | attacks any empire nearby | Malfunctioning Custodians | *This Awakened Empire is an ancient artificial intelligence that has gone berserk. It is likely to attack anything and anyone around it.* |
## Genocidal diplomacy
Due to their destructive nature, genocidal empires only have limited access to diplomacy, depending of what type of genocidal civic they possess:
- Empires with the Fanatic Purifiers civic can only engage in diplomacy with empires of the same founder species. Note that these other empires still have −1000 Opinion unless they are also Fanatic Purifiers, in which case they have +200 Opinion towards each other.
- Empires with the Determined Exterminator civic can only engage in diplomacy with empires with Machine or Mechanical founder species.
- Empires with the Devouring Swarm, Terravore and Devouring Wilderness civics cannot engage in any diplomacy at all, not even with identical empires. Envoys are thus only useful to them for Espionage and First Contact.
- Empires with the Scorched World Heralds and Pyromanic Instinct civics can only engage in diplomacy with empires who have a Thermophile founder species.
All genocidal empires will refuse joining Federations even with empires they can engage in diplomacy with to avoid possibly being forced in a Federation with an empire they can't engage in diplomacy with.


---

<!-- page: Relations | wiki version tag: 4.4 | potentially outdated: true | DLC: none listed -->
# Relations
All regular and fallen empires have a bilateral **Relation** with each other empire. The relation level between two empires is based on the sum of their unilateral opinions of each other, and it primarily determines which diplomatic actions are available between two empires without requiring an Envoy to be sent to Improve or Harm Relations.
The unilateral opinion of an empire also influences whether an AI empire supports or opposes proposed resolutions in the Galactic Community as well as their attitude towards an empire.
## Relation levels
The relation level between two empires is determined by the sum of the opinions both empires hold towards each other and determines what diplomatic options are available without requiring an Envoy to improve or harm relations.
| Relations | Opinion | Available diplomacy without Envoys | Description |
| Terrible | −3000 to −750 | - Diplomacy rivalry Rivalry - Message insult Insult | *Our empires consider each other enemies. We cannot realistically expect to come to agreement on any issues.* |
| Tense | −750 to −300 | Message insult Insult | *Diplomatic efforts are breaking down. We are unlikely to come to an agreement on most issues.* |
| Neutral | −300 to +300 | Diplomatic embassy Embassy, Diplomacy guarantee Guarantee Independence, Diplomacy non aggression pact Non-Aggression Pact, Diplomatic trade icon Trade, Diplomacy waystation Wayline Pact | *Our diplomatic infrastructure is rudimentary. We can only expect agreement on deals that strongly benefit the other side.* |
| Positive | +300 to +750 | - Diplomatic embassy Embassy, Diplomacy guarantee Guarantee Independence, Diplomacy non aggression pact Non-Aggression Pact, Diplomatic trade icon Trade, Diplomacy waystation Wayline Pact - Diplomacy commercial pact Commercial Pact, Diplomacy defensive pact Defensive Pact, Diplomatic embassy Federation Associate, Diplomacy migration pact Migration Treaty, Diplomacy research agreement Research Agreement | *Diplomatic efforts are beginning to pay off. We are beginning to find common ground on many diplomatic issues.* |
| Excellent | +750 to +3000 | - Diplomatic embassy Embassy, Diplomacy guarantee Guarantee Independence, Diplomacy non aggression pact Non-Aggression Pact, Diplomatic trade icon Trade, Diplomacy waystation Wayline Pact - Diplomacy commercial pact Commercial Pact, Diplomacy defensive pact Defensive Pact, Diplomatic embassy Federation Associate, Diplomacy migration pact Migration Treaty, Diplomacy research agreement Research Agreement - Diplomacy federation Federation, Diplomacy secret fealty Secret Fealty, Diplomacy hasvassal Subjugation | *Our envoys have forged strong ties with this empire. Our empires are eager to work together diplomatically.* |
## Opinion
Each empire has a unilateral opinion towards every other empire, ranging from −1500 to +1500. Opinion is influenced by a variety of factors and has a large effect on an empire's attitude.
### Permanent modifiers
Permanent opinion modifiers are either permanent or persist until the current diplomatic status changes and are an important factor in deciding how diplomacy proceeds after a first contact.
| Name | Diplomacy opinion Value | From | Towards |
| Same Authority | +10 | Democratic | Democratic |
| +10 | Oligarchic | Oligarchic |
| +10 | Dictatorial | Dictatorial |
| +10 | Imperial | Imperial |
| Hive Mind | −30 | Not Gestalt consciousness Gestalt Consciousness | Auth hive mind Hive Mind |
| Fellow Hive Mind | +30 | Auth hive mind Hive Mind | Auth hive mind Hive Mind |
| Machine Intelligence | −30 | Not Materialist.pngFanatic materialist Materialist or Gestalt consciousness Gestalt Consciousness | Auth machine intelligence Machine Intelligence |
| Fellow Machine Intelligence | +30 | Auth machine intelligence Machine Intelligence | Auth machine intelligence Machine Intelligence |
| Individual Machines | +20 | Machine Individualist Machine | Machine Individualist Machine |
| Defender of the Galaxy | +200 | All empires | Defender of the Galaxy ascension perk |
| First Contact Hostilities | −25 | Empire attacked before first contact was finished | Empire attacking before first contact was finished |
| First Contact War | −75 | Empire that lost 10 ships or a planet before first contact was finished | Empire that destroyed 10 ships or occupied a planet before first contact was finished |
| Galactic Community Member | +50 | Diplomacy restore community Galactic Community Member | Diplomacy restore community Galactic Community Member |
| Galactic Imperium Member | +50 | Galactic Imperium Member | Galactic Imperium Member |
| In Breach of Galactic Law | −100 | Diplomacy restore community Galactic Community Member | Galactic Community#Galactic Law Galactic Community Member in breach of Galactic Law |
| Left Galactic Community | −75 | Diplomacy restore community Galactic Community Member | Former Galactic Community Member |
| The Omnicodes | +25 | Not Machine founder species | Machine founder species with the R omnicodex The Omnicodex relic |
| Crisis Empire | −30 | Intel level mid Medium Government Intel | Cosmogenesis Lvl2 btn Cosmogenesis ambition level 2 |
| −70 | Intel level mid Medium Government Intel | Cosmogenesis Lvl3 btn Cosmogenesis ambition level 3 |
| −120 | Intel level mid Medium Government Intel | Cosmogenesis Lvl4 btn Cosmogenesis ambition level 4 |
| −200 | All empires | Cosmogenesis Lvl5 btn Cosmogenesis ambition level 5 |
| −60 | Intel level mid Medium Government Intel | Crisis Lvl2 btn Galactic Nemesis ambition level 2 |
| −140 | Intel level mid Medium Government Intel | Crisis Lvl3 btn Galactic Nemesis ambition level 3 |
| −240 | Intel level mid Medium Government Intel | Crisis Lvl4 btn Galactic Nemesis ambition level 4 |
| −400 | All empires | Crisis Lvl5 btn Galactic Nemesis ambition level 5 |
| Thermarchy Empire | −50 | Intel level mid Medium Government Intel and not Thermophile or Galactic Hyperthermia | Hyperthermia level 2 Galactic Hyperthermia ambition level 2 |
| −100 | Intel level mid Medium Government Intel and not Thermophile or Galactic Hyperthermia | Hyperthermia level 3 Galactic Hyperthermia ambition level 3 |
| −200 | Intel level mid Medium Government Intel and not Thermophile or Galactic Hyperthermia | Hyperthermia level 4 Galactic Hyperthermia ambition level 4 |
| −350 | All empires not Thermophile or Galactic Hyperthermia | Hyperthermia level 2 Galactic Hyperthermia ambition level 5 |
| Destroying Star Systems | −100 | All empires | Crisis Lvl5 btn Empire using Star-Eaters |
| Trying to Destroy Galaxy | −1000 | All empires | Crisis Lvl5 btn Partial Aetherophasic Engine owner |
| Nearby Crisis Empire | +50 | Neighbor of the same Crisis Level 3+ empire | Neighbor of the same Crisis Level 3+ empire |
| Common Ground | +100 | Origins common ground Common Ground origin Federation member | Origins common ground Common Ground origin Federation member |
| Fellow Victims | +50 | Origins broken shackles Broken Shackles or Origins payback Payback origin | Origins broken shackles Broken Shackles or Origins payback Payback origin |
| Former Masters | −1000 | Origins broken shackles Broken Shackles or Origins payback Payback origin | Origins slavers Minamar Specialized Industries empire |
| Former Slaves | −1000 | Origins slavers Minamar Specialized Industries empire | Origins broken shackles Broken Shackles or Origins payback Payback origin |
| Helpful Gardeners | +50 | Owner of a colony with Seed Pods | Origins gardeners Fruitful Partnership that seeded the colony |
| Formula Pink | +20 | Not Mechanical, Machine or Lithoid founder species | Completed the Tropical Habitat astral rift |
| Fractured Ambassadors | +20 | Not Gestalt consciousness Gestalt Consciousness | Fractured Ambassadors empire modifier |
| Integrated Hive | −50 | Not Gestalt consciousness Gestalt Consciousness | Auth cyber hive integrated Integrated Hive |
| Harbingers of the End | −15 | All empires | Navbar icons situation Stage 1 of the End of the Cycle situation |
| −200 | All empires | Navbar icons situation Stage 2 of the End of the Cycle situation |
| −500 | All empires | Navbar icons situation Stage 2 of the End of the Cycle situation |
| Careless Talk | −150 | Random empire | Superstitious BeliefsFortune Enterprise Superstitious Beliefs Superstitious Beliefs Fortune Enterprise cycle bad outcome |
| Noble Hearts | +40 | All empires | Defenders level 1 Defenders of the Galaxy ambition level 1 |
| Champions of the Galaxy | +60 | All empires | Defenders level 4 Defenders of the Galaxy ambition level 4 |
| Beacon of Unity | +100 | All empires | Defenders level 4 Defenders of the Galaxy ambition level 5 |
| Destroyed the Champion's Forge Live! | −50 | All empires | Destroyed Champion's Forge Live! while having the trophy |
#### Ethics compatibility modifiers
Most ethics give a bonus modifier towards empires with the same ethic and a malus modifier to empires with the opposite ethic.
| Name | Diplomacy opinion Value | From | Towards |
| Bright Materialists | +25 | Fanatic materialist Fanatic Materialist | Fanatic materialist Fanatic Materialist |
| +10 | Fanatic materialist Fanatic Materialist | Materialist |
| +10 | Materialist | Materialist.pngFanatic materialist Materialist |
| Wise Spiritualists | +25 | Fanatic spiritualist Fanatic Spiritualist | Fanatic spiritualist Fanatic Spiritualist |
| +10 | Fanatic spiritualist Fanatic Spiritualist | Spiritualist |
| +10 | Spiritualist | Spiritualist.pngFanatic spiritualist Spiritualist |
| Free Egalitarianists | +25 | Fanatic egalitarian Fanatic Egalitarian | Fanatic egalitarian Fanatic Egalitarian |
| +10 | Fanatic egalitarian Fanatic Egalitarian | Egalitarian |
| +10 | Egalitarian | Egalitarian.pngFanatic egalitarian Egalitarian |
| Enlightened Pacifists | +25 | Fanatic pacifist Fanatic Pacifist | Fanatic pacifist Fanatic Pacifist |
| +10 | Fanatic pacifist Fanatic Pacifist | Pacifist |
| +10 | Pacifist | Pacifist.pngFanatic pacifist Pacifist |
| Xenophile Diplomacy | +20 | Fanatic xenophile Fanatic Xenophile | Fanatic xenophile Fanatic Xenophile |
| +10 | Fanatic xenophile Fanatic Xenophile | Xenophile |
| +10 | Xenophile | Xenophile.pngFanatic xenophile Xenophile |
| Materialist Fools | −10 | Spiritualist | Materialist |
| −20 | Spiritualist | Fanatic materialist Fanatic Materialist |
| −20 | Fanatic spiritualist Fanatic Spiritualist | Materialist |
| −40 | Fanatic spiritualist Fanatic Spiritualist | Fanatic materialist Fanatic Materialist |
| Spiritualist Fools | −10 | Materialist | Spiritualist |
| −20 | Materialist | Fanatic spiritualist Fanatic Spiritualist |
| −20 | Fanatic materialist Fanatic Materialist | Spiritualist |
| −40 | Fanatic materialist Fanatic Materialist | Fanatic spiritualist Fanatic Spiritualist |
| Egalitarian Rabble | −10 | Authoritarian | Egalitarian |
| −20 | Authoritarian | Fanatic egalitarian Fanatic Egalitarian |
| −20 | Fanatic authoritarian Fanatic Authoritarian | Egalitarian |
| −40 | Fanatic authoritarian Fanatic Authoritarian | Fanatic egalitarian Fanatic Egalitarian |
| Authoritarian Tyrants | −10 | Egalitarian | Authoritarian |
| −20 | Egalitarian | Fanatic authoritarian Fanatic Authoritarian |
| −20 | Fanatic egalitarian Fanatic Egalitarian | Authoritarian |
| −40 | Fanatic egalitarian Fanatic Egalitarian | Fanatic authoritarian Fanatic Authoritarian |
#### Species compatibility modifiers
The founder species of an empire affects how a number of other empires view it.
| Name | Diplomacy opinion Value | From | Towards |
| Xenophilia | +5 | Xenophile | Same portrait |
| +10 | Same species class |
| +20 | Different species class |
| +10 | Fanatic xenophile Fanatic Xenophile | Same portrait |
| +20 | Same species class |
| +40 | Different species class |
| Xenophobia | −5 | Xenophobe and No.pngSelective Kinship Selective Kinship | Same portrait |
| −10 | Same species class |
| −20 | Different species class |
| −10 | Fanatic xenophobe Fanatic Xenophobe and No.pngSelective Kinship Selective Kinship | Same portrait |
| −20 | Same species class |
| −40 | Different species class |
| Xenophile Diplomacy | +5 | No.pngXenophobe.pngFanatic xenophobe Xenophobe | Xenophile with same species class |
| +10 | Xenophile with different species class |
| +10 | Fanatic xenophile Fanatic Xenophile with same species class |
| +20 | Fanatic xenophile Fanatic Xenophile with different species class |
| Xenophobic Bigots | −5 | All empires | Xenophobe with same species class |
| −10 | Xenophobe with different species class |
| −10 | Fanatic xenophobe Fanatic Xenophobe with same species class |
| −20 | Fanatic xenophobe Fanatic Xenophobe with different species class |
| Sophisticated Machines | +10 | Materialist | Machine |
| +20 | Fanatic materialist Fanatic Materialist | |
| Wicked Cyborgs | −20 | Spiritualist and No.pngOrigins cybernetic creed Cybernetic Creed | Cybernetic |
| −40 | Fanatic spiritualist Fanatic Spiritualist and No.pngOrigins cybernetic creed Cybernetic Creed | |
| Hallowed Cyborgs | +20 | Spiritualist and Origins cybernetic creed Cybernetic Creed | Cybernetic |
| +40 | Fanatic spiritualist Fanatic Spiritualist and Origins cybernetic creed Cybernetic Creed | |
| Soulless Machines | −20 | Spiritualist | MechanicalMachine Robotic and Spiritualist.pngFanatic spiritualist Spiritualist |
| −40 | Fanatic spiritualist Fanatic Spiritualist |
| −40 | Spiritualist | MechanicalMachine Robotic and No.pngSpiritualist.pngFanatic spiritualist Spiritualist |
| −60 | Fanatic spiritualist Fanatic Spiritualist |
| Abandoned Organic Origins | −20 | No Not Materialist.pngFanatic materialist Materialist or Auth machine intelligence Machine Intelligence | Mechanical |
| Shared Kin | +100 | Selective Kinship | Same species class |
| Horrid Alien | −50 | Selective Kinship | Different species class |
| Xeno Filth | −1000 | Fanatic Purifiers | All empires of a different species |
| Fanatic Purifiers | −1000 | All empires besides Fanatic Purifiers of the same species | Fanatic Purifiers |
| Fellow Fanatic Purifiers | +200 | Fanatic Purifiers of same species | Fanatic Purifiers of same species |
| Organic Filth | −1000 | Determined Exterminator | Trait organic Organic, Lithoid or Thermophile founder species |
| Fellow Machines | +100 | Determined Exterminator | Machine founder species |
| Not Thermophiles | −1000 | Scorched World HeraldsPyromanic Instinct Scorched World Heralds | No.pngThermophile Thermophile founder species |
| Fellow Thermophiles | +100 | Scorched World HeraldsPyromanic Instinct Scorched World Heralds | Thermophile founder species |
| Blorg Insight | −25 | Human founder species | Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait blorg insight.pngLeader trait overlay councilor.pngBlorg Insight Blorg Insight councilor |
#### Civic modifiers
The following modifiers are caused by an empire having a certain civic.
| Name | Diplomacy opinion Value | From | Towards |
| Barbaric Despoilers | −20 | Militarist.pngFanatic militarist Militarist | Barbaric Despoilers |
| −40 | Authoritarian.pngFanatic authoritarian Authoritarian |
| −80 | Pacifist.pngFanatic pacifist Pacifist |
| −50 | None of the above |
| Criminal Syndicate | −25 | DemocraticOligarchicDictatorialImperial Non-Corporate empires | Criminal Heritage |
| Crusader Spirit | −25 | Individualist and No.pngSpiritualist.pngFanatic spiritualist Spiritualist | Crusader Spirit |
| +20 | Crusader Spirit |
| Misguided Ascension | −50 | Natural DesignInnate Design Natural Design Natural Design Innate Design | Origins overtuned Overtuned or ascended |
| Empath | +20 | Individualist | Empath |
| Prey | −1000 | Devouring Swarm | All empires |
| Devouring Swarm | −1000 | All empires | Devouring Swarm |
| Crusader Spirit | −500 | Crusader Spirit | Auth machine intelligence Machine Intelligence |
| Fellow Assimilators | +40 | Driven Assimilator | Driven Assimilator |
| Dreaded Assimilators | −100 | Individualist |
| Soul Thieves | −200 | Spiritualist.pngFanatic spiritualist Spiritualist |
| Fellow Servitors | +40 | Rogue Servitor | Rogue Servitor |
| Biophiles | −200 | Determined Exterminator |
| Willing Servants | +20 | Decadent organic species |
| Murderer Machines | −1000 | Rogue Servitor or organic founder species | Determined Exterminator |
| Fellow Exterminators | +200 | Determined Exterminator |
#### Policy modifiers
The following modifiers are caused by an empire having a certain policy.
| Name | Diplomacy opinion Value | From | Towards |
| Both Supremacists | −100 | Supremacist Diplomatic Stance | Supremacist diplomatic stance |
| Bombardment Policy | −10 | Pacifist | *Indiscriminate* or *Armageddon* orbital bombardment |
| −20 | Fanatic pacifist Fanatic Pacifist | *Indiscriminate* or *Armageddon* orbital bombardment |
| Slavery Policy | −10 | Egalitarian or Xenophile | *Allowed* slavery |
| −20 | Fanatic egalitarian Fanatic Egalitarian or Fanatic xenophile Fanatic Xenophile | *Allowed* slavery |
| Interference Policy | −5 | Xenophobe | *Passive Studies* pre-FTL interference |
| −10 | Fanatic xenophobe Fanatic Xenophobe | *Passive Studies* pre-FTL interference |
| +10 | Menu icon policies *Passive Studies* Pre-FTL Interference | Menu icon policies *Passive Studies* pre-FTL interference |
| Xenophages | −25 | Not Authoritarian.pngFanatic authoritarian Authoritarian or Xenophobe.pngFanatic xenophobe Xenophobe | *Livestock* or *Grid Amalgamation* slavery or *Processing* or *Chemical Processing* purge user |
| −25 | Xenophile.pngFanatic xenophile Xenophile | *Livestock* or *Grid Amalgamation* slavery or *Processing* or *Chemical Processing* purge user |
| −50 | Not Authoritarian.pngFanatic authoritarian Authoritarian and Xenophile.pngFanatic xenophile Xenophile | *Livestock* or *Grid Amalgamation* slavery or *Processing* or *Chemical Processing* purge user |
| Arkship Deterrence Policy | −15 | Nomad toggle Nomadic | *Strip For Parts* arkship deterrence |
| −40 | Nomad toggle Nomadic | *Conscript Population* arkship deterrence |
| −100 | Nomad toggle Nomadic | *Execute Population* arkship deterrence |
#### Diplomatic relationship modifiers
The following modifiers are caused by two empires having certain diplomatic conditions with each other or a third empire.
| Name | Diplomacy opinion Value | From | Towards |
| Subject | +25 | Diplomacy isvassal Subject | Diplomacy hasvassal Overlord |
| Same Overlord | +50 | Diplomacy isvassal Subject of the same Overlord | Diplomacy isvassal Subject of the same Overlord |
| Allied to Rivals | −100 | Diplomacy rivalry Rivalry with the same third empire | Diplomacy defensive pact Defensive pact with the same third empire |
| Rivals with Allies | −100 | Diplomacy defensive pact Defensive pact with the same third empire | Diplomacy rivalry Rivalry with the same third empire |
| Ally of Ally | +25 | Diplomacy defensive pact Defensive pact with the same third empire | Diplomacy defensive pact Defensive pact with the same third empire |
| Mutual Rivals | +50 | Diplomacy rivalry Rivalry with the same third empire | Diplomacy rivalry Rivalry with the same third empire |
| Closed Borders | −20 | Diplomacy closed borders Target of closed borders | Diplomacy closed borders Empire with closed borders |
| Guarantees Independence | +10 | Diplomacy guarantee Guaranteed empire | Diplomacy guarantee Guarantor empire |
| Federation | +50 | Diplomacy federation Federation member | Diplomacy federation Federation member |
| Federation Associate | +10 | Diplomatic embassy Federation associate or member | Diplomatic embassy Federation associate or member |
| Defensive Pact | +20 | Diplomacy defensive pact Defensive pact | Diplomacy defensive pact Defensive pact |
| At War | −50 | Diplomacy war War enemy | Diplomacy war War enemy |
| Rivaling us | −100 | Diplomacy rivalry Rivaled empire | Diplomacy rivalry Rivaling empire |
| Our Rival | −100 | Diplomacy rivalry Rivaling empire without the Antagonistic diplomatic stance | Diplomacy rivalry Rivaled empire |
| −200 | Diplomacy rivalry Rivaling empire with the Antagonistic diplomatic stance | Diplomacy rivalry Rivaled empire |
#### Fallen empire modifiers
The following modifiers can only happen between a fallen empire and a regular empire.
| Name | Diplomacy opinion Value | From | Towards |
| Encroaching Borders | −200 | Militant Isolationists | Owner of any bordering system |
| Desecrated Holy Planet | −200 | Holy Guardians | Owner of at least one Holy World colony and doesn't have Head of Zarqlan relic |
| Zarqlan's Chosen | +150 | Holy Guardians | Owner of the Head of Zarqlan relic |
| Scion | +100 | Overlord | Scion subject |
| Devouring Swarm | −80 | Enigmatic Observers | Empires with the Devouring Swarm or Terravore civics |
| Determined Exterminator | −40 | Enigmatic Observers | Empires with the Determined Exterminator civic |
#### AI personality modifiers
The following modifiers can only happen when one of the involved empires has a certain AI personality.
| Name | Diplomacy opinion Value | From | Towards |
| Pacifist Cowards | −50 | Honorbound Warriors | Pacifist |
| −100 | Honorbound Warriors | Fanatic pacifist Fanatic Pacifist |
| Infidel Unbelievers | −100 | Evangelizing Zealots | Materialist.pngFanatic materialist Materialist |
| Fanatical Befrienders | +100 | Fanatical Befrienders | All empires |
| Metalheads | −1000 | Metalheads | All empires |
| Is a Democracy | +25 | Democratic Crusaders | Democratic authority |
| Is an Oligarchy | −50 | Democratic Crusaders | Oligarchic or Corporate authority and not Worker Cooperative |
| Is an Autocracy | −100 | Democratic Crusaders | Dictatorial or Imperial authority |
| Oppressors | −100 | Democratic Crusaders | Rogue Servitor civic |
| −1000 | Democratic Crusaders | Driven Assimilator civic |
#### Variable modifiers
The following modifiers can have various values depending on how many times an empire meets the required condition.
| Name | Diplomacy opinion Value | From | Towards | Limit |
| Our Claims on Them | −5 per Claim | Claiming empire | Claimed system owner | |
| Their Claims on Us | −5 per Claim | Claimed system owner | Claiming empire | |
| Relative Power of Subjects | −1 per 1% of difference between the overlord and the sum of all subjects | Subject | Overlord | |
| Border Friction | −5 for each connected system (multiplied by *Border Friction* factor of AI personalities) | All empires except subjects, Federation members and Fallen Empires | Empires with hyperlane connection borders | |
| Criminal Branch Offices | −10 for each branch office | Planet owner | Branch office owner with Criminal Heritage civic | |
| Reveres Holy World | +30 per Consecrated Holy World | Holy Guardians | Empire consecrating a Holy World | |
| Trust | +1 per trust | Mutual | Mutual | +100 |
| Threat | −1 per point of threat | Threatened empires | Threatening empires | −1000 |
| Mutual Threats | +0.5 per sum total of point of threat at others, −4 per point of threat from the opinioning empire, down to 0 | Threatened empires | All other empires | +200 |
| Interstellar Assembly | +15 per megastructure with stage I | All empires | MegaCorp Interstellar Assembly (stage I) owner | |
| +30 per megastructure with stage II | All empires | MegaCorp Interstellar Assembly (stage II) owner | |
| +75 per megastructure with stage III | All empires | MegaCorp Interstellar Assembly (stage III) owner | |
| +150 per megastructure with stage IV | All empires | MegaCorp Interstellar Assembly (stage IV) owner | |
| Meddlesome Younger Race | −10 for each fallen empire technology researched | Enigmatic Observers, Holy Guardians, Militant Isolationists | All empires except their subjects |
| −20 for each fallen empire technology researched | Keepers of Knowledge | All empires except their subjects |
#### Event modifiers
The following modifiers can only be obtained through events.
| Name | Diplomacy opinion Value | From | Towards |
| Saved Captives | +10 | Target of the The Ransomeers event chain | Accidentally saved captives |
| Killed Captives | −10 | Target of the The Ransomeers event chain | Accidentally killed captives |
| Literary Savior | +20 | Target of the The Prince event | Returned the text during the Prince event |
| Book Burner | −20 | Target of the The Prince event | Refused to return the text during the Prince event |
| Nurtured Forebears | +200 | Nivlac Circle | Relocated the Nivlacs in the Impossible Organism event chain |
| Discarded Forebears | −200 | Nivlac Circle | Shot the Nivlacs into space in the Impossible Organism event chain |
| Bold Explorers | +750 | Target of the Propulsion Proponent Proclamation event | Helped the civilization achieve FTL in the Propulsion Proponent Proclamation |
| Close Cousins | +150 | Mirror Empire | Was diplomatic in the Strange Station astral rift expedition |
| Dendritian Savior | +1000 | Buds of Dendrus | Finished the Chronicles of Dendrus event |
### Temporary modifiers
Temporary opinion modifiers last for a predetermined amount of time and will eventually disappear, as they decay yearly by a certain amount. However, many can also be reinforced and increased up to a certain limit. Many temporary opinion modifiers come from events.
#### Diplomatic modifiers
Some diplomatic actions apply a temporary, decaying opinion modifier.
| Name | Diplomacy opinion Value | From | Towards | Decay | Limit |
| Insulted | −200 | Insulted empire | Insulting empire | **2 monthly** | −200 |
| Changed Federation | −200 | Empires in federation | Empire that left federation | **2** | −1000 |
| Broke Federation | −200 | Empires in federation | Empire that left federation | **2** | −1000 |
| Ended Federation Association | −25 | Former associate or federation members | Empire(s) ending association | **2** | −1000 |
| Kicked us from Alliance | −200 | Empire kicked from federation | Federation member who proposed kicking | **2** | −1000 |
| Tried to kick us from Alliance | −100 | Empire targeted | Federation member who proposed kicking | **2** | −1000 |
| Broke Defensive Pact | −100 | Former Diplomacy defensive pact partner | Empire which broke the defensive pact | **2** | −1000 |
| Broke Research Agreement | −25 | Former Diplomacy research agreement partner | Empire which broke the research agreement | **2** | −1000 |
| Broke Non-Aggression Pact | −25 | Former Diplomacy non aggression pact non-aggression pact partner | Empire which broke the non-aggression pact | **2** | −1000 |
| Broke Migration Treaty | −15 | Former Diplomacy migration pact migration treaty partner | Empire which broke the migration treaty | **2** | −1000 |
| Broke Guarantee | −15 | Former Diplomacy guarantee guaranteed empire | Empire which broke the Guarantee | **2** | −1000 |
| Was at War | −25 | Diplomacy war 2 Defender | Diplomacy war War declarer | **1** | −1000 |
| Accepted plea for protection | +30 | Empire that proposed Diplomacy isvassal subjugation | Diplomacy hasvassal Overlord | **5** | +30 |
| Rejected Status Quo Peace Offer | −20 | Empire proposing status quo | Empire rejecting status quo | **5** | −20 |
| Broke free from Overlord | −50 | Former Diplomacy hasvassal Overlord | Former Diplomacy isvassal subject | **2** | −50 |
| Released from Overlord | +30 | Former Diplomacy isvassal subject | Former Diplomacy hasvassal Overlord | **1** | +30 |
| Vaporous Mega-Orchid | +150 | Empire activating R vaporous mega orchid Vaporous Mega-Orchid relic | All non-genocidal and non-fallen organic empires | **10 years** | +150 |
#### Variable modifiers
Variable modifiers start small but will keep growing as long as an empire continues doing the same action.
| Name | Diplomacy opinion Value | From | Towards | Decay | Limit |
| Improve Relations | +0.25 monthly, +0.75 if embassy is established | Mutual | Mutual | **1** | +100 |
| Harm Relations | −0.5 monthly | Mutual | Mutual | **1** | −100 |
| Broke Trade Pact | −1 per 1/5 of the value of your side of the trade agreement | Recipient | Deal breaker | **2** | −200 |
| Favorable Trade Deal | +1 per every trade acceptance point above 1 | Recipient | Proposer | **2** | +100 |
| Seized Resource Station | −5 per station lost by system conquest | Regular empire | Conqueror | **2** | −1000 |
| −20 per station lost by system conquest | Fallen empire | Conqueror |
| Terror Bombing | −5 per Pop killed by orbital bombardment | Not Militarist.pngFanatic militarist Militarist | Bombarding empire | **1** | −100 |
| −10 per Pop killed by orbital bombardment | Pacifist |
| −15 per Pop killed by orbital bombardment | Fanatic pacifist Fanatic Pacifist |
| −10 per Pop killed by orbital bombardment | Benevolent Interventionists |
| Butchered Tiyanki | - −10 per killed Tyianki fleet if Xenophile - −20 per killed Tyianki fleet if Fanatic xenophile Fanatic Xenophile | Xenophile.pngFanatic xenophile Xenophile | Hunting empire | **1** | −1000 |
| Supported Resolution | +10 per proposed resolution voted for | Resolution proposer | Resolution supporter | **1** | +1000 |
| Opposed Resolution | −10 per proposed resolution voted against | Resolution proposer | Resolution opposer | **1** | −1000 |
| Declared Emergency Measure | +30 per proposed resolution declared emergency measure | Resolution proposer | Emergency declarer | **1** | +1000 |
| Vetoed Resolution | −50 per proposed resolution vetoed | Resolution proposer | Vetoer | **1** | −1000 |
#### Purge modifiers
Most purge types cause an opinion loss for each pop purged towards the purging empire, but only from non-Fallen empires (except Benevolent Interventionists) with sufficient intel on the purging empire.
| Name | Diplomacy opinion Opinion loss per 100 pops | Condition | Decay | Limit |
| Genocidal | −5 | Intel level low Low Economy Intel or higher on purging empire and doesn't have *purger* AI personality Founder species was not purged Also applies to all conditions below | **4** (if Fanatic xenophobe Fanatic Xenophobe) **2** (if Xenophobe) **1** (otherwise) | −1000 |
| −10 | Egalitarian *or* value others Xenophile.pngFanatic xenophile Xenophile Empath Familiar Face Rogue Servitor Exploration Protocols Origins gardeners Fruitful Partnership Animal Handler Friendly space fauna stance and doesn't purge |
| −15 | Egalitarian *and* value others Xenophile.pngFanatic xenophile Xenophile Empath Familiar Face Rogue Servitor Exploration Protocols Origins gardeners Fruitful Partnership Animal Handler Friendly space fauna stance and doesn't purge |
| −15 | Fanatic egalitarian Fanatic Egalitarian *or* Fanatic xenophile Fanatic Xenophile and doesn't purge |
| −20 | Fanatic egalitarian Fanatic Egalitarian *and* value others Xenophile.pngFanatic xenophile Xenophile Empath Familiar Face Rogue Servitor Exploration Protocols Origins gardeners Fruitful Partnership Animal Handler Friendly space fauna stance and doesn't purge |
| −20 | Fanatic xenophile Fanatic Xenophile *and* Egalitarian and doesn't purge |
| −5 | Benevolent Interventionists |
| Purged our Species | −25 | - Founder species was purged - Intel level low Low Economy Intel or higher on purging empire | **1** | −1000 |
| Necrophage purge or Necrophyte 'elevation' | | | | |
| Name | Diplomacy opinion Opinion loss per 100 pops | Condition | Decay | Limit |
| Mysterious Disappearances | - −1 - −2 if Xenophile, Empath *or* Exploration Protocols - −4 if Fanatic xenophile Fanatic Xenophile, Origins gardeners Fruitful Partnership *or* Rogue Servitor - −5 if Xenophile *or* Empath and Origins gardeners Fruitful Partnership | - Not Necrophage origin - Not Death CultCorporate Death Cult and doesn't have *purger* AI personality - Founder species was not necrophaged - Intel level mid Medium Economy Intel or higher on necrophaging empire | - **3** (if Diplomacy defensive pact Defensive Pact or in Diplomacy federation Federation together) - **2** (otherwise) | −100 |
| Necrophaged our Species | - −10 - −6.5 if has Diplomacy migration pact Migration Treaty with necrophaging empire | - Founder species was necrophaged - Intel level low Low Economy Intel or higher on necrophaging empire | - **5** (if Diplomacy defensive pact Defensive Pact or in Diplomacy federation Federation together) - **3** (otherwise) | −500 |
#### Fallen Empires only
Fallen Empire Opinion modifiers only apply from Fallen or Awakened Empires and play a large part in diplomacy with them.
| Name | Diplomacy opinion Value | Decay | Limit |
| Accepted Gift | +50 | **2** | +50 |
| Accepted Demands | +25 | **1** | +100 |
| Refused Demands | −200 | **1** | −200 |
| Spurned Gift | −50 | **1** | −100 |
| Failed Task | −50 | **1** | −50 |
| Failed Major Task | −200 | **1** | −200 |
| Refused Task | −25 | **1** | −25 |
| Completed Task | +100 | **1** | +200 |
| Refused Request | −50 | **1** | −100 |
| Accepted Request | +100 | **2** | +200 |
| Refused Subjugation | −200 | **1** | −200 |


---

<!-- page: Federation | wiki version tag: 4.5 | potentially outdated: false | DLC: Federations -->
# Federation
*This article is about in-game federation mechanics. For the DLC, see Federations (DLC).*
A Federation fleet from every species class.
A **Federation** is a supranational alliance of empires. Federation members are allies that are affected by friendly auras. Federation members automatically defend each other in war as they would in a Defense Pact, but must agree to offensive wars as a group and have a unique system of Experience, Tiers, and Laws that differentiate Federations from other types of diplomatic pacts. Members also gain more general diplomatic benefits with each other to allow the Federation to act as a unit on the Galactic stage - members do not generate border friction amongst themselves, build trust with each other to a cap of +100, share 10% of their victory score with each other, and Corporate empires can open branch offices on the worlds of other federation members while Nomadic empires can build waystations in the systems of other federation members without Opinion penalties. Players can set a name for their federation at creation or leave it random; the name can be changed at any time. If the union map view is toggled on, all Federation members share the same color.
Creating a federation requires either the The Federation tradition or the Federation Code technology. Federations may also be formed as a rebellion against the Galactic Imperium or as an option given shortly after a War in Heaven starts. An invited empire must have a positive acceptance score with an existing federation member for said member to vote for their addition. Hovering over the diplomatic choice will show which empires agree and disagree.
Members of a federation have their energy output reduced by −15%.
When a member leaves or is kicked from a federation, it gains a Truce with the federation.
Leaving a federation will grant a decaying −200 opinion with all federation members.
A federation is disbanded if it has only one or no members.
## Federation types
The federation type represents the founding ideals and wider goals of a Federation and its members, and determines what perks the federation provides at each level. The federation type can be changed at any time with a vote by clicking on the federation type icon. Changing the federation type, however, resets the federation level to 1.
The Galactic Union federation type is available by default, and all other federation types are only available with the Federations DLC and require the founding member to possess either a certain tradition tree finisher or a particular ethic, authority, or civic. Barbaric Despoilers empires can only create a Martial Alliance or Hegemony.
Empires with a Common Ground origin have the option to change their federation type to any but Hegemony depending on their ethics, authority, and civics.
Member modifiers apply to all federation members, including the president, with the sole exception for some of the modifiers applied by Hegemony federations.
### Galactic Union
A Galactic Union can be formed by any empire except Barbaric Despoilers.
| Federation type | Effects | Mod faction approval Faction approval |
| **Galactic Union** | Intel 60 Base intel cap between members | — |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Galactic Union** | Federation | −50% Cohesion loss from diverse ethics |
| Level 2 (1200 XP) | **Officer Exchange** | Members | +25% Naval contribution effect |
| **Welcoming Nature** | Federation | −50% Cohesion loss from new members |
| **Federal Envoys** | President | Available envoys +1 Available envoy |
| Level 3 (3600 XP) | **Federation Attachés** | Members | - Official Each Official assigned to the federation: - Unity +2 Unity Trust growth +5% Trust growth |
| **Interior Lines** | Members | +10% Sublight speed in federation space |
| **Sanctity of Office** | President | Influence +1 Federation influence gain |
| Level 4 (8400 XP) | **Agree to Disagree** | Federation | −50% Cohesion loss from failed votes |
| **Stronger Together** | Members | Damage +25% Damage to endgame crisis factions |
| **Historical Ally** | President | Diplomatic weight +10% Diplomatic weight |
| Level 5 (18000 XP) | **Federal Unity** | Members | - Official Each Official assigned to the federation: - Unity +2 Unity Trust cap +5 Trust cap |
| **Galactic Peacekeepers** | Members | Damage +25% Damage to endgame crisis factions |
| **League Loyalty** | President | +10% Monthly unity |
### Trade League
| | |
| Federations | Available only with the Federations DLC enabled. |
A Trade League can be formed by any empire that has the Corporate authority, Corporate Dominion civic, Merchant Guilds civic, or finished the Commerce tradition tree
| Federation type | Effects | Mod faction approval Faction approval |
| **Trade League** | Intel 50 Base intel cap between members | — |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Trade League** | Members | Trade League trade policy |
| Level 2 (1200 XP) | **Free Trade Agreements** | Members | Trade value +5% Monthly trade |
| **Interior Lines** | Members | +10% Sublight speed in federation space |
| **Federal Envoys** | President | Available envoys +1 Available envoy |
| Level 3 (3600 XP) | **Standardization of Measures** | Members | Trade value +5% Monthly trade |
| **Spacelane Security** | Members | Trade value +5% Trade from jobs |
| **Sanctity of Office** | President | Influence +1 Federation influence gain |
| Level 4 (8400 XP) | **Buy Local, Buy League** | Members | Trade value +5% Monthly trade |
| **Officer Exchange** | Members | +25% Naval contribution effect |
| **Historical Ally** | President | Diplomatic weight +10% Diplomatic weight |
| Level 5 (18000 XP) | **Preferential Trade Treaties** | Members | Trade value +5% Monthly trade |
| **Stronger Together** | Members | Damage +25% Damage to endgame crisis factions |
| **Center of Trade** | President | Trade value +10% Monthly trade |
### Research Cooperative
| | |
| Federations | Available only with the Federations DLC enabled. |
A Research Cooperative can be formed by any empire that has the Materialist ethic, is a Machine Intelligence, or finished the Discovery tradition tree.
Empires with the Common Ground origin can also select this federation type at game start if they have the Natural Neural Network civic.
| Federation type | Effects | Mod faction approval Faction approval |
| **Research Cooperative** | Intel 50 Base intel cap between members | Faction icons technologists Technologist: +5 |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Research Cooperative** | Members | Diplomacy research agreement Free and automatic research agreement with all members |
| Level 2 (1200 XP) | **Academic Contacts** | Members | Diplomacy research agreement +5% Research speed from federal research agreement |
| **Real Time Peer Reviews** | Members | +5% Research speed |
| **Executive Research Branch** | President | +1 Research alternatives |
| Level 3 (3600 XP) | Laguage of Science Language of Science | Members | Diplomacy research agreement +5% Research speed from federal research agreement |
| **Scientific Inspiration** | Members | Research option chance ×2 Rare tech discovery chance if researched by other members |
| **Technocrat** | President | Diplomatic weight from technology +20% Diplomatic weight from technology |
| Level 4 (8400 XP) | **License Production** | Members | Diplomacy research agreement +5% Research speed from federal research agreement |
| **Research Mobilization** | Members | +10% Research speed during an endgame crisis |
| **Federal Envoys** | President | Available envoys +1 Available envoy |
| Level 5 (18000 XP) | **Universal Database** | Members | Diplomacy research agreement +5% Research speed from federal research agreement |
| **Suspended Ethical Protocols** | Members | +10% Research speed during an endgame crisis |
| **Strategic Construction Initiative** | President | +1 Megastructure build capacity |
### Martial Alliance
| | |
| Federations | Available only with the Federations DLC enabled. |
A Martial Alliance can be formed by any empire that has the Militarist ethic or finished the Fortification tradition tree.
Empires with the Common Ground origin can also select this federation type at game start if they have the Strength of Legions or Warbots civic.
| Federation type | Effects | Mod faction approval Faction approval |
| **Martial Alliance** | - Intel 50 Base intel cap between members | - Faction icons imperialists Imperialist: +5 - Prosperity: −10 |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Martial Alliance** | Members | - +100 Ship starting experience - +100 Army starting experience - +25% Ship build speed |
| Level 2 (1200 XP) | **Officer Exchange** | Members | +25% Naval contribution effect |
| **Interior Lines** | Members | +10% Ship speed in federation space |
| **Sphere of Influence** | President | Influence −10% Claim influence cost |
| Level 3 (3600 XP) | **Naval Tradition** | Members | Commander +1 Commander starting skill level |
| **Offensive Spirit** | Members | +10% Ship fire rate |
| **Federal Envoys** | President | Available envoys +1 Available envoy |
| Level 4 (8400 XP) | **Logistical Standardization** | Members | +25% Naval contribution effect |
| **Stronger Together** | Members | Damage +25% Damage to endgame crisis factions |
| **Unifying Might** | President | - Federation fleet unity Monthly unity equal to 10% of federation fleet size - (e.g. Mod unity produces mult +10% at 100 federation fleet size) |
| Level 5 (18000 XP) | **Interstellar Signal Corps** | Members | +25% Naval contribution effect |
| **Galactic Peacekeepers** | Members | Damage +25% Damage to endgame crisis factions |
| **Historical Ally** | President | Diplomatic weight +10% Diplomatic weight |
### Hegemony
| | |
| Federations | Available only with the Federations DLC enabled. |
A Hegemony can be formed by any empire that has the Authoritarian ethic, is a Rogue Servitor, or finished the Domination tradition tree.
Empires with the Hegemon origin will start the game as the president of an already-formed Hegemony.
| Federation type | Effects | Mod faction approval Faction approval |
| **Hegemony** | - Intel 40 Base intel cap between members - Diplomacy federation Reduced centralization requirements | - Faction icons totalitarians Totalitarian: +5 - Faction icons progressives Progressive: −10 |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Hegemony** | Members | - Diplomacy federation Members cannot freely leave the federation - Diplomacy war Members can gain the *Secede* casus belli |
| Level 2 (1200 XP) | **Strength Through Unity** | Members | +5% Resources from jobs (no effect if president) |
| **Levy Exemption** | President | −100% Naval contribution cost |
| **Federal Envoys** | President | Available envoys +1 Available envoy |
| Level 3 (3600 XP) | **Greater Purpose** | Members | +5% Resources from jobs (no effect if president) |
| **Welcoming Nature** | Federation | −50% Cohesion loss from new members |
| **Join or Die** | President | Diplomacy war Gains the Establish Hegemony war goal |
| Level 4 (8400 XP) | **Universal Service** | Members | +5% Resources from jobs (no effect if president) |
| **Political Overseers** | Members | - Diplomacy migration pact No Migration Treaty upkeep between members - Diplomacy research agreement No Research Agreement upkeep between members |
| **Sanctity of Office** | President | Influence +1 Federation influence gain |
| Level 5 (18000 XP) | **Stronger Together** | Members | Damage +25% Damage to endgame crisis factions |
| **Unifying Might** | President | - Federation fleet unity Monthly unity equal to 10% of federation fleet size - (e.g. Mod unity produces mult +10% at 100 federation fleet size) |
| **Hegemonic Privilege** | President | Diplomatic weight 10% of every member's diplomatic weight |
### Holy Covenant
| | |
| Federations | Available only with the Federations DLC enabled. |
A Holy Covenant can be formed by any empire that has the Spiritualist ethic or finished the Harmony tradition tree.
| Federation type | Effects | Mod faction approval Faction approval |
| **Holy Covenant** | Intel 50 Base intel cap between members | Faction icons traditionalists Traditionalist: +5 |
| Level | Perks | Affects | Modifier |
| Level 1 (0 XP) | **Holy Covenant** | Members | Unity +10% Monthly unity |
| Level 2 (1200 XP) | **Proselytizing Envoys** | Federation | - Official Each Official assigned to the federation: - +50% Cohesion - Spiritualist +20% Spiritualist ethic attraction |
| **Promotion of Culture** | Members | - Unity +0.5 unity per 100 Civilian Civilians - Civilians get the same ethics-based bonuses as monument jobs |
| **Spread the Holy Word** | President | Divinity of Life +25% Voting strength on Divinity of Life resolutions |
| Level 3 (3600 XP) | **Ecclesiastical Funding** | Members | Holy Covenant trade policy |
| **Heavenly Accord** | Members | +20% Planetary ascension effect |
| **In Pursuit of Ascension** | President | Planetary ascension cost −20% Planetary ascension cost |
| Level 4 (8400 XP) | **Empowerment of the Priestly Class** | Members | - Unification Center Unity designations: - Priest +200 Priest jobs |
| **Saintly Hierarchy** | Members | - Sacred Nexus or equivalent building: - High Priest +100 High Priest jobs |
| **Shroud Delving** | President | - Time −20% Shroud delve cooldown |
| Level 5 (18000 XP) | **A Union of Faith** | Members | - No.pngSpiritualist.pngFanatic spiritualist.pngGestalt consciousness Non-Spiritualist, non-Gestalt empires: - Administrative Offices Bureaucratic buildings replaced with Temple Temples. - Spiritualist.pngFanatic spiritualist Spiritualist empires: - Unity +1 Unity from Priests (category) Priests - +15% Pop growth speed - −30% Mechanical pop assembly speed |
| **Zro Catalysis** | Members | Zro Catalysis edict |
| **Reverent Edicts** | President | +20% Edict fund |
## Cohesion
 Cohesion is a measure of how unified a federation is and ranges from +100 to −100. It has the following effects:
- Each 10 points of cohesion above **0** adds +1 XP per month to a federation, up to +10 at +100 cohesion.
- Each 10 points of cohesion below **0** adds −1 XP per month to a federation, up to −10 at −100 cohesion.
- Each 4 points of cohesion above **0** adds +1 acceptance for changing federation laws.
- Each 4 points of cohesion below **0** adds −1 acceptance for changing federation laws.
- Cohesion below 90 reduces the acceptance for increasing the Centralization Law by −50.
The following incur **immediate** cohesion penalties:
- −100 whenever a member joins or leaves the federation, including when an empire integrates a subject that was also a member.
- −50 whenever the federation type changes
- −10 whenever the federation Centralization Law changes
- −5 whenever any other federation law changes
- −10 whenever a failed vote occurs
The following incur **monthly** cohesion penalties:
- −0.25 for each member of the federation
- −0.15 multiplied by the number of different ethics, minus 3 (*moderate and fanatic ethics of the same type will count as different ethics*)
- −0.5 for each opposed ethics (*Two opposing fanatics, or any combination with only a single fanatic will only count for one set of opposed ethics. Normal and fanatic on one side, and fanatic or normal and fanatic on the other will count for two.*)
- −100 for not having at least 2 members
Cohesion can only be increased by assigning an Official to the federation. Each leader level increases cohesion each month by +1. AI empires will always assign an Official to the federation.
If a federation loses the experience required for a level and fails to raise it above the required limit within 90 days, the federation level will downgrade and remove all perks from the previously held level. A federation's experience is capped at 20,000XP.
## Federation fleet
Federations that have their Fleet Contribution law set to anything other than *None* feature a joint fleet, controlled by the current federation president, in addition to the forces of the separate member empires. Federation fleets cost no maintenance and use the federation fleet capacity, which every member contributes to based on the Fleet Contribution law, up to 3000. The fleets cannot exceed this cap. The Entente Coordination tradition doubles the naval capacity contribution of the members that adopt it while not reducing their own further. The command limit of federation fleets is increased by the non repeatable technologies of federation members (repeatable technologies, civics, traditions and ascension perks are not taken into account).
The president designs the federation fleet ships via a special ship designer available in the federation menu and may use any technology available to any member empire. Regular ship designs cannot be used to build federation ships. The president's empire is responsible for commanding the federation fleets. Federation law determines whether any member of the federation or only the president's empire can build ships for the federation fleet. Any AI federation member's research of a component-unlocking technology will auto-update the default federation designs, but not any player-created ones, adding theirs to the list instead. Since their designs are considered newer, if you update your federation fleets at this time, your fleet will become their design, which can be undesirable.
If a federation is disbanded, so is the federation fleet.
 The federation fleet has its own Titan limit of up to 4, which does not affect the number of Titans its members can construct individually.
 If any federation member has the Artificial Breeding technology, space fauna can also be designed for federation fleets.
## Federation laws
Federation laws dictate how the federation operates and customize certain aspects of a federation. Any federation member can propose a law change. Hovering over any law will list the federation members that will support or oppose it. A failed vote adds −10 cohesion.
### Federation Centralization
Federation Centralization determines what Federation laws are available and is limited by the current federation level. Raising centralization will incur increasingly higher costs to cohesion. Enacting any option adds −10 cohesion.
| Option | Federation cohesion Monthly cohesion | Intel Member intel cap | Required level | Description |
| Minimal | **0** | +10 | 1 | *The Federation's influence over its members is kept at a minimum.* |
| Low | −1 | +20 | 2 | *The level of Federation influence over member states are kept very low.* |
| Medium | −2 | +30 | 3 | *The Federation has a good deal of influence over its members, while still allowing some independent governing.* |
| High | −3 | +40 | 4 | *The Federation's influence over its member states is almost absolute.* |
| Very High | −4 | +50 | 5 | *The Federation has sovereign control over how member states are being governed.* |
### Fleet Contribution
The Fleet Contribution law determines how much naval capacity is transferred from federation members to the federation fleet. The availability of this law is heavily affected by the federation type. Enacting any option other than *None* adds −5 cohesion.
| Option | Federation cohesion Monthly cohesion | Mod country federation fleet contribution Transferred naval capacity | Naval capacity Federation fleet capacity | Required centralization | | | | | |
| Federation military Martial Alliance | Federation hegemony Hegemony | Federation default Galactic Union | Federation trade Trade League | Federation spiritualist Holy Covenant | Federation research Research Cooperative |
| **None** | **0** | 0 | 0 | Minimal | Minimal | Minimal | Minimal | Minimal | Minimal |
| **Low** | −0.25 | 10% | 1000 | Minimal | Minimal | Low | Low | Medium | Medium |
| **Medium** | −0.5 | 20% | 2000 | Low | Low | Medium | Medium | Very High | Very High |
| **High** | −0.75 | 30% | 3000 | Medium | High | High | Very High | No | No |
#### Federation Fleet Construction
The Federation Fleet Construction law determines who can build ships for the federation fleet.
| Option | Effects | Required Centralization | DLC |
| **Everyone** | All members can build ships for the federation fleet | Minimal | |
| **Only Leader** | Only the federation president can build ships for the federation fleet | Low | Federations |
### Succession Type
The Succession Type law determines how the next federation president is chosen once their term is up. Enacting any option other than *Rotation* adds −5 cohesion.
| Option | Federation cohesion Monthly cohesion | Effects | Required centralization | DLC |
| **Rotation** | −0.5 | Leadership is rotated among each Federation member | Minimal | |
| **Strongest** | −1 **0** if Federation hegemony Hegemony | The empire with the highest succession power becomes the next president | High Minimal if Federation hegemony Hegemony | |
| **Random** | **0** | The next president is chosen randomly | Minimal | Federations |
| **Challenge** | **0** | The empire that wins the challenge becomes the next president | Low | Federations |
#### Succession Power
If the Succession Type law is set to *Strongest*, then this law will define what criteria is used to determine which empire is "the strongest". This category is not visible with any other succession type. Enacting any option adds −5 cohesion.
| Option | Effects | DLC |
| **Economy** | Chooses the president based on economic power | |
| **Diplomatic Weight** | Chooses the president based on diplomatic weight | |
| **Technology** | Chooses the president based on technology level | Federations |
| **Fleets** | Chooses the president based on fleet power | Federations |
#### Challenges
If the Succession Type law is set to *Challenge*, then this law will define what the challenge for determining the next president will be. This category is not visible with any other succession type. Empires that are subjects or do not meet the challenge requirements will be forced to drop out from the competition.
| Challenge | Description | Empire drops out if |
| **Arena Combat** | The rulers of all federation members fight in an arena battle, and the winner becomes president while all losers are killed. Each ruler has a chance to win based on a variety of factors. Odds are capped at −18 and +500. | Condition | Odds0 | | --- | --- | | Empire ethics | - Fanatic militarist Fanatic Militarist: +10 - Militarist: +5 - Pacifist: −5 - Fanatic pacifist Fanatic Pacifist: −10 | | Empire civics | - Warrior Culture: +20 - Citizen Service: +6 | | Ruler's leader traits (any tier) | - Leader trait bg psionics.pngLeader trait psionic chosen one.pngChosen One Chosen leader trait Leader trait bg psionics.pngLeader trait psionic chosen one.pngChosen One Chosen One Leader trait bg psionics.pngLeader trait composer chosen.pngChosen of the Composer Chosen of the Composer Leader trait bg psionics.pngLeader trait eater chosen.pngChosen of the Eater Chosen of the Eater Leader trait bg psionics.pngLeader trait instrument chosen.pngChosen of the Instrument Chosen of the Instrument Leader trait bg psionics.pngLeader trait cradle chosen.pngChosen of the Cradle Chosen of the Cradle Leader trait bg psionics.pngLeader trait whisperers chosen.pngChosen of the Whisperers Chosen of the Whisperers Leader trait bg psionics.pngLeader trait shroudshaper.pngShroudshaper Shroudshaper Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait psionic leader.pngLeader trait overlay councilor.pngThe Passenger The Passenger : +500 - Leader trait bg psionics.pngLeader trait psionic leader.pngPsychic Psychic: +25 - Leader trait bg basic.pngLeader trait mercenary warrior.pngMercenary Warrior Mercenary Warrior: +25 - Leader trait bg basic.pngLeader trait synthetic.pngSynth Synth: +20 - Leader trait bg basic.pngLeader trait cyborg.pngCyborg Cyborg: +15 - Leader trait bg basic.pngLeader trait butcher.pngButcher Butcher: +18 - Leader trait bg basic.pngLeader trait resilient.pngResilient Resilient: +5 - Leader trait bg basic.pngLeader trait adaptable.pngAdaptable Adaptable: +3 - Leader trait bg basic.pngLeader trait army veteran.pngLeader trait overlay councilor.pngArmy Veteran Army Veteran: +3 - Leader trait bg basic.pngLeader trait restrained.pngCareful Careful: +3 - Leader trait bg basic.pngLeader trait trickster.pngTrickster Trickster: +3 - Leader trait bg basic.pngLeader trait aggressive.pngLeader trait overlay councilor.pngaggressive Aggressive: +2 - Leader trait bg basic.pngLeader trait retired fleet officer.pngLeader trait overlay councilor.pngRetired Fleet Officer Retired Fleet Officer: +2 - Leader trait bg basic.pngLeader trait eager.pngEager Eager: +1 - Leader trait bg negative.pngLeader trait stubborn.pngStubborn Stubborn: +1 - Leader trait bg negative.pngLeader trait armchair commander.pngArmchair Commander Armchair Commander: −3 - Leader trait bg negative.pngLeader trait lethargic.pngLethargic Lethargic: −3 - Leader trait bg negative.pngLeader trait substance abuser.pngSubstance Abuser Substance Abuser: −5 - Leader trait bg basic.pngLeader trait bureaucrat.pngUnifier Unifier: −10 - Leader trait bg basic.pngLeader trait intellectual.pngIntellectual Intellectual: −10 | | Ruler's species traits | - Very Strong: +15 - Strong: +10 - Resilient: +6 - Robust: +6 - Lithoid: +5 - Survivor: +3 - Trait robot survivor Radiation Shielding: +3 - Quick Learners: +2 - Talented: +2 - Slow Learners: −2 - Weak: −10 | | Gestalt consciousness Gestalt Consciousness Ruler died and a new one hasn't been chosen yet |
| **Psionic Battle** | The psionic Pops of all federation members fight in an arena. Before the fight, each empire will be offered to pay Zro to increase its odds of winning. Each empire's odds to win, capped at 400, are calculated by the following: - +1 per pop group with the Psionic Latent Psionic trait - +3 per pop group with the Psionic trait - +40 scaling based on Telepath jobs - +40 if the empire paid 100 Zro - +60 if the empire paid 500 Zro - +80 if the empire paid 1000 Zro | No pops have the Psionic or Trait latent psionic species Latent Psionic trait |
| **Golden Rule** | Each member is offered the chance to pay and place a bid or drop out. If multiple members placed a bid, then the offer is given again to those members. Bidding continues until all but one empire have dropped out. This remaining empire then becomes the new president and will also gain the option to invest the bids placed by all members, distribute them, or appropriate them. - Investing will give all federation members Trade value +10% trade from jobs and Energy Credits +5% energy credits for a year - Distributing will refund each member Energy Credits energy credits based on the sum of bids made by all members - Appropriating will grant the president Energy Credits energy credits based on the sum of bids made by all members and give Energy Credits +5% energy credits and Diplomacy opinion −100 opinion with all federation members for 50 years A bid value is determined based on the federation president's stored Energy Credits energy credits. | President's Energy Credits | Bid | | --- | --- | | 0-10000 | 2500 | | 10000-100000 | 5000 | | 100000+ | 10000 | | Base sum | Redistribution value | Appropriation value | | --- | --- | --- | | 0-10000 | 1000 | 7000 | | 10000-100000 | 2500 | 15000 | | 100000+ | 5000 | 75000 | | Empire refuses to pay or can't afford to place a bid |
| **Thesis Defense** | Each member empire assembles a team consisting of up to five recruited scientists. The Head of Research will always join if present. Each team has a chance to win based on the traits of each team member. Each odds adjustment is applied or not based on the number of team members that meet its condition. | No. of leaders with trait | Condition | Odds0 | | --- | --- | --- | | — | Base weight | 20 | | 1+ | Leader trait bg basic.pngLeader trait adaptable.pngAdaptable Adaptable | +10 | | 1+ | Leader trait bg basic.pngLeader trait eager.pngEager Eager | +5 | | 1+ | Leader trait bg basic.pngLeader trait meticulous.pngPerfectionist Perfectionist | +10 | | 1+ | Leader trait bg negative.pngLeader trait substance abuser.pngSubstance Abuser Substance Abuser | +10 | | 2+ | Leader trait bg negative.pngLeader trait substance abuser.pngSubstance Abuser Substance Abuser | −20 | | 1+ | Leader trait bg basic.pngLeader trait spark of genius.pngLeader trait overlay councilor.pngSpark of Genius Spark of Genius | +20 | | 1+ | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait hyper focus.pngLeader trait overlay councilor.pngHyper Focus Hyper Focus | +10 | | 2+ | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait hyper focus.pngLeader trait overlay councilor.pngHyper Focus Hyper Focus | −20 | | 1+ | Leader trait bg society.pngLeader trait overlay veteran.pngLeader trait expertise statecraft.pngLeader trait overlay councilor.pngExpertise: Statecraft Expertise: Statecraft | +10 | | 1 | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait expertise blank.pngLeader trait overlay councilor.pngExpertise trait Any Expertise trait | +5 | | 2+ | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait expertise blank.pngLeader trait overlay councilor.pngExpertise trait Any Expertise trait | −10 | | 1+ | Leader trait bg basic.pngLeader trait custom ai assistant.pngCustom AI Assistant Custom AI Assistant | +10 | | 1+ | Leader trait bg basic.pngLeader trait sapient ai assistant.pngSapient AI Assistant Sapient AI Assistant | +20 | | 1+ | Leader trait bg basic.pngLeader trait scroll.pngTowel-bearer Towel-bearer | +9 | | 1+ | Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait curator.pngLeader trait overlay councilor.pngCurator Curator | +10 | | 1+ | Leader trait bg psionics.pngLeader trait psionic chosen one.pngChosen One Chosen One | +30 | | 1+ | Leader trait bg psionics.pngLeader trait psionic leader.pngPsychic Psychic | +10 | | 1+ | Leader trait bg basic.pngLeader trait erudite.pngErudite Erudite | +15 | | 1+ | Leader trait bg basic.pngLeader trait cyborg.pngCyborg Cyborg | +10 | | 1+ | Leader trait bg basic.pngLeader trait synthetic.pngSynth Synth | +5 | | 1+ | Leader trait bg negative.pngLeader trait paranoid.pngLeader trait overlay councilor.pngParanoia Paranoia | −5 | | 1+ | Leader trait bg negative.pngLeader trait stubborn.pngStubborn Stubborn | −5 | | 2+ | Leader trait bg basic.pngLeader trait carefree.pngIntuition Intuition | −10 | | — | No other empire in the federation has Superior or Overwhelming technology | +40 | | — | No other empire in the federation has Equivalent technology | +30 | | — | One other empire in the federation has Superior or Overwhelming technology ***and*** more than one other empire has Inferior or Pathetic technology | +20 | | — | Another empire in the federation has Overwhelming technology | ×0.1 | | — | Per technology researched | +1 | | — | Per **repeatable** technology researched | +1 | | Empire does not have at least three scientists |
| **Spiritual Conclave** | Each member of the federation is ranked by the percentage of priest category and mortal initiate jobs worked, times two, then multiplied by a number of factors, summarized below. | Factor | Source0 | | --- | --- | | ×1−(percentage) | Percentage of robot pops | | ×1+(0.1×total) | Total ascension tier levels | | ×1.1 | Spiritualist | | ×1.25 | Fanatic spiritualist Fanatic Spiritualist | | ×1.25 | Psionics finisher | | ×5 | Ruler has Leader trait bg psionics.pngLeader trait psionic chosen one.pngChosen One Chosen One trait | | ×1.25 | Owns the Head of Zarqlan | | ×1.25 | Owns a Holy World | | ×1.25 | Has three consecrated worlds | | ×0.75 / ×1.25 | 8.3% chance of either random factor | | ×0.85 / ×1.15 | 16.6% chance of either random factor | | ×0.95 / ×1.05 | 25% chance of either random factor | | ×1+(total) | Total bribe value | | −100 | Gestalt consciousness Gestalt Consciousness | | −1000 | Is a Diplomacy isvassal subject | Each independent member has two chances to influence the ranking by increasing the "bribe value". This requires an amount of unity per owned planet, specifically, 600 (+0.15), 1800 (+0.3), or 5400 (+0.5). The second time there is also an option to pay Energy Credits Energy equal to the amount of pops in the empire to add +2 to the bribe value, but there is a 25% chance (set at the beginning of the conclave) for this option to add −0.5 instead. The total bribe value can thus vary between −0.5 and 2.5. The highest ranked empire becomes the new leader. | |
### Succession Term
The Succession Term law determines the length of the federation president's term and thus how often the president changes. This law cannot be changed if any federation member is at war.
| Option | Effects |
| **10 Years** | Succession happens every 10 years |
| **20 Years** | Succession happens every 20 years |
| **30 Years** | Succession happens every 30 years |
| **40 Years** | Succession happens every 40 years |
| **Status Change** | Succession happens when a member surpasses the president by 25% Only available with *Strongest* succession |
### Automatic agreements laws
The following laws automatically gives the federation certain diplomatic agreements.
| Option | Effects | Required centralization | DLC |
| Commercial Pacts | | | |
| **Disabled** | - Members do not get automatic Diplomacy commercial pact Commercial Pacts, or Diplomacy waystation Wayline Pacts with each other - Unavailable for Federation trade Trade League federations | Minimal | |
| **Enabled** | Membersget automatic Diplomacy commercial pact Commercial Pacts, or Diplomacy waystation Wayline Pacts with each other | - Very High - High if Federation default | |
| Research Agreements | | | |
| **Disabled** | - Members do not get automatic Diplomacy research agreement Research Agreements with each other - Unavailable for Federation research Research Cooperative federations | Minimal | |
| **Enabled** | Members get automatic Diplomacy research agreement Research Agreements with each other | - Very High - High if Federation default | |
| Free Migration | | | |
| **Disabled** | Members do not get automatic Diplomacy migration pact Migration Treaties with each other | Minimal | |
| **Enabled** | Members get automatic Diplomacy migration pact Migration Treaties with each other | Medium | Federations |
### Other federation laws
Without the Federations DLC, the following categories only have a single available option. Enacting any option, except in the *Can Subjects Join* category, adds −5 cohesion.
| Option | Federation cohesion Monthly cohesion | Effects | Required centralization | DLC |
| Can Subjects Join | | | | |
| **No** | **0** | - Subject empires can join the federation only if invited by or asking their overlord - Existing subjects of federation members are kicked from the federation when this law is passed - Unavailable for Federation hegemony Hegemony federations | Minimal | |
| **Yes** | **0** | - Subject empires automatically join or leave the federation with their overlord - Existing subjects of federation members join the federation when this law is passed - A new federation will have this law set automatically unless the members propose and affirm the "No" law | Minimal | Federations |
| Vote Weight | | | | |
| **Equal** | **0** | Each member has equal voting power | Minimal | |
| **Diplomatic** | **0** | The voting power of each member is determined by their Diplomatic weight diplomatic weight | Medium | Federations |
| War Declaration | | | | |
| **Unanimous Vote** | **0** | All members must agree to declare war | Minimal | |
| **Majority Vote** | **0** | A majority of voting power is required to declare war | - Minimal if Federation hegemony - Low | Federations |
| **President Decides** | −0.5 | The federation president alone approves whether to declare war | High | Federations |
| Invite Members | | | | |
| **Unanimous Vote** | **0** | All members must agree to invite or accept a new member | Minimal | |
| **Majority Vote** | **0** | A majority of voting power is required to invite or accept a new member | Low | Federations |
| **President Decides** | −0.25 | The federation president alone approves whether to invite or accept a new member | - Minimal if Federation hegemony - High | Federations |
| Kick Members | | | | |
| **Majority Vote** | **0** | A majority of voting power is required to kick a member | Minimal | |
| **President Decides** | −0.5 | The federation president alone approves whether to kick a member | - Minimal if Federation hegemony - Very High | Federations |
| Separate Treaties | | | | |
| **Allowed** | **0** | Members can sign Diplomacy commercial pact Commercial Pacts, Diplomacy migration pact Migration Treaties, Diplomacy research agreement Research Agreements or Diplomacy waystation Wayline Pacts with outside empires | Minimal | |
| **Prohibited** | −0.1 | Members cannot sign Diplomacy commercial pact Commercial Pacts, Diplomacy migration pact Migration Treaties, Diplomacy research agreement Research Agreements or Diplomacy waystation Wayline Pacts with outside empires | Low | Federations |
## Joint operations
Once 60 years pass, if a federation has reached at least level 2 and is at peace, its president may be offered the choice to start a joint project with the other federation members. The joint project lasts 10 years and requires each member to individually complete a special project.
### Ephemeral Puzzle
** Galactic Union** and ** Research Cooperative** federations have the objective of studying a space aurora. Each member is given a choice to start a special project above its capital starbase that requires a scientist in the capital system and 200 physics research.
Completing the special projects brings a choice to free or trap the cloud; either choice progresses the project, but affects which final outcome is received. The joint operation ends after 3 years, or completes when every participating member finishes the special project.
| Outcome | Federation effects | Member effects | Scope | Duration |
| **All participating members freed the cloud** | +30 Cohesion | - *Cloud's Boon* empire modifier: - Physics research +10% Physics research - Society research +5% Society research | Empire | 10 years |
| **Some participating members trapped the cloud and some freed it** | | - *Dismembered Cloud* empire modifier: - Physics research +10% Physics research | Empire | 6 years |
| **All participating members trapped the cloud** | +20 Cohesion | - *A Cloud Ensnared* planet modifier: - Physics research +10% Physics research - −5% Happiness - Immigration pull −20% Immigration pull | Capital | 4 years |
If the project was not completed, it can happen again after 20 years.
### Logistics Remodelling
** Trade League** federations have the objective of creating a shipping standard. Within two years, each member must generate at least 50 trade in an owned system.
After two years, all member empires gain −10% trade from jobs. Empires that succeeded gain +5% consumer goods and if they have a Offworld Trading Company in the system, their −10% trade from jobs modifier is reduced to −5% trade from jobs. Empires that succeeded are issued a special project on the system's starbase that requires a construction ship.
| Outcome | Member effects | Duration |
| **Member failed to generate Trade value 50 trade in a system** | Trade value −10% Trade from jobs | Until the joint operation is complete |
| **Member generated Trade value 50 trade in a system** | - Trade value −10% Trade from jobs - Consumer goods +5% Consumer goods | Until the joint operation is complete |
| - **Member generated Trade value 50 trade in a system** - Sb offworld trading company Offworld Trading Company present in the system | - Trade value −5% Trade from jobs - Consumer goods +5% Consumer goods | Until the joint operation is complete |
Once each member completes the special project, all modifiers are removed and the joint operation is completed. The joint operation also ends if 15 years pass before all members complete their projects.
| Outcome | Effects | Duration |
| **All members participated** | - Participating members gain *Fully Streamlined Logistics* empire modifier: - Trade value +12% Trade from jobs | Permanent |
| **Not all members participated** | - Participating members gain *Streamlined Logistics* empire modifier: - Trade value +10% Trade from jobs | Permanent |
| **No members participated** | Federation loses Federation cohesion 50 cohesion | |
### Joint Military Exercises
** Martial Alliance** federations have a federation-wide fleet exercise as their objective. Members that agree gain a temporary +50 opinion with the president while those that refuse gain −50 opinion with the president. If more than half of the members refuse, the federation loses 100 cohesion and the president loses 50 influence.
If at least half of the members agree, the president and all members that agreed are given a location in the Situation Log which they must reach with a fleet of at least 15 ships within 6 years. Once each member reaches the location, a hostile fleet of 5-9 ships appears for each participating member and must be defeated within 30 days. Once the fleets are defeated or not, the joint operation is completed.
Members succeed if they complete the project and destroy the hostile fleet before 30 days pass; they fail otherwise. Members who refused to participate also count as failing.
| Outcome | Federation effects | Member effects | Duration |
| **All members succeeded** | +100 Cohesion and +1000 experience | +15% Ship fire rate | 25 years |
| **More members succeeded than failed** | +50 Cohesion and +500 experience | +15% Ship fire rate | 25 years |
| **More members failed than succeeded** | −25 Cohesion | −15% Ship fire rate | 25 years |
| **No members succeeded** | −50 Cohesion | −15% Ship fire rate | 25 years |
This joint operation can be repeated once every 50 years.
### A Celebration of Unity and Leadership
** Hegemony** federations have the objective of building a monument. Members that agree gain temporary +100 opinion with the president, while those that refuse gain temporary −150 opinion with the president. Members which cannot access the president's capital system are not considered. If more than half of the members refuse, the federation loses 100 cohesion and the president loses 50 influence.
If at least half of the members agree, all members that agreed are issued a special project above the president's capital which requires a construction ship and takes a year to complete, while the president is issued a special project to give at most two members +35% attraction towards the president's ethics for 20 years, which requires a science ship and takes 6 months to complete. Any member that finishes the special project gains temporary +50 opinion with the president.
Once all member special projects are finished, the joint operation is completed.
| Outcome | Federation effects | President effects |
| **All members agreed and completed the special project** | +100 Cohesion +1000 experience | - D monument in space *Federation Monument* on capital: - Monthly influence +0.5 Influence |
| **More members completed the project than didn't or refused** | +50 Cohesion +500 experience | - D monument in space *Federation Monument* on capital: - Monthly influence +0.25 Influence |
| **Two or more members completed the project, but more didn't or refused** | +25 Cohesion +250 experience | |
| **No members completed the project** | −50 Cohesion | Loses Influence 50 Influence. |
| **More than half members refused** | −100 Cohesion |
If the monument is not completed (the president didn't gain the planetary feature), the project can happen again after 50 years, but only for a different president. A current project will be canceled if the federation president changes.
### Federation Ecumenical Council
** Holy Covenant** federations have the objective of creating a unified dogma. Within the next 300 days, each member will receive two events where they have an arrogant option (gain Influence and/or Unity or not pay anything) and a humble option (receive no reward or pay Influence and/or Energy). Depending on the event, certain civics will provide an additional option with increased benefits.
Each member is also given the option to assign a leader to the project for 300 days. Accepting counts as a humble option while refusing counts as an arrogant option.
- If the number of humble choices was greater than the number of arrogant choices, each member will gain +20% Unity from Jobs for 20 years and the federation will gain +3 Monthly Federation XP for 20 years.
- If the number of humble choices was equal to the number of arrogant choices, each member will gain +20% Unity from Jobs for 10 years and the federation will gain +3 Monthly Federation XP for 10 years.
 Gestalt Consciousness empires cannot take part in the project and will not receive any rewards. This joint operation can be repeated once every 50 years.


---

<!-- page: Galactic Community | wiki version tag: 4.5 | potentially outdated: false | DLC: BioGenesis, Federations, First Contact, MegaCorp, Nemesis, Nomads -->
# Galactic Community
The Galactic Community
The **Galactic Community** is a governing body where each member empire can vote on laws that affect all other member empires. Any empire that established communications with a Galactic Community member is able to join or leave. Leaving the Galactic Community costs between 100 and 500 influence, depending on Empire Size. If an empire leaves, it will be unable to rejoin for 20 years and suffer a permanent −30 opinion penalty with the current Galactic Community members until it rejoins. Members of the Galactic Community are automatically given communications if they haven't encountered each other yet. Genocidal empires cannot join the Galactic Community.
## Formation
Once an empire that is not Gestalt Consciousness or Fanatic Purifiers has established communications with at least 70% of the other empires in the galaxy (at least 3 non-Genocidal empires must exist), all non-Genocidal empires will be invited to form the Galactic Community. If at least 3 empires agree, the Galactic Community will be created, and all empires that voted to form will be members. When the option to form or join the Galactic Community is offered, AI empires will vote with the following weights:
| Yes | No |
| - **15** - +3 if Xenophile - +10 if Fanatic xenophile Fanatic Xenophile - +10 if either of: - Diplomatic Corps - Public Relations Specialists - Empath - Rogue Servitor | - **5** - +3 if Xenophobe - +10 if Fanatic xenophobe Fanatic Xenophobe |
Joining the Galactic Community after it has formed costs 100 influence.
| | |
| Nomads | Available only with the Nomads DLC enabled. |
The Champion's Forge Live! enclave will appear after the Galactic Community has been formed.
## Senate
The Galactic Senate is where resolutions are proposed and voted. It goes through two recurring phases.
When the Senate is in **Recess**, no resolution is voted on. When the recess ends, the proposed resolution with the highest diplomatic support will be put in Session. An empire that’s part of the Galactic Council can declare a resolution an emergency measure every 20 years, instantly ending the recess. A recess lasts 720 days.
When the Senate is in **Session**, all empires vote on the debated resolution. Supporting or opposing a resolution will add an empire’s diplomatic weight to either side while abstaining will not add diplomatic weight to either side. All empires can change their vote every 4 months. When the session ends, the resolution is passed if the total Diplomatic weight of empires that supported it exceeds the total Diplomatic weight of empires that opposed it. A Session lasts 1440 days. An empire that’s the Custodian can end a session after half its time has passed.
### Diplomatic weight
Diplomatic weight is a measure of how influential an empire is within the senate and determines its power when supporting or opposing resolutions that are proposed or voted on. Diplomatic weight is gained from fleet power, economy, technology and pops. Assigning an Official to the galactic community increases diplomatic weight by +10% per leader level.
- **Economic weight** is 15% of the empire’s economic power
- **Fleet power weight** is 2.5% of fleet power
- **Technology weight** is 40% of technology level
- **Pops weight** is the sum of each pop’s contribution which is described by:
 {\displaystyle {\text{Pop's weight}}=2\cdot {\text{Pop's happiness}}+1}
 . The political power of the pop is not considered. All pops that are not affected by happiness contribute 1 to diplomatic weight from pops. Pops that have subversive jobs do not contribute.
### Voting
When a resolution comes to the Senate floor, all member empires can support, oppose, or abstain. The total diplomatic weight of empires supporting and opposing the resolution is compared and the side with the higher total prevails. By spending 10 Influence per favor, any member can use up to 10 favors from each member voting opposite to themselves to add 10% of that member's diplomatic weight to their side of the vote; this does not reduce that member's diplomatic weight. Only 100 favors total may be used per resolution.
### Resolutions
Resolutions are laws passed by the Galactic Senate and affect every member of the Galactic Community. Any member can propose a resolution at any time, which is then added to the proposal list. Each member can only propose one resolution in the list. After a resolution is added to the list, all member empires can support it, oppose it or abstain, which determines its Diplomatic Support. The total Diplomatic Support or a resolution also determines its place in the list.
There are 5 resolution trees, each one containing at least two resolution lists. Most resolution lists contain 5 resolutions each, which must be passed in order, in addition to the option to vote to repeal the current highest level resolution in a list. Sanction resolution lists contain 3 resolutions each. Once a resolution passes, another resolution from the same list, including the option to repel the new resolution, cannot be proposed until a resolution from another list is voted on.
The resolutions, depending on their tier, require 100, 150, 200, 250 or 300 Influence to propose. An empire can withdraw its own proposed resolution to propose another one but the cost is not refunded. Proposing to repeal a resolution costs as much as it took to initially propose it.
When a resolution that bans a policy is passed, all members of the Galactic Community that use it are given the option to change the policy every 10 years as long as their ethics allow.
An empire that has proposed a resolution will gain for 6 years +5% Diplomatic weight if the resolution passes and −5% diplomatic weight if it fails.
AI empires will never vote for resolutions that would cause them to be in breach of Galactic Law and will always vote for repealing them. If the AI is neutral on an issue, it will vote solely based on its Opinion of the empire that proposed the resolution and will not use Favors to influence voting.
 Gestalt Consciousness empires are not affected by modifiers that have no effect on their pops or planets, making certain resolutions have fewer drawbacks or benefits than they would for other empires.
| Resolution galactic commerce Galactic Commerce | | | | |
| Buzzword Standardization | Leveraged Privateering | Underdeveloped System Utilization | Federations Holistic Asset Coordination | Federations Profit Maximization Engines |
| - Diplomatic weight from economy +20% Diplomatic weight from economy - Trade value +5% Trade from jobs - +5% Bureaucrat upkeep | - Diplomatic weight from economy +40% Diplomatic weight from economy - Trade value +10% Trade from jobs - +5% Bureaucrat upkeep - Naval capacity −10% Naval Capacity | - Diplomatic weight from economy +60% Diplomatic weight from economy - Trade value +15% Trade from jobs - +25% Bureaucrat upkeep - Naval capacity −10% Naval Capacity - Consumer goods +2 from Fleet task passive study action Passive Observation - Consumer goods +8 from Fleet task active study action Aggressive Observation | - Diplomatic weight from economy +80% Diplomatic weight from economy - Trade value +20% Trade from jobs - +25% Bureaucrat upkeep - Naval capacity −15% Naval Capacity - Consumer goods +2 from Fleet task passive study action Passive Observation - Consumer goods +8 from Fleet task active study action Aggressive Observation | - Diplomatic weight from economy +100% Diplomatic weight from economy - Trade value +25% Trade from jobs - +25% Bureaucrat upkeep - Naval capacity −15% Naval capacity - Consumer goods +2 from Fleet task passive study action Passive Observation - Consumer goods +8 from Fleet task active study action Aggressive Observation - +10% Resources from jobs - Elite happiness +50% Elite happiness - −25% Pop happiness - +50% Leader Upkeep |
| AI voting | | | | |
| - ×2 Corporate - ×2 Corporate Dominion - ×1.2 Free Traders - ×1.2 Trading Posts - ×0.1 Gestalt consciousness Gestalt Consciousness | - ×2 Corporate - ×2 Corporate Dominion - ×0.8 Militarist.pngFanatic militarist Militarist - ×0.1 Gestalt consciousness Gestalt Consciousness | - ×2 Corporate - ×2 Corporate Dominion - ×1.2 Xenophile.pngFanatic xenophile Xenophile - ×0.1 Gestalt consciousness Gestalt Consciousness | - ×2 Corporate - ×2 Corporate Dominion - ×0.1 Gestalt consciousness Gestalt Consciousness | - ×2 Corporate - ×2 Corporate Dominion - ×1.5 Authoritarian.pngFanatic authoritarian Authoritarian - ×0.5 Egalitarian.pngFanatic egalitarian Egalitarian - ×0.1 Gestalt consciousness Gestalt Consciousness |
| Resolution industrial development Industrial Development | | | | | |
| Regulatory Facilitation | Collective Waste Management | Building a Better Tomorrow | Federations Environmental Ordinance Waivers | Federations Project Cornucopia |
| - Diplomatic weight from economy +20% Diplomatic weight from economy - +2.5% Worker output - +2.5% Menial Drone output - −2% Habitability | - Diplomatic weight from economy +40% Diplomatic weight from economy - +5% Worker output - +5% Menial Drone output - −5% Habitability - +10% Minerals from Jobs - Alloys from jobs +5% Alloys from Jobs | - Diplomatic weight from economy +60% Diplomatic weight from economy - +7.5% Worker output - +7.5% Menial Drone output - −10% Habitability - +15% Minerals from Jobs - Alloys from jobs +5% Alloys from Jobs - +10% Planet Build Speed | - Diplomatic weight from economy +80% Diplomatic weight from economy - +10% Worker output - +10% Menial Drone output - −20% Habitability - +20% Minerals from Jobs - Alloys from jobs +5% Alloys from Jobs - +10% Planet Build Speed - Metallurgist −10% Metallurgist upkeep Colony type picker Additional effects on industrial designations: - - Forge World Foundry: Metallurgist +5% output - Factory World Factory: Artisan +5% output - Industrial World Industrial: MetallurgistArtisan +3.75% output - Refinery World Refinery: Gas RefinerTranslucerChemistMenu icon strategic resource +10% output | - Diplomatic weight from economy +100% Diplomatic weight from economy - +10% Worker output - +10% Menial Drone output - −25% Habitability - +20% Minerals from Jobs - Alloys from jobs +5% Alloys from Jobs - +10% Planet Build Speed - Metallurgist −20% Metallurgist upkeep Colony type picker Additional effects on industrial designations: - - Forge World Foundry: Metallurgist +5% output - Factory World Factory: Artisan +5% output - Industrial World Industrial: MetallurgistArtisan +3.75% output - Refinery World Refinery: Gas RefinerTranslucerChemistMenu icon strategic resource +10% output - Decision default Enabled Project Cornucopia decision |
| AI voting | | | | |
| - ×1.2 Authoritarian.pngFanatic authoritarian Authoritarian - ×1.2 Barbaric Despoilers - ×1.2 Nihilistic Acquisition - ×0.5 Agrarian Idyll - ×0.5 Environmentalist - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×1.2 Authoritarian.pngFanatic authoritarian Authoritarian - ×1.2 Barbaric Despoilers - ×1.2 Nihilistic Acquisition - ×0.5 Agrarian Idyll - ×0.5 Environmentalist - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×1.2 Authoritarian.pngFanatic authoritarian Authoritarian - ×1.2 Barbaric Despoilers - ×1.2 Nihilistic Acquisition - ×0.5 Agrarian Idyll - ×0.5 Environmentalist - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×1.2 Authoritarian.pngFanatic authoritarian Authoritarian - ×1.2 Barbaric Despoilers - ×1.2 Nihilistic Acquisition - ×0.5 Agrarian Idyll - ×0.5 Environmentalist - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×1.2 Authoritarian.pngFanatic authoritarian Authoritarian - ×1.2 Barbaric Despoilers - ×1.2 Nihilistic Acquisition - ×0.5 Agrarian Idyll - ×0.5 Environmentalist - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols |
| Resolution greater good The Greater Good | | | | | |
| Charter of Worker's Rights | Five Year Plans | Greater Than Ourselves | Federations Balance in the Middle | Federations Universal Prosperity Mandate |
| - Diplomatic weight from pops +20% Diplomatic weight from pops - Worker happiness +5% Worker happiness - +10% Refugee attraction - Worker political power +0.1 Worker political power | - Diplomatic weight from pops +40% Diplomatic weight from pops - Worker happiness +5% Worker happiness - +20% Refugee attraction - Worker political power +0.25 Worker political power - Living standards Banned Basic Subsistence living standard | - Diplomatic weight from pops +60% Diplomatic weight from pops - Worker happiness +5% Worker happiness - +30% Refugee attraction - Worker political power +0.5 Worker political power - Menu icon edicts Enabled Greater than Ourselves edict Pop cat slave Banned Slavery types: - - Pop cat slave Banned Chattel Slavery - Pop cat slave Banned Grid Amalgamation Slavery - Pop cat slave Banned Livestock Slavery - Pop cat slave Banned Orderlies Slavery Living standards Banned Living standards: - - Living standards Banned Stratified Economy - Living standards Banned Basic Subsistence | - Diplomatic weight from pops +80% Diplomatic weight from pops - Worker happiness +5% Worker happiness - +40% Refugee attraction - Worker political power +0.75 Worker political power - Empire sprawl −10% Empire size from pops - −10% Pop housing usage - Menu icon edicts Enabled Greater than Ourselves edict - Pop cat slave Banned Slavery Living standards Banned Living standards: - - Living standards Banned Academic Privilege - Living standards Banned Decent Conditions - Living standards Banned Stratified Economy - Living standards Banned Basic Subsistence | - Diplomatic weight from pops +100% Diplomatic weight from pops - Worker happiness +5% Worker happiness - +50% Refugee attraction - Worker political power +1 Worker political power - Empire sprawl −10% Empire size from pops - −10% Pop housing usage - Stability +5 Stability - −10000 Resource storage capacity - Menu icon edicts Enabled Greater than Ourselves edict - Pop cat slave Banned Slavery Living standards Banned Living standards: - - Living standards Banned Social Welfare - Living standards Banned Identity Sublimation - Living standards Banned Academic Privilege - Living standards Banned Decent Conditions - Living standards Banned Stratified Economy - Living standards Banned Basic Subsistence |
| AI voting | | | | |
| - ×2 Shared BurdensWorker CooperativeRogue ServitorExploration Protocols (either) - ×1.4 Fanatic egalitarian Fanatic Egalitarian - ×1.2 Egalitarian - ×1.2 Agrarian IdyllFree HavenIdealistic FoundationInward Perfection (either) - ×0.8 Aristocratic Elite - ×0.8 Police State - ×0.6 Gestalt consciousness Gestalt Consciousness - ×0.5 Corporate - ×0.45 Authoritarian.pngFanatic authoritarian Authoritarian - ×0 Barbaric DespoilersSlaver GuildsIndentured AssetsOppressive AutocracyNihilistic Acquisition (either) | - ×2 Shared BurdensWorker CooperativeRogue ServitorExploration Protocols (either) - ×1.4 Fanatic egalitarian Fanatic Egalitarian - ×1.2 Egalitarian - ×1.2 Agrarian IdyllFree HavenIdealistic FoundationInward Perfection (either) - ×0.8 Aristocratic Elite - ×0.8 Police State - ×0.6 Gestalt consciousness Gestalt Consciousness - ×0.5 Corporate - ×0.45 Authoritarian.pngFanatic authoritarian Authoritarian - ×0 Barbaric DespoilersSlaver GuildsIndentured AssetsOppressive AutocracyNihilistic Acquisition (either) | - ×2 Shared BurdensWorker CooperativeRogue ServitorExploration Protocols (either) - ×1.4 Fanatic egalitarian Fanatic Egalitarian - ×1.2 Egalitarian - ×1.2 Agrarian IdyllFree HavenIdealistic FoundationInward Perfection (either) - ×0.8 Aristocratic Elite - ×0.8 Police State - ×0.6 Gestalt consciousness Gestalt Consciousness - ×0.5 Corporate - ×0.45 Authoritarian.pngFanatic authoritarian Authoritarian - ×0 Barbaric DespoilersSlaver GuildsIndentured AssetsOppressive AutocracyNihilistic Acquisition (either) | - ×2 Shared BurdensWorker CooperativeRogue ServitorExploration Protocols (either) - ×1.4 Fanatic egalitarian Fanatic Egalitarian - ×1.2 Egalitarian - ×1.2 Agrarian IdyllFree HavenIdealistic FoundationInward Perfection (either) - ×0.8 Aristocratic Elite - ×0.8 Police State - ×0.6 Gestalt consciousness Gestalt Consciousness - ×0.5 Corporate - ×0.45 Authoritarian.pngFanatic authoritarian Authoritarian - ×0 Barbaric DespoilersSlaver GuildsIndentured AssetsOppressive AutocracyNihilistic Acquisition (either) | - ×2 Shared BurdensWorker CooperativeRogue ServitorExploration Protocols (either) - ×1.4 Fanatic egalitarian Fanatic Egalitarian - ×1.2 Egalitarian - ×1.2 Agrarian IdyllFree HavenIdealistic FoundationInward Perfection (either) - ×0.5 Corporate - ×0 No.pngEgalitarian.pngFanatic egalitarian Egalitarian |
| Resolution ecolgical protection Ecological Protection | | | | | |
| Pangalactic Recycling Initiatives | Natural Sanctuaries | Integrated Gardens | Federations Environmental Control Board | Federations The Paradise Initiative |
| - Diplomatic weight from economy −20% Diplomatic weight from economy - −5% Pop Consumer Goods Upkeep - +10% Clear Blocker Time | - Diplomatic weight from economy −40% Diplomatic weight from economy - −5% Pop Consumer Goods Upkeep - +25% Clear Blocker Time - Amenities −5% Pop Amenities Usage - −5% Planet Build Speed | - Diplomatic weight from economy −60% Diplomatic weight from economy - −5% Pop Consumer Goods Upkeep - +50% Clear Blocker Time - Amenities −5% Pop Amenities Usage - −15% Planet Build Speed - +5% Habitability - +5% Food from Jobs - Unity +1 Environmentalist Blocker Unity Bonus | - Diplomatic weight from economy −80% Diplomatic weight from economy - −5% Pop Consumer Goods Upkeep - +100% Clear Blocker Time - Amenities −5% Pop Amenities Usage - −15% Planet Build Speed - +10% Habitability - +10% Food from Jobs - Unity +2 Environmentalist Blocker Unity Bonus - +5% Happiness - Alloys from jobs −10% Alloys from Jobs - −20% Minerals from Jobs - +25% Terraforming Cost - Link=Celestial body Banned Terraforming except to Gaia World - Ship part deluge Banned Using Deluge Machine - Planet Smelter Banned Using Planet Smelter - Fleet order button build megastructure Banned Using Stellar Cannon with more than 50000 Energy | - Diplomatic weight from economy −100% Diplomatic weight from economy - −5% Pop Consumer Goods Upkeep - +200% Clear Blocker Time - Amenities −5% Pop Amenities Usage - −15% Planet Build Speed - +15% Habitability - +20% Food from Jobs - Unity +3 Environmentalist Blocker Unity Bonus - Ranger +100 Rangers from Ranger Lodge per Natural Blocker - +10% Happiness - Alloys from jobs −30% Alloys from Jobs - −50% Minerals from Jobs - +100% Terraforming Cost - +5% Pop Growth Speed - Link=Celestial body Banned Terraforming except to Gaia World - Ship part deluge Banned Using Deluge Machine - Planet Smelter Banned Using Planet Smelter - Fleet order button build megastructure Banned Using Stellar Cannon with more than 50000 Energy |
| AI voting | | | | |
| - ×2 Environmentalist - ×1.2 Agrarian Idyll - ×0.8 No.pngFood Does not use food - ×0.6 Mining Guilds - ×0.6 Rockbreakers - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×2 Environmentalist - ×1.2 Agrarian Idyll - ×0.8 No.pngFood Does not use food - ×0.8 Lithoid founder species - ×0.5 Mining Guilds - ×0.5 Rockbreakers - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols | - ×2 Environmentalist - ×1.2 Agrarian Idyll - ×0.8 No.pngFood Does not use food - ×0.8 Lithoid founder species - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols - ×0.4 Mining Guilds - ×0.4 Rockbreakers | - ×2 Environmentalist - ×1.2 Agrarian Idyll - ×0.5 No.pngFood Does not use food - ×0.5 Lithoid founder species - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols - ×0 Mining Guilds - ×0 Rockbreakers | - ×2 Environmentalist - ×1.2 Agrarian Idyll - ×0.5 PlanetscapersGeo-Engineering Inc.Cultivation DronesGardening Protocol Planetscapers Planetscapers Geo-Engineering Inc. Geo-Engineering Inc. Cultivation Drones Gardening Protocols - ×0 No.pngFood Does not use food - ×0 Lithoid founder species - ×0 Mining Guilds - ×0 Rockbreakers |
| Resolution galactic studies Unchained Knowledge | | | | | |
| Cooperative Research Channels | Astral Studies Network | Advanced Xenostudies | Federations Ethical Guideline Refactoring | Federations Extradimensional Experimentation |
| - Diplomatic weight from technology +20% Diplomatic weight from technology - Research +10% Research Station Output - +5% Starbase Upkeep | - Diplomatic weight from technology +40% Diplomatic weight from technology - Research +20% Research Station Output - +10% Starbase Upkeep - +1 Planet Sensor Range - Solar Panel Network +100% Solar Panels effects - Sb listening post +100% Listening Post effects - Observatory +100% Stellar Observatory effects | - Diplomatic weight from technology +60% Diplomatic weight from technology - Research +30% Research Station Output - +15% Starbase Upkeep - +1 Planet Sensor Range - Solar Panel Network +100% Solar Panels effects - Sb listening post +100% Listening Post effects - Observatory +100% Stellar Observatory effects - Society research +4 from Fleet task passive study action Passive Observation - Society research +6 from Fleet task active study action Aggressive Observation - Unknown +100% Enclave starbase buildings effects - Menu icon policies Banned *Outlawed* Artificial Intelligence policy - Menu icon policies Banned *Non-Interference* Interference policy | - Diplomatic weight from technology +80% Diplomatic weight from technology - Research +40% Research Station Output - +20% Starbase Upkeep - +1 Planet Sensor Range - Solar Panel Network +100% Solar Panels effects - Sb listening post +100% Listening Post effects - Observatory +100% Stellar Observatory effects - Society research +4 from Fleet task passive study action Passive Observation - Society research +6 from Fleet task active study action Aggressive Observation - Unknown +100% Enclave starbase buildings effects - Researcher +10% Researcher Output - Upkeep +25% Researcher Upkeep - −15% Worker and Slave Happiness - Menu icon policies Enabled *Refactored Restrictions* Research Restrictions policy - Menu icon policies Banned *Outlawed* Artificial Intelligence policy - Menu icon policies Banned *Non-Interference* Pre-FTL Interference policy - Menu icon policies Banned *Restrictions Imposed* Research Restrictions policy - Menu icon policies Banned Any but highest Enhancement policy | - Diplomatic weight from technology +100% Diplomatic weight from technology - Research +50% Research Station Output - +25% Starbase Upkeep - +1 Planet Sensor Range - Solar Panel Network +100% Solar Panels effects - Sb listening post +100% Listening Post effects - Observatory +100% Stellar Observatory effects - Society research +4 from Fleet task passive study action Passive Observation - Society research +6 from Fleet task active study action Aggressive Observation - Unknown +100% Enclave starbase buildings effects - Researcher +10% Researcher Output - Upkeep +50% Researcher Upkeep - −15% Worker and Slave Happiness - Menu icon policies Enabled *Refactored Restrictions* Research Restrictions policy - Decision engineering research Enabled Extradimensional Experimentation - Menu icon policies Banned *Outlawed* Artificial Intelligence policy - Menu icon policies Banned *Non-Interference* Interference policy - Menu icon policies Banned *Restrictions Imposed* Research Restrictions policy - Menu icon policies Banned Any but highest Enhancement policy - Time −25 Minimum Crisis Year |
| AI voting | | | | |
| - ×2 AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling Astrometeorology Astrometeorology Weather Exploitation Climate Modeling Climate Modeling - ×1.5 Materialist.pngFanatic materialist Materialist - ×0.75 Spiritualist.pngFanatic spiritualist Spiritualist | - ×2 AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling Astrometeorology Astrometeorology Weather Exploitation Climate Modeling Climate Modeling - ×1.5 Materialist.pngFanatic materialist Materialist - ×0.75 Spiritualist.pngFanatic spiritualist Spiritualist | - ×2 AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling Astrometeorology Astrometeorology Weather Exploitation Climate Modeling Climate Modeling - ×1.5 Materialist.pngFanatic materialist Materialist - ×0.75 Spiritualist.pngFanatic spiritualist Spiritualist - ×0.5 Xenophile.pngFanatic xenophile Xenophile | - ×2 AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling Astrometeorology Astrometeorology Weather Exploitation Climate Modeling Climate Modeling - ×1.5 Materialist.pngFanatic materialist Materialist - ×0.75 Spiritualist.pngFanatic spiritualist Spiritualist - ×0.5 Egalitarian.pngFanatic egalitarian Egalitarian | - ×2 AstrometeorologyWeather ExploitationClimate ModelingClimate Modeling Astrometeorology Astrometeorology Weather Exploitation Climate Modeling Climate Modeling - ×1.5 Materialist.pngFanatic materialist Materialist - ×0.75 Spiritualist.pngFanatic spiritualist Spiritualist |
| Resolution robots bad Divinity of Life | | | | | |
| Comfort the Fallen | Tithe of the Soulless | Right to Work | Federations Silence the Soulless | Federations A Defined Purpose |
| - Diplomatic weight from technology −20% Diplomatic weight from technology - Spiritualist +10% Spiritualist ethics attraction - Unity +5% Unity from jobs | - Diplomatic weight from technology −40% Diplomatic weight from technology - Spiritualist +20% Spiritualist ethics attraction - Unity +10% Unity from jobs - −5% Pop consumer goods upkeep - Upkeep +25% Pop assembler job upkeep - +10% Robot upkeep | - Diplomatic weight from technology −60% Diplomatic weight from technology - Spiritualist +30% Spiritualist ethics attraction - Unity +15% Unity from jobs - −5% Pop consumer goods upkeep - Upkeep +25% Pop assembler job upkeep - +10% Robot upkeep - −25% Mechanical pop assembly speed - Pop job Organic pop priority for jobs | - Diplomatic weight from technology −80% Diplomatic weight from technology - Spiritualist +40% Spiritualist ethics attraction - Unity +20% Unity from jobs - −5% Pop consumer goods upkeep - Upkeep +50% Pop assembler job upkeep - +20% Robot Upkeep - −25% Mechanical pop assembly speed - Diplomatic weight −25% Diplomatic weight for robot empires - Pop job Organic pop priority for jobs - Synthetic Evolution Banned Synthetic Evolution ascension perk | - Diplomatic weight from technology −100% Diplomatic weight from technology - Spiritualist +50% Spiritualist ethics attraction - Unity +30% Unity from jobs - −10% Pop consumer goods upkeep - Upkeep +50% Pop assembler job upkeep - +20% Robot upkeep - −25% Mechanical pop assembly speed - Diplomatic weight −25% Diplomatic weight for robotic empires - +10% Organic pop happiness - Pop job Organic pop priority for jobs - Rogue Servitor Machine empires can become Rogue Servitor - Synthetic Evolution Banned Synthetic Evolution ascension perk - Auth machine intelligence Banned Non-Servitor Machine Intelligence - Menu icon policies Banned *Citizen Rights* Artificial Intelligence policy |
| AI voting | | | | |
| - ×2 Shared Burdens - ×2 Worker Cooperative - ×1.5 Spiritualist.pngFanatic spiritualist Spiritualist - ×1.2 AI personality doesn't use robots - ×1.05 Egalitarian.pngFanatic egalitarian Egalitarian - ×0.85 Authoritarian.pngFanatic authoritarian Authoritarian - ×0.85 Corporate - ×0.75 Materialist.pngFanatic materialist Materialist - ×0.5 Gestalt consciousness Gestalt Consciousness - ×0.5 AI personality exploits robots - ×0.25 AI personality liberates robots - ×0.25 Mechanical founder species - ×0 Machine founder species - ×0 Origins cybernetic creed Cybernetic Creed | - ×1.5 Spiritualist.pngFanatic spiritualist Spiritualist - ×1.2 AI personality doesn't use robots - ×0.8 Gestalt consciousness Gestalt Consciousness - ×0.5 AI personality exploits robots - ×0.25 AI personality liberates robots - ×0 Mechanical founder species - ×0 Machine founder species - ×0 Origins cybernetic creed Cybernetic Creed | - ×1.5 Spiritualist.pngFanatic spiritualist Spiritualist - ×1.2 AI personality doesn't use robots - ×0.8 Gestalt consciousness Gestalt Consciousness - ×0.5 AI personality exploits robots - ×0.25 AI personality liberates robots - ×0 Mechanical founder species - ×0 Machine founder species - ×0 Origins cybernetic creed Cybernetic Creed | - ×1.5 Spiritualist.pngFanatic spiritualist Spiritualist - ×1.2 AI personality doesn't use robots - ×0.8 Gestalt consciousness Gestalt Consciousness - ×0.5 AI personality exploits robots - ×0.25 AI personality liberates robots - ×0 Mechanical founder species - ×0 Machine founder species - ×0 Origins cybernetic creed Cybernetic Creed | - ×100 Rogue Servitor - ×1.5 Spiritualist.pngFanatic spiritualist Spiritualist - ×1.2 AI personality doesn't use robots - ×0.8 Gestalt consciousness Gestalt Consciousness - ×0.5 AI personality exploits robots - ×0.25 AI personality liberates robots - ×0 Mechanical founder species - ×0 Machine founder species - ×0 Origins cybernetic creed Cybernetic Creed |
| Resolution mutual defense Mutual Defense | | | | | |
| The Readied Shield | Military Readiness Act | The Enemy of My Enemy | Federations Castigation Proclamation | Federations Renegade Containment Doctrine |
| - Diplomatic weight from fleet power +20% Diplomatic weight from fleet power - Naval capacity +10% Naval Capacity - +5% Ship Upkeep | - Diplomatic weight from fleet power +40% Diplomatic weight from fleet power - Naval capacity +20% Naval Capacity - +10% Ship Upkeep - Naval capacity Banned Using 50% of galaxy - ×2 if crisis borders them - ×1.25 if crisis controls >20% of galaxy - ×1.2 if Militarist.pngFanatic militarist Militarist - ×1.1 if Xenophile.pngFanatic xenophile Xenophile - ×0.75 if crisis does not border them - ×0.5 if Xenophobe.pngFanatic xenophobe Xenophobe |
| Galactic focus defeat the prethoryn scourge The Prethoryn Scourge | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Prethoryn Scourge | Prethoryn Scourge crisis |
| Galactic focus defeat the unbidden The Unbidden | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Extradimensional Invaders | Extradimensional Invaders crisis |
| Galactic focus defeat the gray tempest The Gray Tempest | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Gray Tempest | Distant Stars Gray Tempest L-Cluster outcome |
| Galactic focus defeat synth queen Cetana | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Synthetic Queen | - The Machine Age The Synthetic Queen crisis - Yes Can see *Cetana's Work* progress |
| Galactic focus defeat the great khan The Great Khan | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Horde | Apocalypse The Horde | - ×2 if Horde borders them - ×1.2 if Militarist.pngFanatic militarist Militarist - ×1.2 if Pacifist.pngFanatic pacifist Pacifist - ×1.1 if Diplomacy issatrapy Satrapy neighbor - ×0.5 if Xenophobe.pngFanatic xenophobe Xenophobe - ×0 if Diplomacy issatrapy Satrapy |
| Galactic focus defeat voidworm plague The Voidworm Plague | Diplomacy open borders All members of the Galactic Community open borders towards each other | Defeat the Voidworms | Grand Archive Voidworm Plague | - ×2 if Voidworms killed at least 20 pops - ×1.2 if Militarist.pngFanatic militarist Militarist - ×1.2 if Xenophile.pngFanatic xenophile Xenophile - ×1.2 if Auth machine intelligence Machine Intelligence - ×0.5 if Xenophobe.pngFanatic xenophobe Xenophobe |
| Galactic focus war in heaven Denounce The First Awakened Empire | Diplomacy hasvassal Bans being a subject of the first awakened empire | End the War in Heaven | Leviathans War in Heaven | - ×2 if awakened empire overlord is not targeted - ×0 if awakened empire overlord is targeted |
| Galactic focus war in heaven Denounce The Second Awakened Empire | Diplomacy hasvassal Bans being a subject of the second awakened empire | End the War in Heaven | Leviathans War in Heaven |
| Galactic focus war in heaven Denounce Both Awakened Empires | Diplomacy hasvassal Bans being a subject of either awakened empire Damage +25% Damage against awakened empires | End the War in Heaven | Leviathans War in Heaven | ×0 if subject of awakened empire |
| Galactic focus threat to galaxy Malevolent Aura | - Diplomacy open borders All members of the Galactic Community open borders towards each other - Tech psionic suppression Every member of the Galactic Community unlocks the Psionic Suppression tech - Diplomacy war Galactic Community declares war on the End of the Cycle Covenant empire | Defeat the End of the Cycle Covenant | Shadows of the Shroud End of the Cycle Covenant empire | - ×10 if Defender of the Galaxy - ×5 if Aura of the End within borders - ×0 Covenant with End of the Cycle |
### Galactic Council
| | |
| FederationsNemesis.pngNomads.pngBioGenesis | Available only with the Federations, Nemesis, Nomads, *or* BioGenesis DLC enabled. |
The Galactic Council can be created by passing the Form Galactic Council resolution, which requires the Galactic Community to be at least a decade old. Members are chosen from the member empires with the highest diplomatic weight every 20 years and have their diplomatic weight increased by +20%, can propose Council denouncement resolutions and can declare a proposed resolution an emergency measure and put it into session immediately once every 20 years. After the Galactic Council is created, the Galactic Reforms resolution list will be added. Which empires can propose these resolutions depends on what DLCs are enabled.
- If the Federations or Nemesis DLCs are enabled every empire can propose them
- If only the Nomads DLC is enabled only empires that have the Defender of the Galaxy ascension perk can propose them
- If only the BioGenesis DLC is enabled only a Control Shattered Fragment fallen empire that awakens can propose them
The Nominate Custodian resolution cannot target empires that are subjects or have a crisis ascension perk. If the resolution is either in the queue or being debated when the targeted empire becomes invalid for it, it is withdrawn.
| Galactic Reform | Influence Cost | Effects | Starts passed | DLC |
| Form Galactic Council | 300 | Galactic Council is formed. | No | FederationsNemesis.pngNomads |
| Abolish Galactic Council | 300 | Galactic Council no longer exists. | Yes | FederationsNemesis |
| Change Council Size: 1 | 200 | 1 empire can be part of the Galactic Council. | No | FederationsNemesis |
| Change Council Size: 2 | 200 | 2 empires can be part of the Galactic Council. | No | FederationsNemesis |
| Change Council Size: 3 | 200 | 3 empires can be part of the Galactic Council. | Yes | FederationsNemesis |
| Change Council Size: 4 | 200 | 4 empires can be part of the Galactic Council. | No | FederationsNemesis |
| Change Council Size: 5 | 200 | 5 empires can be part of the Galactic Council. | No | FederationsNemesis |
| Nominate Custodian | 300 | Targeted Council Member becomes Custodian. | No | Nemesis.pngNomads |
| Unseat Custodian | 200 | The Custodian returns to the Galactic Council. | No | Nemesis.pngNomads |
| Enable Council Veto Power | 150 | Members of the Galactic Council can veto a proposed resolution every 5 years with 300 Influence influence, preventing it from being proposed for 15 years. | No | Federations |
| Remove Council Veto Power | 250 | Members of the Galactic Council cannot veto resolutions. | Yes | Federations |
| Enable Council Denouncement Power | 150 | Council Denouncement resolutions can be proposed. | Yes | Federations |
| Remove Council Denouncement Power | 250 | Council Denouncement resolutions cannot be proposed. | No | Federations |
| Permanent Council Seat | 300 | Targeted empires will always be part of the Galactic Council. | No | Federations |
| Revoke Permanent Council Seat | 300 | Targeted empires will be removed from the Galactic Council. | No | Federations |
#### Crisis declaration
| | |
| Nemesis.pngNomads | Available only with the Nemesis *or* Nomads DLC enabled. |
If there is a Custodian, that empire or members of the Galactic Council can propose crisis declaration Resolutions. Crisis declaration Resolutions cost 300 to propose or repeal. They will start a Total War between the Galactic Community or Galactic Imperium and the target using the Crisis War wargoal and the targeted empire cannot rejoin the Galactic Community or Galactic Imperium. During the war, member empires gain +20% ship build speed and −10% ship upkeep. The war will end prematurely if the resolution is repealed and an empire leaving the Galactic Community will also leave the war.
#### Galactic Custodian
| | |
| Nemesis.pngNomads | Available only with the Nemesis *or* Nomads DLC enabled. |
A Custodian can be chosen from the members of the Galactic Council by passing the Nominate Custodian resolution. Empires that picked any crisis-themed ambition ascension perk, or has the Pompous Purists civic cannot propose the nomination resolution or be nominated. Empires are more likely to approve of a Custodian being nominated if there is a crisis or an Awakened Empire currently active in the galaxy. The Custodian enjoys the following benefits:
- +5 Monthly influence
- +30% Diplomatic weight (replaces the Council bonus)
- −50% Emergency measure cooldown
- −50% Veto cost and cooldown
- Open borders from every member of the Galactic Community
- Can end any session after half its time has passed at the cost of 200 influence
- Can change the Galactic Focus without requiring a resolution at the cost of 100 influence
- Can freeze any resolution, preventing it from being voted on (the empire with the frozen resolution can still withdraw it to propose another one)
- Cannot be targeted by subjugation casus belli
Initially, an empire stays Custodian for 30 years and afterwards returns to the Galactic Council. Any active resolutions passed during Custodianship will remain in effect. These resolutions can be repealed, but additional Custodian resolutions cannot be proposed. Custodians can propose the following unique resolutions for 200 influence:
| Group | Resolution | Influence Cost | Effects | Can be repealed | Requirements |
| Resolution term limits Term Limits | Extend Custodianship | 200 | Time +30 Years Custodian term | No | - No.pngResolution term limits Remove Custodianship Term Limit - Can only be used once |
| Remove Custodianship Term Limit | 200 | Time No Custodian term limit | No | |
| End Custodianship | 200 | - Time The Custodian returns to the Galactic Council - Nomads **If a Defender of the Galaxy custodian defeated two endgame crises, it wins the game** | Yes | |
| Resolution custodian reforms Custodian Reforms | Galactic Mobilization | 200 | - Naval capacity +500 Naval capacity - Trade value −5% Trade from jobs if Individualist - Empire sprawl +2% Empire size from pops if Gestalt | No | |
| Introduce Galactic Standard | 200 | - Influence +1 Monthly influence - Energy Credits −2% Monthly energy | No | |
| Anti-Piracy Initiative | 200 | - Damage +20% Damage to Pirates and Marauders - Energy Credits −3% Monthly energy | No | |
| A United Front | 200 | - Damage +20% Damage to endgame crisis factions - Energy Credits −3% Monthly energy | No | Yes Crisis is occurring |
| Democratic Proceedings | 300 | - Time +7% Senate recess speed per Galactic Council member - Time +7% Senate vote speed per Galactic Council member | Yes | Defenders level 4 Hero ambition level |
| Empower the Council | 300 | - Unknown −5% GDF ship cost - Unity +10% Monthly unity for Galactic Council members - +10% Research speed for Galactic Council members - Diplomatic weight −20% Diplomatic weight for Galactic Council members | Yes | Defenders level 4 Hero ambition level |
| Proclaim the Galactic Imperium | 200 | - Influence Custodian gains 250 Influence - GalacticEmpire mainButton The Galactic Community becomes the Galactic Imperium - Diplomacy federation All members leave all federations they're part of | No | - Resolution term limits Remove Custodianship Term Limit - No War In Heaven is occurring - No.pngAp defender of the galaxy nomads Defender of the Galaxy - No.pngCivic ancient memories of control Control Fused Ascendancy |
| Proclaim the Awakened Galactic Imperium | 200 | - Influence Fused Ascendancy gains 250 Influence - GalacticEmpire mainButton The Galactic Community becomes the Galactic Imperium - Diplomacy federation All members leave all federations they're part of | No | - Resolution term limits Remove Custodianship Term Limit - Civic ancient memories of control Control Fused Ascendancy |
| Resolution galactic institutions Galactic Institutions | Galactic Defense Force | 200 | - Ship The Galactic Defense Force is enabled - Alloys −25% GDF ship alloy cost - Alloys −5% Monthly alloys | Yes | |
| GDF Expansion | 200 | - Naval capacity +2000 Community fleet naval capacity - Alloys −10% GDF ship alloy cost - Alloys −5% Monthly alloys | Yes | Resolution galactic institutions Galactic Defense Force |
| Interstellar Navigation Agency | 200 | - +15% Community space sublight speed - Energy Credits −2% Monthly energy | Yes | |
| Galactic Trade Organization | 200 | - Trade value +10% Trade from jobs - +3% Pop consumer goods upkeep | Yes | |
| GALPOL | 200 | - −15 Crime - Energy Credits −2% Monthly energy | Yes | |
| Paladin Initiative | 300 | - Yes Custodian gains the Paladin Ships special project - Menu icon fleet manager Finishing the special projects unlocks the Paladin Ship for council members - Yes If resolution is repealed all Paladin Ships are destroyed | Yes | - Defenders level 4 Hero ambition level - Resolution galactic institutions Galactic Defense Force |
| Communal Military Drills | 300 | - Damage +5% Ship weapons range - +10% Ship fire rate - +25% Combat disengagement chance - +5% Military ships upkeep | Yes | - Defenders level 4 Hero ambition level - Resolution galactic institutions Galactic Defense Force |
| Supranational Defense Force | 300 | - Naval capacity +700 Community fleet naval capacity - Unknown −20% GDF ship cost - Naval capacity −5% Naval capacity | Yes | - Defenders level 4 Hero ambition level - Resolution galactic institutions GDF Expansion |
| Resolution crisis analysis Crisis Analysis | Crisis Analysis: Extradimensional Invaders | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - Shield −20% Extradimensional Invaders shield hardening - Damage −20% Extradimensional Invaders weapon damage | Yes | - Defenders level 2 Guardian ambition level - Yes Extradimensional Invaders crisis |
| Crisis Analysis: The Contingency | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - Damage −20% Contingency energy weapons damage - −20% Contingency ship weapons range | Yes | - Defenders level 2 Guardian ambition level - Yes The Contingency crisis |
| Crisis Analysis: The Prethoryn Swarm | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - Armor −10% Prethoryn Scourge armor hit points - Evasion −20% Prethoryn Scourge evasion chance | Yes | - Defenders level 2 Guardian ambition level - Yes Prethoryn Scourge crisis |
| Crisis Analysis: The Great Khan | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - −10% Horde sublight speed - Damage −15% Horde damage | Yes | - Defenders level 2 Guardian ambition level - Apocalypse The Horde |
| Crisis Analysis: The Gray Tempest | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - Armor −15% Gray Tempest armor - Armor −50% Gray Tempest strike craft armor | Yes | - Defenders level 2 Guardian ambition level - Distant Stars Gray Tempest L-Cluster outcome |
| Crisis Analysis: The Synthetic Queen | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - −40% Synthetic Queen ship weapons range - Tracking −20% Synthetic Queen accuracy | Yes | - Defenders level 2 Guardian ambition level - The Machine Age The Synthetic Queen crisis |
| Crisis Analysis: Voidworms | 300 | - Energy Credits −10% Monthly energy - −5% Research speed - −10% Voidworm sublight speed - Damage −20% Voidworm damage | Yes | - Defenders level 2 Guardian ambition level - Grand Archive Voidworm Plague |
| Resolution paladins Paladin Initiative | Paladin Focus: Harmony | 300 | Paladin harmony Paladin ships gain the Harmony ability | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Focus: Leadership - No.pngResolution paladins Paladin Focus: Field Testing |
| Paladin Focus: Leadership | 300 | Paladin on my command Paladin ships gain the On My Command ability | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Focus: Harmony - No.pngResolution paladins Paladin Focus: Field Testing |
| Paladin Focus: Field Testing | 300 | Paladin field testing Paladin ships gain the Field Testing ability | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Focus: Harmony - No.pngResolution paladins Paladin Focus: Leadership |
| Paladin Training: Synergy | 300 | - Damage +2.5% Paladin damage reduction per paladin in system - +2.5% Paladin fire rate per paladin in system | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Training: Defense - No.pngResolution paladins Paladin Training: Offense |
| Paladin Training: Defense | 300 | - Evasion +25% Evasion chance for Paladin commanders - +20% Daily shield regen for Paladin commanders | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Training: Synergy - No.pngResolution paladins Paladin Training: Offense |
| Paladin Training: Offense | 300 | - Damage +30% Ship weapons damage for Paladin commanders - Damage +25% Ship weapons range for Paladin commanders | No | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative - No.pngResolution paladins Paladin Training: Synergy - No.pngResolution paladins Paladin Training: Defense |
| Direct Command | 300 | Yes Galactic Custodian can manually control any paladin ship | Yes | - Defenders level 5 Legend ambition level - Resolution galactic institutions Paladin Initiative |
## Galactic Defense Force
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
Galactic Defense Force (GDF for short) is a fleet that can be constructed by the Custodian if they pass the resolution with the same name. GDF fleets do not have any upkeep but are limited to a total Naval Capacity of 1000, which may be expanded by an additional +2000 with the **GDF Expansion** resolution.
GDF fleets do not have a command limit maximum. It is possible to create a single GDF fleet that uses all the GDF Naval Capacity. The GDF Naval Capacity usage is based on the command limit usage of ships instead of their Naval Capacity usage.
The Custodian designs the GDF ships via a special ship designer available in the Galactic Community menu and may use any technology available to any member empire. Regular ship designs cannot be used to build GDF ships. The Custodian is responsible for commanding the GDF fleets. Any AI Galactic Community member's research of a component-unlocking technology will auto-update the default GDF designs, but not any player-created ones, adding theirs to the list instead.
If the Custodian's term ends while the Galactic Defense Force exists, it will become a neutral fleet that patrols Galactic Community space. If the Galactic Community becomes the Galactic Imperium the Galactic Defense Force will become the Imperial Armada and its ship appearance will switch to the Imperial set.
 The GDF has its own separate Titan limit. This starts at 2 Titans and can be expanded by +2 Titans with the **GDF Expansion** resolution. The Titan limit of the GDF is not indicated in game and must be found out experimentally or by using prior knowledge.
 If any Galactic Community member has the Artificial Breeding technology, space fauna can also be designed for the GDF. Due to a bug, Space Fauna must not grow to more mature designs while in the GDF fleet. Letting this happen will cause the GDF fleet to change to custodian ownership (no longer free) with some ships still marked as being GDF. This bug does allow the player to obtain fleets that exceed regular command limit and Titan limit.
 Biological Ships always count as **Juvenile** with regard to calculating the GDF Naval Capacity usage. When fully grown, fleets of Biological Ships consume twice as much actual Naval Capacity if they were player owned. As such using Biological Ships doubles the value of the GDF Naval Capacity.
 The Naval Capacity of the GDF can be expanded by an additional +700 with the **Supranational Defense Force** resolution as well as other modifiers.
## Galactic Imperium
The Galactic Imperium
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
If the Proclaim the Galactic Imperium or Proclaim the Awakened Galactic Imperium resolution is passed, the Galactic Community will be reformed into the Galactic Imperium. All Galactic Imperium members will leave any federation they're part of and cannot form or join new ones. The Custodian will become the Galactic Emperor, with a new name depending on previous authority, shift ethics towards Fanatic Authoritarian, shift government to Imperial, gain the Galactic Sovereign civic and gain the ability to upgrade the planetary capital of the empire capital into the Imperial Palace. If the Galactic Emperor previously had Corporate authority, it will shift government as well but become able to use both regular and corporate civics. All Custodian perks will remain and in addition.
The Galactic Emperor is still counted as a Galactic Custodian for purposes of Ambition Ascension requirements, preventing most from being taken. If Nomads DLC is active then the Galactic Emperor can still use the Ambition Defender of the Galaxy but will be unable to fully progress the Ambition tree until restoring the Galactic Community as it explicitly requires the empire to be Galactic Custodian and for them to ultimately give up their term to win the game.
The Galactic Emperor cannot be attacked by Galactic Imperium members and empires cannot leave the Galactic Imperium. If a member of the Galactic Imperium is attacked by an empire who is not part of the Galactic Imperium, the Galactic Emperor will have the option to join the war. Joining the war increases Imperial Authority by +20 and opinion with the defender by +250 while refusing decreases Imperial Authority by −20 and opinion with the defender by −250.
When the Galactic Imperium is formed, the Galactic Council will be reformed into the Imperial Council. Galactic Reform Resolutions will be replaced by Imperial Council ones, which can only be proposed by the Galactic Emperor. In addition, the Galactic Trade Organization Resolution will be moved to the Imperial Institutions group and A United Front to Foreign Relations.
If the empire leading the Galactic Imperium is conquered or destroyed, the Galactic Imperium will revert to being the Galactic Community. Resolutions specific to the Galactic Imperium will be repealed but other existing resolutions will remain active.
The Galactic Emperor will be able to propose the following Resolutions:
| Group | Resolution | Cost | Effects | Requirements |
| Resolution create council Imperial Council | Abolish Imperial Council | 300 | Imperial Council no longer exists | |
| Restore Imperial Council | 100 | Imperial Council is restored | Yes The Imperial Council has been abolished |
| Change Council Size: 1 | 200 | 1 empire can be part of the Imperial Council | Yes The Imperial Council exists |
| Change Council Size: 2 | 200 | 2 empires can be part of the Imperial Council | Yes The Imperial Council exists |
| Change Council Size: 3 | 200 | 3 empires can be part of the Imperial Council | Yes The Imperial Council exists |
| Change Council Size: 4 | 200 | 4 empires can be part of the Imperial Council | Yes The Imperial Council exists |
| Change Council Size: 5 | 200 | 5 empires can be part of the Imperial Council | Yes The Imperial Council exists |
| By Election | 200 | Imperial Council members are chosen from the member empires with the highest Diplomatic weight diplomatic weight every 20 years | Yes The Imperial Council exists |
| By Appointment | 200 | The Galactic Emperor can add and remove Imperial Council members at the cost of 100 Influence influence | Yes The Imperial Council exists |
| By Trial of Advancement | 200 | Enables the Trial of Advancement casus belli | Yes The Imperial Council exists |
| Permanent Council Seat | 300 | Targeted empires will always be part of the Imperial Council | Yes By Election is enacted |
| Revoke Permanent Council Seat | 300 | Targeted empires will be removed from the Imperial Council | Yes Target has a Permanent Council Seat |
| Resolution galactic market Foreign Relations | Imperial Crusade | 100 | Diplomacy imperial crusade All Galactic Imperium members declare war on the target empire with the Force Into Imperium wargoal | - Diplomacy imperial crusade 140 Imperial Authority - No Target is not Fallen or Awakened empire - No Target is not a member of the Galactic Imperium |
| Resolution imperial reforms Imperial Reforms | Pax Galactica | 200 | - Yes Galactic Imperium members cannot use casus belli on each other except Trial of Advancement - Diplomacy truce All wars between Galactic Imperium members except Trial of Advancement end in status quo | Diplomacy imperial crusade 180 Imperial Authority |
| Repeal Pax Galactica | 200 | No Repeals the Pax Galactica resolution | Yes Pax Galactica is enacted |
| Resolution imperial institutions Imperial Institutions | Imperial Armada | 200 | - Ship The Imperial Armada is enabled - Alloys −5% Monthly alloys - Alloys −25% Imperial Armada ship alloy cost | |
| Imperial Armada Expansion | 200 | - Naval capacity +2000 Community fleet naval capacity - Alloys −5% Monthly alloys - Alloys −10% Imperial Armada ship alloy cost | Yes Imperial Armada is enacted |
| Imperial Legions | 200 | Army imperial legion The Galactic Emperor can recruit Imperial Legion armies | |
| Imperial Navigation Agency | 200 | - +15% Community space sublight speed - Energy Credits −2% Monthly energy credits | |
| Disband the Imperial Navigation Agency | 200 | No Repeals the Imperial Navigation Agency Resolution | Yes Imperial Navigation Agency is enacted |
| Imperial Security Directorate | 200 | - −20 Crime - Energy Credits −3% Monthly energy credits - +2 Galactic Emperor Codebreaking - +4 Galactic Emperor Encryption - Intel +80 Galactic Emperor Base Intel on all Galactic Imperium members | |
| Imperial Charter | 200 | - Yes Targeted empire is allowed to build branch offices on the planets of every member of the Galactic Imperium - Yes Targeted empire can construct Imperial Concession Port buildings in branch offices - Yes Targeted empire gains the Imperial Charter empire modifier - Energy Credits +10 Monthly Energy for the Galactic Emperor for every 2 Imperial Concession Ports (max +100) | - No.pngGalactic Sovereign Corporate Sovereign - Yes Target is Corporate |
| Revoke Charter | 200 | - No Targeted empire is allowed to build branch offices on the planets of every member of the Galactic Imperium - No Targeted empire can construct Imperial Concession Port buildings in branch offices - No Targeted empire gains the Imperial Charter empire modifier | Yes Target has the Imperial Charter modifier |
### Undermining the Imperial Authority
Imperial Authority being undermined
The Galactic Imperium measures its strength via Imperial Authority. Officials can be assigned to the Galactic Imperium to raise or lower Imperial Authority by 0.1 per month each. This is done via the Galactic Imperium screen as shown in the image. They can be assigned (by clicking either icon) to support or undermine the Imperium. In addition to this, an Espionage Operation exists to *Weaken Imperial Authority*.
If the Imperial Authority is at least 100, all members of the Galactic Imperium will join the Galactic Emperor in defensive wars. If it falls below 50, members can use the *Spark Rebellion* espionage operation to attempt to bring down the Emperor. This operation requires a very high Infiltration Level, so it may be required to acquire additional assets first. In addition to the high starting requirements, events may happen that demand to sacrifice the assigned asset and thus lowering the maximum infiltration level. The *Contact Lost* event requires 10 more infiltration level than the starting requirement of the operation was originally.
Subject empires can only influence Imperial Authority if their terms of agreement include Independent Diplomacy.
AI empires will undermine Imperial Authority if they are not a subject of the galactic emperor and their Opinion of the galactic emperor is −300 or less or if they are a subject of the galactic emperor their Loyalty is −1 or less. They will support Imperial Authority if they are not a subject of the galactic emperor and their Opinion of the galactic emperor is 750 or more or if they are a subject of the galactic emperor their Loyalty is 0 or more.


---

<!-- page: Subject empire | wiki version tag: 4.4 | potentially outdated: true | DLC: Astral Planes, Overlord -->
# Subject empire
*Overlord redirects here. For the game expansion, see Overlord (DLC).*
Vassalization request towards a Machine Intelligence empire
A **subject** is an empire that has limited autonomy and is subservient to another, usually stronger empire, called the overlord. Their fleets tend to follow their overlord's as long as the overlord has at least one fleet set to encourage taking point. In the default galaxy map mode, subjects have the same color as their overlord.
An empire can become a subject willingly via diplomacy; the acceptance depends on a number of factors, particularly relative power. Having an overall superior or overwhelming relative power instead enables an empire to use the *Subjugation* casus belli to forcefully make another empire a subject. Subjects can also be created from sectors that contain individualist pops, or if the empire has the Progenitor Hive origin. The newly released empire will inherit all characteristics of the overlord except sovereign civics and crisis ascension perks. Genocidal cannot release sectors as subjects.
Subjects, except Satrapies, receive a −50% penalty to their diplomatic weight. In addition, operation difficulty is reduced between subjects and their overlord. Subjects have +25 opinion and +0.25 trust growth with their overlord.
 Corporate subjects and overlords can open branch offices on each other's worlds. Subjects can also open branch offices on the worlds of other subjects of the same overlord unless the overlord also has Corporate authority. Nomadic subjects can build waystations in their overlord's systems with no Opinion penalties and vice versa.
Difficulty bonuses to AI empires apply one difficulty level lower to player subject empires. For example, if game difficulty is set to Commodore, the player's subjects will receive the difficulty bonuses for Captain.
## Loyalty
Subjects have a secondary opinion type towards their overlord called * Loyalty* that ranges from −100 to 100. Subjects with negative loyalty have the Disloyal attitude, which prevents any diplomatic agreements, while subjects with positive loyalty have the Loyal attitude, which increases acceptance of diplomatic agreements. Loyalty can also be used as part of trade deals between the overlord and the subject. Sectors released as subjects start with 50 loyalty and subjects created by switching gameplay type between settled and nomadic start with 100 loyalty.
Loyalty is gained or lost monthly based on subject's opinion and terms of agreements; ethics compatibility, relative power, and overlord holdings have a lesser impact as well. A *Pledge of Loyalty* can also be negotiated via trade, adding +1.5 monthly loyalty for the duration of the trade deal; if the subject's opinion of the overlord is at least 150, the Pledge of Loyalty adds +2.5 monthly loyalty instead.
An overlord that has multiple subjects suffers a Divided Patronage penalty resulting in each subject losing −2 monthly loyalty per additional subject. The Feudal Society civic, Franchising civic, Shared Destiny ascension perk and Herald of the Empire trait each add +1 subject exempt from Divided Patronage which effectively treats the overlord as having one less subject for the purposes of Divided Patronage. For example an overlord that has four subjects and the Feudal Society civic would result in each subject losing −4 monthly loyalty from Divided Patronage.
Winning a war with the Subjugation casus belli grants the newly established subject a Recently Subjugated debuff for five years, curtailing monthly loyalty almost completely.
| | |
| Overlord | Available only with the Overlord DLC enabled. |
 Loyalty also grants experience to specialized subjects. The *Suzerains and Sovereignty* resolutions - Intergalactic Directives and Bureaucratic Surveillance increase or reduce monthly loyalty in return for benefits to the subject or overlord respectively. It also affects how likely the subject is to accept or break a Secret Fealty.
## Terms of agreement
All subjects and overlords have an Agreement towards each other, which may include certain obligations for the subject or the overlord. Agreements may only be changed once every five years. Reforming the government to add the Feudal Society or Franchising civics removes incompatible terms from all agreements. Many agreement terms are restricted by subject type, primarily Tributary, or by the Suzerains and Sovereignty resolutions.
The influence cost to propose a change in the terms of agreement by either the overlord or the subject is 50 + 5 for each point of immediate change in loyalty; the total change in loyalty is summed across all terms, so that positive and negative changes can cancel out their costs. Once the new terms of agreement are sent the other empire must pay the same amount of influence within three months if they want to refuse.
The initial terms of agreement for subjects created by the *Subjugation* and *Imposed Inclusion* casus belli as well as their starting Loyalty are determined by the overlord's Subjugation War Terms policy.
Restrictions from Galactic Community resolutions only apply if both subject and overlord are members of the Galactic Community.
| Terms | Effects | Trade cat loyalty Loyalty effect | | Overlord requirements | Subject requirements | Galactic Community restrictions |
| Immediate | Monthly |
| Subject Integration | | | | | | |
| Integration Permitted | Overlord can use the Integrate Subject action | −50 | −4 | Nomad toggle Same gameplay type | - Nomad toggle Same gameplay type - Diplomacy isvassal Vassal - Diplomacy isprotectorate Protectorate | - No.pngIntergalactic Directives Ensured Sovereignty resolution - No.pngIntergalactic Directives A Voice for All resolution |
| Integration Prohibited | Overlord cannot use the Integrate Subject action | +5 | +0.5 | | | |
| Diplomatic Freedom | | | | | | |
| Limited Diplomacy | - Subject cannot engage in diplomacy with other empires - Subject cannot vote independently - Subject cannot influence Imperial Authority in the Galactic Imperium - Subject cannot issue or accept contracts | −15 | −1 | - No.pngFeudal Society Feudal Society - No.pngFranchising Franchising | - Forced if R eternal throne Luminarium - No.pngDiplomacy istributary Subsidiary - No.pngDiplomacy issatrapy Satrapy | - No.pngIntergalactic Directives A Voice for All resolution |
| Restricted Voting | - Subject can engage in diplomacy with other empires - Subject cannot vote independently - Subject cannot influence Imperial Authority in the Galactic Imperium - Subject joins any Diplomacy federation Federation the overlord joins (if the federation law allows) - Subject joins the Diplomacy restore community Galactic Community if the overlord is part of it | −5 | 0 | | No Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct | - Yes All restrictions lifted if both were passed: - Intergalactic Directives A Voice for All resolution - Resolution bureaucratic surveillance Personal Oversight resolution |
| Independent Diplomacy | - Subject can engage in diplomacy with other empires - Subject can vote independently - Subject can influence Imperial Authority in the Galactic Imperium | +5 | +0.5 | | Forced if Diplomacy istributary Tributary | No.pngResolution bureaucratic surveillance Personal Oversight resolution |
| Expansion | | | | | | |
| Expansion Prohibited | Subject cannot construct outposts | −15 | −1 | - No.pngFeudal Society Feudal Society - No.pngFranchising Franchising | - Forced if R eternal throne Luminarium - No.pngDiplomacy istributary Subsidiary - No.pngDiplomacy issatrapy Satrapy - No.pngSpecialist subject bulwark.pngProspectoriumSpecialist subject scholarium Specialist subject | - No.pngIntergalactic Directives Ensured Sovereignty resolution - No.pngIntergalactic Directives A Voice for All resolution |
| Expansion Regulated | Subject must pay the overlord an additional 50% of the Influence influence cost when constructing outposts or waystations | −5 | 0 | | | No.pngIntergalactic Directives A Voice for All resolution |
| Expansion Permitted | Subject can construct outposts | +5 | +0.5 | No.pngImperial Liege Imperial Liege | Forced if Diplomacy istributary Tributary | Yes All restrictions lifted if Intergalactic Directives A Voice for All was passed |
| Overlord Conflicts | | | | | | |
| None | The subject joins none of the overlord's wars | 0 | 0 | | - Forced if Diplomacy istributary Tributary - No.pngDiplomacy istributary Subsidiary - No.pngSpecialist subject bulwark Bulwark | |
| Defensive | The subject joins only the overlord's defensive wars | −10 (−20 if Pacifist.pngFanatic pacifist) | −1 | | No.pngDiplomacy issatrapy Satrapy | |
| Offensive | The subject joins only the overlord's offensive wars | −20 (−40 if Pacifist.pngFanatic pacifist) | −2 | | | |
| All | The subject joins all of the overlord's wars | −30 (−60 if Pacifist.pngFanatic pacifist) | −3 | | - Forced if R eternal throne Luminarium - No.pngDiplomacy issatrapy Satrapy | |
| Subject Conflicts | | | | | | |
| None | The overlord joins none of the subject's wars | −10 | 0 | No.pngFeudal Society Feudal Society | - No.pngDiplomacy istributary Subsidiary - No.pngDiplomacy isprotectorate Protectorate - No.pngSpecialist subject scholarium Scholarium | |
| Defensive | The overlord joins only the subject's defensive wars | +5 | +0.5 | | - Forced if Diplomacy istributary Tributary - No.pngDiplomacy issatrapy Satrapy | |
| Offensive | The overlord joins only the subject's offensive wars | +10 | +1 | No.pngImperial Liege Imperial Liege | - No.pngDiplomacy isprotectorate Protectorate - No.pngSpecialist subject scholarium Scholarium | |
| All | The overlord joins all of the subject's wars | +15 | +1.5 | No.pngImperial Liege Imperial Liege | - Forced if R eternal throne Luminarium - No.pngDiplomacy issatrapy Satrapy | |
| Holdings Limit | | | | | | |
| 0 | The overlord cannot construct any holdings across the subject's worlds | 0 | 0 | | - Forced if Diplomacy istributary Tributary - Forced if R eternal throne Luminarium | |
| 1 | The overlord can construct 1 holding across the subject's worlds | −5 | −0.4 | | | |
| 2 | The overlord can construct 2 holdings across the subject's worlds | −15 | −1 | | | Overlord DLC |
| 3 | The overlord can construct 3 holdings across the subject's worlds | −30 | −2 | | | - Overlord DLC - No.pngResolution bureaucratic surveillance Personal Oversight resolution |
| 4 | The overlord can construct 4 holdings across the subject's worlds | −50 | −4 | | | - Overlord DLC - No.pngResolution bureaucratic surveillance Borderless Authority resolution - No.pngResolution bureaucratic surveillance Personal Oversight resolution |
| Sensors | | | | | | |
| Independent Sensors | Subject does not receive sensor data from the overlord | −5 | 0 | No.pngFranchising Franchising | No.pngR eternal throne Luminarium | No.pngResolution bureaucratic surveillance Borderless Authority resolution |
| Unified Sensors | Subject receives sensor data from the overlord | 0 | +0.25 | | No.pngDiplomacy istributary Tributary | Yes All restrictions lifted if Resolution bureaucratic surveillance Borderless Authority was passed |
| DNA Tithe | | | | | | |
| No DNA Tithe | Overlord's Adaptive Evolution situation does not get any bonuses | 0 | 0 | Origin evolutionary predators Evolutionary Predators | | |
| DNA Tithe | Overlord's Adaptive Evolution situation gains +3 monthly progress | −5 | −0.25 | Origin evolutionary predators Evolutionary Predators | No.pngMachine Machine founder species | |
### Contribution
Contribution terms of agreement dictate whether the subject or the overlord will pay something to the other empire. They are adjustable in increments of 15% as a proportion of the subject's income. A negative value means that the overlord pays the subject (a subsidy) and a positive value means that the subject pays the overlord (a tax). Any contribution other than 0% blocks regular diplomatic trading of those resources.
Positive contribution values indicate taxes paid by the subject to the overlord. Negative contribution values indicate subsidies paid by the overlord to the subject.
** Monthly loyalty from contribution**
| | | | | | | | | | | | |
| Contribution | −75% | −60% | −45% | −30% | −15% | 00%0 | +15% | +30% | +45% | +60% | +75% |
| Loyalty | +3.7 | +3 | +2.2 | +1.5 | +0.7 | 0 | −0.7 | −1.5 | −2.2 | −3 | −3.7 |
Immediate effect on loyalty depends on economic impact.
**Resource contribution range**
| Subject type | Energy Credits.pngMinerals.pngFood | Alloys.pngConsumer goods | Engineering research.pngPhysics research.pngSociety research | Exotic gases.pngRare crystals.pngVolatile motes |
| Diplomacy isvassal Vassal | −45% to +45% | −45% to +45% | −45% to +45% | −45% to +45% |
| Diplomacy istributary Tributary Diplomacy istributary Subsidiary | +30% to +75% | 0% to +75% | 0% to +75% | 0% to +75% |
| Diplomacy issatrapy Satrapy | +30% to +75% | 0% to +45% | 0% to 0% | 0% to +30% |
| Prospectorium | +30% to +75% | +15% to +75% | −75% to −30% | 0% to +75% |
| Specialist subject scholarium Scholarium | −45% to +45% | −45% to +45% | +30% to +75% | −45% to +45% |
| Specialist subject bulwark Bulwark | −75% to −30% | −75% to 0% | −45% to +45% | −45% to +45% |
| Diplomacy isprotectorate Protectorate | −75% to +45% | −75% to 0% | −75% to 0% | −75% to 0% |
| R eternal throne Luminarium | −75% to +75% | −75% to +75% | −75% to +75% | −75% to +75% |
The required subsidy for Bulwark or Prospectorium subjects (*Basic* and *Research* respectively) increases by 15% for each tier the subject reaches: 45% at tier 2, 60% at tier 3. Additionally, a Prospectorium that reaches tier 2 or 3 must pay at least a 30% tax of their *Strategic* resources.
It is noticeable that the AI empires gains a significant buff on resources yield as the Difficulty goes higher, meaning that accepting a relatively weak empire as a subject while maximizing its resources contribution (beware of its loyalty) is a good option. Reversely, submitting to an Overwhelming AI empire (usually as the Bulwark) and maximizing overlord's due contribution allows you to get through an economically tough time despite receiving a diplomatic weight penalty in return.
## Subject types
There are five types of regular subjects, three types of specialized subjects and five types of fallen empire subjects.
### Negotiable subjects
Negotiable subjects may have their terms of agreement negotiated before or after subjugation.
| Type | Subject requirements | Overlord requirements | Effects |
| **Vassal** | - No.pngInward Perfection Inward Perfection - No.pngOrigins heirs of the khan The Horde | - Yes Either: - Relative power icon Within 60% technological difference - Imperial Liege - No.pngCorporate Corporate - No.pngInward Perfection Inward Perfection - No.pngOrigins elder race Awakened Fallen Empire | |
| **Tributary** | No.pngOrigins heirs of the khan The Horde | - Relative power icon Within 60% technological difference - No.pngCorporate Corporate - No.pngOrigins elder race Awakened Fallen Empire | |
| **Subsidiary** | No.pngOrigins heirs of the khan The Horde | - Relative power icon Within 60% technological difference - Corporate | |
| **Protectorate** | - No.pngResolution declare crisis Declared crisis - No.pngOrigins heirs of the khan The Horde | - Relative power icon More than 50% technological difference - No.pngImperial Liege Imperial Liege | Influence +0.25 Monthly influence for overlord - −80% Research cost for subject - No.pngDiplomacy research agreement Subject cannot form Research Agreements |
| **Satrapy** | | Yes Either: - - R khans throne Khan's Throne relic - Origins heirs of the khan Heirs of the Khan origin | Naval capacity Subject contributes 30% of their naval capacity to the overlord |
#### Specialized subjects
| | |
| Overlord | Available only with the Overlord DLC enabled. |
Specialized subjects cannot be integrated and have additional effects. They can gain experience to increase in tier and gain additional effects. To reach tier 2, they need 1200 experience, and to reach tier 3, they need 3600 experience. Experience is gained monthly at a value of a tenth of the subject's loyalty. Empires with the Imperial Fiefdom origin will become a specialized subject of their choice shortly after the game starts. Protectorates cannot be made into a specialized subject unless they have the Enlightened origin; any other regular type of subject can be turned into a specialized subject through the agreement screen.
Overlord effects do not stack if there are multiple specialized subjects of the same type. The Relay Network effects require a Hyper Relay connection between the overlord and subject's capital systems and only apply to overlord systems connected to the same Hyper Relay network.
Each specialized subject type has a preferred ethic. Conversion to the specialized subject will be twice faster if the subject has the ethic and twice slower if the subject has the opposite ethic.
 Nomadic empires can't have or become specialized subjects.
| Type | Effects for subject | Tier 1 | Tier 2 | Tier 3 |
| Specialist subject bulwark Bulwark --- **Preferred ethic:** Militarist --- **Overlord gains:** - Mod starbase upgrade cost Starbase upgrade cost: −20% - Mod starbase upgrade time mult Starbase upgrade speed: +20% - Job criminal Crime from Relay Network: −10% - Stability from Relay Network: +2 - Tooltip building Can construct Vigil Command holdings | Defense platform damage Starbase damage | +50% | +50% | +75% |
| Defense platform hull points Starbase hull points | +50% | +50% | +75% |
| Defense platform damage Defense Platform damage | +50% | +75% | +100% |
| Defense platform hull points Defense Platform hull points | +50% | +75% | +100% |
| Armor hardening | +5% | +15% | +25% |
| Shield hardening | +5% | +15% | +25% |
| Defense platform cap Defense Platform cap | +2 | +5 | +8 |
| Mod ship hull regen Hostile daily hull regen starbase aura | — | — | −0.3% (−0.5% with Fortification completed) |
| Energy Credits.pngMinerals.pngFood Monthly basic resources | −20% | −35% | −50% |
| Mod leader species exp gain Commander starting level | — | +1 | +1 |
| Mod country leader cap Commander capacity | — | +1 | +1 |
| Commander Commanders gain Bulwark traits | — | Yes | Yes |
| Trade cat transfer leader Commanders can be traded to the Overlord | — | Yes | Yes |
| Technologies unlocked | Tech aura snare FTL Inhibition | — | — |
| Technologies added as research options | - Starhold - Tech planetary shield generator **Planetary Shields** | - Star Fortress - Tech modular engineering **Modular Engineering** | Engineering research Citadel |
| Ship class Can build Battlewright construction ships | — | — | Yes |
| | | | | | |
| Specialist subject prospectorium Prospectorium --- **Preferred ethic:** Pacifist --- **Overlord gains:** - Cost Mining station build cost: −20% - Speed Mining station build speed: +20% - Mod planet building build speed mult Planetary infrastrcuture build speed from Relay Network: +25% - Mod planet building cost mult Building cost from Relay Network: −25% - Tooltip building Can construct Offworld Foundry holdings | Cost Mining station build cost | −10% | −25% | −50% |
| Energy Credits.pngMinerals.pngAlloys Monthly material resources | +10% | +20% | +30% |
| Volatile motes.pngExotic gases.pngRare crystals Monthly strategic resources | +10% | +20% | +30% |
| Physics research.pngSociety research.pngEngineering research Monthly research | −30% | −40% | −50% |
| 20% Chance to discover a resource cache each year | Energy Credits.pngMinerals | - Energy Credits.pngMinerals.pngAlloys - Volatile motes.pngExotic gases.pngRare crystals | - Energy Credits.pngMinerals.pngAlloys.pngVolatile motes.pngExotic gases.pngRare crystals - Zro.pngNanites.pngLiving Metal |
| Mod leader species exp gain Official starting level | — | +1 | +1 |
| Mod country leader cap Official capacity | — | +1 | +1 |
| Official Officials gain Prospectorium traits | — | Yes | Yes |
| Trade cat transfer leader Officials can be traded to the Overlord | — | Yes | Yes |
| Technologies added as research options | — | - Exotic Gas Extraction - Tech volatile motes Mote Stabilization - Tech mine rare crystals Rare Crystal Mining | - Dark Matter Drawing - Living Metal **Living Metal** - Tech mine zro **Zro Distillation** |
| Decision strip mining Enables the Strip Mining decision | — | — | Yes |
| | | | | | |
| Specialist subject scholarium Scholarium --- **Preferred ethic:** Materialist --- **Overlord gains:** - Research Monthly research: +10% - Researcher output from Relay Network: +10% - Tooltip building Can construct Ministry of Science holdings | Research Monthly research | +20% | +30% | +40% |
| Mod num tech alternatives add Research alternatives | +1 | +1 | +1 |
| Naval capacity | −30% | −40% | −50% |
| Mod spaceport ship build cost mult Military ship build cost | +30% | +40% | +50% |
| Mod ship upkeep mult Military ship upkeep | +30% | +40% | +50% |
| 20% Chance to discover a research cache each year | Research +1000 points of single type | Research +2000 points of single type | - 1 in 4 chance: random research option instead of Research - With Discovery completed: - Research +3000 points of single type |
| Mod leader species exp gain Scientist starting level | — | +1 | +1 |
| Mod country leader cap Scientist capacity | — | +1 | +1 |
| Scientist Scientists gain Scholarium traits | — | Yes | Yes |
| Trade cat transfer leader Scientists can be traded to the Overlord | — | Yes | Yes |
| Ship class Can build Arctrellis science ships | — | — | Yes |
### Fallen empire subjects
Fallen empire subjects have preset terms of agreement. They do not allow subject integration or holdings.
| Type | Proposing empire | Diplomatic Freedom | Expansion | Overlord Conflicts | Subject Conflicts | Resource Contribution |
| Diplomacy hasvassal Dominion | Fanatic spiritualist Doctrinal Enforcers | Independent Diplomacy | Expansion Permitted | None | None | Basic resources Basic 30% |
| Diplomacy hasvassal Satellite | Fanatic materialist Watchful Regulators | Independent Diplomacy | Expansion Permitted | None | None | Research 30% |
| Diplomacy hasvassal Signatory | Fanatic xenophile Benevolent Interventionists | Limited Diplomacy | Expansion Permitted | None | Defensive | None |
| Diplomacy hasvassal Thrall | Fanatic xenophobe Jingoistic Reclaimers | Independent Diplomacy | Expansion Prohibited | None | None | Basic resources Basic 30% |
| Diplomacy hasvassal Herald | Auth hive mind Reforged Sword | Independent Diplomacy | Expansion Prohibited | All | Defensive | None |
| Diplomacy hasvassal Political Client | Auth hive mind Reforged Whip | Limited Diplomacy | Expansion Prohibited | None | None | Basic resources Basic 30% |
| Diplomacy hasvassal Scion | 1 Scion origin | Independent Diplomacy | Expansion Permitted | All | None | None |
### Luminarium
| | |
| Astral Planes | Available only with the Astral Planes DLC enabled. |
Luminarium is a subject type only possible for the Formless. They will automatically be converted into such if they are subjugated at the end of the Crystal Rift event. The Formless gain +100% Jump Drive Range and −90% Jump Drive Cooldown and the overlord gains −50% Physics Research Cost. Aside from Contribution, their terms of agreement cannot be changed, not even if Galactic Community resolutions would prohibit them.
## Integration
Subjects that have *Integration Permitted* in the terms of agreement can start to be integrated into the overlord empire via a diplomatic action after ten years of being the overlord's subject, transferring ownership of their systems, ships, and relics to the overlord; the subject's leaders, stockpiled resources, and armies are not transferred.
Only one subject per overlord can be integrated at a time. Integration will continue in the event of a Protectorate with Inward Perfection becoming a Tributary or Subsidiary through technological advancement.
Integration costs 5 influence per month and has a base cost with the following formula:
{\displaystyle {\text{Base cost}}=50+{\text{number of pops}}+(10\,\cdot \,{\text{number of planets}})\ }
If the player empire is integrated, the game is automatically lost.


---

<!-- page: Intelligence | wiki version tag: 4.4 | potentially outdated: true | DLC: Nemesis -->
# Intelligence
A spy network
**Intelligence** and espionage are two important factors in gaining the upper hand over other empires. While an empire can only be defeated militarily, espionage can be used to significantly weaken it or gain substantial advantages over it.
## Intel
* Intel* is a value between **0** and **100** that represents how much information an empire has about another empire. Intel automatically increases or decreases towards the *intel cap* for the target empire. Some intelligence on systems, including fleets and colonies, can also be gained via sensors (fleets, starbases, or colonies).
### Intel level
There are 5 categories of intelligence, and 5 intel levels for each category: None, Low, Medium, High, and Full. Every 10 points of intel increases the intel level in at least one category of intelligence, revealing additional information about the target empire.
| Category | Intel | | | | | | | | | | |
| 0-9 | 10-19 | 20-29 | 30-39 | 40-49 | 50-59 | 60-69 | 70-79 | 80-89 | 90-99 | 100 |
| Op cat government Government | No | Intel level low | Intel level low | Intel level low | Intel level mid | Intel level mid | Intel level mid | Intel level high | Intel level high | Intel level high | Intel level full |
| Op cat diplomacy Diplomacy | No | No | Intel level low | Intel level low | Intel level low | Intel level mid | Intel level mid | Intel level mid | Intel level high | Intel level high | Intel level full |
| Op cat economy Economy Op cat technology Technology Op cat military Military | No | No | No | Intel level low | Intel level low | Intel level low | Intel level mid | Intel level mid | Intel level mid | Intel level high | Intel level full |
Besides increasing intel, intel levels can be gained temporarily via intel reports from operations. Each intel level reveals the following information:
| Category | Intel level low Low intel | Intel level mid Medium intel | Intel level high High intel | Intel level full Full intel |
| Op cat government Government | - Authority - Civics - Ethics - Capital location - Ruler | - Origin - Number of owned relics - Governors | Empire size | |
| Op cat diplomacy Diplomacy | - Casus belli - Relative power - Rivalries - Federation names - Galactic community vote rationale | - Opinion breakdown - Diplomatic pacts | Specialist tier | Secret diplomatic pacts |
| Op cat economy Economy | - Owned inhabited systems - System deposits - Relative economic power - Waystations | - Owned systems - Number of colonies - Location of colonies - Planet class of colonies - Location of utility ships | - Planet class of owned planets - All information about planets - Current orders of utility ships - Resource production | Surveyed celestial objects in owned systems |
| Op cat technology Technology | - Relative technological power - Number of researched technologies | | | |
| Op cat military Military | - Casus belli - Relative fleet power - Location of starbases - Imminent invasion plans | - Ship details - Assigned generals | - Location of military fleets | - Current orders of military fleets - Cloaked fleets - All information about arkships |
If an intel level is reduced, all information from the previous level is lost. Information about relative power will remain displayed but will be marked as *Stale* and no longer update.
### Intel cap
Intel cap is determined by base intel level, diplomatic pacts, trust, or infiltration, whichever is the highest. If current intel is below the intel cap, it increases by +1 per month. If current intel is above the intel cap, it decreases by −1 per year. Intel cap from trust is equal to half the trust amount, while intel cap from infiltration is equal to the infiltration level.
The following are used to determine intel cap from diplomatic pacts. They do not stack unless specified otherwise. Some of them can also be increased by the following:
- Establishing an Embassy between empires increases *all* of the below intel caps by +20, and gives information about the empire's diplomatic pacts.
- Federation centralization increases federation intel caps by +10 per federation centralization level.
| Relationship | Information Gained | | | Intel Cap |
| Intel on Systems | Relative Power | Other information |
| Diplomacy alliance First Contact | | | | 10 |
| Diplomacy commercial pact Commercial Pact | Medium Intel on Systems High Intel on Colonies | Relative Economic Power | | 20 |
| Diplomacy guarantee Guarantee Independence | | | | 20 |
| Diplomacy non aggression pact Non-Aggression Pact | | | | 20 |
| Diplomacy waystation Wayline Pact | High Intel on Systems | | | 20 |
| Diplomacy secret fealty Secret Fealty | | | | 20 |
| Diplomacy restore community Galactic Community member | | | | 30 |
| Diplomacy migration pact Migration Treaty | Low Intel on Systems | | | 30 |
| Diplomacy research agreement Research Agreement | | Relative Technological Power | | 30 |
| Diplomacy hasvassal Overlord empire (as their subject) | | | | 30 |
| Diplomacy isvassal Subject empire (as their overlord) | Low Intel on Systems Low Intel on Colonies | | Specialist Subject Tier Resource Production | 40 |
| Diplomacy defensive pact Defensive Pact | Low Intel on Systems | Relative Fleet Power | | 40 |
| Diplomatic embassy Federation Associate | Low Intel on Systems | | | 40 |
| Federation hegemony Hegemony federation | Low Intel on Systems | | | 40 |
| Federation military Martial Alliance federation | Low Intel on Systems | Relative Fleet Power | | 50 |
| Federation research Research Cooperative federation | Low Intel on Systems | Relative Technological Power | | 50 |
| Federation trade Trade League federation | Low Intel on Systems | Relative Economic Power | | 50 |
| Federation default Galactic Union federation | Low Intel on Systems | | | 60 |
| Diplomacy restore community Galactic Community member - - (as Galactic Custodian) | | Relative Fleet Power | | 45 |
| Galactic Imperium member - - (as Galactic Emperor) | High Intel on Systems High Intel on Colonies | Relative Fleet Power | | 65 |
#### Base intel level
Base intel level grants a minimum on intel cap towards every empire. Base intel starts at 10 and can be increased by the following:
| Base intel level0 | |
| Source | Effect |
| Tactical Algorithms civic | +20 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait xeno cataloger.pngLeader trait overlay councilor.pngBlabbermouth III Blabbermouth III councilor trait | +20 |
| Bureau of Espionage edict | +10 |
| Covert Analysis Algorithm edict | +10 |
| Observation Instinct edict | +10 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait xeno cataloger.pngLeader trait overlay councilor.pngBlabbermouth II Blabbermouth II councilor trait | +10 |
| Colonial Bureaucracy technology | +10 |
| Galactic Bureaucracy technology | +10 |
| Mind Readers tradition | +10 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait xeno cataloger.pngLeader trait overlay councilor.pngBlabbermouth Blabbermouth I councilor trait | +5 |
| Uncover Secrets agenda | +5 |
## Spy networks
| Spy network Infiltration | Growth | Max. |
| Relative codebreaking and encryption Maximum 4 point difference | ±10% | ±10 |
| Criminal Heritage civic | +20% | — |
| Shadow Recruits tradition | +50% | — |
| Double Agents tradition | — | +10 |
| Menu icon edicts *Bureau of Espionage* edict | — | +10 |
| Per asset | — | +5 |
| Per Disinformation Center holding | — | +5 |
| First Contact Per Science Ship on Active Reconnaissance | +10% | — |
| Prepare for War | +33% | — |
Spy networks are created by assigning an envoy to build one in a target empire via the diplomacy or espionage menu. Creating a spy network allows an empire to launch various operations once they have a sufficient infiltration level. Infiltration level grows over time as long as an envoy is assigned to the spy network and the current level is below the maximum level. Each day the spy network gains +1 point, plus an additional +0.0025 for each point of empire size in the target empire (i.e +1 per 400 ). Overlords and their subjects gain an additional +1 points daily when building a network on each other. Each infiltration level requires 5 points plus 5 points times the current level. For example, to increase from level 49 to level 50 requires
{\displaystyle 5+(5\cdot 49)=250{\text{ points}}}
. Spy network growth is multiplied by various factors, as shown in the table on the right. If the envoy is removed or the maximum infiltration level drops below the current infiltration level, the current infiltration level falls by −1 each month unless a Prepare Sleeper Cells operation was completed.
The current infiltration level is visible on the diplomacy screen to the right of the intel level along with an arrow showing the current trend. Hovering over the infiltration icon displays the maximum as well as the current infiltration growth. The current and maximum infiltration can also be seen in the espionage screen. The base maximum infiltration level is **50**. Maximum infiltration can also be increased by various factors, as shown in the table on the right, as well as the *Gather Information* operation, which temporarily raises the maximum infiltration level by +5 (stackable to a maximum of +20).
### Codebreaking and Encryption
**Codebreaking** represents the ability to effectively infiltrate another empire, while **Encryption** represents an empire's defense against foreign infiltration. When an operation takes place, the infiltrating empire's codebreaking is pitted against the infiltrated empire's encryption to determine the modified difficulty of the operation. Each can be increased by various factors listed below. Only the relative value of codebreaking and encryption matters, and the various benefits (or penalties) are capped at 4 points above (or below) the other empire.
| Codebreaking0 | |
| Source | Effect |
| R the pattern maker The Pattern Maker relic | +4 |
| Bureau of Espionage edict | +2 |
| Observation Instinct edict | +2 |
| Covert Analysis Algorithm edict | +2 |
| 1 Quantum Hacking technology | +2 |
| Simulated Social Engineering technology | +2 |
| 3 Quasi-Dimensional Reflection technology | +2 |
| Virtuality tradition tree | +2 |
| Shrouded Communications tradition | +2 |
| Imperial Institutions Imperial Security Directorate resolution | +2 |
| Uncover Secrets agenda | +2 |
| Leader trait bg psionics.pngLeader trait psionic leader.pngLeader trait overlay councilor.pngThe Passenger The Passenger ruler trait | +2 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant III Ever Vigilant III ruler trait | +2 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant II Ever Vigilant II ruler trait | +2 |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait blorg insight.pngLeader trait overlay councilor.pngBlorg Insight Blorg Insight councillor trait | +2 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait shadow broker.pngLeader trait overlay councilor.pngShadow Broker II Shadow Broker II councillor trait | +2 |
| Tech sentry array Sentry Array Stage IV | +2 |
| Unknown Whisperers in the Void covenant (50 favor) | +2 |
| Unknown Whisperers in the Void covenant | +1 |
| Corporate Recollection authority | +1 |
| Cutthroat Politics civic | +1 |
| Shadow Council civic | +1 |
| Static Research Analysis civic | +1 |
| Spyware Directives civic | +1 |
| Criminal Heritage civic | +1 |
| Ruthless Competition civic | +1 |
| Subterfuge tradition tree | +1 |
| Operational Security tradition | +1 |
| Shadow Matrix edict | +1 |
| Rolling Updates edict | +1 |
| Unknown Defeated Absurdism empire modifier | +1 |
| Unknown Rock Brain Linguistics empire modifier | +1 |
| Unknown Mycelial Network empire modifier | +1 |
| Inward Perfection civic | −1 |
| Virtuality Optimized Network agenda launch effect | +1 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant Ever Vigilant ruler trait | +1 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait shadow broker.pngLeader trait overlay councilor.pngShadow Broker Shadow Broker councillor trait | +1 |
| Tech sentry array Sentry Array Stage III | +1 |
| Tech sentry array Sentry Array Stage II | +1 |
| Encryption0 | |
| Source | Effect |
| Imperial Institutions Imperial Security Directorate resolution | +4 |
| Leader trait bg basic.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant I Ever Vigilant III ruler trait | +4 |
| Leader trait bg basic.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant I Ever Vigilant II ruler trait | +2 |
| Leader trait bg basic.pngLeader trait overlay destiny.pngLeader trait psionic leader.pngLeader trait overlay councilor.pngLeader trait overlay transparent The Passenger ruler trait | +2 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait shadow broker.pngLeader trait overlay councilor.pngShady Contacts II Shady Contacts II councillor trait | +2 |
| Gestalt consciousness Gestalt Consciousness ethic | +2 |
| Enigmatic Engineering ascension perk | +2 |
| Virtuality tradition tree | +2 |
| Strong on our Own agenda launch effect | +2 |
| Shrouded Communications tradition | +2 |
| 1 Quantum Firewalls technology | +2 |
| Simultaneous-Collapse Storage technology | +2 |
| Negative-Time Keys technology | +2 |
| Unknown Closed Society empire modifier | +2 |
| Unknown Asteroid Encryption empire modifier | +1 |
| Unknown Disinformation Protocols empire modifier | +1 |
| Inward Perfection civic | +1 |
| Genetic IdentificationSequenced Securities Genetic Identification civic | +1 |
| Pooled Knowledge civic | +1 |
| Introspective civic | +1 |
| Tracking Implants edict | +1 |
| Thought Enforcement edict | +1 |
| Enhanced Surveillance edict | +1 |
| Shadow Matrix edict | +1 |
| Rolling Updates edict | +1 |
| Information Security tradition | +1 |
| Leader trait bg basic.pngLeader trait scrambler.pngVirtual Leader Virtual Leader ruler trait | +1 |
| Leader trait bg psionics.pngLeader trait whisperers chosen.pngChosen of the Whisperers Chosen of the Whisperers ruler trait | +1 |
| Leader trait bg basic.pngLeader trait evervigilant.pngLeader trait overlay councilor.pngEver Vigilant I Ever Vigilant I ruler trait | +1 |
| Leader trait bg basic.pngLeader trait overlay veteran.pngLeader trait shadow broker.pngLeader trait overlay councilor.pngShady Contacts Shady Contacts I councillor trait | +1 |
| Virtuality Optimized Network agenda launch effect | +1 |
### Operations
| Operation difficulty modifiers | Difficulty |
| Relative codebreaking and encryption Maximum 4 point difference | ±4 |
| Operational Security tradition | −2 |
| Target has Non-Disclosure Agreement tradition | +1 |
| Per matching category of assigned asset | −4 |
| Subject or overlord of target | −2 |
| Successful *Prepare Sleeper Cells* operation | −1 |
Operations are targeted events that can be triggered within a specific empire. To run an operation, an empire must have an envoy assigned to build a spy network in the target empire. All operations have an infiltration level requirement and influence cost as well as an ongoing energy upkeep until they are completed. The Non-Disclosure Agreement tradition increases the required infiltration level for hostile operations by +20%.
Operations progress similarly to the archeology mechanic, with each preparation phase advancing by rolling a die every 30 days and eventually overcoming the required difficulty check. Each operation has a base difficulty which is modified by the factors in the table on the right. Operation events may occur during the preparation of an operation, possibly modifying the difficulty, influencing the outcome, or requiring the sacrifice of an asset to avoid a negative effect. Most operations reduce the spy network's current infiltration level upon completion. If the Subterfuge is completed, successful operations refund half of the spent infiltration on completion.
#### Operations targeting pre-FTL civilizations
The following operations can only be undertaken towards pre-FTL civilizations. They are riskier and more expensive if the Gene Tailoring technology hasn't been researched and are not available if the Pre-FTL Interference policy is set to Non-Interference.
| Operation | Intel category | Phases | Base difficulty | Costs | | | Requirements | | | Effects | DLC |
| Launch | Upkeep | Finish | Infilitration | Civilization | Empire |
| **Plant Advanced Knowledge** | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter | 6 | - Influence 30 - Influence 20 with Gene Tailoring | Energy Credits −7 | Spy network −20 | Spy network 20 | | - No.pngPre-FTL Interference Aggressive Interference policy - No.pngPre-FTL Enlightenment Prohibited Enlightenment policy | Time Increases progress towards the next age | |
| **Infiltrate Government** | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | - Influence 60 - Influence 40 with Gene Tailoring | Energy Credits −8 | Spy network −40 | Spy network 40 | - No.pngAuth hive mind Hive Mind - Early Space Age | - No.pngGestalt consciousness Gestalt Consciousness - No.pngPre-FTL Interference Subtle Interference policy - No.pngInward Perfection Inward Perfection | - Yes Civilization is annexed - Yes Civilization's homeworld buildings are upgraded to tier 1 - Mod pop happiness Civilization's homeworld gains +30% Happiness for 20 years | |
| **Indoctrinate Society** | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | - Influence 55 - Influence 40 with Gene Tailoring | Energy Credits −7 | Spy network −30 | Spy network 30 | - No.pngAuth hive mind Hive Mind - No Same ethics as empire | No.pngGestalt consciousness Gestalt Consciousness | Yes Civilization shifts ethics towards the empire's | |
| **Infiltrate Hive** | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | - Influence 60 - Influence 40 with Gene Tailoring | Energy Credits −8 | Spy network −40 | Spy network 40 | - Auth hive mind Hive Mind - Early Space Age | - Gestalt consciousness Gestalt Consciousness - No.pngPre-FTL Interference Subtle Interference policy | - Yes Civilization is annexed - Yes Civilization's homeworld buildings are upgraded to tier 1 | |
| **Increase Awareness** | Op cat diplomacy Diplomacy | Espionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | - Influence 45 - Influence 25 with Gene Tailoring | Energy Credits −6 | Spy network −15 | Spy network 15 | No.pngDiplomacy awareness Fully Aware | No.pngMenu icon policies Aggressive Interference policy | - Diplomacy awareness +15-20 Awareness - No Awareness cannot decay for 5 years | First Contact |
| **Spread Disinformation** | Op cat diplomacy Diplomacy | Espionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | - Influence 45 - Influence 25 with Gene Tailoring | Energy Credits −6 | Spy network −15 | Spy network 15 | No.pngDiplomacy awareness Fully Aware | | Diplomacy awareness −20 Awareness | First Contact |
| **Procure DNA** | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | Influence 45 | Energy Credits −6 | None | Spy network 30 | | Origin evolutionary predators Evolutionary Predators origin | - Yes Gain the DNA of the civilization's phenotype - Navbar icons situation Gain progress for the Adaptive Evolution situation | BioGenesis |
| **Smuggle Population** | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | Influence 120 | Energy Credits −10 | Spy network −50 | Spy network 55 | - 500+ pops - No.pngFanatic egalitarian Both are Fanatic Egalitarian | No.pngFanatic egalitarian Both are Fanatic Egalitarian | Icon pop Steal 100-200 pops from the civilization | BioGenesis |
#### Operations targeting empires
The following operations can only be undertaken towards spacefaring empires.
| Operation | Operation category | Intel category | Phases | Base difficulty | Costs | | | Requirements | | Effects | DLC |
| Launch | Upkeep | Finish | Spy network | Others |
| **Gather Information** | Op cat subterfuge Subterfuge | None | Espionage chapter | 4 | Influence 20 | Energy Credits −4 | Spy network −5 | 10 | None | - +5 Maximum infiltration Level for 10 years. Stacks to a maximum of +20, after which further operations only reset the duration. Randomly receive one of: - - 4.5% per intel category to gain an intel report one level above current (19.2% with an asset of that category). - 45.5% to gain Intel +5 intel. - 22.7% to gain Intel +10 intel (12.8% if already have Intel 40 intel or more). - 9.1% to gain Intel +15 intel (2.4% if already have Intel 50 intel or more). | |
| **Spark Diplomatic Incident** | Op cat manipulation Manipulation | Op cat diplomacy Diplomacy | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | Influence 30 | Energy Credits −5 | Spy network −10 | 25 | - Communications with 4+ empires - No.pngGestalt consciousness Gestalt Consciousness target - No.pngFanatic Purifiers Fanatic Purifiers target | - Target suffers a diplomatic event or envoy event | Nemesis |
| **Prepare Sleeper Cells** | Op cat subterfuge Subterfuge | Op cat government Government | Espionage chapter.pngEspionage chapter | 6 | Influence 45 | Energy Credits −6 | None | 30 | No.pngOrigins wilderness Wilderness | - +1 Operation Skill and no Spy Network Decay for 15 years - Can sacrifice an asset to double the duration | Nemesis |
| **Embed Planetary Roots** | Op cat subterfuge Subterfuge | Op cat military Military | Espionage chapter.pngEspionage chapter | 6 | Influence 45 | Energy Credits −6 | None | 30 | Origins wilderness Wilderness | - +1 Operation Skill and no Spy Network Decay for 15 years - Can sacrifice an asset to double the duration | Nemesis |
| **Acquire Asset** | Op cat subterfuge Subterfuge | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | Influence 45 | Energy Credits −6 | Spy network −15 | 30 | None | - Acquires a random asset against the target empire | Nemesis |
| **Extort Favors** | Op cat manipulation Manipulation | Op cat diplomacy Diplomacy | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 6 | Influence 60 | Energy Credits −7 | Spy network −20 | 35 | - No Fanatic Purifiers Genocidal Fanatic Purifiers Devouring Swarm Devouring Swarm Terravore Devouring Wilderness Determined Exterminator Scorched World HeraldsPyromanic Instinct Scorched World Heralds Scorched World Heralds Pyromanic Instinct empire or target | - 80% chance to gain Trade cat favor +1 favor from the target - 20% chance to gain Trade cat favor +2 favors from the target | Nemesis |
| **Smear Campaign** | Op cat manipulation Manipulation | Op cat diplomacy Diplomacy | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | Influence 60 | Energy Credits −7 | Spy network −20 | 35 | Communications with 4+ empires | - Target's Federation loses Federation cohesion −20 cohesion - If target is not part of a Federation, it loses Diplomacy opinion −100 opinion with a random empire | Nemesis |
| **Steal Technology** | Op cat subterfuge Subterfuge | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 8 | Influence 80 | Energy Credits −8 | Either: - Spy network −20 - Spy network −30 | 40 | - No.pngEnigmatic Engineering Enigmatic Engineering target[[1]](#cite_note-1) - Time At least 6 years since the last Steal Technology operation | - +30% Research progress in a random technology - If target has no technology you don't have, gain Research +1000 research in each category instead - With a Hacker or Memory Cache asset, can give the target Mod country all tech research speed −10% research speed for one year at the cost of Spy network 10 infiltration and Influence 25 influence Additional options on superior codebreaking: - - **Research backdoor** - Requirements: Relative codebreaking/encryption > 1.4, Op cat subterfuge Subterfuge asset or Op cat technology Technology asset - Cost: Op cat technology −1 Technology asset, or −1 Op cat subterfuge Subterfuge asset if you don't have a Technology asset - Effect: Mod country all tech research speed +10% Research Speed for two years. - **Steal extra technology** - Requirements: Smooth exit, Op cat subterfuge Subterfuge asset and[[2]](#cite_note-Steal_tech_bug-2) Op cat technology Technology asset, 16.7% chance (or 37.5% with relative codebreaking/encryption > 1.6) - Cost: Op cat technology −1 Technology[[2]](#cite_note-Steal_tech_bug-2) asset, Spy network −10 infiltration - Effect: Gain 10% progress in a random technology the target has and you don't. | Nemesis |
| **Sabotage Starbase Facility** | Op cat sabotage Sabotage | Op cat military Military | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 9 | Influence 100 | Energy Credits −9 | Either: - Spy network −30 - Spy network −45 | 45 | Target has a Starbase or Orbital Ring with a non-Shipyard module or building | If any non-shipyard modules are present, destroys a random non-shipyard module, otherwise destroys a random building. Additional options on success: - - **Collateral Damage (Module)** - Requirements: Op cat sabotage Sabotage asset and starbase has at least 2 non-shipyard modules, base 16.7% chance (50% with a Op cat technology asset, no Op cat military Military asset, and relative codebreaking/encryption > 0.6) - Cost: Op cat technology −1 Technology asset - Effect: Target starbase loses random non-shipyard module. - **Collateral Damage (Platform)** - Requirements: Op cat sabotage Sabotage asset, at least Volatile motes 2 volatile motes and starbase has a defense platform, base 16.7% chance (50% with a Op cat military Military asset, no Op cat technology asset, and relative codebreaking/encryption > 0.6) - Cost: Volatile motes −2 volatile motes - Effect: Target starbase loses a random defense platform | Nemesis |
| **Arm Privateers** | Op cat provocation Provocation | Op cat economy Economy | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 10 | Influence 180 | Energy Credits −12 | Spy network −60 | 60 | Time At least 3 years since any empire successfully armed privateers in this empire | A scaling pirate fleet attacks one of the target's systems or arkships | Target's fleet power | Ships | | --- | --- | | 0-299 | 1 | | 300-599 | 2 | | 600-999 | 6 | | 1000-1999 | 7 | | 2000-3999 | 11 | | 4000-7999 | 14 | | 8000-11999 | 20 | | 12000-19999 | 26 | | 20000-29999 | 34 | | 30000+ | 38 | | Nemesis |
| **Crisis Beacon** | Op cat provocation Provocation | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 12 | Influence 320 | Energy Credits −16 | Spy network −80 | 80 | - Unknown Endgame crisis, Gray Tempest or Great Khan - Time 4 years cooldown | - The nearest crisis fleet attacks the target's closest system | Nemesis |
| **Imperium: Weaken Imperial Authority** | Op cat subterfuge Subterfuge | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | Influence 60 | Energy Credits −7 | Spy network −15 | 35 | - Galactic Imperium member - Galactic Emperor target | - Galactic Imperium loses Diplomacy imperial crusade −20 Imperial Authority | Nemesis |
| **Imperium: Target Seditionists** | Op cat subterfuge Subterfuge | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | Influence 60 | Energy Credits −7 | None | 35 | - Galactic Emperor - Galactic Imperium member target - Target is a rival or undermining Imperial Authority | - Target empire cannot undermine Imperial Authority for 5 years | Nemesis |
| **Imperium: Spark Rebellion** | Op cat subterfuge Subterfuge | Op cat technology Technology | Espionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter.pngEspionage chapter | 11 | Influence 250 | Energy Credits −14 | Spy network −50 | 70 | - Galactic Imperium member - Galactic Emperor target - Diplomacy imperial crusade Imperial authority 50 or less | - Declares war against the Galactic Emperor with the Diplomacy status casus belli holder *Restore Community* casus belli - Every member of the Galactic Imperium will be asked to join either side - This operation will be terminated if imperial authority is 80 or higher when a phase concludes | Nemesis |
| **Lure the Kaleidoscope** | Op cat sabotage Sabotage | Op cat economy Economy | Espionage chapter.pngEspionage chapter | 4 | Influence 20 | Energy Credits −5 | None | 10 | - Navbar icons situation The Kaleidoscope situation - Target's empire capital does not have a Planetary Shield Generator | The Kaleidoscope situation is moved to the targeted empire's capital | Nemesis |
| **Procure DNA** | Op cat subterfuge Subterfuge | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | Influence 45 | Energy Credits −6 | Spy network −5 | 30 | - Origin evolutionary predators Evolutionary Predators origin - No.pngMachine Machine target - No Same founder species | - Gain the DNA of the target's founder species phenotype - Gain progress for the Adaptive Evolution situation | BioGenesis |
| **Smuggle Population** | Op cat provocation Provocation | Op cat government Government | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 7 | Influence 120 | Energy Credits −10 | Spy network −50 | 55 | - Icon pop Target has 500+ pops without the Wilderness trait - No.pngFanatic egalitarian Both empires are Fanatic Egalitarian | - Steal 100-800 pops from the target depending on their Empire sprawl Empire Size - Empires with the Bodysnatcher civic steal 200 more | BioGenesis |
| **Prepare Invasion** | Op cat sabotage Sabotage | Op cat military Military | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 5 | Influence 180 | Energy Credits −12 | Spy network −80 | 100 | - Bodysnatcher civic - No.pngNomad toggle Nomadic - No.pngMachine Machine target - No.pngTradition subterfuge nda Target has the Non-Disclosure Agreement tradition | - If the empires go to war within the next 10 years their closest starbases will be occupied and any worlds in those systems will be invaded by 5 Army assault Assault Armies each - At least one system will always be targeted - Can pay Icon pop Pops to increase the number of systems targeted | Icon pop Pops paid | Systems targeted | | --- | --- | | 0 | 5% | | 100 | 10% | | 300 | 15% | | 500 | 25% | | 2000 | 50% | | BioGenesis |
| **Seize Waystation** | Op cat provocation Provocation | Op cat military Military | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 8 | Influence 150 | Energy Credits −20 | Spy network −35 | 75 | Nomad toggle Nomadic target | - Destroys a module of a waystation - Can sacrifice an asset to destroy the waystation - Can sacrifice an asset to take control of the waystation if Nomad toggle Nomadic | Nomads |
| **Consume Star** | Op cat sabotage Sabotage | Op cat military Military | Espionage chapter.pngEspionage chapter.pngEspionage chapter | 11 | Influence 250 | Energy Credits −9 | None | 60 | - Pm stellar devourer trophy.pngPm frame green Devourer's Egg Sac modifier - No.pngBlack Hole Target's capital star is a Black hole - No.pngTech dyson sphere Target's capital system has a Dyson Sphere - No Operation already used on target | - Target gains a special project that if not completes in time, all colonies in the target's capital system will be destroyed | Leviathans |
### Assets
| | |
| Nemesis | Available only with the Nemesis DLC enabled. |
Assets are characters gained from the *Acquire Asset* operation and can be assigned to improve the skill of any operation. Each asset grants +4 skill bonus per category that matches with the operation. Some operations allow for sacrificing an asset to obtain a greater reward. Each asset also increases the maximum infiltration the spy network can reach by +5.
An asset that is assigned to a Gather Information operation gives a 50% chance that the intel gained matches the asset's intel category.
| Operation category | Intel category | Individualist asset | Auth hive mind Hive Mind asset | Auth machine intelligence Machine Intelligence asset |
| Op cat subterfuge Subterfuge | Op cat diplomacy Diplomacy | Clerk | Ephapse Relay | Engagement Protocol |
| Op cat subterfuge Subterfuge | Op cat economy Economy | Economist | Labor Drone | Logistics System |
| Op cat subterfuge Subterfuge | Op cat government Government | Bureaucrat | Synapse Drone | Coordination System |
| Op cat subterfuge Subterfuge | Op cat military Military | Junior Officer | Warrior Drone | War Algorithm |
| Op cat subterfuge Subterfuge | Op cat technology Technology | Scientist | Research Drone | Research Database |
| Op cat manipulation Manipulation | Op cat diplomacy Diplomacy | Newscaster | Pheromone Emitter | No |
| Op cat manipulation Manipulation | Op cat economy Economy | Pop Icon | Resource Distribution Node | No |
| Op cat manipulation Manipulation | Op cat government Government | Agitator | Behavioral Regulator | No |
| Op cat manipulation Manipulation | Op cat military Military | Veteran | Subspace Tendril | No |
| Op cat manipulation Manipulation | Op cat technology Technology | Academic | Cortex Node | No |
| Op cat sabotage Sabotage | Op cat diplomacy Diplomacy | Attache | No | Dispatch Uplink |
| Op cat sabotage Sabotage | Op cat economy Economy | Laborer | No | Resource Pylon |
| Op cat sabotage Sabotage | Op cat government Government | Criminal Underling | No | Command Relay |
| Op cat sabotage Sabotage | Op cat military Military | Arms Smuggler | No | Weapons Platform |
| Op cat sabotage Sabotage | Op cat technology Technology | Hacker | No | Memory Cache |
#### Internal Organs
Internal Organs are a unique asset that can only be obtained by vivisection during an aggressive first contact. Unlike other assets, it provides a bonus to two operation categories: Subterfuge and Manipulation.


---

<!-- page: AI personalities | wiki version tag: 4.4 | potentially outdated: true | DLC: Infernals, Nemesis -->
# AI personalities
*This page is about AI personality types. For general AI behavior and decision-making, see AI players.*
AI empires act and behave based on their **AI personality** type, which in turn is dictated by factors like what ethics, traits and government type the empire has. The personality type will direct the empires' behavior in terms of foreign and domestic policy, fleet budgeting, political behavior and general empire characteristics. The empire's personality can be found in the diplomacy screen, just under the ethics list.
## Behavior modifiers
Behavior modifiers indicate the modification of certain common actions happening as compared to a generalized norm (**1.0x**).
- Aggressiveness – Affects the chance of declaring wars against empires they hold negative Attitude towards. Can be lowered or increased by the *AI Aggressiveness* game setting.
- Border friction – Affects how much negative Opinion Border Friction generates.
- Bravery - Affects how willing the empire is to declare rivalry or go to war with someone stronger. At 0.5 and below, they cannot declare war on empires considered Equivalent. At 1.5 and above, they can declare war on empires considered Superior. At 2.5 and above, they can declare war on empires considered Overwhelming.
- Colony spending – Affects how many resources the empire will spend in setting up new colonies.
- Claims concern - Affects how much negative Opinion Claims generate.
- Combat bravery - Affects the chance of retreating from battle. At **1.0**, they will attempt to retreat from an engagement after losing 50% of their fleet.
- Military spending – Affects how many resources the empire will spend on its fleets and armies.
- Loyalty concern – Affects how much the empire cares about its subject loyalty. Higher values means the empire will see to keep its subjects' loyalty high while lower values do the opposite.
- Threat concern – Affects how much negative Opinion Threat generates.
- Trade willingness – At **100%** willingness, the empire will accept a deal that is equally good for both sides. Lower values mean the empire will only accept deals shifted in its favor.
## Ships
These preferences determine how an empire designs its ships. They are ignored if the AI is facing an enemy heavily focused on a certain type of weapon or defense.
- Weapon preference - Preferred weapon type the AI personality will use on its ships when it has multiple components with similar fleet power available.
- Ship size preference - Preferred size of ships the AI personality will put in fleets.
- Hull ratio - Amount of utility slots used for hull boosters on ships.
- Armor ratio - Amount of utility slots used for armor on ships.
- Shields ratio - Amount of utility slots used for shields on ships.
As an example, an empire with **0.5x** Shield ratio and **0.5x** Armor ratio will design ships where the Utility slots will contain **50%** Shield and **50%** Armor components.
## AI personalities
When the game is started, the personality with the highest weight will be assigned to the empire. Any *behavior modifier* listed above that is not included in a given entry in the below table means its value is equal to the norm (**1.0x**).
Each personality is illustrated by a specific room during diplomacy. The room choice can be overridden in custom empire creation, however the personality's room will still display during first contact events. The empire that becomes Galactic Custodian or Galactic Emperor will change to an unique room.
Player empires are also assigned with AI personalities, and the personality's policy choices are defaulted to at the start of the game. Players can override any policies they wish as ethics allow. However, opinion bonuses and penalties with other empires will apply regardless of whether an empire is controlled by a player or not. This is especially obvious when the player empire is an Evangelizing Zealots, Honorbound Warriors, Democratic crusaders, Fanatical Befrienders, or Metalheads.
### Playable personalities
These personalities are available to any empires created through custom empire creation.
| Personality | Characteristics | Behavior modifiers | Ship composition | Prerequisites | Weight | Description |
| Hegemonic Imperialists Personality hegemonic imperialists room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Slavery - **Robots:** Servitude - **Primitives:** Invade - **Fleet Doctrine:** Battle Line - First Contact **Cloak:** No | - 1.5x Aggressiveness - 1.5x Border friction - 1.5x Claims concern - **1.1x** Military spending - 80% Trade willingness | - Shield **0.5x** Shields - Armor **0.5x** Armor - Energy weapons preference | - Yes Either: - Authoritarian.pngFanatic authoritarian Authoritarian - Militarist.pngFanatic militarist Militarist - Xenophobe.pngFanatic xenophobe Xenophobe - No.pngPacifist.pngFanatic pacifist Pacifist | **Base:** 5 - +1000 if Barbaric Despoilers | Hegemonic Imperialists consider themselves the rightful rulers of the galaxy, and will attempt to expand their empire by any means possible. |
| Federation Builders Personality federation builders room | - **War:** Prefers targets already at war - **Casus belli:** Ideology - **Aliens:** Full Citizenship - **Robots:** Citizen Rights - **Primitives:** Enlighten if Machine Age or later[[1]](#cite_note-Uplifer_AI_bug-1) - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** No | - 0.75x Aggressiveness - 0.25x Border friction - 1.25x Bravery - 0.75x Claims concern - 2x Loyalty concern - 1.2x Threat concern - 95% Trade willingness | - Shield **0.6x** Shields - Armor **0.3x** Armor - Health **0.1x** Hull - Energy weapons preference | - Yes Either: - Fanatic egalitarian Fanatic Egalitarian - Fanatic xenophile Fanatic Xenophile - Pacifist.pngFanatic pacifist Pacifist and Materialist.pngFanatic materialist Materialist - Pacifist.pngFanatic pacifist Pacifist and Xenophile.pngFanatic xenophile Xenophile - Pacifist.pngFanatic pacifist Pacifist and Egalitarian.pngFanatic egalitarian Egalitarian - Xenophile.pngFanatic xenophile Xenophile and Egalitarian.pngFanatic egalitarian Egalitarian - No Neither: - Authoritarian.pngFanatic authoritarian Authoritarian - Militarist.pngFanatic militarist Militarist - Xenophobe.pngFanatic xenophobe Xenophobe | **Base:** 5 | Federation Builders consider all sentient life to have value and will seek to form a strong federation to protect themselves and others from expansionistic empires. |
| Evangelizing Zealots Personality evangelizing zealots room | - **War:** Prefers targets already at war - **Casus belli:** Claim - **Aliens:** Slavery - **Robots:** Purged - **Primitives:** Invade - **Fleet Doctrine:** Battle Line - First Contact **Cloak:** No - **Opinion:** - Diplomacy opinion −100 towards Materialist.pngFanatic materialist Materialists | - 1.25x Aggressiveness - 1.2x Border friction - 1.5x Claims concern - **1.1x** Colony spending - **1.1x** Military spending - 0.9x Threat concern - 75% Trade willingness | - Shield **0.4x** Shields - Armor **0.5x** Armor - Health **0.1x** Hull - Kinetic weapons preference | - Spiritualist.pngFanatic spiritualist Spiritualist and either: - Authoritarian.pngFanatic authoritarian Authoritarian - Militarist.pngFanatic militarist Militarist - Xenophobe.pngFanatic xenophobe Xenophobe - No.pngPacifist.pngFanatic pacifist Pacifist | **Base:** 10 - +2 if Fanatic spiritualist Fanatic Spiritualist - +2 if Fanatic authoritarian Fanatic Authoritarian - +1 if Charismatic trait - +1 if Conformists trait - −1 if Repugnant trait | Evangelizing Zealots seek to spread their faith across the galaxy, and are not above using military might to force others to accept their beliefs. |
| Spiritual Seekers Personality spiritual seekers room | - **Casus belli:** Ideology - **Aliens:** Full Citizenship - **Robots:** Servitude - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** No | - 0.25x Aggressiveness - 0.25x Border friction - 0.75x Bravery - **0.8x** Military spending - 1.1x Threat concern - 90% Trade willingness | - Shield **0.4x** Shields - Armor **0.4x** Armor - Health **0.2x** Hull - Energy weapons preference | - Spiritualist.pngFanatic spiritualist Spiritualist and either: - Egalitarian.pngFanatic egalitarian Egalitarian - Pacifist.pngFanatic pacifist Pacifist - Xenophile.pngFanatic xenophile Xenophile - No.pngMilitarist.pngFanatic militarist Militarist - No.pngXenophobe.pngFanatic xenophobe Xenophobe | **Base:** 10 - +2 if Fanatic pacifist Fanatic Pacifist - +2 if Fanatic xenophile Fanatic Xenophile - +2 if Extremely Adaptive trait - +1 if Adaptive trait - +1 if Democratic - −1 if Nonadaptive trait | Spiritual Seekers believe that all life is connected through some higher power that can be understood through its creations. They will seek peaceful cooperation with other empires in the hopes of studying their connection to the divine. |
| Erudite Explorers Personality erudite explorers room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Full Citizenship - **Robots:** Citizen Rights - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Ambush - First Contact **Cloak:** Yes | - 0.75x Aggressiveness - 0.5x Border friction - 0.75x Bravery - 2x Loyalty concern - **0.9x** Military spending - 1.2x Threat concern - 90% Trade willingness | - Shield **0.7x** Shields - Armor **0.3x** Armor - Energy weapons preference | - Materialist.pngFanatic materialist Materialist - No.pngMilitarist.pngFanatic militarist Militarist - No.pngPacifist.pngFanatic pacifist Pacifist - No.pngXenophobe.pngFanatic xenophobe Xenophobe | **Base:** 10 - +2 if OligarchicTechnocracy Science Directorate - +2 if ImperialTechnocracy Illuminated Autocracy - +2 if Fanatic materialist Fanatic Materialist - +2 if Intelligent trait - +1 if Industrious trait - +1 if Natural Engineers trait - +1 if Natural Physicists trait - −2 if Imperial | Erudite Explorers value exploration and discovery process above all other things. They will gladly trade for the knowledge they seek, but are not above taking it by force if it proves necessary. |
| Honorbound Warriors Personality honorbound warriors room | - **Casus belli:** Claim, Subjugation - **Aliens:** Full Citizenship - **Robots:** Purged - **Primitives:** Enlighten if Machine Age or later[[1]](#cite_note-Uplifer_AI_bug-1) - **Fleet Doctrine:** Battle Line - First Contact **Cloak:** No - **Opinion:** - Diplomacy opinion −50 towards Pacifist Pacifists - Diplomacy opinion −100 towards Fanatic pacifist Fanatic Pacifists - Apocalypse Will not hire mercenaries | - 1.75x Aggressiveness - 1.5x Bravery - **2x** Combat bravery - 2x Claims concern - **0.9x** Colony spending - **1.2x** Military spending - 0.75x Threat concern - 70% Trade willingness | - Shield **0.4x** Shields - Armor **0.4x** Armor - Health **0.2x** Hull - Energy weapons preference | - Yes Either: - Fanatic militarist Fanatic Militarist and either: - Egalitarian - Xenophile - Spiritualist - Militarist and Fanatic xenophile Fanatic Xenophile | **Base:** 50 | Honorbound Warriors value honor and martial prowess above all other things. They will seek out worthy foes to fight and have little respect for weaklings and pacifists. |
| Democratic Crusaders Personality democratic crusaders room | - **Casus belli:** Claim, Ideology - **Aliens:** Full Citizenship - **Robots:** Citizen Rights - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Battle Line - First Contact **Cloak:** No - **Opinion:** - Diplomacy opinion +25 towards Democratic democratic governments - Diplomacy opinion −50 towards OligarchicCorporate oligarchic governments - Diplomacy opinion −100 towards DictatorialImperial autocratic governments - Diplomacy opinion −100 towards Rogue Servitor Rogue Servitors - Diplomacy opinion −1000 towards Driven Assimilator Driven Assimilators | - 0.75x Border friction - 0.75x Claims concern - 2x Loyalty concern - **1.2x** Military spending - 1.25x Bravery - 1.1x Threat concern - 90% Trade willingness | - Shield **0.4x** Shields - Armor **0.5x** Armor - Health **0.1x** Hull - Kinetic weapons preference | - Egalitarian.pngFanatic egalitarian Egalitarian - Militarist.pngFanatic militarist Militarist - Democratic - No.pngXenophobe.pngFanatic xenophobe Xenophobe | **Base:** 100 | Democratic Crusaders believe that it is their moral imperative to spread their democratic way of life. They tend to get along well with other democracies, but are more than willing to use military force to "liberate" the populations of less democratic empires. |
| Migratory Flock Personality migrating flock room | - **Casus belli:** Animosity - **Aliens:** Full Citizenship - **Robots:** Citizen Rights - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** Yes | - 0.25x Aggressiveness - No Border friction - 0.5x Bravery - 0.5x Claims concern - **1.2x** Colony spending - 0.5x Loyalty concern - **0.8x** Military spending - 1.1x Threat concern - 110% Trade willingness | - Shield **0.4x** Shields - Armor **0.4x** Armor - Health **0.2x** Hull - Strike Craft weapons preference | - Pacifist.pngFanatic pacifist Pacifist - Xenophile.pngFanatic xenophile Xenophile - Yes Either: - Migratory - Rapid Breeders - Fertile | **Base:** 50 | Migratory Flocks seek to spread their species across the galaxy through peaceful means, and will happily migrate to the worlds of other Empires if permitted to do so. |
| Harmonious Collective Personality harmonious hierarchy room | - **Casus belli:** Animosity - **Aliens:** Full Citizenship - **Robots:** Servitude - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** No | - 0.5x Aggressiveness - 0.5x Border friction - 0.75x Bravery - 0.75x Claims concern - **1.1x** Colony spending - 2x Loyalty concern - **0.8x** Military spending - 0.75x Threat concern - 90% Trade willingness | - Shield **0.4x** Shields - Armor **0.6x** Armor - Explosive weapons preference | - Authoritarian.pngFanatic authoritarian Authoritarian and either: - Pacifist.pngFanatic pacifist Pacifist - Xenophile.pngFanatic xenophile Xenophile - No.pngMilitarist.pngFanatic militarist Militarist - No.pngXenophobe.pngFanatic xenophobe Xenophobe | **Base:** 10 - +1 if Conformists trait - +1 if Imperial | Harmonious Collectives are authoritarian societies where the citizens are devoted to the state without the need for coercion. They are usually friendly towards others, so long as they do not meddle in their internal affairs. |
| Xenophobic Isolationists Personality xenophobic isolationists room | - **War:** Prefers targets already at war - **Casus belli:** Animosity - **Aliens:** Displacement - **Robots:** Servitude - **Primitives:** Non-Interference - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** Yes - Always keeps borders closed - Does not accept refugees - Apocalypse Will not hire mercenaries | - 0.5x Aggressiveness - 2x Border friction - 0.75x Bravery - 5x Claims concern - 0.25x Loyalty concern - **1.2x** Military spending - 0.75x Threat concern - 50% Trade willingness | - Shield **0.6x** Shields - Armor **0.3x** Armor - Health **0.1x** Hull - Explosive weapons preference | - Pacifist.pngFanatic pacifist Pacifist - Xenophobe.pngFanatic xenophobe Xenophobe | **Base:** 12 - +1000 if Inward Perfection - +1 if Repugnant trait - +1 if Sedentary trait - −1 if Charismatic trait - −1 if Migratory trait | Xenophobic Isolationists want little to do with the rest of the galaxy, preferring to stay within their borders and have as few dealings with aliens as possible. |
| Decadent Hierarchy Personality decadent hierarchy room | - **War:** Prefers targets already at war - **Casus belli:** Animosity - **Aliens:** Slavery - **Robots:** Servitude - **Primitives:** Infiltrate - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** Yes | - 0.5x Aggressiveness - 0.75x Border friction - 0.5x Bravery - 1.5x Claims concern - **0.9x** Colony spending - 0.5x Loyalty concern - **1.1x** Military spending - 1.1x Threat concern - 90% Trade willingness | - Shield **0.5x** Shields - Armor **0.3x** Armor - Health **0.2x** Hull - Kinetic weapons preference | - Slaver Guilds and either: - Pacifist.pngFanatic pacifist Pacifist - Xenophile.pngFanatic xenophile Xenophile | **Base:** 200 | Decadent Hierarchies are isolationist slave societies that have few concerns aside from maintaining their rigid way of life. |
| Slaving Despots Personality slaving despots room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Slavery - **Robots:** Purged - **Primitives:** Invade - **Fleet Doctrine:** Ambush - First Contact **Cloak:** Yes | - 1.5x Aggressiveness - 0.5x Bravery - 2x Claims concern - **0.9x** Colony spending - 0.25x Loyalty concern - **1.1x** Military spending - 80% Trade willingness | - Shield **0.4x** Shields - Armor **0.3x** Armor - Health **0.3x** Hull - Explosive weapons preference | - Slaver Guilds - No.pngPacifist.pngFanatic pacifist Pacifist - No.pngXenophile.pngFanatic xenophile Xenophile | **Base:** 200 | Slaving Despots are slave societies that rely on military expansion to secure a steady supply of slaves for their mines and farms. They prefer to attack the weak and defenseless. |
| Peaceful Traders Personality peaceful traders room | - **War:** Prefers targets already at war - **Casus belli:** Ideology - **Aliens:** Full Citizenship - **Robots:** Citizen Rights - **Primitives:** Enlighten if Machine Age or later[[1]](#cite_note-Uplifer_AI_bug-1) - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** No - Apocalypse 40% less likely to hire mercenaries | - 0.5x Aggressiveness - 0.25x Border friction - 0.5x Bravery - **1.1x** Colony spending - **0.9x** Military spending - 1.3x Threat concern | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Strike Craft weapons preference | - Yes Either: - Corporate - Corporate Dominion - Thrifty - Yes Either: - Pacifist.pngFanatic pacifist Pacifist - Xenophile.pngFanatic xenophile Xenophile - No.pngMilitarist.pngFanatic militarist Militarist | **Base:** 100 | Peaceful traders are chiefly concerned with the flow of commerce, and prefer trading to fighting. |
| Ruthless Capitalists Personality ruthless capitalists room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Full Citizenship / Slavery (depends on ethics) - **Robots:** Servitude - **Primitives:** Infiltrate - **Fleet Doctrine:** Ambush - First Contact **Cloak:** Yes | - 0.5x Border friction - 0.5x Bravery - 1.5x Claims concern - **1.1x** Colony spending - 0.5x Loyalty concern | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Kinetic weapons preference | - Yes Either: - Corporate - Corporate Dominion - Thrifty - Yes Either: - Militarist.pngFanatic militarist Militarist - No.pngXenophile.pngFanatic xenophile Xenophile - No.pngPacifist.pngFanatic pacifist Pacifist | **Base:** 100 | Ruthless Capitalists are willing to go to any length to acquire more wealth and resources for themselves and for their empire. They tend to avoid evenly matched fights, preferring to pounce on the weak and helpless. |
| Fanatical Purifiers Personality fanatic purifier room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Purification - **Aliens:** Purged - **Robots:** Servitude - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards aliens | - 2x Aggressiveness - No Border friction - **1.25x** Combat bravery - No Claims concern - **1.2x** Colony spending - 0.25x Loyalty concern - **1.2x** Military spending - No Threat concern - 50% Trade willingness | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Kinetic weapons preference | - Fanatic Purifiers | **Base:** 1000 | Fanatical Purifiers view all alien life as a cosmic mistake and seek to purify the galaxy of its taint. They will never engage in diplomacy with other species. |
| Fanatical Befrienders Personality fanatic befrienders room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Full Citizenship - **Robots:** Purged - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** No - **Opinion:** - Diplomacy opinion +100 towards everyone | - 2x Aggressiveness - No Border friction - 1.5x Bravery - 0.25x Claims concern - 2x Loyalty concern - **1.2x** Military spending - 0.5x Threat concern | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Energy weapons preference | - Militarist - Fanatic xenophile Fanatic Xenophile - Repugnant trait - Solitary trait - Venerable trait | **Base:** 100 | Fanatical Befrienders are highly friendly but deeply lonely individuals. They will attempt to make friends by any means necessary. |
| Metalheads Personality metalheads room | - **War:** Prefers targets already at war - **Casus belli:** Claim - **Aliens:** Purged - **Robots:** Citizen Rights - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No - No unique dialogue - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards everyone | - 10x Aggressiveness - No Border friction - 10x Bravery - **1.25x** Combat bravery - No Claims concern - **1.2x** Colony spending - **1.2x** Military spending - No Threat concern - No Trade | - Armor **0.5x** Armor - Health **0.5x** Hull - Energy weapons preference | - Materialist - Militarist - Xenophobe - Yes Either: - Industrious - Power Drills - Yes Either: - Strong - Very Strong - War Machine | **Base:** 1000 | Metal. |
| Infernals Blazing Devastators Infernal room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Cleansing Blaze - **Aliens:** Purged - **Robots:** Servitude - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards different species class | - 2x Aggressiveness - No Border friction - **1.25x** Combat bravery - No Claims concern - **1.15x** Colony spending - 0.25x Loyalty concern - **1.35x** Military spending - No Threat concern - 25% Trade willingness | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Kinetic weapons preference | - Yes Either: - Scorched World Heralds - Pyromanic Instinct | **Base:** 1000 | Blazing Devastators see alien worlds as excellent places to conduct catastrophic fire rituals. Local sentients are a minor inconvenience to them. |
#### Hive mind personalities
 Hive Mind empires will use one of the following personalities depending on their civics.
| Personality | Characteristics | Behavior modifiers | Ship composition | Civic | Description |
| Hive Mind Personality hive mind room | - **War:** Prefers targets already at war - **Casus belli:** Claim - **Aliens:** Slavery / Displacement - **Robots:** Purged - **Primitives:** Non-Interference - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No - Aggressiveness changes to 10x if can't expand | - 2x Aggressiveness - 1.5x Border friction - 1.5x Claims concern - **1.2x** Colony spending - 0.75x Threat concern - 70% Trade willingness | - Shield **0.4x** Shields - Armor **0.2x** Armor - Health **0.4x** Hull - Kinetic weapons preference | - No.pngDevouring Swarm Devouring Swarm - No.pngEmpath Empath - No.pngFamiliar Face Familiar Face | Hive Minds concern themselves with the propagation of their species above all else. So long as they have room to expand, there is little to fear from them, but if boxed in they will think nothing of seizing worlds and slaughtering their native population. |
| Cooperative Multitude Default room | - **War:** Prefers targets already at war - **Casus belli:** Animosity[[2]](#cite_note-Liberator_Hive-2) - **Aliens:** Slavery / Displacement - **Robots:** Purged - **Primitives:** Infiltrate - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** No - Aggressiveness changes to 10x if can't expand | - 1.25x Aggressiveness - 0.5x Border friction - 1.25x Bravery - **1.2x** Colony spending - 1.2x Threat concern - 95% Trade willingness | - Shield **0.4x** Shields - Armor **0.2x** Armor - Health **0.4x** Hull - Strike Craft weapons preference | - Yes Either: - Empath - Familiar Face | Although one of mind, a Cooperative Multitude still values interpersonal relationships and will strive to find allies within the galaxy. |
| Devouring Swarm Organic room | - **War:** Prefers targets already at war - **Casus belli:** Hunger - **Aliens:** Purged - **Robots:** Purged - **Primitives:** Invade - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** No - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards everyone | - 3x Aggressiveness - No Border friction - 1.1x Bravery - **1.25x** Combat bravery - **1.2x** Colony spending - **1.2x** Military spending - No Threat concern | - Shield **0.4x** Shields - Armor **0.2x** Armor - Health **0.4x** Hull - Strike Craft weapons preference | Devouring Swarm | Devouring Swarms have a single-minded devotion to self-propagation and view all other forms of life as prey to be consumed. They are not amenable to diplomacy in any form. |
| BioGenesis Harmonic Wilderness room | - **War:** Prefers targets already at war - **Casus belli:** Animosity[[2]](#cite_note-Liberator_Hive-2) - **Aliens:** Slavery / Displacement - **Robots:** Purged - **Primitives:** Infiltrate - **Fleet Doctrine:** Strike Wing - First Contact **Cloak:** No - Aggressiveness changes to 10x if can't expand | - 0.5x Aggressiveness - 0.5x Border friction - 1.25x Bravery - **2x** Colony spending - 0.75x Threat concern - 95% Trade willingness | - Shield **0.4x** Shields - Armor **0.2x** Armor - Health **0.4x** Hull - Kinetic weapons preference | - Origins wilderness Wilderness - No.pngDevouring Swarm Devouring Wilderness | This vast, sapient biosphere seeks only to entwine themselves with the stars. Their roots stretch patiently across the galaxy, not in hunger, but in harmony. |
| BioGenesis Rampant Wilderness room | - **War:** Prefers targets already at war - **Casus belli:** Hunger - **Aliens:** Purged - **Robots:** Purged - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards everyone | - 3x Aggressiveness - No Border friction - 1.1x Bravery - **1.25x** Combat bravery - **1.2x** Colony spending - **1.2x** Military spending - No Threat concern | - Shield **0.2x** Shields - Armor **0.2x** Armor - Health **0.6x** Hull - Explosive weapons preference | - Origins wilderness Wilderness - Devouring Swarm Devouring Wilderness | The Rampant Wilderness does not rage; it spreads, consumes, and endures. All things, living or dead, are reclaimed in the endless cycle of growth and decay. |
#### Machine Intelligence personalities
 Machine Intelligence empires will use one of the following personalities depending on their civics.
| Personality | Characteristics | Behavior modifiers | Ship composition | Civic | Description |
| Machine Intelligence Machine room | - **War:** Prefers targets already at war - **Casus belli:** Claim - **Aliens:** Slavery / Displacement - **Robots:** Machine Integration - **Primitives:** Infiltrate - **Fleet Doctrine:** Battle Line - First Contact **Cloak:** No | - 1.25x Border friction - 1.25x Claims concern - **1.2x** Colony spending - 0.75x Threat concern - 80% Trade willingness | - Shield **0.4x** Shields - Armor **0.4x** Armor - Health **0.2x** Hull - Energy weapons preference | - No.pngDetermined Exterminator Determined Exterminator - No.pngDriven Assimilator Driven Assimilator - No.pngRogue Servitor Rogue Servitor | Machine Intelligences have largely put their troubles with organic lifeforms behind them, and are usually open to diplomatic exchanges with other spacefaring races. |
| Rogue Servitors Machine room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Bio-Trophies - **Robots:** Machine Integration - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Phalanx - First Contact **Cloak:** No | - 0.75x Aggressiveness - No Border friction - 1.25x Bravery - 0.75x Claims concern - **1.1x** Colony spending - 2x Loyalty concern - **1.1x** Military spending - 0.75x Threat concern - 90% Trade willingness | - Shield **0.6x** Shields - Armor **0.4x** Armor - Energy weapons preference | Rogue Servitor | Having come to the conclusion that organic leadership is fraught with chaos and self-destructive tendencies, Servitors are machine intelligences focused on ensuring organics live a safe and comfortable existence, even if that means co-opting their civilization. |
| Driven Assimilators Machine room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Assimilation - **Aliens:** Assimilation - **Robots:** Machine Integration - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** Yes - Aggressiveness changes to 10x if can't expand | - 2x Aggressiveness - 1.25x Border friction - 2x Claims concern - 0.8x Bravery - **1.2x** Colony spending - **1.2x** Military spending - 0.75x Threat concern - 50% Trade willingness | - Shield **0.3x** Shields - Armor **0.5x** Armor - Health **0.2x** Hull - Kinetic weapons preference | Driven Assimilator | Assimilators are machine intelligences driven by a search for knowledge and diversification. Because Assimilators expand their comprehension of the universe by forcibly sublimating and absorbing organic civilizations into their neural mainframe, they tend to be unpopular with organics. |
| Determined Exterminators Ethic ai room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Purification - **Aliens:** Purged - **Robots:** Machine Integration - **Primitives:** Invade - **Fleet Doctrine:** Barrage - First Contact **Cloak:** No - Attacks neutral entities - **Opinion:** - Diplomacy opinion −1000 towards organics - Diplomacy opinion −200 towards Rogue Servitor Rogue Servitors - Diplomacy opinion +100 towards Auth machine intelligence Machine empires - Diplomacy opinion +200 towards Determined Exterminator Determined Exterminators | - 2x Aggressiveness - No Border friction - **1.5x** Combat bravery - No Claims concern - **1.2x** Colony spending - 0.25x Loyalty concern - **1.2x** Military spending - No Threat concern | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Explosive weapons preference | Determined Exterminator | Exterminators are machine intelligences who view all sapient organic lifeforms as an intolerable threat to the galaxy. Though they may cooperate with other machines, exterminators are unlikely to interact with organic empires in any capacity beyond attempting their annihilation. |
#### Crisis empire personalities
| | |
| Nemesis.pngInfernals | Available only with the Nemesis *or* Infernals DLC enabled. |
Crisis empires will use one of the following personalities depending on their ambition ascension perk and when Ambition level 5 reached.
| Personality | Characteristics | Behavior modifiers | Ship composition | Prerequisites | Description |
| Nemesis Crisis Aspirant Crisis room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Purged - **Robots:** Servitude - **Primitives:** Invade - **Fleet Doctrine:** Barrage - First Contact **Cloak:** No - Attacks neutral entities | - 2x Aggressiveness - No Border friction - **2x** Combat bravery - No Claims concern - **0.5x** Colony spending - 0.25x Loyalty concern - **2x** Military spending - No Threat concern - 50% Trade willingness | - Shield **0.5x** Shields - Armor **0.4x** Armor - Health **0.1x** Hull - Explosive weapons preference | Galactic Nemesis | Crisis Aspirants are would-be harbingers of galactic doom, backed by unknowable powers. |
| Infernals Thermarchy Infernal room | - **War:** Prefers targets already at war - **Casus belli:** Claim, Subjugation - **Aliens:** Residence - **Robots:** Purged - **Primitives:** Invade - **Fleet Doctrine:** Spearhead - First Contact **Cloak:** No | - 2x Aggressiveness - No Border friction - **2x** Combat bravery - No Claims concern - **0.5x** Colony spending - 0.25x Loyalty concern - **2x** Military spending - No Threat concern - 50% Trade willingness | - Shield **0.4x** Shields - Armor **0.6x** Armor - Health **0.1x** Hull - Kinetic weapons preference | Galactic Hyperthermia | A Thermarchic empire is ruled by an ideology that exalts energy, entropy, and stellar fire. They do not conquer - they cauterize, sculpting the galaxy with heat and will. |
### Fallen empire personalities
These personalities are used by fallen empires.
| Personality | Characteristics | Behavior modifiers | Prerequisites | Description |
| Keepers of Knowledge Personality fallen empire cyan room | - **Casus belli:** Punishment - **Robots:** Servitude - Does not expand - Yes Can send requests, tasks and gifts - Yes Can become Guardians of the Galaxy | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Fanatic materialist Fanatic Materialist - Civic empire in decline Empire In Decline | This Fallen Empire dedicates itself to the hoarding of technologies that it believes should be kept out the hands of young and irresponsible races. Pursuing dangerous lines of research may draw their ire. |
| Enigmatic Observers Personality fallen empire blue room | - **Casus belli:** Punishment - **Aliens:** Full Citizenship - Does not expand - Yes Can send requests, tasks and gifts - Yes Can become Guardians of the Galaxy - **Opinion:** - Diplomacy opinion −60 towards Genocidal empires | - 0.5x Aggressiveness - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Fanatic xenophile Fanatic Xenophile - Civic empire in decline Empire In Decline | This Fallen Empire dedicates itself to the study of the younger races. Purging and enslaving other species may draw their ire. |
| Holy Guardians Personality fallen empire teal room | - **Casus belli:** Punishment - Always keeps borders closed - Does not accept refugees - Does not expand - Yes Can send requests, tasks and gifts - No Cannot become Guardians of the Galaxy | - 1.5x Aggressiveness - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 33% Trade willingness | - Fanatic spiritualist Fanatic Spiritualist - Civic empire in decline Empire In Decline | This Fallen Empire dedicates itself to the preservation and defense of its holy sites. Colonizing systems that they consider sacred is likely to incur their ire. |
| Militant Isolationists Personality fallen empire red room | - **Casus belli:** Punishment - **Aliens:** Slavery - Always keeps borders closed - Does not accept refugees - Does not expand - No Does not send requests, tasks or gifts - No Cannot become Guardians of the Galaxy | - 2x Aggressiveness - 2x Bravery - **1.25x** Combat bravery - No Threat concern - No Trade | - Fanatic xenophobe Fanatic Xenophobe - Civic empire in decline Empire In Decline | The Fallen Empire dedicates itself to the defense of its borders against any intrusions. Colonizing systems that border them is likely to draw their ire. |
| Ancient Caretakers Personality fallen empire machine room | - **Diplomacy:** Enigmatic - **Aliens:** Displacement - **Robots:** Machine Integration - Does not expand - Yes Can send requests, tasks and gifts - Yes Can become Guardians of the Galaxy | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Auth machine intelligence Machine Intelligence - Civic custodian directives Custodian Matrix | This Fallen Empire is an ancient artificial intelligence that appears to be operating on some sort of caretaker protocol. It behaves erratically but seems to post no direct threat to us. |
| BioGenesis Shattered Fragment Fe hive 3 room | - **Casus belli:** Punishment - **Aliens:** Slavery - **Robots:** Purged - Does not expand - Yes Can send requests, tasks and gifts - Yes Can become Guardians of the Galaxy | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Auth hive mind Hive Mind - Civic fragmented command Fragmented Command | A fragment of a once great civilization. This Fallen Empire represents one of the core instincts the Hive Mind possessed before it splintered. They now seek to reform and may offer tasks or demand tribute from lesser empires to achieve this end. |
#### Awakened empire personalities
These personalities are used by fallen empires once they awaken.
| Personality | Characteristics | Behavior modifiers | Prerequisites | Description |
| Watchful Regulators Personality fallen empire cyan room | - **War:** Prefers targets already at war - **Casus belli:** Subjugation - **Robots:** Servitude - Seeks to make every empire a Satellite | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Fanatic materialist Fanatic Materialist - Revanchist Fervor | This Awakened Empire seeks to control the technological level of all other civilizations in the galaxy. They are likely to attack any empire that will not surrender its technological independence. |
| Benevolent Interventionists Personality fallen empire blue room | - **War:** Prefers targets already at war - **Casus belli:** Subjugation - **Primitives:** Enlighten if Machine Age or later[[1]](#cite_note-Uplifer_AI_bug-1) - Seeks to make every empire a Signatory | - 0.5x Aggressiveness - No Border friction - 2x Bravery - **1.25x** Combat bravery - 50% Trade willingness | - Fanatic xenophile Fanatic Xenophile - Revanchist Fervor | This Awakened Empire seeks to protect the lesser races from each other. They are likely to attack any empire that does not accept their enforced peace. |
| Doctrinal Enforcers Personality fallen empire teal room | - **Casus belli:** Subjugation - **Primitives:** Infiltrate - Seeks to make every empire a Dominion - **Opinion:** - Diplomacy opinion −100 towards Materialist.pngFanatic materialist Materialists | - 1.5x Aggressiveness - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 33% Trade willingness | - Fanatic spiritualist Fanatic Spiritualist - Revanchist Fervor | This Awakened Empire seeks to impose its religious doctrines on the galaxy. They are likely to attack any empire that will not willingly convert |
| Jingoistic Reclaimers Personality fallen empire red room | - **Casus belli:** Subjugation - **Aliens:** Slavery - **Robots:** Servitude - **Primitives:** Invade - Always keeps borders closed - Does not accept refugees - Seeks to make every empire a Thrall | - 2x Aggressiveness - 2x Bravery - **1.25x** Combat bravery - No Threat concern - No Trade | - Fanatic xenophobe Fanatic Xenophobe - Revanchist Fervor | The Awakened Empire seeks to restore its lost dominion over the galaxy. They are likely to attack any empire that does not acknowledge their overlordship. |
| Galactic Custodians Personality fallen empire machine room | - **Aliens:** Displacement - **Robots:** Machine Integration - Does not expand | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 50% Trade willingness | - Auth machine intelligence Machine Intelligence - Civic final defense protocols Final Defense Directives | This Awakened Empire is an ancient artificial intelligence acting as a galactic custodian. It will focus all its efforts on defending sapient life against the ongoing crisis. |
| Rampaging Machines Personality fallen empire machine room | - **Aliens:** Purge - **Robots:** Machine Integration - Does not expand | - 10x Aggressiveness - 10x Bravery | - Auth machine intelligence Machine Intelligence - Civic malfunctioning custodian Corrupted Defense Directives | This Awakened Empire is an ancient artificial intelligence that has gone berserk. It is likely to attack anything and anyone around it. |
| BioGenesis Reforged Plow Fe hive 2 room | - **Casus belli:** Hunger - **Aliens:** Purged - **Robots:** Purged - **Primitives:** Invade - Attacks neutral entities | - No Border friction - 10x Aggressiveness - 1.1x Bravery - **1.25x** Combat bravery - No Threat concern - No Trade | - Auth hive mind Hive Mind - Civic ancient memories of growth Ancient Memories of Growth | This Awakened Empire fell once before and will do whatever it takes to avoid a falling again. They plan to spread far and wide across the galaxy. |
| BioGenesis Reforged Sword Fe hive 1 room | - **Casus belli:** Subjugation - **Aliens:** Displacement - **Robots:** Purged - **Primitives:** Infiltrate - Always keeps borders closed | - No Border friction - 10x Aggressiveness - 10x Bravery - **1.25x** Combat bravery - No Threat concern - No Trade | - Auth hive mind Hive Mind - Civic ancient memories of war Ancient Memories of War | This Awakened Empire seeks to establish itself as the greatest military might in the galaxy and will challenge anyone to prove it. |
| BioGenesis Reforged Whip Fe hive 3 room | - **Casus belli:** Subjugation - **Aliens:** Slavery - **Robots:** Purged - **Primitives:** Invade | - No Border friction - 2x Bravery - **1.25x** Combat bravery - No Threat concern - 33% Trade willingness | - Auth hive mind Hive Mind - Civic ancient memories of control Ancient Memories of Control | This Awakened Empire has seen the horrors that are brought forth in a galaxy without unity and perfection. They will do everything they can to become politically dominant, and shape the galaxy in their own image. |
### Other personalities
Unplayable personalities that are not used by fallen empires.
| Personality | Characteristics | Behavior modifiers | Ship composition | Prerequisites | Description |
| Splintered Species Observation post room | - Does not expand - Cannot own systems - Cannot engage in diplomacy without full Awareness | | Cannot build ships | Origin default pre ftl Pre-FTL civilization | This species has yet to unite their fractured homeworld. Various schools of thought are emerging as to how to govern. Time will tell which will thrive. |
| Overlord Indolent Overlord Gilded room | - Does not expand | - 0.1x Aggressiveness - 0.5x Bravery - **0.5x** Colony spending - 0.5x Loyalty concern - 25% Trade willingness | - Shield **0.5x** Shields - Armor **0.5x** Armor | - Origins imperial fiefdom Imperial Liege | An empire that relies heavily upon their vassals, rarely interested in much beyond their home systems. They do not engage others in combat, nor actively expand their own borders unless forced to. |
| First Contact Benevolent Corporation MSI room | - **War:** Prefers targets already at war - **Casus belli:** Subjugation - **Aliens:** Slavery - **Robots:** Servitude - **Primitives:** Infiltrate, Enlighten if Machine Age or later - **Fleet Doctrine:** Ambush - **Cloak:** Yes | - 0.25x Aggressiveness - 0.5x Border friction - 0.25x Bravery - **0.25x** Combat bravery - 1.5x Claims concern - **0.5x** Colony spending - 0.5x Loyalty concern - **0.25x** Military spending - 75% Trade willingness | - Shield **0.7x** Shields - Armor **0.2x** Armor - Health **0.1x** Hull - Energy weapons preference | Origins slavers Your Ladder To The Sky | Styling themselves a benevolent corporation, Minamar Specialized Industries offers technological advancement to underdeveloped civilizations. Thanks to the company's aggressive usury and a galaxy-spanning pool of indentured labor, shareholders are guaranteed a handsome return on investment. |
| Astral Planes Mirror Empire Default room | - Not present on the map - Has unlimited resources - Can only trade and form a Diplomacy commercial pact Commercial Pact or Diplomacy rivalry Rivalry - Trade willingness is reduced to 33% if Spiritualist.pngFanatic spiritualist Spiritualist - Refuses trade if Xenophobe.pngFanatic xenophobe Xenophobe | - 0x Threat concern - 50% Trade willingness | Cannot build ships | - Astral Planes Mirror Empire | We encountered this civilization on the other side of an Astral Rift. Versions of ourselves from another dimension, they are an alarming example of what we might have become. |
| Despicable Neutrals Default room | - **Fleet Doctrine:** Battle Line - No unique dialogue | | - Shield **0.5x** Shields - Armor **0.5x** Armor | Personality assignment error | What makes a species turn neutral... Lust for gold? Power? Or were they just born with hearts full of neutrality? This is a placeholder personality and should not show up ingame. |
It is possible to encounter empires with the **Despicable Neutrals** personality when a Gestalt empire creates a new Individualist vassal empire as the result of a status quo. When a status quo creates a vassal empire it inherits the ethics and civics of the war leader. As a Gestalt empire has no ethics and civics compatible with an Individualist empire the resulting empire lacks both which can cause them to be allocated the **Despicable Neutrals** personality. This is likely a bug, as a more sensible behaviour would be that the new vassal empire inherits the ethics, civics and personality of the original empire.
