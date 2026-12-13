using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Rules.Design;

namespace StellarisAssistant.Rules.Tests;

public class DesignRulesTests
{
  private static ReferenceItem Item(RefKind kind, string key, string name, string definition = "", JsonObject? details = null) =>
    new(kind, key, name, string.Empty, details ?? new JsonObject(), ClausewitzJson.ToJson(ClausewitzParser.Parse(definition)));

  private static ReferenceItem Ethic(string key, string name, int cost, string category) =>
    Item(RefKind.Ethic, key, name, details: new JsonObject { ["cost"] = cost, ["category"] = category });

  private static ReferenceItem Preference(string key, string name, bool pickable) =>
    Item(RefKind.SpeciesTrait, key, name, details: new JsonObject
    {
      ["cost"] = 0,
      ["allowed_archetypes"] = new JsonArray("BIOLOGICAL", "LITHOID"),
      ["preference"] = true,
      ["pickable_preference"] = pickable,
      ["planet_class"] = key.Replace("trait_", "").Replace("_preference", ""),
    });

  // A machine preference: bound to planet classes rather than named after one, initial = no in the files.
  private static ReferenceItem MachinePreference(string key, string name, bool pickable, params string[] classes) =>
    Item(RefKind.SpeciesTrait, key, name, "initial = no", new JsonObject
    {
      ["cost"] = 0,
      ["allowed_archetypes"] = new JsonArray("MACHINE", "ROBOT"),
      ["preference"] = true,
      ["pickable_preference"] = pickable,
      ["planet_classes"] = new JsonArray(classes.Select(c => (JsonNode)c).ToArray()),
    });

  private static ReferenceItem Trait(string key, string name, int cost, string definition = "", string[]? opposites = null, string[]? archetypes = null) =>
    Item(RefKind.SpeciesTrait, key, name, definition, new JsonObject
    {
      ["cost"] = cost,
      ["allowed_archetypes"] = new JsonArray((archetypes ?? ["BIOLOGICAL", "LITHOID"]).Select(a => (JsonNode)a).ToArray()),
      ["opposites"] = new JsonArray((opposites ?? []).Select(a => (JsonNode)a).ToArray()),
    });

  private static readonly DesignRules Rules = new(DesignCatalog.From(
  [
    Ethic("ethic_materialist", "Materialist", 1, "spi"),
    Ethic("ethic_fanatic_materialist", "Fanatic Materialist", 2, "spi"),
    Ethic("ethic_spiritualist", "Spiritualist", 1, "spi"),
    Ethic("ethic_fanatic_spiritualist", "Fanatic Spiritualist", 2, "spi"),
    Ethic("ethic_absolute_materialist", "Absolute Materialist", 3, "spi"),
    Ethic("ethic_egalitarian", "Egalitarian", 1, "col"),
    Ethic("ethic_xenophile", "Xenophile", 1, "xen"),
    Ethic("ethic_militarist", "Militarist", 1, "mil"),
    Ethic("ethic_gestalt_consciousness", "Gestalt Consciousness", 3, "hive"),
    Item(RefKind.Authority, "auth_democratic", "Democratic", """
      possible = { ethics = { NOR = { value = ethic_gestalt_consciousness } } }
      """),
    Item(RefKind.Authority, "auth_hive_mind", "Hive Mind", """
      possible = { ethics = { value = ethic_gestalt_consciousness } }
      """),
    Item(RefKind.Civic, "civic_technocracy", "Technocracy", """
      potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } }
      possible = { ethics = { OR = { text = civic_tooltip_materialist value = ethic_materialist value = ethic_fanatic_materialist value = ethic_absolute_materialist } } }
      """, new JsonObject { ["cost"] = 1.0, ["playable"] = "conditional" }),
    Item(RefKind.Civic, "civic_meritocracy", "Meritocracy", """
      potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } }
      possible = { authority = { OR = { value = auth_democratic value = auth_oligarchic } } }
      """, new JsonObject { ["cost"] = 1.0 }),
    Item(RefKind.Civic, "civic_idealistic_foundation", "Idealistic Foundation", """
      potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } }
      possible = { ethics = { OR = { value = ethic_egalitarian } } }
      """, new JsonObject { ["cost"] = 1.0 }),
    Item(RefKind.Civic, "civic_hive_devouring_swarm", "Devouring Swarm", """
      potential = { ethics = { value = ethic_gestalt_consciousness } authority = { value = auth_hive_mind } }
      """, new JsonObject { ["cost"] = 1.0 }),
    Item(RefKind.Civic, "civic_old", "Old", "", new JsonObject { ["cost"] = 1.0, ["playable"] = "no" }),
    Item(RefKind.Civic, "civic_star_seekers", "Star Seekers", "potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } } possible = { is_nomadic = yes }", new JsonObject { ["cost"] = 1.0 }),
    Item(RefKind.Civic, "civic_mining_guilds", "Mining Guilds", "potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } } possible = { is_nomadic = no }", new JsonObject { ["cost"] = 1.0 }),
    Item(RefKind.Origin, "origin_default_nomads", "Nomadic Unification", "possible = { is_nomadic = yes }"),
    Preference("trait_pc_ark_preference", "Arkship Preference", pickable: false),
    Item(RefKind.Origin, "origin_default", "Prosperous Unification", "potential = { always = yes }"),
    Item(RefKind.Origin, "origin_lost_makers", "Lost Makers", """
      potential = { ethics = { value = ethic_gestalt_consciousness } authority = { value = auth_hive_mind } }
      """),
    Item(RefKind.Origin, "origin_great_mosaic", "Great Mosaic", "modifier = { country_government_civic_points_add = 1 }"),
    Item(RefKind.Origin, "origin_syncretic_evolution", "Syncretic Evolution", """
      possible = { species_archetype = { NOT = { value = MACHINE } } civics = { NOR = { value = civic_hive_devouring_swarm } } }
      has_secondary_species = { title = x traits = { trait = trait_syncretic_proles } }
      """),
    Item(RefKind.Origin, "origin_evolutionary_predators", "Evolutionary Predators", """
      traits = { trait = trait_malleable_genes }
      modifier = { BIOLOGICAL_species_trait_picks_add = 1 }
      """),
    Item(RefKind.Origin, "origin_overtuned", "Overtuned", "modifier = { BIOLOGICAL_species_trait_points_add = 2 BIOLOGICAL_species_trait_picks_add = 1 }"),
    Item(RefKind.Origin, "origin_machine_only", "Machine Only", "potential = { species_archetype = { value = MACHINE } }"),
    Item(RefKind.Origin, "origin_shoreline", "Shoreline", "possible = { species_class = { value = AQUATIC } }"),
    Item(RefKind.Origin, "origin_legendary_leader_imperial", "Under One Rule", """
      potential = { origin = { OR = { value = origin_legendary_leader_death value = origin_legendary_leader_imperial } } }
      """),
    Trait("trait_intelligent", "Intelligent", 2, opposites: ["trait_nerve_stapled"]),
    Trait("trait_nerve_stapled", "Nerve Stapled", -1, "initial = no"),
    Trait("trait_strong", "Strong", 1, opposites: ["trait_weak"]),
    Trait("trait_weak", "Weak", -1),
    Trait("trait_repugnant", "Repugnant", -1),
    Trait("trait_rapid_breeders", "Rapid Breeders", 2, "cost = { base = 2 modifier = { add = 1 } }"),
    Trait("trait_syncretic_proles", "Syncretic Proles", 0, "initial = no"),
    Trait("trait_malleable_genes", "Malleable Genes", 6, "initial = no", opposites: ["trait_adaptive_mutations"]),
    Trait("trait_adaptive_mutations", "Adaptive Mutations", 2),
    Trait("trait_logic_engines", "Logic Engines", 2, archetypes: ["MACHINE"]),
    Preference("trait_pc_arctic_preference", "Arctic Preference", pickable: true),
    Preference("trait_pc_ocean_preference", "Ocean Preference", pickable: true),
    Preference("trait_pc_ai_preference", "AI World Preference", pickable: false),
    Preference("trait_pc_habitat_preference", "Habitat Preference", pickable: false),
    MachinePreference("trait_wet_planet_preference", "Wet Planet Preference", true, "pc_ocean", "pc_tropical", "pc_continental"),
    MachinePreference("trait_cold_planet_preference", "Cold Planet Preference", true, "pc_tundra", "pc_arctic", "pc_alpine"),
    MachinePreference("trait_volcanic_planet_preference", "Volcanic Preference", false, "pc_volcanic"),
    MachinePreference("trait_machine_habitat_planet_preference", "Machine Habitat Preference", false, "pc_habitat"),
    Item(RefKind.Origin, "origin_void_dwellers", "Void Dwellers", "habitability_preference = pc_habitat"),
    Item(RefKind.ScriptedTrigger, "is_regular_empire", "is_regular_empire", "NOT = { has_ethic = ethic_gestalt_consciousness }"),
    Item(RefKind.ScriptedTrigger, "has_genetic_ascension", "has_genetic_ascension", "has_ascension_perk = ap_engineered_evolution"),
    Item(RefKind.TraditionTree, "tradition_discovery", "Discovery"),
    Item(RefKind.TraditionTree, "tradition_genetics", "Genetics", "potential = { has_genetic_ascension = yes }"),
    Item(RefKind.TraditionTree, "tradition_hive", "Hive", "potential = { is_hive_empire = yes }"),
    Item(RefKind.TraditionTree, "tradition_flagged", "Flagged", "potential = { has_country_flag = some_event_flag }"),
    Item(RefKind.AscensionPerk, "ap_technological_ascendancy", "Technological Ascendancy", "potential = { is_regular_empire = yes }"),
    Item(RefKind.AscensionPerk, "ap_engineered_evolution", "Engineered Evolution", "possible = { custom_tooltip = { fail_text = requires_ascension_perks_1 num_ascension_perks > 0 } }"),
    Item(RefKind.AscensionPerk, "ap_defender_of_the_galaxy", "Defender of the Galaxy", "possible = { custom_tooltip = { fail_text = requires_ascension_perks_3 num_ascension_perks > 2 } }"),
    Item(RefKind.AscensionPerk, "ap_evolutionary_mastery", "Evolutionary Mastery", "possible = { has_ascension_perk = ap_engineered_evolution }"),
    Item(RefKind.AscensionPerk, "ap_expansion_reward", "Expansion Reward", "possible = { has_tradition = tr_expansion_finish }"),
    Item(RefKind.AscensionPerk, "ap_mind_over_matter", "Mind Over Matter", """
      possible = {
        custom_tooltip = { fail_text = requires_ascension_perks_2 num_ascension_perks > 1 }
        custom_tooltip = { fail_text = requires_free_tradition_tree num_tradition_categories < 7 }
      }
      """, new JsonObject { ["path"] = true }),
    Item(RefKind.TraditionTree, "tradition_psionics", "Psionics", "potential = { has_ascension_perk = ap_mind_over_matter }", new JsonObject { ["ascension"] = true }),
  ]));

  private static EmpireDesign Design(
    string[]? ethics = null, string? authority = null, string[]? civics = null, string? origin = null,
    string archetype = "BIOLOGICAL", string[]? traits = null, SpeciesDesign? second = null) =>
    new(new SpeciesDesign("Kel", archetype, traits ?? []), second, ethics ?? [], authority, civics ?? [], origin);

  [Fact]
  public void Being_nomadic_decides_the_nomad_only_and_planet_bound_options_and_sets_arkship_preference()
  {
    var settled = Design(["ethic_fanatic_materialist", "ethic_egalitarian"], "auth_democratic");
    var nomads = settled with { IsNomadic = true };

    static bool Blocked(IReadOnlyList<DesignOption> options, string key) => options.SingleOrDefault(o => o.Key == key) is not { } o || o.IsBlocked;

    Assert.True(Blocked(Rules.OriginOptions(settled), "origin_default_nomads"));
    Assert.False(Blocked(Rules.OriginOptions(nomads), "origin_default_nomads"));
    Assert.True(Blocked(Rules.CivicOptions(settled), "civic_star_seekers"));
    Assert.False(Blocked(Rules.CivicOptions(nomads), "civic_star_seekers"));
    Assert.False(Blocked(Rules.CivicOptions(settled), "civic_mining_guilds"));
    Assert.True(Blocked(Rules.CivicOptions(nomads), "civic_mining_guilds"));

    Assert.Equal("trait_pc_ark_preference", Rules.ForcedPreference(nomads, secondary: false));
    Assert.Null(Rules.ForcedPreference(settled, secondary: false));
    Assert.Contains(Rules.Validate(nomads with { Civics = ["civic_mining_guilds"] }), i => i.Message.Contains("not for nomadic empires"));
  }

  [Fact]
  public void Two_fanatics_on_one_axis_are_refused_both_for_points_and_for_the_axis()
  {
    var issues = Rules.Validate(Design(["ethic_fanatic_spiritualist", "ethic_fanatic_materialist"]));

    Assert.Contains(issues, i => i.Level == DesignIssueLevel.Error && i.Message.Contains("cost 4 points"));
    Assert.Contains(issues, i => i.Level == DesignIssueLevel.Error && i.Message.Contains("same axis"));
  }

  [Fact]
  public void Ethic_options_block_the_opposite_and_what_the_points_cannot_cover()
  {
    var options = Rules.EthicOptions(Design(["ethic_fanatic_materialist"])).ToDictionary(o => o.Key);

    Assert.True(options["ethic_spiritualist"].IsBlocked);
    Assert.Contains("opposite of Fanatic Materialist", options["ethic_spiritualist"].Reasons);
    Assert.False(options["ethic_egalitarian"].IsBlocked); // 1 point left, another axis
    Assert.True(options["ethic_gestalt_consciousness"].IsBlocked);
    Assert.Equal(1, options["ethic_egalitarian"].Cost);

    Assert.Contains(Rules.Validate(Design(["ethic_fanatic_materialist"])), i => i.Message.Contains("use 2 of 3 points"));
    Assert.DoesNotContain(Rules.Validate(Design(["ethic_fanatic_materialist", "ethic_egalitarian"])), i => i.Area == "Ethics");
  }

  [Fact]
  public void Absolute_ethics_are_never_a_starting_choice()
  {
    Assert.DoesNotContain(Rules.EthicOptions(Design()), o => o.Key == "ethic_absolute_materialist");
    Assert.Contains(Rules.Validate(Design(["ethic_absolute_materialist"])), i => i.Message == "Absolute Materialist can't be picked when creating an empire.");
  }

  [Fact]
  public void Origins_given_by_story_events_are_not_offered_at_creation()
  {
    // Its potential asks for an origin the empire already has: one an empire being created never has.
    Assert.DoesNotContain(Rules.OriginOptions(Design()), o => o.Key == "origin_legendary_leader_imperial");
    Assert.Contains(Rules.Validate(Design(origin: "origin_legendary_leader_imperial")), i => i.Area == "Origin" && i.Level == DesignIssueLevel.Error);
  }

  [Fact]
  public void Civics_are_hidden_by_potential_and_blocked_by_possible()
  {
    var options = Rules.CivicOptions(Design(["ethic_fanatic_spiritualist", "ethic_militarist"], "auth_democratic")).ToDictionary(o => o.Key);

    Assert.DoesNotContain("civic_hive_devouring_swarm", options.Keys); // potential: gestalt hive minds only
    Assert.DoesNotContain("civic_old", options.Keys);                  // playable = no
    Assert.True(options["civic_technocracy"].IsBlocked);
    Assert.Equal("needs Materialist or Fanatic Materialist", Assert.Single(options["civic_technocracy"].Reasons));
    Assert.False(options["civic_meritocracy"].IsBlocked);

    var gestalt = Rules.CivicOptions(Design(["ethic_gestalt_consciousness"], "auth_hive_mind")).Select(o => o.Key).ToList();
    Assert.Equal(["civic_hive_devouring_swarm"], gestalt);
  }

  [Fact]
  public void Civic_points_come_from_the_origin_too_and_run_out()
  {
    var design = Design(["ethic_fanatic_materialist", "ethic_egalitarian"], "auth_democratic", ["civic_technocracy", "civic_meritocracy"], "origin_default");
    Assert.Equal(2, Rules.CivicPointsAvailable(design));
    Assert.Contains("no civic points left", Rules.CivicOptions(design).Single(o => o.Key == "civic_idealistic_foundation").Reasons);

    var mosaic = design with { Origin = "origin_great_mosaic" };
    Assert.Equal(3, Rules.CivicPointsAvailable(mosaic));
    Assert.False(Rules.CivicOptions(mosaic).Single(o => o.Key == "civic_idealistic_foundation").IsBlocked);
    Assert.Contains(Rules.Validate(mosaic), i => i.Message == "1 civic point unspent.");
  }

  [Fact]
  public void Origins_are_filtered_by_potential_and_report_what_cannot_be_checked()
  {
    var organic = Rules.OriginOptions(Design()).Select(o => o.Key).ToList();
    Assert.DoesNotContain("origin_machine_only", organic);
    Assert.Contains("origin_machine_only", Rules.OriginOptions(Design(archetype: "MACHINE")).Select(o => o.Key));

    var syncretic = Rules.OriginOptions(Design(archetype: "MACHINE")).Single(o => o.Key == "origin_syncretic_evolution");
    Assert.True(syncretic.IsBlocked);
    Assert.Equal("not with Machine", Assert.Single(syncretic.Reasons));

    var shoreline = Rules.OriginOptions(Design()).Single(o => o.Key == "origin_shoreline");
    Assert.False(shoreline.IsBlocked);
    Assert.Equal(["species portrait class"], shoreline.Unchecked);
  }

  [Fact]
  public void Traits_show_their_cost_and_are_limited_by_points_picks_archetype_and_opposites()
  {
    var options = Rules.TraitOptions(Design(traits: ["trait_intelligent", "trait_strong"]), secondary: false).ToDictionary(o => o.Key);

    Assert.DoesNotContain("trait_nerve_stapled", options.Keys); // initial = no
    Assert.DoesNotContain("trait_logic_engines", options.Keys); // a machine trait
    Assert.Equal(2, options["trait_rapid_breeders"].Cost);       // cost = { base = 2 }
    Assert.Contains("costs 2 points, 0 left", options["trait_rapid_breeders"].Reasons);
    Assert.Contains("opposite of Strong", options["trait_weak"].Reasons);
    Assert.False(options["trait_repugnant"].IsBlocked);          // a negative trait gives points back

    var budget = Rules.Budget(Design(traits: ["trait_intelligent", "trait_strong", "trait_repugnant"]), secondary: false);
    Assert.Equal(new TraitBudget(2, 2, 3, 5), budget);
    Assert.Equal(1, Rules.Budget(Design(archetype: "MACHINE"), secondary: false).Available);

    var over = Rules.Validate(Design(traits: ["trait_intelligent", "trait_rapid_breeders"]));
    Assert.Contains(over, i => i.Area == "Species" && i.Message.Contains("cost 4 points"));
  }

  [Fact]
  public void An_origin_trait_is_the_species_own_paid_for_and_rules_out_its_opposite()
  {
    var predators = Design(origin: "origin_evolutionary_predators", traits: ["trait_strong"]);

    Assert.Equal(["trait_malleable_genes"], Rules.ForcedTraits(predators, secondary: false));
    // Malleable Genes costs its 6 points and a pick, like a picked trait; the origin adds a pick.
    Assert.Equal(new TraitBudget(7, 2, 2, 6), Rules.Budget(predators, secondary: false));
    Assert.Contains(Rules.Validate(predators), i => i.Message == "The traits cost 7 points, the origin's or civics' included; this organic species has 2.");
    Assert.DoesNotContain(Rules.TraitOptions(predators, secondary: false), o => o.Key == "trait_malleable_genes");
    Assert.True(Rules.TraitOptions(predators, secondary: false).Single(o => o.Key == "trait_adaptive_mutations").IsBlocked);
    Assert.False(Rules.TraitOptions(Design(), secondary: false).Single(o => o.Key == "trait_adaptive_mutations").IsBlocked);

    var both = Design(origin: "origin_evolutionary_predators", traits: ["trait_adaptive_mutations"]);
    Assert.Contains(Rules.Validate(both), i => i.Message == "Adaptive Mutations: opposite of Malleable Genes.");
  }

  [Fact]
  public void Origin_modifiers_add_trait_points_and_picks_for_the_archetypes_they_name()
  {
    Assert.Equal(new TraitBudget(0, 4, 0, 6), Rules.Budget(Design(origin: "origin_overtuned"), secondary: false));
    Assert.Equal(new TraitBudget(0, 4, 0, 6), Rules.Budget(Design(origin: "origin_overtuned", archetype: "LITHOID"), secondary: false)); // organic, in game
    Assert.Equal(new TraitBudget(0, 1, 0, 5), Rules.Budget(Design(origin: "origin_overtuned", archetype: "MACHINE"), secondary: false));
  }

  [Fact]
  public void A_second_species_needs_an_origin_or_civic_that_adds_one()
  {
    var second = new SpeciesDesign("Proles", "BIOLOGICAL", ["trait_strong", "trait_pc_ocean_preference"]);

    Assert.Contains(Rules.Validate(Design(second: second)), i => i.Area == "Second species" && i.Level == DesignIssueLevel.Error);

    var syncretic = Design(origin: "origin_syncretic_evolution", second: second);
    Assert.DoesNotContain(Rules.Validate(syncretic), i => i.Area == "Second species" && i.Level != DesignIssueLevel.Note);
    Assert.Equal(["trait_syncretic_proles"], Rules.ForcedTraits(syncretic, secondary: true));
    Assert.Equal("Syncretic Evolution", Assert.Single(Rules.SecondarySpeciesSources(syncretic)).Name);

    Assert.Contains(Rules.Validate(Design(origin: "origin_syncretic_evolution")), i => i.Area == "Second species" && i.Level == DesignIssueLevel.Warning);
  }

  [Fact]
  public void A_species_has_one_world_preference_from_the_climates_unless_its_origin_sets_one()
  {
    Assert.Equal(["Arctic Preference", "Ocean Preference"], Rules.PreferenceOptions(Design(), secondary: false).Select(o => o.Name));
    Assert.DoesNotContain(Rules.TraitOptions(Design(), secondary: false), o => o.Key.EndsWith("_preference"));

    Assert.Contains(Rules.Validate(Design()), i => i.Message == "Pick a world preference.");
    Assert.Contains(Rules.Validate(Design(traits: ["trait_pc_arctic_preference", "trait_pc_ocean_preference"])), i => i.Message.StartsWith("One world preference only"));
    Assert.Contains(Rules.Validate(Design(traits: ["trait_pc_ai_preference"])), i => i.Message == "AI World Preference can't be picked: only an origin or an event gives it.");
    Assert.DoesNotContain(Rules.Validate(Design(traits: ["trait_pc_arctic_preference"])), i => i.Area == "Species" && i.Level == DesignIssueLevel.Error);

    var voidDwellers = Design(origin: "origin_void_dwellers");
    Assert.Equal("trait_pc_habitat_preference", Rules.ForcedPreference(voidDwellers, secondary: false));
    Assert.Empty(Rules.PreferenceOptions(voidDwellers, secondary: false));
    Assert.DoesNotContain(Rules.Validate(voidDwellers), i => i.Message.Contains("preference"));
    Assert.Contains(Rules.Validate(voidDwellers with { Species = new SpeciesDesign("X", "BIOLOGICAL", ["trait_pc_arctic_preference"]) }),
      i => i.Message.StartsWith("Void Dwellers sets the world preference to Habitat Preference"));
  }

  [Fact]
  public void An_origin_picked_before_ethics_and_authority_is_offered_and_then_decides_them()
  {
    // Ethics and authority still open: Lost Makers is offered, since Gestalt Consciousness and a Hive Mind would suit it.
    Assert.Contains(Rules.OriginOptions(Design()), o => o.Key == "origin_lost_makers" && !o.IsBlocked);

    // Picked, it forces the only ethics and authority that suit it.
    var lost = Design(origin: "origin_lost_makers");
    var (forcedEthics, forcedAuthority) = Rules.FitToOrigin(lost);
    Assert.Equal(["ethic_gestalt_consciousness"], forcedEthics);
    Assert.Equal("auth_hive_mind", forcedAuthority);

    // Picks that can't suit it are cleared down to what it decides.
    var (ethics, authority) = Rules.FitToOrigin(Design(["ethic_materialist"], "auth_democratic", origin: "origin_lost_makers"));
    Assert.Equal(["ethic_gestalt_consciousness"], ethics);
    Assert.Equal("auth_hive_mind", authority);

    // Until then the pickers only offer what suits it.
    var ethicOptions = Rules.EthicOptions(lost).ToDictionary(o => o.Key);
    Assert.False(ethicOptions["ethic_gestalt_consciousness"].IsBlocked);
    Assert.True(ethicOptions["ethic_materialist"].IsBlocked);
    Assert.StartsWith("Lost Makers", ethicOptions["ethic_materialist"].Reasons[0]);
    var democratic = Rules.AuthorityOptions(lost).Single(o => o.Key == "auth_democratic");
    Assert.True(democratic.IsBlocked);
    Assert.StartsWith("Lost Makers", democratic.Reasons[0]);

    // An origin with no ethics or authority needs leaves them alone.
    var (keptEthics, keptAuthority) = Rules.FitToOrigin(Design(["ethic_materialist"], "auth_democratic", origin: "origin_default"));
    Assert.Equal(["ethic_materialist"], keptEthics);
    Assert.Equal("auth_democratic", keptAuthority);

    // With ethics and authority already set against it, it isn't offered.
    Assert.DoesNotContain(Rules.OriginOptions(Design(["ethic_fanatic_materialist", "ethic_egalitarian"], "auth_democratic")), o => o.Key == "origin_lost_makers");
  }

  [Fact]
  public void A_machine_picks_a_wet_dry_or_cold_world_preference()
  {
    var bot = Design(archetype: "MACHINE");
    Assert.True(Rules.HasPreference(bot.Species));
    Assert.Equal(["Cold Planet Preference", "Wet Planet Preference"], Rules.PreferenceOptions(bot, secondary: false).Select(o => o.Name));
    Assert.Contains(Rules.Validate(bot), i => i.Message == "Pick a world preference.");
    Assert.DoesNotContain(Rules.Validate(Design(archetype: "MACHINE", traits: ["trait_wet_planet_preference"])), i => i.Area == "Species" && i.Level == DesignIssueLevel.Error);

    // Organic and machine preferences don't mix.
    Assert.Contains(Rules.Validate(Design(archetype: "MACHINE", traits: ["trait_pc_ocean_preference"])), i => i.Message == "Ocean Preference isn't for machine species.");
    Assert.Contains(Rules.Validate(Design(traits: ["trait_wet_planet_preference"])), i => i.Message == "Wet Planet Preference isn't for organic species.");

    // An origin's planet class gives the machine version.
    Assert.Equal("trait_machine_habitat_planet_preference", Rules.ForcedPreference(Design(archetype: "MACHINE", origin: "origin_void_dwellers"), secondary: false));
    Assert.Equal("trait_pc_habitat_preference", Rules.ForcedPreference(Design(origin: "origin_void_dwellers"), secondary: false));
  }

  [Fact]
  public void A_perk_that_needs_earlier_perks_is_only_offered_from_the_slot_where_it_can_be_taken()
  {
    var design = Design(["ethic_fanatic_materialist", "ethic_egalitarian"]);
    string[] none = ["", "", "", "", "", "", "", ""];

    var first = Rules.PerkOptions(design, [], none, 0).Select(o => o.Key).ToList();
    Assert.Contains("ap_technological_ascendancy", first);
    Assert.DoesNotContain("ap_defender_of_the_galaxy", first);   // num_ascension_perks > 2
    Assert.DoesNotContain("ap_engineered_evolution", first);     // num_ascension_perks > 0
    Assert.DoesNotContain("ap_evolutionary_mastery", first);     // has_ascension_perk, none taken yet
    Assert.DoesNotContain("ap_expansion_reward", first);         // has_tradition: Expansion isn't planned

    string[] three = ["ap_technological_ascendancy", "ap_engineered_evolution", "", "", "", "", "", ""];
    Assert.DoesNotContain("ap_defender_of_the_galaxy", Rules.PerkOptions(design, [], three, 2).Select(o => o.Key));
    Assert.Contains("ap_evolutionary_mastery", Rules.PerkOptions(design, [], three, 2).Select(o => o.Key));
    Assert.Contains("ap_defender_of_the_galaxy", Rules.PerkOptions(design, [], ["ap_technological_ascendancy", "ap_engineered_evolution", "ap_evolutionary_mastery", "", "", "", "", ""], 3).Select(o => o.Key));
    Assert.Contains("ap_expansion_reward", Rules.PerkOptions(design, ["tradition_expansion"], none, 0).Select(o => o.Key));

    // Scripted triggers expand: a gestalt empire isn't a regular one.
    Assert.DoesNotContain("ap_technological_ascendancy", Rules.PerkOptions(Design(["ethic_gestalt_consciousness"]), [], none, 0).Select(o => o.Key));

    var issues = Rules.ValidateStrategy(design, new PlanStrategy([], [new AscensionPerkPlan("ap_defender_of_the_galaxy")]));
    Assert.Equal("Defender of the Galaxy (perk 1): needs at least 3 ascension perks taken before it.", Assert.Single(issues).Message);
  }

  [Fact]
  public void A_path_perk_is_offered_in_a_full_plan_and_validation_asks_for_a_slot_for_its_tree()
  {
    var design = Design(["ethic_fanatic_materialist", "ethic_egalitarian"]);
    string[] seven = ["tr_a", "tr_b", "tr_c", "tr_d", "tr_e", "tr_f", "tr_g"];
    string[] perks = ["ap_technological_ascendancy", "ap_expansion_reward", "", "", "", "", "", ""];

    // Seven planned trees used to count as adopted before every perk, which hid the path perk for good.
    Assert.Contains("ap_mind_over_matter", Rules.PerkOptions(design, seven, perks, 2).Select(o => o.Key));

    static PlanStrategy Plan(IEnumerable<string> trees) => new(
      trees.Select(t => new TraditionTreePlan(t, [])).ToList(),
      [new AscensionPerkPlan("ap_technological_ascendancy"), new AscensionPerkPlan("ap_expansion_reward"), new AscensionPerkPlan("ap_mind_over_matter")]);

    var full = Rules.ValidateStrategy(design, Plan(seven)).Select(i => i.Message).ToList();
    Assert.Contains("Mind Over Matter (perk 3): its ascension tree needs one of the 7 tradition slots, so plan at most 6 other trees.", full);

    // Six trees and Psionics: the ascension tree doesn't count against the perk.
    var withTree = Rules.ValidateStrategy(design, Plan(seven.Take(6).Append("tradition_psionics"))).Select(i => i.Message).ToList();
    Assert.DoesNotContain(withTree, m => m.StartsWith("Mind Over Matter", StringComparison.Ordinal));
  }

  [Fact]
  public void Tradition_trees_follow_the_empire_and_the_path_perk_and_unknowns_stay_offered()
  {
    var design = Design(["ethic_fanatic_materialist", "ethic_egalitarian"], "auth_democratic");
    string[] trees = ["", "", "", "", "", "", ""];

    var plain = Rules.TreeOptions(design, trees, [], 0).Select(o => o.Key).ToList();
    Assert.Contains("tradition_discovery", plain);
    Assert.Contains("tradition_flagged", plain);   // an event flag: only the game knows, so it stays
    Assert.DoesNotContain("tradition_hive", plain);
    Assert.DoesNotContain("tradition_genetics", plain);

    Assert.Contains("tradition_genetics", Rules.TreeOptions(design, trees, ["ap_engineered_evolution"], 0).Select(o => o.Key));
    Assert.Contains("tradition_hive", Rules.TreeOptions(Design(["ethic_gestalt_consciousness"], "auth_hive_mind"), trees, [], 0).Select(o => o.Key));

    // A tree in another slot isn't offered again.
    Assert.DoesNotContain("tradition_discovery", Rules.TreeOptions(design, ["tradition_discovery", "", "", "", "", "", ""], [], 1).Select(o => o.Key));
  }

  [Fact]
  public void Choices_are_checked_against_each_other_in_any_order()
  {
    // Democratic first: Gestalt Consciousness would break it, so it isn't offered.
    var democratic = Rules.EthicOptions(Design(authority: "auth_democratic")).Single(o => o.Key == "ethic_gestalt_consciousness");
    Assert.True(democratic.IsBlocked);
    Assert.Equal("Democratic not with Gestalt Consciousness", Assert.Single(democratic.Reasons));

    // Gestalt first: Democratic isn't offered either (its own requirement).
    Assert.True(Rules.AuthorityOptions(Design(["ethic_gestalt_consciousness"])).Single(o => o.Key == "auth_democratic").IsBlocked);

    // A civic still waiting for its ethic doesn't block other ethics: Egalitarian can come later.
    var waiting = Design(civics: ["civic_idealistic_foundation"]);
    Assert.False(Rules.EthicOptions(waiting).Single(o => o.Key == "ethic_materialist").IsBlocked);

    // Meritocracy picked: an authority it doesn't allow is blocked, naming the civic.
    var hive = Rules.AuthorityOptions(Design(civics: ["civic_meritocracy"])).Single(o => o.Key == "auth_hive_mind");
    Assert.True(hive.IsBlocked);
  }
}
