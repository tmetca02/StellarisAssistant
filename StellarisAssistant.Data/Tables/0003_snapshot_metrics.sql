-- One narrow row per ingested save. Kept when deltas are rolled up into bookmarks, so charts and
-- alert backtests still see every save. C#: StellarisAssistant.Core.SnapshotMetrics.
CREATE TABLE IF NOT EXISTS snapshot_metrics
(
    game_id              bigint           NOT NULL REFERENCES games (game_id) ON DELETE CASCADE,
    game_date            stellaris_date   NOT NULL,

    energy               double precision NOT NULL DEFAULT 0,
    minerals             double precision NOT NULL DEFAULT 0,
    food                 double precision NOT NULL DEFAULT 0,
    consumer_goods       double precision NOT NULL DEFAULT 0,
    alloys               double precision NOT NULL DEFAULT 0,
    unity                double precision NOT NULL DEFAULT 0,
    influence            double precision NOT NULL DEFAULT 0,
    trade                double precision NOT NULL DEFAULT 0,

    energy_net           double precision NOT NULL DEFAULT 0,
    minerals_net         double precision NOT NULL DEFAULT 0,
    food_net             double precision NOT NULL DEFAULT 0,
    consumer_goods_net   double precision NOT NULL DEFAULT 0,
    alloys_net           double precision NOT NULL DEFAULT 0,
    unity_net            double precision NOT NULL DEFAULT 0,
    influence_net        double precision NOT NULL DEFAULT 0,
    trade_net            double precision NOT NULL DEFAULT 0,

    physics_research     double precision NOT NULL DEFAULT 0,
    society_research     double precision NOT NULL DEFAULT 0,
    engineering_research double precision NOT NULL DEFAULT 0,

    fleet_power          double precision NOT NULL DEFAULT 0,
    colonies             integer          NOT NULL DEFAULT 0,
    pops                 bigint           NOT NULL DEFAULT 0,
    technologies         integer          NOT NULL DEFAULT 0,
    ideology_strength    double precision,

    CONSTRAINT snapshot_metrics_pkey PRIMARY KEY (game_id, game_date)
);
