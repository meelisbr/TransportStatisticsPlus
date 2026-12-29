using System;
using System.IO;
using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.UI;
using ICities;
using UnityEngine;

namespace TransportStatisticsPlus
{
    // =========================================================================
    // 1. STRINGS, TOOLTIPS (WITH TIPS) & TONE-MATCHED CITIZEN QUOTE POOLS
    //    Keep all user-facing text here so editing or translating is painless.
    // =========================================================================
    internal static class Loc
    {
        private static readonly Dictionary<string,string> English = Defaults();
        private static volatile Dictionary<string,string> active = English;
        private static readonly List<string> codes = new List<string>();
        public static string[] Names;
        public static int Selected;
        private static Dictionary<string,string> Defaults()
        {
            Dictionary<string,string> d = new Dictionary<string,string>();
            d["mod_description"] = "City finances, district rankings, transit trends, line heat maps and CSV export.";
            d["tab_summary"] = "Summary";
            d["tab_stats"] = "Stats";
            d["sub_lines"] = "Lines";
            d["sub_transfers"] = "Transfers";
            d["sub_problem_stops"] = "Problem Stops";
            d["btn_back"] = "Back";
            d["btn_refresh"] = "Refresh";
            d["btn_reset_stats"] = "Reset Rolling Line Stats";
            d["btn_line_info"] = "Line Info";
            d["btn_worst_stop"] = "Worst Stop";
            d["btn_bunching_spot"] = "Bunching Spot";
            d["tip_fallback_btn"] = "{0}\nDrag to move. You can hide this in Options if you use UnifiedUI.";
            d["tip_uui_btn"] = "{0} (Ctrl+Shift+T)";
            d["status_ready"] = "Ready";
            d["status_line_detail"] = "Line detail | Day {0}{1}";
            d["status_lines_overview"] = "{0} lines | Day {1}{2}";
            d["tip_status_settling"] = "* = Less than 1 game day collected; numbers are still settling.";
            d["tip_status_saved"] = "Saved automatically with your city.";
            d["filter_all"] = "All";
            d["filter_day"] = "Day";
            d["filter_night"] = "Night";
            d["label_preset"] = "Preset: {0}";
            d["label_time"] = "Time: {0}";
            d["preset_strict"] = "Strict";
            d["preset_balanced"] = "Balanced";
            d["preset_relaxed"] = "Relaxed";
            d["tip_preset_fmt"] = "{0} preset\nMax headway: {1:F0} min | Bunching CV: > {2:F2}\nMin road speed: {3} | Min rail speed: {4}\nPeak load warning: >= {5:F0}%";
            d["fare_direct"] = "Direct";
            d["fare_full"] = "+Depots";
            d["unit_kmh"] = "km/h";
            d["unit_mph"] = "mph";
            d["unit_km"] = "km";
            d["unit_m"] = "m";
            d["unit_mi"] = "mi";
            d["unit_ft"] = "ft";
            d["unit_min_short"] = "{0:F1}m";
            d["unit_min"] = "{0:F1} min";
            d["unit_veh_short"] = "veh";
            d["mode_bus"] = "Bus";
            d["mode_tram"] = "Tram";
            d["mode_metro"] = "Metro";
            d["mode_train"] = "Train";
            d["mode_ferry"] = "Ferry";
            d["mode_air"] = "Air";
            d["mode_mono"] = "Mono";
            d["mode_trolley"] = "Trolley";
            d["mode_cable"] = "Cable";
            d["mode_taxi"] = "Taxi";
            d["mode_blimp"] = "Blimp";
            d["mode_sightseeing_bus"] = "Sightseeing";
            d["mode_evacuation_bus"] = "Evac";
            d["col_line"] = "Line";
            d["col_mode"] = "Mode";
            d["col_speed"] = "Speed";
            d["col_headway"] = "Headway";
            d["col_bunching"] = "Bunching";
            d["col_peak_load"] = "Peak Load";
            d["col_left_behind"] = "Left Behind";
            d["col_farebox"] = "Farebox";
            d["col_from_line"] = "From Line";
            d["col_to_line"] = "To Line";
            d["col_transfers"] = "Transfers";
            d["col_stop"] = "Stop";
            d["col_bored"] = "Bored";
            d["col_waiting"] = "Waiting";
            d["tip_summary_tab"] = "Short summary of recurring line issues and ridership trends. Click a row to open that line.";
            d["tip_stats_tab"] = "Line metrics, transfer pairs, and problem stops. Click a line to open its load strip.";
            d["tip_time_filter"] = "Switch metrics between All, Day, and Night.";
            d["tip_unit_toggle"] = "Switch displayed speeds and distances between metric and imperial.";
            d["tip_fare_mode"] = "Direct counts vehicle upkeep only. +Depots adds a share of depot/station upkeep for that mode.";
            d["tip_refresh"] = "Refresh now. Data collects passively while simulation is unpaused.";
            d["tip_col_speed"] = "Average stop-to-stop speed, including dwell and traffic waits (ignores depot trips).\nMeasured in sim ticks, so 1x vs 3x does not affect it.";
            d["tip_col_headway"] = "Average in-game minutes between departures at a stop.";
            d["tip_col_bunching"] = "Spacing variance (CV). Needs 2+ active vehicles and 4+ departure gaps.\n{0} alert threshold: > {1:F2}.";
            d["tip_col_peak_load"] = "Average load on the busiest stretch.\nColors: <70% green, 70-95% amber, 95%+ red ({0} alert: >= {1:F0}%).";
            d["tip_col_left_behind"] = "Times a full vehicle left riders waiting at a stop in the last 30 in-game minutes.\nAt shared curbs, riders waiting for another line can trigger this (waiting counts update every ~2 sim seconds).";
            d["tip_col_farebox"] = "Share of vehicle upkeep covered by ticket fares. Drill-down also shows \"w/ infra\" (vehicles + dispatching depots + linked stations).\nShared intercity hubs charge full station upkeep to calling player lines. Free Public Transport sets ticket income to 0%; older values fade over time.";
            d["tip_strip_legend"] = "Loop from 0% to 100%. Gray = no data yet, Blue <35%, Green 35-70%, Amber 70-95%, Red 95%+.\nDots show live vehicles (amber = boarding, red = full). Click a dot to jump to it.";
            d["tip_transfers"] = "Riders who get off one line and board another within 3 sim minutes and 450 m.\nDay/Night bucketing uses the boarding time on the connecting line.";
            d["tip_stop_pain"] = "Stops with left-behind events or riders close to giving up (wait counter >= 230/255).\nShared curbs are tagged; waiting riders are assigned to their nearest stop to reduce cross-line false positives.";
            d["tip_warmup_speed"] = "Waiting for at least 3 completed stop-to-stop legs (depot trips excluded).";
            d["tip_warmup_headway"] = "Waiting for at least 2 departures at a stop on this line.";
            d["tip_warmup_bunching"] = "Needs 2+ active vehicles and at least 4 departure gaps.";
            d["tip_single_vehicle_bunching"] = "Only 1 vehicle on this line, so it can't bunch.";
            d["tip_busiest_stretch"] = "Busiest stretch: {0}\n{1}";
            d["tip_col_line_click"] = "Click a row to open its load strip.";
            d["tip_col_mode"] = "Transit mode.";
            d["tip_line_row_click"] = "Click to open line details.";
            d["tip_mode_cell"] = "Active vehicles: {0} | Stops: {1}";
            d["tip_origin_line"] = "Open origin line";
            d["tip_dest_line"] = "Open destination line";
            d["tip_stop_row_jump_header"] = "Click a row to jump to the stop.";
            d["tip_stop_row_jump"] = "Click to jump to stop.";
            d["tip_stop_col_bored"] = "Riders near giving up on waiting (wait counter >= 230/255).";
            d["tip_stop_col_waiting"] = "Waiting riders near this stop.";
            d["tip_stop_col_bored_short"] = "Riders close to giving up on waiting.";
            d["tip_btn_back"] = "Back to list.";
            d["tip_btn_line_info"] = "Open the built-in line info window.";
            d["tip_btn_worst_stop"] = "Jump to the stop with the most left-behind / bored riders.";
            d["tip_btn_bunching_spot"] = "Jump to the stop with the most uneven departure gaps.";
            d["tip_stop_index_jump"] = "Click to jump to stop #{0}";
            d["tip_seg_fmt"] = "{0} → {1}\nDistance: {2}\nLoad: {3}  |  Peak: {4}\nSpeed: {5}";
            d["tip_tick_fmt"] = "{0}\nWait (Headway): {1}  |  Waiting: {2}\nLeft Behind: {3}  |  Bored: {4}";
            d["tip_vehicle_fmt"] = "Vehicle #{0} ({1})\nPassengers: {2} / {3}\nClick to jump to it.";
            d["tip_transfers_window"] = "Riders switching lines within 3 sim min and 450 m.";
            d["summary_hint"] = "Hover a row for numbers, click to open that line.";
            d["summary_empty"] = "Still collecting data.\nNotes show up once an issue repeats across a couple of checks (about a minute at 1x).";
            d["badge_full"] = "FULL";
            d["badge_packed"] = "PACKED";
            d["badge_bunching"] = "BUNCHING";
            d["badge_slow"] = "SLOW";
            d["badge_long_wait"] = "LONG WAIT";
            d["badge_up"] = "UP";
            d["badge_down"] = "DOWN";
            d["badge_high_rev"] = "HIGH REV";
            d["badge_low_rev"] = "LOW REV";
            d["badge_steady"] = "STEADY";
            d["fallback_busiest_stop"] = "its busiest stop";
            d["fallback_peak_stretch"] = "peak stretch";
            d["fallback_mid_route"] = "mid-route";
            d["fallback_its_stops"] = "its stops";
            d["fallback_its_corridor"] = "its corridor";
            d["tip_note_full"] = "{0} left-behind events (last 30 sim min), {1} bored riders on {2}. Seen across {3} checks.";
            d["tip_note_packed"] = "Peak stretch avg: {0:F0}% (limit {1:F0}%, {2} samples, {3} checks).";
            d["tip_note_bunching"] = "Bunching CV {0:F2} near {1} (limit {2:F2}, {3} checks).";
            d["tip_note_slow"] = "Avg speed {0} (minimum {1}, {2} checks).";
            d["tip_note_long_wait"] = "Avg headway {0:F1} min (max {1:F0} min, {2} checks).";
            d["tip_note_up"] = "+{0:F0}% daily ridership for {1} consecutive days.";
            d["tip_note_down"] = "{0:F0}% ridership dip for {1} consecutive days.";
            d["tip_note_high_rev"] = "{0:F0}% farebox recovery (vehicles).";
            d["tip_note_low_rev"] = "{0:F0}% farebox recovery (vehicles). Common on quieter feeders.";
            d["tip_note_steady"] = "{0:F1} min headway, {1} speed, CV {2}.";
            d["tip_warming_up"] = "warming up";
            d["empty_lines"] = "No finished lines yet.";
            d["empty_transfers"] = "No transfers recorded yet.\nThey show up as riders get off one line and board another nearby.";
            d["empty_problem_stops"] = "No problem stops yet. Nobody has been left behind or waited too long.";
            d["strip_title"] = "Route Load & Vehicles";
            d["legend_load"] = "Load:";
            d["legend_no_data"] = "No data";
            d["legend_vehicles"] = "Vehicles:";
            d["legend_moving"] = "Moving";
            d["legend_boarding"] = "Boarding";
            d["legend_full"] = "Full";
            d["cmp_title"] = "Day vs. Night";
            d["cmp_col_metric"] = "Metric";
            d["cmp_row_speed"] = "Speed";
            d["cmp_row_headway"] = "Headway";
            d["cmp_row_peak_load"] = "Peak Load";
            d["cmp_row_farebox"] = "Farebox";
            d["cmp_collecting"] = "— (collecting)";
            d["cmp_collecting_short"] = "collecting";
            d["cmp_warming_up"] = "warming up";
            d["cmp_no_data"] = "no data";
            d["cmp_busiest_stretch_pct"] = "{0}% busiest stretch";
            d["cmp_with_depots"] = "{0} (w/ infra: {1})";
            d["stops_heading"] = "Stops";
            d["stop_label_fallback"] = "Stop #{0}";
            d["line_label_fallback"] = "Line #{0}";
            d["lbl_headway"] = "Headway: {0}";
            d["lbl_waiting"] = "Waiting: {0}";
            d["lbl_left_behind"] = "Left behind: {0}";
            d["lbl_bored"] = "Bored: {0}";
            d["lbl_transfers"] = "Transfers: {0}";
            d["transfers_none"] = "No transfers recorded yet.";
            d["transfers_none_filter"] = "No transfers in this time filter yet.";
            d["transfers_to"] = "Transfers to:";
            d["transfers_more_lines"] = "(+{0} more lines)";
            d["vehicle_boarding"] = "Boarding";
            d["vehicle_moving"] = "Moving";
            d["opt_group_display"] = "Display & Controls";
            d["opt_language"] = "Language (reopen Options to update these labels)";
            d["opt_language_auto"] = "Auto (Game language)";
            d["opt_help_translate"] = "Help translate on Crowdin";
            d["opt_sensitivity"] = "Sensitivity";
            d["opt_use_mph"] = "Use imperial units (mph / ft / mi)";
            d["opt_show_fallback"] = "Show floating TS+ button (when UnifiedUI isn't active)";
            d["opt_verbose_log"] = "Verbose logging (output_log.txt)";
            d["opt_group_actions"] = "Actions";
            d["opt_toggle_window"] = "Toggle window";
            d["opt_reset_stats"] = "Reset Rolling Line Stats";
            d["opt_reset_confirm"] = "Click again to confirm reset (or Shift+click)";
            d["opt_group_save"] = "Save Data";
            d["opt_save_readout"] = "Saved size: {0} bytes | Restored lines: {1}";
            d["opt_save_note"] = "Reset/erase changes are written to your city file the next time you save.";
            d["opt_erase_saved"] = "Erase saved stats";
            d["opt_erase_confirm"] = "Click again to confirm erase (or Shift+click)";
            d["quote_left_behind_0"] = "{line} left riders waiting at {stop} after filling up.";
            d["quote_left_behind_1"] = "A full {line} pulled out of {stop} while riders were still waiting.";
            d["quote_left_behind_2"] = "{line} ran out of room at {stop}, leaving people on the platform.";
            d["quote_left_behind_3"] = "Full vehicle on {line} at {stop}; some waiting riders couldn't board.";
            d["quote_left_behind_4"] = "Riders were left behind by {line} at {stop}.";
            d["quote_crowd_0"] = "{line} is averaging {load}% full along {leg}.";
            d["quote_crowd_1"] = "{leg} on {line} is sitting near {load}% load.";
            d["quote_crowd_2"] = "{line} is packed past {leg} ({load}% average). Very little margin left.";
            d["quote_crowd_3"] = "Heavy crowding on {line} between {leg} ({load}% avg).";
            d["quote_crowd_4"] = "{line} runs around {load}% capacity on its busiest stretch ({leg}).";
            d["quote_bunch_0"] = "{line} vehicles are bunching around {stop} (CV {cv}).";
            d["quote_bunch_1"] = "Uneven spacing on {line} near {stop} (CV {cv}). Arrivals are clumping up.";
            d["quote_bunch_2"] = "Departure gaps on {line} broke down near {stop} (CV {cv}).";
            d["quote_bunch_3"] = "{line} is running in convoys past {stop} (CV {cv}).";
            d["quote_bunch_4"] = "Two-at-a-time arrivals showing up on {line} around {stop} (CV {cv}).";
            d["quote_headway_0"] = "{line} averages {hw} min between departures at {stop}.";
            d["quote_headway_1"] = "Waits on {line} are running around {hw} min near {stop}.";
            d["quote_headway_2"] = "{line} comes through {stop} roughly every {hw} min.";
            d["quote_headway_3"] = "Average gap on {line} has stretched to {hw} min.";
            d["quote_headway_4"] = "Long gaps on {line}: about {hw} min between vehicles.";
            d["quote_slow_0"] = "{line} is only averaging {spd} stop-to-stop.";
            d["quote_slow_1"] = "End-to-end speed on {line} sits at {spd}.";
            d["quote_slow_2"] = "{line} moves at {spd} on average, stops and signals included.";
            d["quote_slow_3"] = "Slow going on {line}: {spd} average.";
            d["quote_slow_4"] = "{line} is dragging along at roughly {spd}.";
            d["quote_praise_0"] = "{line} is steady at {hw} min headways and {spd} past {stop}.";
            d["quote_praise_1"] = "{line} looks consistent: {hw} min gaps, even spacing, {spd} avg.";
            d["quote_praise_2"] = "Reliable service on {line} ({hw} min avg, {spd}).";
            d["quote_praise_3"] = "{line} is holding even spacing and {spd} average speed.";
            d["quote_praise_4"] = "No issues on {line}: {hw} min waits and {spd} overall.";
            d["quote_fiscal_good_0"] = "{line} covers about {fb}% of its vehicle upkeep from fares.";
            d["quote_fiscal_good_1"] = "Ticket income on {line} hits {fb}% of vehicle costs.";
            d["quote_fiscal_good_2"] = "{line} sits at {fb}% farebox recovery (vehicles).";
            d["quote_fiscal_good_3"] = "Strong cost recovery on {line}: {fb}% (vehicles).";
            d["quote_fiscal_low_0"] = "{line} covers {fb}% of its vehicle upkeep from fares.";
            d["quote_fiscal_low_1"] = "Farebox recovery on {line} is down at {fb}% (vehicles).";
            d["quote_fiscal_low_2"] = "{line} runs mostly on subsidy ({fb}% of vehicle costs).";
            d["quote_fiscal_low_3"] = "Fares cover only {fb}% of {line}'s vehicle costs.";
            d["quote_surge_0"] = "{line} ridership is up {pct}% over recent days ({prev} to {now}/day).";
            d["quote_surge_1"] = "Daily boardings on {line} climbed {pct}%, from {prev} to {now}.";
            d["quote_surge_2"] = "Noticeable increase on {line}: {now}/day vs. {prev}/day earlier (+{pct}%).";
            d["quote_surge_3"] = "{line} has held a {pct}% ridership jump over several days.";
            d["quote_drop_0"] = "{line} ridership is down {pct}% from its earlier baseline ({prev} to {now}/day).";
            d["quote_drop_1"] = "Boardings on {line} dropped {pct}%, from {prev} to {now}/day.";
            d["quote_drop_2"] = "{line} has carried {pct}% fewer riders over the last few days.";
            d["quote_drop_3"] = "Downward trend on {line}: {prev}/day down to {now}/day ({pct}%).";
            d["tab_city"] = "City";
            d["tip_city_tab"] = "Network, finances and district rankings";
            d["opt_hotkey"] = "Toggle hotkey";
            d["opt_hotkey_disabled"] = "Disabled";
            d["opt_window_size"] = "Window size";
            d["opt_window_compact"] = "Compact";
            d["opt_window_large"] = "Large";
            d["opt_reset_city"] = "Reset All-Time City Stats";
            d["opt_reset_city_confirm"] = "Click again to reset city history";
            d["opt_erase_no_city"] = "No active city loaded (nothing erased).";
            d["mode_other"] = "Other";
            d["mode_tours"] = "Tours";
            d["mode_post"] = "Post";
            d["tip_filter_mode"] = "Filter by mode";
            d["label_search"] = "Search";
            d["tip_search_label"] = "Line name or ID";
            d["tip_search_field"] = "Search by line name or ID. Press Enter or Escape to return to the game.";
            d["tip_line_name"] = "Line name";
            d["tip_sort"] = "Click to sort or reverse order.";
            d["tip_previous_page"] = "Previous page";
            d["tip_next_page"] = "Next page";
            d["empty_matching_lines"] = "No matching lines";
            d["status_page"] = "Page {0} / {1}     •     {2} lines";
            d["tip_line_details"] = "Click for details";
            d["summary_hint_filtered"] = "Hover a row for numbers, click to open that line. Ridership trends appear under Time: All.";
            d["tip_note_also"] = "Also • {0} — {1}";
            d["stop_shared_curb"] = "{0} [shared curb]";
            d["tip_shared_curb"] = "Shared curb: another line has a stop within {0:F1} m. Waiting riders are assigned to the nearest stop.";
            d["line_history_heading"] = "Boardings • 14 days";
            d["tip_line_history"] = "Completed game days";
            d["line_history_empty"] = "No history";
            d["tip_line_history_day"] = "Day {0} • {1} boardings";
            d["line_detail_title"] = "{0}  ({1} • {2} veh • {3})";
            d["status_city_day"] = "City • Day {0}";
            d["tip_city_day"] = "Days since city tracking began or was reset";
            d["btn_export_csv"] = "Export CSV";
            d["tip_export_csv"] = "Save three CSV files to:\n{0}\nExisting exports are overwritten.";
            d["csv_folder"] = "Folder: {0}";
            d["tip_csv_folder"] = "CSV export folder:\n{0}";
            d["status_csv_saved"] = "3 CSV files saved";
            d["status_csv_failed"] = "CSV export failed";
            d["city_network_heading"] = "Network overview";
            d["tip_city_network"] = "Current network and passenger statistics.";
            d["city_active_lines"] = "Active lines  {0}";
            d["tip_city_active_lines"] = "Lines with at least one active vehicle.";
            d["city_vehicles"] = "Vehicles  {0}";
            d["tip_city_vehicles"] = "Vehicles currently assigned to lines.";
            d["city_route_length"] = "Route length  {0}";
            d["tip_city_route_length"] = "Total length of completed lines.";
            d["city_onboard"] = "Onboard  {0}";
            d["tip_city_onboard"] = "Passengers currently onboard tracked vehicles.";
            d["city_lifetime_boardings"] = "Lifetime boardings  {0}";
            d["tip_city_lifetime_boardings"] = "Since city statistics began or were reset.";
            d["city_day_night"] = "Day  {0}     Night  {1}";
            d["tip_city_day_night"] = "Lifetime boardings by time of day.";
            d["city_transfer_share"] = "Transfers  {0}  ({1})";
            d["tip_city_transfer_share"] = "Transfers as a share of lifetime boardings.";
            d["city_today_boardings"] = "Today  {0}";
            d["tip_city_today_boardings"] = "Boardings today.";
            d["city_yesterday_boardings"] = "Yesterday  {0}";
            d["tip_city_yesterday_boardings"] = "Boardings on the previous completed day.";
            d["city_avg_boardings"] = "7-day average  {0}";
            d["tip_city_avg_boardings"] = "Average of up to seven completed days.";
            d["city_waiting_issues"] = "Left behind  {0}     Bored  {1}";
            d["tip_city_waiting_issues"] = "Left behind uses the last 30 simulation minutes. Bored uses the rolling line counters.";
            d["city_finances_heading"] = "Finances   /   game currency";
            d["tip_city_finances"] = "Observed boardings × ticket price, excluding free trips. Costs include linked infrastructure.";
            d["finance_lifetime"] = "Lifetime";
            d["finance_today"] = "Today";
            d["finance_last_14d"] = "Last 14d";
            d["finance_col_period"] = "Period";
            d["finance_col_fares"] = "Fares";
            d["finance_col_forgone"] = "Forgone";
            d["finance_col_vehicles"] = "Vehicles";
            d["finance_col_infra"] = "Infra";
            d["finance_col_net"] = "Net";
            d["finance_col_veh_pct"] = "Veh %";
            d["finance_col_full_pct"] = "Full %";
            d["finance_col_fare_pax"] = "Fare/pax";
            d["finance_col_net_pax"] = "Net/pax";
            d["tip_finance_period"] = "Only completed days enter the 14-day total";
            d["tip_finance_fares"] = "Paid boardings at the observed fare";
            d["tip_finance_forgone"] = "Fares waived by Free Public Transport";
            d["tip_finance_vehicles"] = "Vehicle upkeep";
            d["tip_finance_infra"] = "Depot and linked station upkeep";
            d["tip_finance_net"] = "Fares less all upkeep";
            d["tip_finance_veh_pct"] = "Vehicle farebox recovery";
            d["tip_finance_full_pct"] = "Farebox including infrastructure";
            d["tip_finance_fare_pax"] = "Revenue per passenger";
            d["tip_finance_net_pax"] = "Profit (+) or subsidy (−) per passenger";
            d["chart_heading"] = "Daily history chart";
            d["tip_chart_heading"] = "Choose a statistic and the number of completed days to display.";
            d["chart_statistic"] = "Chart statistic";
            d["tip_chart_statistic"] = "Choose what each bar shows.";
            d["chart_metric_boardings"] = "Boardings";
            d["chart_metric_net_profit"] = "Net profit";
            d["chart_metric_transfers"] = "Transfers";
            d["chart_metric_left_behind"] = "Left behind";
            d["tip_chart_metric"] = "Show daily {0}";
            d["chart_range"] = "Chart range";
            d["tip_chart_range"] = "Number of completed days shown in the chart.";
            d["chart_days_14"] = "14 days";
            d["chart_days_30"] = "30 days";
            d["tip_chart_days_14"] = "Show up to 14 completed days";
            d["tip_chart_days_30"] = "Show up to 30 completed days";
            d["chart_selection"] = "{0} • last {1} completed days";
            d["chart_day_night_legend"] = "blue: day, purple: night";
            d["tip_chart_selection"] = "The selection changes this chart. Today appears after the game day ends.";
            d["chart_empty"] = "No completed days yet. The first {0} bar appears after a game day ends.";
            d["tip_chart_bar"] = "Day {0} • {1}  {2}";
            d["city_modes_heading"] = "Modes    /    lifetime boardings and finances";
            d["tip_city_modes"] = "Speed = distance divided by time across all completed, validated legs";
            d["tip_mode_share"] = "{0} share of lifetime boardings";
            d["city_mode_totals"] = "{0} lines     {1} vehicles     {2} boardings      {3}";
            d["tip_mode_speed"] = "Time-weighted speed";
            d["city_mode_finances"] = "Fares  {0}     Upkeep  {1}     Net  {2}     Farebox  {3}";
            d["city_mode_cost_breakdown"] = "Vehicles  {0}     Infrastructure  {1}";
            d["city_district_heading"] = "District rankings    /    click to focus";
            d["tip_district_sample"] = "Compares sampled car and public transport trips by people living in each district.\nThe percentage shows the share of those trips made by car or public transport.\nCovers today and the previous 13 days. Only districts with at least 200 residents and 25 sampled trips are ranked.";
            d["district_most_car"] = "Most car-dependent";
            d["district_most_transit"] = "Most transit-reliant";
            d["district_busiest"] = "Busiest by boardings";
            d["district_busiest_per_1000"] = "Busiest per 1,000";
            d["district_best_hub"] = "Best transfer hub";
            d["district_most_stranded"] = "Most stranded";
            d["district_best_farebox"] = "Best farebox";
            d["district_worst_farebox"] = "Worst farebox";
            d["district_trip_rate"] = "{0}     {1} trips / 1,000";
            d["tip_district_trip_sample"] = "Sample: {0} car trips, {1} public transport trips. Residents: {2}.";
            d["district_per_1000"] = "{0} / 1,000";
            d["tip_district_boardings"] = "Lifetime boardings by stop district";
            d["district_transfer_count"] = "{0} transfers";
            d["tip_district_transfers"] = "Lifetime transfers at the origin platform";
            d["district_waiting_issues"] = "{0} left behind     {1} bored";
            d["tip_district_waiting_issues"] = "Today and 13 prior days";
            d["tip_district_farebox"] = "Lifetime boarding revenue / upkeep. Line costs are split evenly across stops.";
            d["district_insufficient"] = "{0}     •     Insufficient data";
            d["tip_district_no_qualifying"] = "No qualifying district";
            d["city_leaders_heading"] = "Hall of Fame & Shame    /    click to open a line";
            d["tip_city_leaders"] = "Current lines only. Financial results include infrastructure.";
            d["leader_ridden_lifetime"] = "Most ridden • lifetime";
            d["leader_ridden_today"] = "Most ridden • today";
            d["leader_profitable"] = "Most profitable";
            d["leader_subsidy"] = "Biggest subsidy";
            d["leader_fastest"] = "Fastest";
            d["leader_slowest"] = "Slowest";
            d["leader_transfers"] = "Most transfers";
            d["leader_boardings"] = "{0} boardings";
            d["leader_outgoing"] = "{0} outgoing";
            d["tip_leader_lifetime"] = "Lifetime since tracking began";
            d["leader_no_qualifying"] = "{0}     •     No qualifying line";
            d["tip_transit_mode"] = "Transit mode";
            return d;
        }
        public static string T(string key) { return active[key]; }
        public static string F(string key, params object[] args) { return string.Format(T(key), args); }
        public static string Mode(string value)
        {
            switch (value)
            {
                case "All": return T("filter_all");
                case "Bus": return T("mode_bus");
                case "Tram": return T("mode_tram");
                case "Metro": return T("mode_metro");
                case "Train": return T("mode_train");
                case "Ferry": return T("mode_ferry");
                case "Air": return T("mode_air");
                case "Mono": return T("mode_mono");
                case "Trolley": return T("mode_trolley");
                case "Cable": return T("mode_cable");
                case "Taxi": return T("mode_taxi");
                case "Blimp": return T("mode_blimp");
                case "Sightseeing": return T("mode_sightseeing_bus");
                case "Evac": return T("mode_evacuation_bus");
                case "Other": return T("mode_other");
                case "Tours": return T("mode_tours");
                case "Post": return T("mode_post");
                default: return value;
            }
        }
        private static string DirectoryPath()
        {
            try
            {
                foreach (var plugin in ColossalFramework.Plugins.PluginManager.instance.GetPluginsInfo())
                    foreach (var a in plugin.GetAssemblies())
                        if (a == typeof(Loc).Assembly) return Path.Combine(plugin.modPath, "Translations");
            }
            catch (Exception) { }
            string path = typeof(Loc).Assembly.Location;
            return string.IsNullOrEmpty(path) ? null : Path.Combine(Path.GetDirectoryName(path), "Translations");
        }
        private static string Tokens(string value)
        {
            List<string> tokens = new List<string>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(value, @"\{[^{}]+\}|[{}]"))
                tokens.Add(m.Value);
            tokens.Sort(StringComparer.Ordinal);
            return string.Join("|",tokens.ToArray());
        }
        private static string DecodeValue(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(value,
                @"\\(?:u[0-9A-Fa-f]{4}|[\\nrtf:=#! ])", delegate(System.Text.RegularExpressions.Match m)
                {
                    if (m.Value[1] == 'u')
                        return ((char)Convert.ToInt32(m.Value.Substring(2), 16)).ToString();
                    switch (m.Value[1])
                    {
                        case 'n': return "\n";
                        case 'r': return "\r";
                        case 't': return "\t";
                        case 'f': return "\f";
                        default: return m.Value.Substring(1);
                    }
                });
        }
        private static Dictionary<string,string> Read(string path)
        {
            Dictionary<string,string> result = new Dictionary<string,string>(English);
            foreach (string line in File.ReadAllLines(path, new System.Text.UTF8Encoding(false,true)))
            {
                int i = line.IndexOf('=');
                if (i < 1 || (line.TrimStart().StartsWith("#") || line.TrimStart().StartsWith("!"))) continue;
                string key = line.Substring(0,i).Trim(), original;
                string value = DecodeValue(line.Substring(i+1));
                if (!English.TryGetValue(key,out original) || value.Trim().Length == 0 || Tokens(value) != Tokens(original)) continue;
                result[key] = value;
            }
            return result;
        }
        private static int Match(string language)
        {
            string code = language.ToLowerInvariant().Replace('_','-');
            int exact = codes.IndexOf(code);
            if (exact > 0) return exact;
            if (code == "zh-hant" || code == "zh-hk" || code == "zh-tw") return Math.Max(1,codes.IndexOf("zh-tw"));
            if ((code == "zh" || code == "zh-hans") && codes.Contains("zh-cn")) return codes.IndexOf("zh-cn");
            string prefix = code.Split('-')[0];
            for (int i=1;i<codes.Count;i++) if (codes[i].Split('-')[0] == prefix) return i;
            return 1;
        }
        // Locale filenames determine the displayed language name.
        private static string NativeLanguageName(string code)
        {
            switch (code)
            {
                case "en-us": return "English (US)";
                case "zh":
                case "zh-cn":
                case "zh-sg":
                case "zh-hans": return "简体中文";
                case "zh-tw":
                case "zh-hk":
                case "zh-mo":
                case "zh-hant": return "繁體中文";
                case "fr": return "Français";
                case "et": return "Eesti";
                case "en": return "English";
            }
            // Legacy Mono may not recognize every modern locale or script tag.
            try
            {
                string name = System.Globalization.CultureInfo.GetCultureInfo(code).NativeName;
                if (!string.IsNullOrEmpty(name)) return name;
            }
            catch (ArgumentException) { }
            return code;
        }
        public static void Reload()
        {
            codes.Clear(); codes.Add("auto"); codes.Add("en-us");
            List<Dictionary<string,string>> packs = new List<Dictionary<string,string>>();
            packs.Add(English); packs.Add(English);
            try
            {
                string dir = DirectoryPath();
                if (Directory.Exists(dir))
                {
                    string[] paths = Directory.GetFiles(dir,"*.txt");
                    Array.Sort(paths,StringComparer.OrdinalIgnoreCase);
                    List<string> files = new List<string>(paths);
                    string[] properties = Directory.GetFiles(dir,"*.properties");
                    Array.Sort(properties,StringComparer.OrdinalIgnoreCase);
                    files.AddRange(properties);
                    foreach (string path in files)
                    {
                        string id = Path.GetFileNameWithoutExtension(path).ToLowerInvariant().Replace('_','-');
                        if (!System.Text.RegularExpressions.Regex.IsMatch(id,@"^[a-z]{2,3}(-[a-z0-9]{2,8})*$")) continue;
                        try
                        {
                            if (id == "en-us")
                            {
                                if (packs[1] == English) packs[1] = Read(path);
                            }
                            else if (!codes.Contains(id)) { packs.Add(Read(path)); codes.Add(id); }
                        }
                        catch (Exception e) { Debug.LogWarning("[TransportStatisticsPlus] " + e.Message); }
                    }
                }
            }
            catch (Exception e) { Debug.LogWarning("[TransportStatisticsPlus] " + e.Message); }
            Selected = Math.Max(0,codes.IndexOf(Settings.Language));
            int index = Selected;
            if (index == 0)
            {
                index = 1;
                try { index = Match(ColossalFramework.Globalization.LocaleManager.instance.language); }
                catch (Exception) { }
            }
            active = packs[index];
            Names = new string[codes.Count];
            Names[0] = T("opt_language_auto");
            for (int i=1;i<codes.Count;i++)
                Names[i] = NativeLanguageName(codes[i]);
        }
        public static void Select(int index)
        {
            if (index < 0 || index >= codes.Count || index == Selected) return;
            Settings.Language = codes[index];
            Settings.Save();
            Reload();
            if (Loader.InGame)
            {
                bool visible = StatsWindowUI.IsVisible;
                StatsWindowUI.SavePositions();
                StatsWindowUI.Create();
                StatsWindowUI.SetVisible(visible);
            }
        }
    }

    public static class Strings
    {
public const string ModName = "Transport Statistics+";
        public const string ModVersion = "v0.3.0";
        public static string ModDescription { get { return Loc.T("mod_description"); } }

        public static string TabMayor { get { return Loc.T("tab_summary"); } }
        public static string TabAnalyst { get { return Loc.T("tab_stats"); } }
        public static string SubLines { get { return Loc.T("sub_lines"); } }
        public static string SubTransfers { get { return Loc.T("sub_transfers"); } }
        public static string SubStopPain { get { return Loc.T("sub_problem_stops"); } }
        public static string BtnBack { get { return Loc.T("btn_back"); } }
        public static string BtnRefresh { get { return Loc.T("btn_refresh"); } }
        public static string BtnResetStats { get { return Loc.T("btn_reset_stats"); } }
        public static string BtnResetStatsConfirm { get { return Loc.T("opt_reset_confirm"); } }
        public static string BtnEraseStats { get { return Loc.T("opt_erase_saved"); } }
        public static string BtnEraseStatsConfirm { get { return Loc.T("opt_erase_confirm"); } }

        public static string FilterAll { get { return Loc.T("filter_all"); } }
        public static string FilterDay { get { return Loc.T("filter_day"); } }
        public static string FilterNight { get { return Loc.T("filter_night"); } }

        public static string PresetUrbanist { get { return Loc.T("preset_strict"); } }
        public static string PresetBalanced { get { return Loc.T("preset_balanced"); } }
        public static string PresetRelaxed { get { return Loc.T("preset_relaxed"); } }

        public static string UnitKmh { get { return Loc.T("unit_kmh"); } }
        public static string UnitMph { get { return Loc.T("unit_mph"); } }

        // Column headers
        public static string ColLine { get { return Loc.T("col_line"); } }
        public static string ColMode { get { return Loc.T("col_mode"); } }
        public static string ColSpeed { get { return Loc.T("col_speed"); } }
        public static string ColHeadway { get { return Loc.T("col_headway"); } }
        public static string ColBunching { get { return Loc.T("col_bunching"); } }
        public static string ColPeakLoad { get { return Loc.T("col_peak_load"); } }
        public static string ColLeftBehind { get { return Loc.T("col_left_behind"); } }
        public static string ColFarebox { get { return Loc.T("col_farebox"); } }

        // Header / control tooltips
        public static string TipMayorTab { get { return Loc.T("tip_summary_tab"); } }

        public static string TipAnalystTab { get { return Loc.T("tip_stats_tab"); } }

        public static string TipTimeFilter { get { return Loc.T("tip_time_filter"); } }

        public static string TipRefresh { get { return Loc.T("tip_refresh"); } }

        // Column tooltips
        public static string TipColSpeed { get { return Loc.T("tip_col_speed"); } }

        public static string TipColHeadway { get { return Loc.T("tip_col_headway"); } }

        public static string BunchingTooltip()
        {
            PresetThresholds t = PresetThresholds.Get(Settings.Preset);
            return string.Format(
                Loc.T("tip_col_bunching"),
                t.Name, t.MaxBunchingCV);
        }

        public static string PeakLoadTooltip()
        {
            PresetThresholds t = PresetThresholds.Get(Settings.Preset);
            return string.Format(
                Loc.T("tip_col_peak_load"),
                t.Name, t.PeakLoadWarn * 100f);
        }

        public static string TipColLeftBehind { get { return Loc.T("tip_col_left_behind"); } }

        public static string TipColFarebox { get { return Loc.T("tip_col_farebox"); } }

        public static string TipStripLegend { get { return Loc.T("tip_strip_legend"); } }

        public static string TipTransfers { get { return Loc.T("tip_transfers"); } }

        public static string TipStopPain { get { return Loc.T("tip_stop_pain"); } }

        public static string TipWarmupSpeed { get { return Loc.T("tip_warmup_speed"); } }
        public static string TipWarmupHeadway { get { return Loc.T("tip_warmup_headway"); } }
        public static string TipWarmupBunching { get { return Loc.T("tip_warmup_bunching"); } }

        // Natural, concise note pools for Summary view
        public static string[] LeftBehindLines { get { return new string[] {
            Loc.T("quote_left_behind_0"),
            Loc.T("quote_left_behind_1"),
            Loc.T("quote_left_behind_2"),
            Loc.T("quote_left_behind_3"),
            Loc.T("quote_left_behind_4")
        }; } }

        public static string[] CrowdLines { get { return new string[] {
            Loc.T("quote_crowd_0"),
            Loc.T("quote_crowd_1"),
            Loc.T("quote_crowd_2"),
            Loc.T("quote_crowd_3"),
            Loc.T("quote_crowd_4")
        }; } }

        public static string[] BunchLines { get { return new string[] {
            Loc.T("quote_bunch_0"),
            Loc.T("quote_bunch_1"),
            Loc.T("quote_bunch_2"),
            Loc.T("quote_bunch_3"),
            Loc.T("quote_bunch_4")
        }; } }

        public static string[] HeadwayLines { get { return new string[] {
            Loc.T("quote_headway_0"),
            Loc.T("quote_headway_1"),
            Loc.T("quote_headway_2"),
            Loc.T("quote_headway_3"),
            Loc.T("quote_headway_4")
        }; } }

        public static string[] SlowLines { get { return new string[] {
            Loc.T("quote_slow_0"),
            Loc.T("quote_slow_1"),
            Loc.T("quote_slow_2"),
            Loc.T("quote_slow_3"),
            Loc.T("quote_slow_4")
        }; } }

        public static string[] PraiseLines { get { return new string[] {
            Loc.T("quote_praise_0"),
            Loc.T("quote_praise_1"),
            Loc.T("quote_praise_2"),
            Loc.T("quote_praise_3"),
            Loc.T("quote_praise_4")
        }; } }

        public static string[] FiscalGoodLines { get { return new string[] {
            Loc.T("quote_fiscal_good_0"),
            Loc.T("quote_fiscal_good_1"),
            Loc.T("quote_fiscal_good_2"),
            Loc.T("quote_fiscal_good_3")
        }; } }

        public static string[] FiscalLowLines { get { return new string[] {
            Loc.T("quote_fiscal_low_0"),
            Loc.T("quote_fiscal_low_1"),
            Loc.T("quote_fiscal_low_2"),
            Loc.T("quote_fiscal_low_3")
        }; } }

        public static string[] SurgeLines { get { return new string[] {
            Loc.T("quote_surge_0"),
            Loc.T("quote_surge_1"),
            Loc.T("quote_surge_2"),
            Loc.T("quote_surge_3")
        }; } }

        public static string[] DropLines { get { return new string[] {
            Loc.T("quote_drop_0"),
            Loc.T("quote_drop_1"),
            Loc.T("quote_drop_2"),
            Loc.T("quote_drop_3")
        }; } }

        public static string PresetTooltip(PresetType preset)
        {
            PresetThresholds t = PresetThresholds.Get(preset);
            return string.Format(
                Loc.T("tip_preset_fmt"),
                t.Name,
                t.MaxHeadwayMin,
                t.MaxBunchingCV,
                FormatSpeed(t.MinRoadSpeedKmh),
                FormatSpeed(t.MinRailSpeedKmh),
                t.PeakLoadWarn * 100f);
        }

        public static string FormatSpeed(float kmh)
        {
            if (Settings.UseMph)
            {
                return (kmh * 0.621371f).ToString("F1") + " " + UnitMph;
            }
            return kmh.ToString("F1") + " " + UnitKmh;
        }

        public static string FormatDistance(float meters)
        {
            if (Settings.UseMph)
            {
                if (meters >= 1609.34f) return (meters / 1609.34f).ToString("F2") + " " + Loc.T("unit_mi");
                return (meters * 3.28084f).ToString("F0") + " " + Loc.T("unit_ft");
            }
            if (meters >= 1000f) return (meters / 1000f).ToString("F2") + " " + Loc.T("unit_km");
            return meters.ToString("F0") + " " + Loc.T("unit_m");
        }
    }
    // =========================================================================
    // 2. ENUMS, PRESETS & RUNTIME SETTINGS
    // =========================================================================
    public enum PresetType
    {
        Urbanist = 0,
        Balanced = 1,
        Relaxed = 2
    }

    public enum TimeFilter
    {
        All = 0,
        Day = 1,
        Night = 2
    }

    public enum MainTab
    {
        Mayor = 0,
        Analyst = 1,
        City = 2
    }

    public enum AnalystSubTab
    {
        Lines = 0,
        Transfers = 1,
        StopPain = 2
    }

    public struct PresetThresholds
    {
        public string Name;
        public float MaxHeadwayMin;
        public float MaxBunchingCV;
        public float MinRoadSpeedKmh;
        public float MinRailSpeedKmh;
        public float PeakLoadWarn;
        public float FiscalLowPct;
        public float FiscalHighPct;
        public float TrendPctThreshold;
        public float TrendAbsMinRiders;

        public static PresetThresholds Get(PresetType p)
        {
            PresetThresholds t;
            switch (p)
            {
                case PresetType.Urbanist:
                    t.Name = Strings.PresetUrbanist;
                    t.MaxHeadwayMin = 6f;
                    t.MaxBunchingCV = 0.35f;
                    t.MinRoadSpeedKmh = 16f;
                    t.MinRailSpeedKmh = 28f;
                    t.PeakLoadWarn = 0.85f;
                    t.FiscalLowPct = 40f;
                    t.FiscalHighPct = 95f;
                    t.TrendPctThreshold = 15f;
                    t.TrendAbsMinRiders = 25f;
                    return t;
                case PresetType.Relaxed:
                    t.Name = Strings.PresetRelaxed;
                    t.MaxHeadwayMin = 18f;
                    t.MaxBunchingCV = 0.60f;
                    t.MinRoadSpeedKmh = 9f;
                    t.MinRailSpeedKmh = 16f;
                    t.PeakLoadWarn = 0.95f;
                    t.FiscalLowPct = 15f;
                    t.FiscalHighPct = 85f;
                    t.TrendPctThreshold = 25f;
                    t.TrendAbsMinRiders = 40f;
                    return t;
                default:
                    t.Name = Strings.PresetBalanced;
                    t.MaxHeadwayMin = 10f;
                    t.MaxBunchingCV = 0.45f;
                    t.MinRoadSpeedKmh = 12f;
                    t.MinRailSpeedKmh = 22f;
                    t.PeakLoadWarn = 0.90f;
                    t.FiscalLowPct = 25f;
                    t.FiscalHighPct = 95f;
                    t.TrendPctThreshold = 20f;
                    t.TrendAbsMinRiders = 30f;
                    return t;
            }
        }
    }

    public static class Settings
    {
        public static string Language = "auto";
        public static PresetType Preset = PresetType.Balanced;
        public static TimeFilter Filter = TimeFilter.All;
        public static bool Large;
        public static int Shortcut;
        public static readonly string[] Shortcuts = { "Ctrl+Shift+T", "Ctrl+Shift+S", "Ctrl+Shift+Y", "F8", "F9", "Disabled" };
        public static readonly KeyCode[] Keys = { KeyCode.T, KeyCode.S, KeyCode.Y, KeyCode.F8, KeyCode.F9 };
        public static bool UseMph = false;
        public static bool ShowFallbackButton = true;
        public static bool VerboseLog = false;

        public static bool HasFallbackPos = false;
        public static float FallbackBtnX = 12f;
        public static float FallbackBtnY = 0f;

        public static bool HasWindowPos = false;
        public static float WindowX = 0f;
        public static float WindowY = 0f;

        private static bool _loaded = false;

        private static string GetConfigPath()
        {
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return System.IO.Path.Combine(
                System.IO.Path.Combine(localApp, "Colossal Order"),
                System.IO.Path.Combine("Cities_Skylines", "TransportStatisticsPlus.cfg"));
        }

        public static void Load()
        {
            if (_loaded) return;
            _loaded = true;
            try
            {
                string path = GetConfigPath();
                if (!System.IO.File.Exists(path)) return;
                string[] lines = System.IO.File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    int iv;
                    float fv;
                    bool bv;
                    if (k == "Preset" && int.TryParse(v, out iv) && iv >= 0 && iv <= 2) Preset = (PresetType)iv;
                    else if (k == "Filter" && int.TryParse(v, out iv) && iv >= 0 && iv <= 2) Filter = (TimeFilter)iv;
                    else if (k == "Large" && bool.TryParse(v, out bv)) Large = bv;
                    else if (k == "Language") Language = v;
                    else if (k == "Shortcut" && int.TryParse(v, out iv) && iv >= 0 && iv < Shortcuts.Length) Shortcut = iv;
                    else if (k == "UseMph" && bool.TryParse(v, out bv)) UseMph = bv;
                    else if (k == "ShowFallbackButton" && bool.TryParse(v, out bv)) ShowFallbackButton = bv;
                    else if (k == "VerboseLog" && bool.TryParse(v, out bv)) VerboseLog = bv;
                    else if (k == "FallbackBtnX" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv)) { FallbackBtnX = fv; HasFallbackPos = true; }
                    else if (k == "FallbackBtnY" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv)) { FallbackBtnY = fv; HasFallbackPos = true; }
                    else if (k == "WindowX" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv)) { WindowX = fv; HasWindowPos = true; }
                    else if (k == "WindowY" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv)) { WindowY = fv; HasWindowPos = true; }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Failed to load config: " + ex.Message);
            }
        }

        public static void Save()
        {
            try
            {
                string path = GetConfigPath();
                string dir = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                }
                System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.AppendLine("Preset=" + (int)Preset);
                sb.AppendLine("Filter=" + (int)Filter);
                sb.AppendLine("Language=" + Language);
                sb.AppendLine("Large=" + Large);
                sb.AppendLine("Shortcut=" + Shortcut);
                sb.AppendLine("UseMph=" + UseMph);
                sb.AppendLine("ShowFallbackButton=" + ShowFallbackButton);
                sb.AppendLine("VerboseLog=" + VerboseLog);
                if (HasFallbackPos)
                {
                    sb.AppendLine("FallbackBtnX=" + FallbackBtnX.ToString("F1", inv));
                    sb.AppendLine("FallbackBtnY=" + FallbackBtnY.ToString("F1", inv));
                }
                if (HasWindowPos)
                {
                    sb.AppendLine("WindowX=" + WindowX.ToString("F1", inv));
                    sb.AppendLine("WindowY=" + WindowY.ToString("F1", inv));
                }
                System.IO.File.WriteAllText(path, sb.ToString());
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Failed to save config: " + ex.Message);
            }
        }

        // Warm-up gates
        public const int MinLegsForSpeed = 3;
        // One measured gap requires two departures; bunching needs four measured gaps.
        public const int MinGapsForHeadway = 1;
        public const int MinGapsForBunching = 4;
        public const int MinDaysForTrend = 6;
        public const float TransferMaxSimSeconds = 180f;
        public const float TransferMaxDistMeters = 450f;
        public const float LeftBehindWindowSimSeconds = 1800f;
        public const float TicksPerSimSecond = 60f;
    }

    // =========================================================================
    // 3. IUserMod ENTRY & OPTIONS UI
    // =========================================================================
    public class ModInfo : IUserMod
    {
        private sealed class ConfirmResetTimer : MonoBehaviour
        {
            private UIButton _button;
            private string _idleText;
            private float _deadline = -1f;
            private Action _onExpire;

            public void Init(UIButton button, string idleText, Action onExpire)
            {
                _button = button;
                _idleText = idleText;
                _onExpire = onExpire;
                enabled = false;
            }

            public void Arm(float seconds, string confirmText)
            {
                _deadline = Time.realtimeSinceStartup + seconds;
                if (_button != null) _button.text = confirmText;
                enabled = true;
            }

            public void Disarm()
            {
                _deadline = -1f;
                if (_button != null) _button.text = _idleText;
                enabled = false;
            }

            private void Update()
            {
                if (_deadline >= 0f && Time.realtimeSinceStartup >= _deadline)
                {
                    Disarm();
                    if (_onExpire != null) _onExpire();
                }
            }

            private void OnDisable()
            {
                if (_deadline >= 0f)
                {
                    _deadline = -1f;
                    if (_button != null) _button.text = _idleText;
                    if (_onExpire != null) _onExpire();
                }
                enabled = false;
            }
        }

        public string Name
        {
            get { return Strings.ModName + " " + Strings.ModVersion; }
        }

        public string Description
        {
            get { return Strings.ModDescription; }
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            Settings.Load();
            Loc.Reload();
            UIHelperBase g = helper.AddGroup(Loc.T("opt_group_display"));
            g.AddDropdown(Loc.T("opt_language"), Loc.Names, Loc.Selected, delegate(int idx) { Loc.Select(idx); });
            g.AddButton(Loc.T("opt_help_translate"), delegate()
            {
                UnityEngine.Application.OpenURL("https://crowdin.com/project/transport-statistics");
            });
            string[] shortcuts = (string[])Settings.Shortcuts.Clone();
            shortcuts[shortcuts.Length - 1] = Loc.T("opt_hotkey_disabled");
            g.AddDropdown(Loc.T("opt_hotkey"), shortcuts, Settings.Shortcut, delegate(int idx)
            {
                if (idx < 0 || idx >= Settings.Shortcuts.Length) return;
                Settings.Shortcut = idx;
                Settings.Save();
            });
            g.AddDropdown(Loc.T("opt_window_size"), new string[] { Loc.T("opt_window_compact"), Loc.T("opt_window_large") }, Settings.Large ? 1 : 0, delegate(int idx)
            {
                Settings.Large = idx == 1;
                Settings.Save();
                if (Loader.InGame)
                {
                    bool visible = StatsWindowUI.IsVisible;
                    StatsWindowUI.SavePositions();
                    StatsWindowUI.Create();
                    StatsWindowUI.SetVisible(visible);
                }
            });
            g.AddDropdown(Loc.T("opt_sensitivity"), new string[] { Strings.PresetUrbanist, Strings.PresetBalanced, Strings.PresetRelaxed }, (int)Settings.Preset, delegate(int idx)
            {
                if (idx >= 0 && idx <= 2)
                {
                    bool changed = (PresetType)idx != Settings.Preset;
                    Settings.Preset = (PresetType)idx;
                    Settings.Save();
                    if (changed) StatsCollector.ResetStreaks();
                }
                StatsWindowUI.RequestRefresh();
            });
            g.AddCheckbox(Loc.T("opt_use_mph"), Settings.UseMph, delegate(bool v)
            {
                Settings.UseMph = v;
                Settings.Save();
                StatsWindowUI.RequestRefresh();
            });
            g.AddCheckbox(Loc.T("opt_show_fallback"), Settings.ShowFallbackButton, delegate(bool v)
            {
                Settings.ShowFallbackButton = v;
                Settings.Save();
                StatsWindowUI.UpdateFallbackButtonVisibility();
            });
            g.AddCheckbox(Loc.T("opt_verbose_log"), Settings.VerboseLog, delegate(bool v)
            {
                Settings.VerboseLog = v;
                Settings.Save();
            });

            UIHelperBase a = helper.AddGroup(Loc.T("opt_group_actions"));
            UIComponent actionsPanel = (a is UIHelper) ? (((UIHelper)a).self as UIComponent) : null;
            a.AddButton(Loc.T("opt_toggle_window"), delegate()
            {
                StatsWindowUI.ToggleWindow();
            });

            UILabel saveInfoLabel = null;
            float resetArmUntil = -1f;
            ConfirmResetTimer resetTimer = null;
            UIButton resetBtn = null;
            resetBtn = a.AddButton(Strings.BtnResetStats, delegate()
            {
                bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (!shiftHeld && Time.realtimeSinceStartup > resetArmUntil)
                {
                    resetArmUntil = Time.realtimeSinceStartup + 4f;
                    if (resetTimer != null) resetTimer.Arm(4f, Strings.BtnResetStatsConfirm);
                    else if (resetBtn != null) resetBtn.text = Strings.BtnResetStatsConfirm;
                    return;
                }
                resetArmUntil = -1f;
                if (resetTimer != null) resetTimer.Disarm();
                else if (resetBtn != null) resetBtn.text = Strings.BtnResetStats;
                StatsCollector.ResetRolling();
                if (saveInfoLabel != null) saveInfoLabel.text = FormatSaveReadout();
                if (StatsWindowUI.IsVisible) StatsWindowUI.RequestRefresh();
            }) as UIButton;
            if (resetBtn != null)
            {
                resetTimer = resetBtn.gameObject.AddComponent<ConfirmResetTimer>();
                resetTimer.Init(resetBtn, Strings.BtnResetStats, delegate() { resetArmUntil = -1f; });
                resetBtn.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (!vis)
                    {
                        resetArmUntil = -1f;
                        if (resetTimer != null) resetTimer.Disarm();
                    }
                };
            }
            if (actionsPanel != null)
            {
                actionsPanel.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (!vis)
                    {
                        resetArmUntil = -1f;
                        if (resetTimer != null) resetTimer.Disarm();
                    }
                };
            }

            float cityUntil = -1f;
            ConfirmResetTimer cityTimer = null;
            string cityReset = Loc.T("opt_reset_city");
            UIButton cityButton = a.AddButton(cityReset, delegate()
            {
                if (Time.realtimeSinceStartup > cityUntil && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
                {
                    cityUntil = Time.realtimeSinceStartup + 4f;
                    if (cityTimer != null) cityTimer.Arm(4f, Loc.T("opt_reset_city_confirm"));
                    return;
                }
                cityUntil = -1f;
                if (cityTimer != null) cityTimer.Disarm();
                StatsCollector.ResetCity();
                StatsWindowUI.RequestRefresh();
            }) as UIButton;
            if (cityButton != null)
            {
                cityTimer = cityButton.gameObject.AddComponent<ConfirmResetTimer>();
                cityTimer.Init(cityButton, cityReset, delegate() { cityUntil = -1f; });
                cityButton.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (!vis) { cityUntil = -1f; cityTimer.Disarm(); }
                };
            }

            UIHelperBase s = helper.AddGroup(Loc.T("opt_group_save"));
            UIComponent savePanel = (s is UIHelper) ? (((UIHelper)s).self as UIComponent) : null;
            if (savePanel != null)
            {
                saveInfoLabel = savePanel.AddUIComponent<UILabel>();
                saveInfoLabel.textScale = 0.85f;
                saveInfoLabel.textColor = new Color32(200, 210, 220, 255);
                saveInfoLabel.autoSize = true;
                saveInfoLabel.text = FormatSaveReadout();
                savePanel.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (vis && saveInfoLabel != null) saveInfoLabel.text = FormatSaveReadout();
                };
            }

            float eraseArmUntil = -1f;
            ConfirmResetTimer eraseTimer = null;
            UIButton eraseBtn = null;
            eraseBtn = s.AddButton(Strings.BtnEraseStats, delegate()
            {
                bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (!shiftHeld && Time.realtimeSinceStartup > eraseArmUntil)
                {
                    eraseArmUntil = Time.realtimeSinceStartup + 4f;
                    if (eraseTimer != null) eraseTimer.Arm(4f, Strings.BtnEraseStatsConfirm);
                    else if (eraseBtn != null) eraseBtn.text = Strings.BtnEraseStatsConfirm;
                    return;
                }
                eraseArmUntil = -1f;
                if (eraseTimer != null) eraseTimer.Disarm();
                else if (eraseBtn != null) eraseBtn.text = Strings.BtnEraseStats;
                bool erased = StatsSerializableData.EraseSavedData();
                if (!erased)
                {
                    if (saveInfoLabel != null) saveInfoLabel.text = Loc.T("opt_erase_no_city");
                    return;
                }
                StatsCollector.ClearStagedSaveData();
                StatsCollector.ResetAll();
                StatsCollector.LastSaveBytes = 0;
                if (saveInfoLabel != null) saveInfoLabel.text = FormatSaveReadout();
                if (StatsWindowUI.IsVisible) StatsWindowUI.RequestRefresh();
            }) as UIButton;
            if (eraseBtn != null)
            {
                eraseTimer = eraseBtn.gameObject.AddComponent<ConfirmResetTimer>();
                eraseTimer.Init(eraseBtn, Strings.BtnEraseStats, delegate() { eraseArmUntil = -1f; });
                eraseBtn.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (!vis)
                    {
                        eraseArmUntil = -1f;
                        if (eraseTimer != null) eraseTimer.Disarm();
                    }
                };
            }
            if (savePanel != null)
            {
                savePanel.eventVisibilityChanged += delegate(UIComponent c, bool vis)
                {
                    if (!vis)
                    {
                        eraseArmUntil = -1f;
                        if (eraseTimer != null) eraseTimer.Disarm();
                    }
                };
            }
        }

        private static string FormatSaveReadout()
        {
            return string.Format(Loc.T("opt_save_readout"),
                StatsCollector.LastSaveBytes, StatsCollector.LastRestoredLineCount);
        }
    }

    // =========================================================================
    // 4. LEVEL LIFECYCLE
    // =========================================================================
    public class Loader : LoadingExtensionBase
    {
        public static bool InGame = false;

        public override void OnLevelLoaded(LoadMode mode)
        {
            InGame =
                mode == LoadMode.LoadGame ||
                mode == LoadMode.NewGame ||
                mode == LoadMode.LoadScenario ||
                mode == LoadMode.NewGameFromScenario;

            if (!InGame)
            {
                StatsCollector.ClearStagedSaveData();
                return;
            }

            Settings.Load();
            Loc.Reload();
            StatsCollector.ResetAll();
            int restored = StatsCollector.ApplyStagedSaveData();
            Threading.ResetTimers();
            UUIBridge.TryRegister();
            StatsWindowUI.Create();
            Debug.Log("[TransportStatisticsPlus] Loaded " + Strings.ModVersion +
                      ". Restored lines: " + restored +
                      ", UUI registered: " + UUIBridge.IsRegistered);
        }

        public override void OnLevelUnloading()
        {
            InGame = false;
            Threading.ResetTimers();
            StatsWindowUI.SavePositions();
            UUIBridge.Unregister();
            StatsWindowUI.Destroy();
            StatsCollector.ClearStagedSaveData();
            StatsCollector.ResetAll();
        }
    }

    public class StatsSerializableData : SerializableDataExtensionBase
    {
        private static ISerializableData _serializableDataManager;

        public override void OnCreated(ISerializableData serializableData)
        {
            base.OnCreated(serializableData);
            _serializableDataManager = serializableData;
        }

        public override void OnReleased()
        {
            base.OnReleased();
            _serializableDataManager = null;
        }

        public static bool EraseSavedData()
        {
            if (_serializableDataManager == null) return false;
            try
            {
                _serializableDataManager.EraseData(StatsCollector.SaveDataKey);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Failed to erase saved stats: " + ex.Message);
                return false;
            }
        }

        public override void OnLoadData()
        {
            if (serializableDataManager == null) return;
            _serializableDataManager = serializableDataManager;
            try
            {
                byte[] raw = serializableDataManager.LoadData(StatsCollector.SaveDataKey);
                StatsCollector.StageSaveData(raw);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Failed to read saved stats: " + ex.Message);
                StatsCollector.ClearStagedSaveData();
                StatsCollector.LastSaveBytes = 0;
            }
        }

        public override void OnSaveData()
        {
            if (!Loader.InGame || serializableDataManager == null) return;
            _serializableDataManager = serializableDataManager;
            try
            {
                byte[] payload = StatsCollector.SerializeSaveData();
                if (payload == null || payload.Length == 0)
                {
                    serializableDataManager.EraseData(StatsCollector.SaveDataKey);
                    StatsCollector.LastSaveBytes = 0;
                }
                else
                {
                    serializableDataManager.SaveData(StatsCollector.SaveDataKey, payload);
                    StatsCollector.LastSaveBytes = payload.Length;
                    if (Settings.VerboseLog)
                    {
                        Debug.Log("[TransportStatisticsPlus] Saved " + payload.Length + " bytes of stats.");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Failed to save stats: " + ex.Message);
            }
        }
    }
    // =========================================================================
    // 5. THREADING EXTENSION (SIM TICK COLLECTOR + HOTKEY / UI UPDATE)
    // =========================================================================
    public class Threading : ThreadingExtensionBase
    {
        private static uint _lastFastTick = 0u;
        private static uint _lastSlowTick = 0u;
        private static float _uiRefreshAccum = 0f;
        private static bool _loggedFastError = false;
        private static bool _loggedSlowError = false;

        public static void ResetTimers()
        {
            _lastFastTick = 0u;
            _lastSlowTick = 0u;
            _uiRefreshAccum = 0f;
            _loggedFastError = false;
            _loggedSlowError = false;
        }

        public static void ResetUiAccum()
        {
            _uiRefreshAccum = 0f;
        }

        public override void OnAfterSimulationTick()
        {
            if (!Loader.InGame || !Singleton<SimulationManager>.exists) return;
            SimulationManager sm = Singleton<SimulationManager>.instance;
            if (sm.SimulationPaused) return;

            uint tick = sm.m_currentTickIndex;

            // Fast collector (~0.27s at 1x) to avoid missing brief empty stops
            if (_lastFastTick == 0u || tick - _lastFastTick >= 16u)
            {
                _lastFastTick = tick;
                try
                {
                    StatsCollector.StepFast(tick);
                }
                catch (Exception ex)
                {
                    if (!_loggedFastError)
                    {
                        _loggedFastError = true;
                        Debug.LogException(ex);
                    }
                }
            }

            // Slow collector (~2s at 1x): waiting/bored riders, depot upkeep, metadata refresh, pruning
            if (_lastSlowTick == 0u || tick - _lastSlowTick >= 128u)
            {
                _lastSlowTick = tick;
                try
                {
                    StatsCollector.StepSlow(tick);
                }
                catch (Exception ex)
                {
                    if (!_loggedSlowError)
                    {
                        _loggedSlowError = true;
                        Debug.LogException(ex);
                    }
                }
            }
        }

        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
        {
            if (!Loader.InGame) return;

            // Respect text input, modal dialogs and disabled shortcuts.
            if (!UIView.HasModalInput() && !UIView.HasInputFocus())
            {
                bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                int key = Settings.Shortcut;
                if (key < Settings.Keys.Length && ctrl == (key < 3) && shift == (key < 3) && Input.GetKeyDown(Settings.Keys[key]))
                {
                    StatsWindowUI.ToggleWindow();
                }
            }

            // Only auto-refresh the single-line Drill-Down view (updates widgets in place).
            // Overview tabs refresh only on open, tab/filter/preset change, or clicking Refresh.
            if (StatsWindowUI.IsLineDetailActive())
            {
                _uiRefreshAccum += realTimeDelta;
                if (_uiRefreshAccum >= 2.0f)
                {
                    _uiRefreshAccum = 0f;
                    StatsWindowUI.RefreshIfNeeded(false);
                }
            }
            else
            {
                _uiRefreshAccum = 0f;
            }
        }
    }

    // =========================================================================
    // 6. DATA MODELS (INTERNAL COLLECTOR + THREAD-SAFE UI SNAPSHOTS)
    // =========================================================================
    public class RollingFloat
    {
        private readonly float[] _buf;
        private int _head = 0;
        private int _count = 0;

        public RollingFloat(int capacity)
        {
            _buf = new float[Math.Max(2, capacity)];
        }

        public void Add(float v)
        {
            _buf[_head] = v;
            _head = (_head + 1) % _buf.Length;
            if (_count < _buf.Length) _count++;
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;
        }

        public int Count { get { return _count; } }

        public void CopyTo(List<float> dest)
        {
            dest.Clear();
            int start = (_count < _buf.Length) ? 0 : _head;
            for (int i = 0; i < _count; i++)
            {
                dest.Add(_buf[(start + i) % _buf.Length]);
            }
        }

        public float Mean()
        {
            if (_count == 0) return 0f;
            float sum = 0f;
            for (int i = 0; i < _count; i++) sum += _buf[i];
            return sum / _count;
        }

        public float Total()
        {
            float sum = 0f;
            for (int i = 0; i < _count; i++) sum += _buf[i];
            return sum;
        }

        public float StdDev()
        {
            if (_count < 2) return 0f;
            float mean = Mean();
            float sumSq = 0f;
            for (int i = 0; i < _count; i++)
            {
                float d = _buf[i] - mean;
                sumSq += d * d;
            }
            return Mathf.Sqrt(sumSq / _count);
        }

        public float CV()
        {
            float mean = Mean();
            if (_count < 2 || mean <= 0.0001f) return 0f;
            return StdDev() / mean;
        }
    }

    public struct DayBucket
    {
        public int Boardings;
        public int DayBoardings;
        public int NightBoardings;
        public bool Valid;
    }

    public struct AlightRecord
    {
        public ushort LineId;
        public ushort StopNodeId;
        public uint Tick;
        public Vector3 Position;
    }

    public struct LinePairKey : IEquatable<LinePairKey>
    {
        public ushort FromLine;
        public ushort ToLine;

        public LinePairKey(ushort fromLine, ushort toLine)
        {
            FromLine = fromLine;
            ToLine = toLine;
        }

        public bool Equals(LinePairKey other)
        {
            return FromLine == other.FromLine && ToLine == other.ToLine;
        }

        public override bool Equals(object obj)
        {
            if (obj is LinePairKey) return Equals((LinePairKey)obj);
            return false;
        }

        public override int GetHashCode()
        {
            return (FromLine << 16) | ToLine;
        }
    }

    public struct LeftBehindEvent
    {
        public uint Tick;
        public bool IsNight;

        public LeftBehindEvent(uint tick, bool isNight)
        {
            Tick = tick;
            IsNight = isNight;
        }
    }

    public class TransferStatData
    {
        public float All;
        public float Day;
        public float Night;

        public void Add(bool isNight)
        {
            if (isNight) Night += 1f;
            else Day += 1f;
            All = Day + Night;
        }
    }

    public class StopStatData
    {
        public int DistrictId;
        public ushort LineId;
        public ushort StopNodeId;
        public int StopIndex;
        public Vector3 Position;
        public string Label;

        public uint LastDepartureTickAll = 0u;
        public uint LastDepartureTickDay = 0u;
        public uint LastDepartureTickNight = 0u;
        public ushort LastDepartureVehicle = 0;

        public RollingFloat HeadwaysAll = new RollingFloat(8);
        public RollingFloat HeadwaysDay = new RollingFloat(8);
        public RollingFloat HeadwaysNight = new RollingFloat(8);

        // Counts below represent only events inside the recent warning window.
        public int LeftBehindAll = 0;
        public int LeftBehindDay = 0;
        public int LeftBehindNight = 0;
        public Queue<LeftBehindEvent> RecentLeftBehind = new Queue<LeftBehindEvent>();

        public int BoredAll = 0;
        public int BoredDay = 0;
        public int BoredNight = 0;

        public int CurrentWaiting = 0;
        public List<ushort> WaitingInstances = new List<ushort>(4);
        public bool IsCoLocated = false;
        public float HubTransfersAll = 0f;
        public float HubTransfersDay = 0f;
        public float HubTransfersNight = 0f;
        public Dictionary<ushort, TransferStatData> TransfersToLine = new Dictionary<ushort, TransferStatData>();
    }

    public class LegStatData
    {
        public int FromStopIdx;
        public int ToStopIdx;
        public ushort FromStopNodeId;
        public ushort ToStopNodeId;

        public float EstDistanceMeters;
        public float AvgDistanceMeters;
        public int DistanceSamples;

        public RollingFloat TravelDistanceAll = new RollingFloat(12);
        public RollingFloat TravelDistanceDay = new RollingFloat(10);
        public RollingFloat TravelDistanceNight = new RollingFloat(10);
        public RollingFloat TravelSecondsAll = new RollingFloat(12);
        public RollingFloat TravelSecondsDay = new RollingFloat(10);
        public RollingFloat TravelSecondsNight = new RollingFloat(10);

        public RollingFloat LoadAll = new RollingFloat(12);
        public RollingFloat LoadDay = new RollingFloat(10);
        public RollingFloat LoadNight = new RollingFloat(10);

        public float PeakLoadAll = 0f;
        public float PeakLoadDay = 0f;
        public float PeakLoadNight = 0f;
    }

    public class VehicleTrackState
    {
        public ushort VehicleId;
        public ushort LineId;
        public bool HasCompletedFirstStop = false;
        public bool HasSampledPassengers = false;
        public ushort LastStopNodeId = 0;
        public int LastStopIndex = -1;
        public bool WasStopped = false;
        public uint LastStopArrivalTick = 0u;
        public uint LastStopDepartureTick = 0u;
        public Vector3 LastPos = Vector3.zero;
        public float LegDistMeters = 0f;
        public float LegLoadSum = 0f;
        public int LegLoadSamples = 0;
        public float LegMaxLoad = 0f;
        public bool LegStartedNight = false;
        public uint LastSeenTick = 0u;
        public HashSet<uint> Passengers = new HashSet<uint>();
        public int CurrentPax = 0;
        public int MaxPax = 0;
    }

    public struct PhaseStreaks
    {
        public int Overflow;
        public int Crowded;
        public int Bunching;
        public int Slow;
        public int Headway;

        public void Reset()
        {
            Overflow = 0;
            Crowded = 0;
            Bunching = 0;
            Slow = 0;
            Headway = 0;
        }
    }

    public class LineTrackData
    {
        public ushort LineId;
        public string Name = "";
        public string ModeName = "";
        public ItemClass.SubService SubService = ItemClass.SubService.None;
        public bool IsRail = false;
        public Color Color = Color.white;
        public int TicketPriceCents = 0;
        public int RawVehicleMaint = 0;
        public int ActiveVehicles = 0;
        public int TopologyHash = 0;
        public List<ushort> StopNodes = new List<ushort>();
        public Dictionary<ushort, int> StopNodeToIndex = new Dictionary<ushort, int>();
        public List<StopStatData> Stops = new List<StopStatData>();
        public List<LegStatData> Legs = new List<LegStatData>();

        // Fiscal accumulators (cents)
        public double RevCentsAll = 0.0;
        public double RevCentsDay = 0.0;
        public double RevCentsNight = 0.0;
        public double DirectCostCentsAll = 0.0;
        public double DirectCostCentsDay = 0.0;
        public double DirectCostCentsNight = 0.0;
        public double FullCostCentsAll = 0.0;
        public double FullCostCentsDay = 0.0;
        public double FullCostCentsNight = 0.0;

        // Boardings & totals
        public int BoardingsAll = 0;
        public int BoardingsDay = 0;
        public int BoardingsNight = 0;
        public int CompletedLegsAll = 0;
        public int CompletedLegsDay = 0;
        public int CompletedLegsNight = 0;

        // Rolling 14-day history ring buffer
        public DayBucket[] History = new DayBucket[14];
        public int HistoryHead = 0;
        public int HistoryFilled = 0;
        public int CurrentDayBoardings = 0;
        public int CurrentDayDayBoardings = 0;
        public int CurrentDayNightBoardings = 0;
        public int ConsecutiveSurgeDays = 0;
        public int ConsecutiveDropDays = 0;
        public float LastTrendPct = 0f;
        public float LastTrendPrevAvg = 0f;
        public float LastTrendNowAvg = 0f;

        // Recurring Mayor's View streaks (evaluated passively in StepSlow ~every 20 sim sec)
        public PhaseStreaks StreaksAll;
        public PhaseStreaks StreaksDay;
        public PhaseStreaks StreaksNight;

        public void ResetMetricsKeepTopology()
        {
            for (int i = 0; i < Stops.Count; i++)
            {
                StopStatData s = Stops[i];
                s.LastDepartureTickAll = 0u;
                s.LastDepartureTickDay = 0u;
                s.LastDepartureTickNight = 0u;
                s.LastDepartureVehicle = 0;
                s.HeadwaysAll.Clear();
                s.HeadwaysDay.Clear();
                s.HeadwaysNight.Clear();
                s.LeftBehindAll = 0;
                s.LeftBehindDay = 0;
                s.LeftBehindNight = 0;
                s.RecentLeftBehind.Clear();
                s.BoredAll = 0;
                s.BoredDay = 0;
                s.BoredNight = 0;
                s.HubTransfersAll = 0f;
                s.HubTransfersDay = 0f;
                s.HubTransfersNight = 0f;
                s.TransfersToLine.Clear();
            }
            for (int i = 0; i < Legs.Count; i++)
            {
                LegStatData l = Legs[i];
                l.AvgDistanceMeters = l.EstDistanceMeters;
                l.DistanceSamples = 0;
                l.TravelDistanceAll.Clear();
                l.TravelDistanceDay.Clear();
                l.TravelDistanceNight.Clear();
                l.TravelSecondsAll.Clear();
                l.TravelSecondsDay.Clear();
                l.TravelSecondsNight.Clear();
                l.LoadAll.Clear();
                l.LoadDay.Clear();
                l.LoadNight.Clear();
                l.PeakLoadAll = 0f;
                l.PeakLoadDay = 0f;
                l.PeakLoadNight = 0f;
            }
            RevCentsAll = RevCentsDay = RevCentsNight = 0.0;
            DirectCostCentsAll = DirectCostCentsDay = DirectCostCentsNight = 0.0;
            FullCostCentsAll = FullCostCentsDay = FullCostCentsNight = 0.0;
            BoardingsAll = BoardingsDay = BoardingsNight = 0;
            CompletedLegsAll = CompletedLegsDay = CompletedLegsNight = 0;
            HistoryHead = 0;
            HistoryFilled = 0;
            CurrentDayBoardings = 0;
            CurrentDayDayBoardings = 0;
            CurrentDayNightBoardings = 0;
            ConsecutiveSurgeDays = 0;
            ConsecutiveDropDays = 0;
            LastTrendPct = 0f;
            LastTrendPrevAvg = 0f;
            LastTrendNowAvg = 0f;
            StreaksAll.Reset();
            StreaksDay.Reset();
            StreaksNight.Reset();
        }
    }

    // --- Immutable Snapshots for UI thread ---
    public class LegSnapshot
    {
        public int FromIdx;
        public int ToIdx;
        public ushort FromNodeId;
        public ushort ToNodeId;
        public string FromLabel;
        public string ToLabel;
        public float DistanceMeters;
        public bool HasLoad;
        public float AvgLoad;
        public float PeakLoad;
        public bool HasSpeed;
        public float AvgSpeedKmh;
    }

    public class StopSnapshot
    {
        public int StopIndex;
        public ushort StopNodeId;
        public string Label;
        public bool HasHeadway;
        public float AvgHeadwayMin;
        public int Waiting;
        public int LeftBehind;
        public int Bored;
        public bool IsCoLocated;
        public int HubTransfers;
        public string TransferBreakdown;
    }

    public class VehicleDotSnapshot
    {
        public ushort VehicleId;
        public float NormalizedLoopPos; // 0..1
        public int Pax;
        public int MaxPax;
        public bool IsDepotRun;
        public bool IsStopped;
        public Vector3 Position;
    }

    public class LineSnapshot
    {
        public int ModeId, DayNumber;
        public DayBucket[] History;
        public ushort LineId;
        public string Name;
        public string ModeName;
        public bool IsRail;
        public Color Color;
        public int ActiveVehicles;
        public int StopCount;
        public float TotalLengthMeters;

        public bool HasSpeed;
        public float AvgSpeedKmh;
        public bool HasAllSpeed;
        public float AllSpeedKmh;
        public float DaySpeedKmh;
        public bool HasDaySpeed;
        public float NightSpeedKmh;
        public bool HasNightSpeed;

        public bool HasHeadway;
        public float AvgHeadwayMin;
        public bool HasAllHeadway;
        public float AllHeadwayMin;
        public float DayHeadwayMin;
        public bool HasDayHeadway;
        public float NightHeadwayMin;
        public bool HasNightHeadway;

        public bool HasBunching;
        public float BunchingCV;
        public ushort WorstBunchingStopNode;
        public string WorstBunchingStopLabel;
        public Vector3 WorstBunchingPos;

        public bool HasPeakLoad;
        public float PeakLoad;
        public bool HasAllPeakLoad;
        public float AllPeakLoad;
        public float DayPeakLoad;
        public bool HasDayPeakLoad;
        public float NightPeakLoad;
        public bool HasNightPeakLoad;
        public string PeakLegLabel;

        public int LeftBehind;
        public int BoredTotal;
        public ushort WorstPainStopNode;
        public string WorstPainStopLabel;
        public Vector3 WorstPainPos;

        public bool HasFarebox;
        public bool HasFareboxDirect;
        public float FareboxPctDirect;
        public bool HasAllFareboxDirect;
        public bool HasAllFareboxFull;
        public float AllFareboxPctDirect;
        public float AllFareboxPctFull;
        public float DayFareboxPctDirect;
        public float DayFareboxPctFull;
        public float NightFareboxPctDirect;
        public float NightFareboxPctFull;
        public bool HasDayFarebox;
        public bool HasDayFareboxFull;
        public bool HasNightFarebox;
        public bool HasNightFareboxFull;

        public int Boardings;
        public int ConsecutiveSurgeDays;
        public int ConsecutiveDropDays;
        public float TrendPct;
        public float TrendPrevAvg;
        public float TrendNowAvg;

        public string FirstStopLabel;
        public int CompletedLegs;
        public int CompletedLegsAll;
        public int TotalHeadwayGaps;
        public int TotalHeadwayGapsAll;
        public int PeakLegLoadSamples;
        public bool HasLowDaySample;
        public bool IsLowSampleFareboxDirect;
        public bool IsLowSampleAllFareboxDirect;
        public bool IsLowSampleAllFareboxFull;
        public bool IsLowSampleDayFarebox;
        public bool IsLowSampleDayFareboxFull;
        public bool IsLowSampleNightFarebox;
        public bool IsLowSampleNightFareboxFull;
        public int StreakOverflow;
        public int StreakCrowded;
        public int StreakBunching;
        public int StreakSlow;
        public int StreakHeadway;

        public bool IsWarmedUp;
        public List<LegSnapshot> Legs = new List<LegSnapshot>();
        public List<StopSnapshot> Stops = new List<StopSnapshot>();
        public List<VehicleDotSnapshot> VehicleDots = new List<VehicleDotSnapshot>();
    }

    public class TransferSnapshot
    {
        public ushort FromLineId;
        public ushort ToLineId;
        public string FromName;
        public string ToName;
        public int Count;
    }

    public class StopPainSnapshot
    {
        public ushort LineId;
        public string LineName;
        public ushort StopNodeId;
        public string StopLabel;
        public int LeftBehind;
        public int Bored;
        public int Waiting;
        public float AvgHeadwayMin;
        public bool HasHeadway;
        public bool IsCoLocated;
        public Vector3 Position;
        public int PainScore;
    }

    // City accounting is independent of every rolling window on LineTrackData.
    public class CityDayBucket
    {
        public long Day, Night, Transfers, Left, Bored;
        public double Revenue, ForgoneRevCents, Vehicles, Infra, Meters, Seconds;
        public long Riders { get { return Day + Night; } }
        public double Cost { get { return Vehicles + Infra; } }
        public double Net { get { return Revenue - Cost; } }

        public void Board(bool night, int fare, bool free)
        {
            if (night) Night++; else Day++;
            if (free) ForgoneRevCents += fare; else Revenue += fare;
        }
        public void Add(CityDayBucket b)
        {
            Day += b.Day; Night += b.Night; Transfers += b.Transfers;
            Left += b.Left; Bored += b.Bored;
            Revenue += b.Revenue; ForgoneRevCents += b.ForgoneRevCents;
            Vehicles += b.Vehicles; Infra += b.Infra;
            Meters += b.Meters; Seconds += b.Seconds;
        }
        public void Write(BinaryWriter w)
        {
            w.Write(Day); w.Write(Night); w.Write(Transfers); w.Write(Left); w.Write(Bored);
            w.Write(Revenue); w.Write(ForgoneRevCents); w.Write(Vehicles); w.Write(Infra);
            w.Write(Meters); w.Write(Seconds);
        }
        private static double Value(BinaryReader r)
        {
            double x = r.ReadDouble();
            if (!(x >= 0 && x < 1e25)) throw new InvalidDataException("Invalid city value");
            return x;
        }
        public static CityDayBucket Read(BinaryReader r)
        {
            CityDayBucket b = new CityDayBucket();
            b.Day = r.ReadInt64(); b.Night = r.ReadInt64(); b.Transfers = r.ReadInt64();
            b.Left = r.ReadInt64(); b.Bored = r.ReadInt64();
            if (b.Day < 0 || b.Night < 0 || b.Riders < 0 || b.Transfers < 0 || b.Left < 0 || b.Bored < 0)
                throw new InvalidDataException("Invalid city count");
            b.Revenue = Value(r); b.ForgoneRevCents = Value(r);
            b.Vehicles = Value(r); b.Infra = Value(r);
            b.Meters = Value(r); b.Seconds = Value(r);
            return b;
        }
    }

    public struct DistrictSample
    {
        public int Car, Transit, Left, Bored;
        public int Trips { get { return Car + Transit; } }
    }

    public class DistrictTotals
    {
        public CityDayBucket Total = new CityDayBucket();
        public DistrictSample[] Window = new DistrictSample[14];
        public DistrictSample Rolling()
        {
            DistrictSample sum = new DistrictSample();
            foreach (DistrictSample d in Window)
            {
                sum.Car += d.Car; sum.Transit += d.Transit;
                sum.Left += d.Left; sum.Bored += d.Bored;
            }
            return sum;
        }
    }

    public class CityStatsData
    {
        public CityDayBucket Lifetime = new CityDayBucket(), Today = new CityDayBucket();
        public CityDayBucket[] History = new CityDayBucket[30]; // newest completed day first
        public int Days;
        public Dictionary<int, CityDayBucket> Modes = new Dictionary<int, CityDayBucket>();
        public Dictionary<int, CityDayBucket> Lines = new Dictionary<int, CityDayBucket>();
        public Dictionary<int, CityDayBucket> TodayLines = new Dictionary<int, CityDayBucket>();
        public Dictionary<int, DistrictTotals> Districts = new Dictionary<int, DistrictTotals>();

        public static CityDayBucket Get(Dictionary<int, CityDayBucket> map, int key)
        {
            CityDayBucket b;
            if (!map.TryGetValue(key, out b)) map[key] = b = new CityDayBucket();
            return b;
        }
        public DistrictTotals Area(int key)
        {
            DistrictTotals d;
            if (!Districts.TryGetValue(key, out d)) Districts[key] = d = new DistrictTotals();
            return d;
        }
        public void Advance()
        {
            Array.Copy(History, 0, History, 1, 29);
            History[0] = Today;
            Today = new CityDayBucket();
            TodayLines.Clear();
            Days++;
            foreach (DistrictTotals d in Districts.Values)
            {
                Array.Copy(d.Window, 0, d.Window, 1, 13);
                d.Window[0] = new DistrictSample();
            }
        }
        public CityDayBucket Recent(int count)
        {
            CityDayBucket b = new CityDayBucket();
            for (int i = 0; i < Math.Min(count, Math.Min(Days, 30)); i++) b.Add(History[i]);
            return b;
        }
        public void Board(int line, int mode, int area, bool night, int fare, bool free)
        {
            Lifetime.Board(night, fare, free);
            Today.Board(night, fare, free);
            Get(Lines, line).Board(night, fare, free);
            Get(TodayLines, line).Board(night, fare, free);
            Get(Modes, mode).Board(night, fare, free);
            Area(area).Total.Board(night, fare, free);
        }
        public void Transfer(int line, int mode, int origin)
        {
            Lifetime.Transfers++; Today.Transfers++;
            Get(Lines, line).Transfers++; Get(Modes, mode).Transfers++;
            Area(origin).Total.Transfers++;
        }
        public void Stranded(int area, bool bored)
        {
            DistrictTotals d = Area(area);
            if (bored) { Lifetime.Bored++; Today.Bored++; d.Total.Bored++; d.Window[0].Bored++; }
            else { Lifetime.Left++; Today.Left++; d.Total.Left++; d.Window[0].Left++; }
        }
        public void Charge(int line, int mode, double vehicle, double infra)
        {
            CityDayBucket l = Get(Lines, line), m = Get(Modes, mode);
            Lifetime.Vehicles += vehicle; Today.Vehicles += vehicle; l.Vehicles += vehicle; m.Vehicles += vehicle;
            Lifetime.Infra += infra; Today.Infra += infra; l.Infra += infra; m.Infra += infra;
        }
        private static void WriteMap(BinaryWriter w, Dictionary<int, CityDayBucket> map)
        {
            w.Write(map.Count);
            foreach (KeyValuePair<int, CityDayBucket> p in map)
            {
                w.Write(p.Key); p.Value.Write(w);
            }
        }
        private static void ReadMap(BinaryReader r, Dictionary<int, CityDayBucket> map, int limit)
        {
            int n = r.ReadInt32();
            if (n < 0 || n > limit) throw new InvalidDataException("Invalid city table size");
            for (int i = 0; i < n; i++)
            {
                int key = r.ReadInt32();
                if (key < 0 || key >= limit) throw new InvalidDataException("Invalid city key");
                map.Add(key, CityDayBucket.Read(r));
            }
        }
        public void Write(BinaryWriter w)
        {
            w.Write(0x34505354); w.Write(Days);
            Lifetime.Write(w); Today.Write(w);
            for (int i = 0; i < Math.Min(Days, 30); i++) History[i].Write(w);
            WriteMap(w, Modes); WriteMap(w, Lines); WriteMap(w, TodayLines);
            w.Write(Districts.Count);
            foreach (KeyValuePair<int, DistrictTotals> p in Districts)
            {
                w.Write((byte)p.Key); p.Value.Total.Write(w);
                foreach (DistrictSample s in p.Value.Window)
                {
                    w.Write(s.Car); w.Write(s.Transit); w.Write(s.Left); w.Write(s.Bored);
                }
            }
        }
        public static CityStatsData Read(BinaryReader r)
        {
            CityStatsData c = new CityStatsData();
            if (r.ReadInt32() != 0x34505354) throw new InvalidDataException("Missing city data");
            c.Days = r.ReadInt32();
            if (c.Days < 0 || c.Days > 4000000) throw new InvalidDataException("Invalid city day");
            c.Lifetime = CityDayBucket.Read(r); c.Today = CityDayBucket.Read(r);
            for (int i = 0; i < Math.Min(c.Days, 30); i++) c.History[i] = CityDayBucket.Read(r);
            ReadMap(r, c.Modes, 256); ReadMap(r, c.Lines, 65536); ReadMap(r, c.TodayLines, 65536);
            int n = r.ReadInt32();
            if (n < 0 || n > 256) throw new InvalidDataException("Invalid district count");
            for (int i = 0; i < n; i++)
            {
                DistrictTotals d = new DistrictTotals();
                c.Districts.Add(r.ReadByte(), d);
                d.Total = CityDayBucket.Read(r);
                for (int j = 0; j < d.Window.Length; j++)
                {
                    DistrictSample s;
                    s.Car = r.ReadInt32(); s.Transit = r.ReadInt32(); s.Left = r.ReadInt32(); s.Bored = r.ReadInt32();
                    if (s.Car < 0 || s.Transit < 0 || s.Left < 0 || s.Bored < 0)
                        throw new InvalidDataException("Invalid district sample");
                    d.Window[j] = s;
                }
            }
            return c;
        }
    }

    public class FullSnapshot
    {
        public CityStatsData City;
        public int Onboard;
        public int CurrentDayIndex;
        public TimeFilter Filter;
        public List<LineSnapshot> Lines = new List<LineSnapshot>();
        public List<TransferSnapshot> TopTransfers = new List<TransferSnapshot>();
        public List<StopPainSnapshot> StopPain = new List<StopPainSnapshot>();
    }

    // =========================================================================
    // 7. PASSIVE READ-ONLY STATS COLLECTOR
    // =========================================================================
    public static class StatsCollector
    {
        private static readonly object _lock = new object();

        private static Dictionary<ushort, LineTrackData> _lines = new Dictionary<ushort, LineTrackData>();
        private static Dictionary<ushort, VehicleTrackState> _vehicles = new Dictionary<ushort, VehicleTrackState>();
        private static Dictionary<uint, AlightRecord> _lastAlights = new Dictionary<uint, AlightRecord>();
        private struct TransferTotals
        {
            public float Day;
            public float Night;
        }

        private static Dictionary<ushort, double> _depotMaintByBuilding = new Dictionary<ushort, double>();
        private static Dictionary<ushort, ItemClass.SubService> _depotSubByBuilding = new Dictionary<ushort, ItemClass.SubService>();
        private static Dictionary<ushort, Dictionary<int, double>> _stationMaintByRootSub =
            new Dictionary<ushort, Dictionary<int, double>>();
        private static Dictionary<ushort, List<ushort>> _stationLinesByRoot = new Dictionary<ushort, List<ushort>>();
        private static Dictionary<ushort, int> _tempDepotTotalVeh = new Dictionary<ushort, int>();
        private static Dictionary<uint, int> _tempDepotLineVeh = new Dictionary<uint, int>();
        private static Dictionary<ushort, double> _tempInfraCentsByLine = new Dictionary<ushort, double>();
        private static List<ushort> _tempStationRoots = new List<ushort>();
        private static HashSet<ushort> _tempStationMatchedLines = new HashSet<ushort>();
        private static int _lastInfraLinkSig = 0;
        private static bool _infraLinksDirty = true;
        private static bool _hasScannedDepots = false;
        private static bool _loggedMissingSourceDepot = false;
        private static HashSet<ushort> _flaggedBoredInstances = new HashSet<ushort>();
        private static HashSet<ushort> _tempStillBored = new HashSet<ushort>();
        private static HashSet<uint> _tempPaxScratch = new HashSet<uint>();
        private static HashSet<ushort> _tempAliveLines = new HashSet<ushort>();
        private static List<ushort> _tempDeadKeys = new List<ushort>();
        private static List<uint> _tempDeadCitizens = new List<uint>();
        private static Dictionary<LinePairKey, TransferTotals> _tempTransferTotals = new Dictionary<LinePairKey, TransferTotals>();
        private static HashSet<ushort> _warnedLongStopLines = new HashSet<ushort>();
        private const float StopGridCellSize = 40f;
        public const float SharedCurbDistanceMeters = 3.5f;
        private static Dictionary<long, List<StopStatData>> _stopGrid = new Dictionary<long, List<StopStatData>>();
        private static List<List<StopStatData>> _stopGridPool = new List<List<StopStatData>>();
        private static bool _stopGridDirty = true;
        private static readonly List<StopStatData>[] _tempNearBuckets = new List<StopStatData>[9];
        private static List<StopStatData> _tempCoLocatedStops = new List<StopStatData>();
        private static List<float> _tempLegStarts = new List<float>();

        public const string SaveDataKey = "TransportStatisticsPlus_v1";
        private const uint SaveMagic = 0x54535031u; // "TSP1"
        private const ushort SaveFormatVersion = 4;
        public static int LastSaveBytes = 0;
        public static int LastRestoredLineCount = 0;
        private const int MaxSaveBytes = 16 * 1024 * 1024;
        private const int MaxSavedTransfers = 512; // Legacy v2 footer validation only.
        private const uint MaxUpkeepAccrualDeltaTicks = 4096u; // Cap catch-up to one economy week.
        private const uint DepotScanIntervalTicks = 1800u; // ~30 sim seconds.
        private const uint PeakDecayIntervalTicks = 8192u;    // ~2.2 sim min
        private const uint FiscalDecayIntervalTicks = 16384u; // ~4.5 sim min
        private const uint XferDecayIntervalTicks = 32768u;   // ~9 sim min

        private static byte[] _stagedSaveData = null;
        private static readonly List<float> _tmpF1 = new List<float>(16);
        private static readonly List<float> _tmpF2 = new List<float>(16);
        private static readonly List<ushort> _tmpRemoveUShort = new List<ushort>();
        private static readonly List<LeftBehindEvent> _tmpLeftBehindEvents = new List<LeftBehindEvent>(32);

        private static uint _lastFastTick = 0u;
        private static uint _lastDepotScanTick = 0u;
        private static int _lastDepotScanLineCount = -1;
        private static int _lastDepotScanBuildingCount = -1;
        private static uint _lastMetaTick = 0u;
        private static uint _lastStreakTick = 0u;
        private static uint _lastPeakDecayTick = 0u;
        private static uint _lastDecayTick = 0u;
        private static uint _lastXferDecayTick = 0u;
        private const double MinFareCostCents = 2000.0;
        private const double LowSampleFareCostCents = 15000.0;
        private static DateTime _lastGameTime = DateTime.MinValue;
        private static int _lastDayOfYear = -1;
        private static int _dayCounter = 0;
        private static bool _hasLastIsNight = false;
        private static bool _lastIsNight = false;

        private static CityStatsData _city = new CityStatsData();
        private static HashSet<uint> _previousTrips = new HashSet<uint>(), _currentTrips = new HashSet<uint>();
        private static bool _seedTrips = true;
        private static int DistrictAt(Vector3 pos)
        {
            return Singleton<DistrictManager>.exists ? Singleton<DistrictManager>.instance.GetDistrict(pos) : 0;
        }

        // Sample both modes at the same cadence. Count entries, not repeated sightings.
        private static void SampleTrips()
        {
            if (!Singleton<VehicleManager>.exists || !Singleton<DistrictManager>.exists) return;
            CitizenManager cm = Singleton<CitizenManager>.instance;
            Vehicle[] vehicles = Singleton<VehicleManager>.instance.m_vehicles.m_buffer;
            Citizen[] citizens = cm.m_citizens.m_buffer;
            Building[] buildings = Singleton<BuildingManager>.instance.m_buildings.m_buffer;
            _currentTrips.Clear();
            for (int i = 1; i < vehicles.Length && i <= ushort.MaxValue; i++)
            {
                if ((vehicles[i].m_flags & (Vehicle.Flags.Created | Vehicle.Flags.Deleted)) != Vehicle.Flags.Created ||
                    vehicles[i].m_leadingVehicle != 0 || vehicles[i].m_citizenUnits == 0) continue;
                VehicleInfo info = vehicles[i].Info;
                bool car = info != null && info.m_vehicleAI is PassengerCarAI;
                VehicleTrackState tracker;
                HashSet<uint> passengers;
                if (car)
                {
                    _tempPaxScratch.Clear();
                    CollectConsistCitizens((ushort)i, vehicles, cm.m_units.m_buffer, citizens, _tempPaxScratch);
                    passengers = _tempPaxScratch;
                }
                else if (_vehicles.TryGetValue((ushort)i, out tracker) && tracker.LastSeenTick == _lastFastTick) passengers = tracker.Passengers;
                else continue;
                foreach (uint citizen in passengers)
                {
                    if (!_currentTrips.Add(citizen) || _seedTrips || _previousTrips.Contains(citizen)) continue;
                    ushort home = citizens[citizen].m_homeBuilding;
                    if (home == 0 || home >= buildings.Length) continue;
                    int district = DistrictAt(buildings[home].m_position);
                    if (district == 0) continue;
                    DistrictTotals d = _city.Area(district);
                    if (car) d.Window[0].Car++; else d.Window[0].Transit++;
                }
            }
            HashSet<uint> swap = _previousTrips;
            _previousTrips = _currentTrips;
            _currentTrips = swap;
            _seedTrips = false;
        }

        public static void ResetCity()
        {
            lock (_lock)
            {
                _city = new CityStatsData();
                _previousTrips.Clear(); _currentTrips.Clear(); _seedTrips = true;
            }
        }

        public static void ResetRolling()
        {
            lock (_lock)
            {
                foreach (LineTrackData line in _lines.Values) line.ResetMetricsKeepTopology();
                _lastAlights.Clear();
                _tempTransferTotals.Clear();
                _vehicles.Clear();
                _dayCounter = 0;
                LastRestoredLineCount = 0;
            }
        }

        // Only copy city history on demand. Never hold the simulation lock while rendering or writing CSV.
        public static FullSnapshot CitySnapshot()
        {
            lock (_lock)
            {
                FullSnapshot snap = BuildSnapshot(TimeFilter.All);
                using (MemoryStream stream = new MemoryStream())
                {
                    BinaryWriter w = new BinaryWriter(stream);
                    _city.Write(w); w.Flush(); stream.Position = 0;
                    snap.City = CityStatsData.Read(new BinaryReader(stream));
                }
                foreach (VehicleTrackState v in _vehicles.Values)
                    if (v.LastSeenTick == _lastFastTick) snap.Onboard += v.Passengers.Count;
                return snap;
            }
        }

        public static void ResetAll()
        {
            lock (_lock)
            {
                ResetCity();
                _lines.Clear();
                _vehicles.Clear();
                _lastAlights.Clear();
                _tempTransferTotals.Clear();
                _warnedLongStopLines.Clear();
                _depotMaintByBuilding.Clear();
                _depotSubByBuilding.Clear();
                _stationMaintByRootSub.Clear();
                _stationLinesByRoot.Clear();
                _tempDepotTotalVeh.Clear();
                _tempDepotLineVeh.Clear();
                _tempInfraCentsByLine.Clear();
                _tempStationRoots.Clear();
                _tempStationMatchedLines.Clear();
                _lastInfraLinkSig = 0;
                _infraLinksDirty = true;
                _hasScannedDepots = false;
                _loggedMissingSourceDepot = false;
                _flaggedBoredInstances.Clear();
                _tempStillBored.Clear();
                _tempAliveLines.Clear();
                _tempCoLocatedStops.Clear();
                ClearStopGrid();
                _stopGridDirty = true;
                _lastFastTick = 0u;
                _lastDepotScanTick = 0u;
                _lastDepotScanLineCount = -1;
                _lastDepotScanBuildingCount = -1;
                _lastMetaTick = 0u;
                _lastStreakTick = 0u;
                _lastPeakDecayTick = 0u;
                _lastDecayTick = 0u;
                _lastXferDecayTick = 0u;
                _lastGameTime = DateTime.MinValue;
                _lastDayOfYear = -1;
                _dayCounter = 0;
                _hasLastIsNight = false;
                _lastIsNight = false;
                LastRestoredLineCount = 0;
            }
        }

        public static void ResetStreaks()
        {
            object __lk = _lock;
            System.Threading.Monitor.Enter(__lk);
            try
            {
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    LineTrackData ld = kv.Value;
                    ld.StreaksAll.Reset();
                    ld.StreaksDay.Reset();
                    ld.StreaksNight.Reset();
                    ld.ConsecutiveSurgeDays = 0;
                    ld.ConsecutiveDropDays = 0;
                    ld.LastTrendPct = 0f;
                    ld.LastTrendPrevAvg = 0f;
                    ld.LastTrendNowAvg = 0f;
                }
                _lastStreakTick = 0u;
            }
            finally
            {
                System.Threading.Monitor.Exit(__lk);
            }
        }

        private static long GridKey(int cx, int cz)
        {
            return (((long)(cx + 32768)) << 32) | (uint)(cz + 32768);
        }

        private static void ClearStopGrid()
        {
            for (int b = 0; b < _tempNearBuckets.Length; b++) _tempNearBuckets[b] = null;
            foreach (KeyValuePair<long, List<StopStatData>> kv in _stopGrid)
            {
                kv.Value.Clear();
                _stopGridPool.Add(kv.Value);
            }
            _stopGrid.Clear();
        }

        private static void RebuildStopGrid()
        {
            ClearStopGrid();
            foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
            {
                List<StopStatData> stops = kv.Value.Stops;
                for (int i = 0; i < stops.Count; i++)
                {
                    StopStatData sd = stops[i];
                    sd.IsCoLocated = false;
                    int cx = Mathf.FloorToInt(sd.Position.x / StopGridCellSize);
                    int cz = Mathf.FloorToInt(sd.Position.z / StopGridCellSize);
                    long key = GridKey(cx, cz);
                    List<StopStatData> bucket;
                    if (!_stopGrid.TryGetValue(key, out bucket))
                    {
                        int poolCount = _stopGridPool.Count;
                        if (poolCount > 0)
                        {
                            bucket = _stopGridPool[poolCount - 1];
                            _stopGridPool.RemoveAt(poolCount - 1);
                        }
                        else
                        {
                            bucket = new List<StopStatData>(4);
                        }
                        _stopGrid[key] = bucket;
                    }
                    bucket.Add(sd);
                }
            }

            // Flag stops shared by different lines so Problem Stops can explain potentially
            // ambiguous platform-level waiting. Only nearby grid cells need to be inspected.
            float sharedSq = SharedCurbDistanceMeters * SharedCurbDistanceMeters;
            foreach (KeyValuePair<long, List<StopStatData>> kv in _stopGrid)
            {
                List<StopStatData> stops = kv.Value;
                for (int i = 0; i < stops.Count; i++)
                {
                    StopStatData sd = stops[i];
                    int cx = Mathf.FloorToInt(sd.Position.x / StopGridCellSize);
                    int cz = Mathf.FloorToInt(sd.Position.z / StopGridCellSize);
                    bool found = false;
                    for (int dx = -1; dx <= 1 && !found; dx++)
                    {
                        for (int dz = -1; dz <= 1 && !found; dz++)
                        {
                            List<StopStatData> nearby;
                            if (!_stopGrid.TryGetValue(GridKey(cx + dx, cz + dz), out nearby)) continue;
                            for (int n = 0; n < nearby.Count; n++)
                            {
                                StopStatData other = nearby[n];
                                if (other == sd || other.LineId == sd.LineId) continue;
                                if ((other.Position - sd.Position).sqrMagnitude <= sharedSq)
                                {
                                    sd.IsCoLocated = true;
                                    other.IsCoLocated = true;
                                    found = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void PruneRecentLeftBehindEvents(uint tick)
        {
            uint maxAgeTicks = (uint)(Settings.LeftBehindWindowSimSeconds * Settings.TicksPerSimSecond);
            foreach (KeyValuePair<ushort, LineTrackData> linePair in _lines)
            {
                List<StopStatData> stops = linePair.Value.Stops;
                for (int i = 0; i < stops.Count; i++)
                {
                    StopStatData stop = stops[i];
                    while (stop.RecentLeftBehind.Count > 0)
                    {
                        uint eventTick = stop.RecentLeftBehind.Peek().Tick;

                        // Simulation ticks are uints. If a level reload or unusual clock reset
                        // moves the current tick backwards, do not subtract and underflow; the
                        // queued event belongs to the previous tick epoch and should be discarded.
                        if (tick >= eventTick && tick - eventTick <= maxAgeTicks)
                        {
                            break;
                        }

                        LeftBehindEvent oldEvent = stop.RecentLeftBehind.Dequeue();
                        if (stop.LeftBehindAll > 0) stop.LeftBehindAll--;
                        if (oldEvent.IsNight)
                        {
                            if (stop.LeftBehindNight > 0) stop.LeftBehindNight--;
                        }
                        else
                        {
                            if (stop.LeftBehindDay > 0) stop.LeftBehindDay--;
                        }
                    }
                }
            }
        }

        private static void WarnLongStopLineOnce(ushort lineId, string lineName)
        {
            if (!_warnedLongStopLines.Add(lineId)) return;
            string name = string.IsNullOrEmpty(lineName) ? ("line #" + lineId) : lineName;
            Debug.LogWarning("[TransportStatisticsPlus] " + name + " exceeds 256 stops. TS+ tracks only the first 256 stops; the remaining route stops are omitted from metrics and saved history.");
        }

        public static void StepFast(uint tick)
        {
            if (!Singleton<TransportManager>.exists ||
                !Singleton<VehicleManager>.exists ||
                !Singleton<NetManager>.exists ||
                !Singleton<CitizenManager>.exists ||
                !Singleton<SimulationManager>.exists) return;

            SimulationManager sm = Singleton<SimulationManager>.instance;
            TransportManager tm = Singleton<TransportManager>.instance;
            VehicleManager vm = Singleton<VehicleManager>.instance;
            NetManager nm = Singleton<NetManager>.instance;
            CitizenManager cm = Singleton<CitizenManager>.instance;

            bool isNight = sm.m_isNightTime;
            uint deltaTicks = (_lastFastTick == 0u || tick < _lastFastTick) ? 16u : (tick - _lastFastTick);
            if (deltaTicks > MaxUpkeepAccrualDeltaTicks) deltaTicks = MaxUpkeepAccrualDeltaTicks;

            // CS1 EconomyManager charges upkeep every 256 ticks (16x per 4,096-tick economy week).
            // Using economy ticks stays accurate even when Real Time or calendar-speed mods are active.
            double deltaWeeks = (double)deltaTicks / 4096.0;

            int daysElapsed = 0;
            DateTime gt = sm.m_currentGameTime;
            if (_lastGameTime != DateTime.MinValue)
            {
                double deltaDays = (gt - _lastGameTime).TotalDays;
                if (_lastDayOfYear != gt.DayOfYear && deltaDays >= 0.0 && deltaDays < 5.0)
                {
                    daysElapsed = (gt.Date - _lastGameTime.Date).Days;
                }
            }
            _lastGameTime = gt;
            _lastDayOfYear = gt.DayOfYear;

            { object __lk = _lock; System.Threading.Monitor.Enter(__lk); try {
                _lastFastTick = tick;
                for (int day = 0; day < daysElapsed; day++) AdvanceDayBuckets();

                DecayMetricsIfDue(tick);

                // Clear per-phase departure baseline when Day/Night flips so cross-cycle gaps don't skew headways
                if (!_hasLastIsNight)
                {
                    _hasLastIsNight = true;
                    _lastIsNight = isNight;
                }
                else if (isNight != _lastIsNight)
                {
                    _lastIsNight = isNight;
                    foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                    {
                        List<StopStatData> stList = kv.Value.Stops;
                        for (int s = 0; s < stList.Count; s++)
                        {
                            if (isNight) stList[s].LastDepartureTickNight = 0u;
                            else stList[s].LastDepartureTickDay = 0u;
                        }
                    }
                }

                if (!_hasScannedDepots && Singleton<BuildingManager>.exists)
                {
                    _lastDepotScanTick = tick;
                    ScanDepotUpkeep();
                }

                // 1) Sync active transport lines and detect route edits
                TransportLine[] lineBuf = tm.m_lines.m_buffer;
                Vehicle[] vehBuf = vm.m_vehicles.m_buffer;
                NetNode[] nodeBuf = nm.m_nodes.m_buffer;
                CitizenUnit[] unitBuf = cm.m_units.m_buffer;
                Citizen[] citBuf = cm.m_citizens.m_buffer;

                _tempDepotTotalVeh.Clear();
                _tempDepotLineVeh.Clear();
                _tempAliveLines.Clear();

                for (ushort i = 1; i < lineBuf.Length; i++)
                {
                    TransportLine tl = lineBuf[i];
                    if ((tl.m_flags & TransportLine.Flags.Created) == 0) continue;
                    if ((tl.m_flags & TransportLine.Flags.Temporary) != 0) continue;
                    if ((tl.m_flags & TransportLine.Flags.Complete) == 0) continue;

                    TransportInfo ti = tl.Info;
                    if (ti == null || ti.m_class == null) continue;
                    if (ti.m_class.m_service != ItemClass.Service.PublicTransport) continue;

                    ItemClass.SubService sub = ti.m_class.m_subService;
                    if (sub == ItemClass.SubService.None) continue;

                    _tempAliveLines.Add(i);

                    LineTrackData ld;
                    bool isNewLine = false;
                    if (!_lines.TryGetValue(i, out ld))
                    {
                        ld = new LineTrackData();
                        ld.LineId = i;
                        _lines[i] = ld;
                        isNewLine = true;
                    }

                    // Only fetch string/color on line creation here; StepSlow refreshes renames/recolors every ~2s
                    if (isNewLine || string.IsNullOrEmpty(ld.Name))
                    {
                        ld.Name = tm.GetLineName(i);
                        ld.Color = tm.GetLineColor(i);
                        ld.ModeName = FormatSubService(sub);
                    }
                    else if (ld.SubService != sub)
                    {
                        ld.ModeName = FormatSubService(sub);
                    }
                    ld.SubService = sub;
                    ld.IsRail = IsRailMode(sub);
                    ld.TicketPriceCents = Math.Max(0, ti.m_ticketPrice);
                    ld.RawVehicleMaint = Math.Max(0, ti.m_maintenanceCostPerVehicle);

                    SyncLineTopology(ld, ref tl, nodeBuf);

                    // Count active vehicles along this line
                    int vehCount = 0;
                    ushort vId = tl.m_vehicles;
                    int safety = 0;
                    while (vId != 0 && vId < vehBuf.Length && safety < 512)
                    {
                        Vehicle v = vehBuf[vId];
                        if ((v.m_flags & Vehicle.Flags.Created) != 0 &&
                            (v.m_flags & Vehicle.Flags.Deleted) == 0 &&
                            v.m_leadingVehicle == 0)
                        {
                            vehCount++;
                            ushort srcDepot = v.m_sourceBuilding;
                            if (srcDepot != 0 && _depotMaintByBuilding.ContainsKey(srcDepot))
                            {
                                int dTot;
                                _tempDepotTotalVeh.TryGetValue(srcDepot, out dTot);
                                _tempDepotTotalVeh[srcDepot] = dTot + 1;

                                uint dlKey = ((uint)srcDepot << 16) | ld.LineId;
                                int dlCnt;
                                _tempDepotLineVeh.TryGetValue(dlKey, out dlCnt);
                                _tempDepotLineVeh[dlKey] = dlCnt + 1;
                            }
                            else if (_hasScannedDepots && Settings.VerboseLog && !_loggedMissingSourceDepot)
                            {
                                _loggedMissingSourceDepot = true;
                                Debug.Log("[TransportStatisticsPlus] Vehicle #" + vId + " on " + ld.Name + " has m_sourceBuilding=" + srcDepot + " (not an active DepotAI; depot upkeep skipped for this vehicle).");
                            }
                            ProcessVehicle(ld, vId, ref v, vehBuf, nodeBuf, unitBuf, citBuf, tick, isNight);
                        }
                        vId = v.m_nextLineVehicle;
                        safety++;
                    }
                    ld.ActiveVehicles = vehCount;
                }

                // Prune deleted lines and purge their ghost transfer/alight entries
                _tempDeadKeys.Clear();
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    if (!_tempAliveLines.Contains(kv.Key)) _tempDeadKeys.Add(kv.Key);
                }
                if (_tempDeadKeys.Count > 0)
                {
                    for (int i = 0; i < _tempDeadKeys.Count; i++)
                    {
                        _lines.Remove(_tempDeadKeys[i]);
                        _city.Lines.Remove(_tempDeadKeys[i]);
                        _city.TodayLines.Remove(_tempDeadKeys[i]);
                    }
                    _infraLinksDirty = true;
                    _stopGridDirty = true;

                    _tempDeadCitizens.Clear();
                    foreach (KeyValuePair<uint, AlightRecord> kv in _lastAlights)
                    {
                        if (!_lines.ContainsKey(kv.Value.LineId)) _tempDeadCitizens.Add(kv.Key);
                    }
                    for (int i = 0; i < _tempDeadCitizens.Count; i++)
                    {
                        _lastAlights.Remove(_tempDeadCitizens[i]);
                    }
                    foreach (KeyValuePair<ushort, LineTrackData> lkv in _lines)
                    {
                        List<StopStatData> stList = lkv.Value.Stops;
                        for (int s = 0; s < stList.Count; s++)
                        {
                            StopStatData sd = stList[s];
                            bool removedAny = false;
                            for (int d = 0; d < _tempDeadKeys.Count; d++)
                            {
                                if (sd.TransfersToLine.Remove(_tempDeadKeys[d])) removedAny = true;
                            }
                            if (removedAny)
                            {
                                float hubDay = 0f;
                                float hubNight = 0f;
                                foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                                {
                                    hubDay += tk.Value.Day;
                                    hubNight += tk.Value.Night;
                                }
                                sd.HubTransfersDay = hubDay;
                                sd.HubTransfersNight = hubNight;
                                sd.HubTransfersAll = hubDay + hubNight;
                            }
                        }
                    }
                }

                // Prune stale vehicle trackers
                _tempDeadKeys.Clear();
                foreach (KeyValuePair<ushort, VehicleTrackState> kv in _vehicles)
                {
                    if (tick < kv.Value.LastSeenTick || tick - kv.Value.LastSeenTick > 600u || !_lines.ContainsKey(kv.Value.LineId))
                    {
                        _tempDeadKeys.Add(kv.Key);
                    }
                }
                for (int i = 0; i < _tempDeadKeys.Count; i++)
                {
                    _vehicles.Remove(_tempDeadKeys[i]);
                }

                // Accrue direct vehicle upkeep + exact depot & linked station shares for this slice
                if (deltaWeeks > 0.0)
                {
                    _tempInfraCentsByLine.Clear();

                    // 1) DepotAI shares: only lines dispatching active vehicles from each depot
                    foreach (KeyValuePair<uint, int> kv in _tempDepotLineVeh)
                    {
                        ushort depotId = (ushort)(kv.Key >> 16);
                        ushort lineId = (ushort)(kv.Key & 0xFFFFu);
                        int lineVehsFromDepot = kv.Value;
                        int totalDepotVehs;
                        double depotBaseWeekCents;
                        if (lineVehsFromDepot <= 0) continue;
                        if (!_tempDepotTotalVeh.TryGetValue(depotId, out totalDepotVehs) || totalDepotVehs <= 0) continue;
                        if (!_depotMaintByBuilding.TryGetValue(depotId, out depotBaseWeekCents) || depotBaseWeekCents <= 0.0) continue;

                        ItemClass.SubService depSub;
                        _depotSubByBuilding.TryGetValue(depotId, out depSub);
                        float depBudgetMult = 1f;
                        if (Singleton<EconomyManager>.exists && depSub != ItemClass.SubService.None)
                        {
                            int b = Singleton<EconomyManager>.instance.GetBudget(ItemClass.Service.PublicTransport, depSub, isNight);
                            if (b >= 0) depBudgetMult = b / 100f;
                        }

                        double share = deltaWeeks * depotBaseWeekCents * (double)depBudgetMult * ((double)lineVehsFromDepot / (double)totalDepotVehs);
                        double prev;
                        _tempInfraCentsByLine.TryGetValue(lineId, out prev);
                        _tempInfraCentsByLine[lineId] = prev + share;
                    }

                    // 2) TransportStationAI shares: split equally across player lines actually calling at each station root
                    foreach (KeyValuePair<ushort, List<ushort>> kv in _stationLinesByRoot)
                    {
                        ushort rootId = kv.Key;
                        List<ushort> calling = kv.Value;
                        if (calling == null || calling.Count == 0) continue;
                        Dictionary<int, double> bySub;
                        if (!_stationMaintByRootSub.TryGetValue(rootId, out bySub) || bySub.Count == 0) continue;

                        double weightedWeekCents = 0.0;
                        foreach (KeyValuePair<int, double> skv in bySub)
                        {
                            ItemClass.SubService sub = (ItemClass.SubService)skv.Key;
                            float stBudgetMult = 1f;
                            if (Singleton<EconomyManager>.exists && sub != ItemClass.SubService.None)
                            {
                                int b = Singleton<EconomyManager>.instance.GetBudget(ItemClass.Service.PublicTransport, sub, isNight);
                                if (b >= 0) stBudgetMult = b / 100f;
                            }
                            weightedWeekCents += skv.Value * (double)stBudgetMult;
                        }
                        if (weightedWeekCents <= 0.0) continue;

                        int aliveCalling = 0;
                        for (int c = 0; c < calling.Count; c++)
                        {
                            if (_lines.ContainsKey(calling[c])) aliveCalling++;
                        }
                        if (aliveCalling <= 0) continue;

                        double perLine = (deltaWeeks * weightedWeekCents) / (double)aliveCalling;
                        for (int c = 0; c < calling.Count; c++)
                        {
                            ushort lid = calling[c];
                            if (!_lines.ContainsKey(lid)) continue;
                            double prev;
                            _tempInfraCentsByLine.TryGetValue(lid, out prev);
                            _tempInfraCentsByLine[lid] = prev + perLine;
                        }
                    }

                    foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                    {
                        LineTrackData ld = kv.Value;
                        float budgetMult = 1f;
                        if (Singleton<EconomyManager>.exists)
                        {
                            int b = Singleton<EconomyManager>.instance.GetBudget(ItemClass.Service.PublicTransport, ld.SubService, isNight);
                            if (b >= 0) budgetMult = b / 100f;
                        }

                        // CS1 upkeep scaling: raw cost * 16 = cents per 4,096-tick economy week
                        double directCents = deltaWeeks * (double)ld.ActiveVehicles * (double)ld.RawVehicleMaint * 16.0 * (double)budgetMult;
                        double infraShareCents;
                        _tempInfraCentsByLine.TryGetValue(ld.LineId, out infraShareCents);
                        double fullCents = directCents + infraShareCents;
                        _city.Charge(ld.LineId, (int)ld.SubService, directCents, infraShareCents);
                        // Distribute each line's upkeep by stop share, including unzoned stops.
                        int count = ld.Stops.Count;
                        for (int j = 0; j < count; j++)
                        {
                            CityDayBucket district = _city.Area(ld.Stops[j].DistrictId).Total;
                            district.Vehicles += directCents / count;
                            district.Infra += infraShareCents / count;
                        }

                        ld.DirectCostCentsAll += directCents;
                        ld.FullCostCentsAll += fullCents;
                        if (isNight)
                        {
                            ld.DirectCostCentsNight += directCents;
                            ld.FullCostCentsNight += fullCents;
                        }
                        else
                        {
                            ld.DirectCostCentsDay += directCents;
                            ld.FullCostCentsDay += fullCents;
                        }
                    }
                } } finally { System.Threading.Monitor.Exit(__lk); } }
        }

        public static void StepSlow(uint tick)
        {
            if (!Singleton<CitizenManager>.exists ||
                !Singleton<NetManager>.exists ||
                !Singleton<BuildingManager>.exists) return;

            { object __lk = _lock; System.Threading.Monitor.Enter(__lk); try {                 // Prune expired alight records (> transfer window)
                uint maxAgeTicks = (uint)(Settings.TransferMaxSimSeconds * Settings.TicksPerSimSecond);
                _tempDeadCitizens.Clear();
                foreach (KeyValuePair<uint, AlightRecord> kv in _lastAlights)
                {
                    if (tick < kv.Value.Tick || tick - kv.Value.Tick > maxAgeTicks) _tempDeadCitizens.Add(kv.Key);
                }
                for (int i = 0; i < _tempDeadCitizens.Count; i++)
                {
                    _lastAlights.Remove(_tempDeadCitizens[i]);
                }

                // Recent overflow events only need pruning on the slower ~2s cadence.
                PruneRecentLeftBehindEvents(tick);
                SampleTrips();

                // Building slots are expensive to scan. Refresh every ~30s, or immediately
                // when the live transport-line/building counts change.
                int buildingCountHint = GetBuildingCountHint();
                bool depotCountsChanged = _lines.Count != _lastDepotScanLineCount ||
                    (buildingCountHint >= 0 && buildingCountHint != _lastDepotScanBuildingCount);
                if (!_hasScannedDepots || depotCountsChanged || _lastDepotScanTick == 0u ||
                    tick < _lastDepotScanTick || tick - _lastDepotScanTick >= DepotScanIntervalTicks)
                {
                    _lastDepotScanTick = tick;
                    ScanDepotUpkeep();
                }

                // Refresh line names/colors every ~10s (keeps GC pressure low)
                if (Singleton<TransportManager>.exists && (_lastMetaTick == 0u || tick < _lastMetaTick || tick - _lastMetaTick >= 600u))
                {
                    _lastMetaTick = tick;
                    TransportManager tm = Singleton<TransportManager>.instance;
                    TransportLine[] lBuf = tm.m_lines.m_buffer;
                    foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                    {
                        LineTrackData ld = kv.Value;
                        if (ld.LineId > 0 && ld.LineId < lBuf.Length && (lBuf[ld.LineId].m_flags & TransportLine.Flags.Created) != 0)
                        {
                            ld.Name = tm.GetLineName(ld.LineId);
                            ld.Color = tm.GetLineColor(ld.LineId);
                        }
                    }
                }

                // Reset live waiting counts per stop & rebuild spatial grid only when stop topology changed
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    List<StopStatData> stops = kv.Value.Stops;
                    for (int i = 0; i < stops.Count; i++)
                    {
                        stops[i].CurrentWaiting = 0;
                        stops[i].DistrictId = DistrictAt(stops[i].Position);
                        stops[i].WaitingInstances.Clear();
                    }
                }
                if (_stopGridDirty)
                {
                    _stopGridDirty = false;
                    RebuildStopGrid();
                }

                // Single pass over CitizenInstances using spatial grid to count waiting & near-boredom riders
                bool isNight = Singleton<SimulationManager>.exists && Singleton<SimulationManager>.instance.m_isNightTime;
                CitizenInstance[] instBuf = Singleton<CitizenManager>.instance.m_instances.m_buffer;
                _tempStillBored.Clear();

                // Citizen instance IDs are ushort, but use an int loop counter so
                // incrementing past 65535 cannot wrap to zero and loop forever.
                for (int i = 1; i < instBuf.Length && i <= ushort.MaxValue; i++)
                {
                    ushort instanceId = (ushort)i;
                    CitizenInstance ci = instBuf[i];
                    if ((ci.m_flags & CitizenInstance.Flags.Created) == 0) continue;
                    if ((ci.m_flags & CitizenInstance.Flags.Deleted) != 0) continue;
                    if ((ci.m_flags & CitizenInstance.Flags.WaitingTransport) == 0) continue;

                    Vector3 pos = ci.GetLastFramePosition();
                    StopStatData nearest = FindStopsNear(pos, 32f, 3.5f, _tempCoLocatedStops);
                    if (nearest == null) continue;

                    // Assign each waiting rider to only the nearest stop. Crediting every nearby
                    // stop duplicates shared-curb riders across multiple lines.
                    nearest.CurrentWaiting++;
                    nearest.WaitingInstances.Add(instanceId);

                    // Keep boredom counts on the single closest stop to avoid inflating citywide totals
                    if (ci.m_waitCounter >= 230)
                    {
                        _tempStillBored.Add(instanceId);
                        if (!_flaggedBoredInstances.Contains(instanceId))
                        {
                            nearest.BoredAll++;
                            _city.Stranded(nearest.DistrictId, true);
                            if (isNight) nearest.BoredNight++;
                            else nearest.BoredDay++;
                        }
                    }
                }

                // Ping-pong swap HashSets (zero heap allocations)
                HashSet<ushort> swap = _flaggedBoredInstances;
                _flaggedBoredInstances = _tempStillBored;
                _tempStillBored = swap;

                // Evaluate recurring Mayor's View streaks roughly every 20 simulated seconds
                if (_lastStreakTick == 0u || tick < _lastStreakTick || tick - _lastStreakTick >= 1200u)
                {
                    _lastStreakTick = tick;
                    UpdateMayorStreaks();
                } } finally { System.Threading.Monitor.Exit(__lk); } }
        }

        private static void UpdateMayorStreaks()
        {
            PresetThresholds thr = PresetThresholds.Get(Settings.Preset);
            foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
            {
                LineTrackData ld = kv.Value;
                EvaluatePhaseStreaks(ld, TimeFilter.All, thr, ref ld.StreaksAll);
                EvaluatePhaseStreaks(ld, TimeFilter.Day, thr, ref ld.StreaksDay);
                EvaluatePhaseStreaks(ld, TimeFilter.Night, thr, ref ld.StreaksNight);
            }
        }

        private static void EvaluatePhaseStreaks(LineTrackData ld, TimeFilter phase, PresetThresholds thr, ref PhaseStreaks streaks)
        {
            double dist = 0.0, sec = 0.0;
            float bestPeak = -1f;
            int peakSamples = 0;
            for (int i = 0; i < ld.Legs.Count; i++)
            {
                LegStatData lg = ld.Legs[i];
                RollingFloat distPool = phase == TimeFilter.Day ? lg.TravelDistanceDay : (phase == TimeFilter.Night ? lg.TravelDistanceNight : lg.TravelDistanceAll);
                RollingFloat secPool = phase == TimeFilter.Day ? lg.TravelSecondsDay : (phase == TimeFilter.Night ? lg.TravelSecondsNight : lg.TravelSecondsAll);
                RollingFloat loadPool = phase == TimeFilter.Day ? lg.LoadDay : (phase == TimeFilter.Night ? lg.LoadNight : lg.LoadAll);
                dist += distPool.Total();
                sec += secPool.Total();
                if (loadPool.Count > 0)
                {
                    float m = loadPool.Mean();
                    if (m > bestPeak) { bestPeak = m; peakSamples = loadPool.Count; }
                }
            }

            float hwSum = 0f; int hwCnt = 0; int totalGaps = 0;
            float cvMax = 0f; int cvCnt = 0; int leftBehind = 0;
            for (int i = 0; i < ld.Stops.Count; i++)
            {
                StopStatData sd = ld.Stops[i];
                leftBehind += phase == TimeFilter.Day ? sd.LeftBehindDay : (phase == TimeFilter.Night ? sd.LeftBehindNight : sd.LeftBehindAll);
                RollingFloat hwPool = phase == TimeFilter.Day ? sd.HeadwaysDay : (phase == TimeFilter.Night ? sd.HeadwaysNight : sd.HeadwaysAll);
                if (hwPool.Count >= Settings.MinGapsForHeadway)
                {
                    hwSum += hwPool.Mean();
                    hwCnt++;
                    totalGaps += hwPool.Count;
                }
                if (hwPool.Count >= Settings.MinGapsForBunching)
                {
                    float cv = hwPool.CV();
                    cvCnt++;
                    if (cv > cvMax) cvMax = cv;
                }
            }

            int completedLegs = phase == TimeFilter.Day ? ld.CompletedLegsDay : (phase == TimeFilter.Night ? ld.CompletedLegsNight : ld.CompletedLegsAll);
            bool hitOverflow = leftBehind >= 3;
            bool hitCrowded = peakSamples >= 3 && bestPeak >= thr.PeakLoadWarn;
            bool hitBunching = ld.ActiveVehicles >= 2 && cvCnt > 0 && totalGaps >= 8 && cvMax > thr.MaxBunchingCV;
            float minSpd = ld.IsRail ? thr.MinRailSpeedKmh : thr.MinRoadSpeedKmh;
            bool hitSlow = completedLegs >= 6 && sec > 0.0 && ((float)(dist / sec * 3.6)) < minSpd;
            bool hitHeadway = hwCnt > 0 && totalGaps >= 6 && (hwSum / hwCnt) > thr.MaxHeadwayMin;

            streaks.Overflow = hitOverflow ? Math.Min(20, streaks.Overflow + 1) : Math.Max(0, streaks.Overflow - 1);
            streaks.Crowded  = hitCrowded  ? Math.Min(20, streaks.Crowded + 1)  : Math.Max(0, streaks.Crowded - 1);
            streaks.Bunching = hitBunching ? Math.Min(20, streaks.Bunching + 1) : Math.Max(0, streaks.Bunching - 1);
            streaks.Slow     = hitSlow     ? Math.Min(20, streaks.Slow + 1)     : Math.Max(0, streaks.Slow - 1);
            streaks.Headway  = hitHeadway  ? Math.Min(20, streaks.Headway + 1)  : Math.Max(0, streaks.Headway - 1);
        }

        private static ushort GetBuildingRoot(ushort buildingId, Building[] bBuf)
        {
            ushort cur = buildingId;
            int guard = 0;
            while (cur != 0 && cur < bBuf.Length && guard < 16)
            {
                ushort parent = bBuf[cur].m_parentBuilding;
                if (parent == 0 || parent >= bBuf.Length || parent == cur) break;
                cur = parent;
                guard++;
            }
            return cur;
        }

        private static float PointToSegmentDistSqXZ(Vector3 p, Vector3 a, Vector3 b)
        {
            float abx = b.x - a.x;
            float abz = b.z - a.z;
            float apx = p.x - a.x;
            float apz = p.z - a.z;
            float abLenSq = abx * abx + abz * abz;
            float t = abLenSq > 0.0001f ? Mathf.Clamp01((apx * abx + apz * abz) / abLenSq) : 0f;
            float dx = apx - abx * t;
            float dz = apz - abz * t;
            return dx * dx + dz * dz;
        }

        private static bool StopMatchesStationComponent(StopStatData sd, ref Building b, NetNode[] nodeBuf, NetSegment[] segBuf)
        {
            Vector3 sp = sd.Position;
            ushort bn = b.m_netNode;
            int nodeGuard = 0;
            while (bn != 0 && bn < nodeBuf.Length && nodeGuard < 64)
            {
                NetNode node = nodeBuf[bn];
                for (int s = 0; s < 8; s++)
                {
                    ushort segId = node.GetSegment(s);
                    if (segId == 0 || segId >= segBuf.Length) continue;
                    NetSegment seg = segBuf[segId];
                    if (seg.m_startNode == 0 || seg.m_startNode >= nodeBuf.Length) continue;
                    if (seg.m_endNode == 0 || seg.m_endNode >= nodeBuf.Length) continue;
                    Vector3 pa = nodeBuf[seg.m_startNode].m_position;
                    Vector3 pb = nodeBuf[seg.m_endNode].m_position;
                    float segMinY = Math.Min(pa.y, pb.y);
                    float segMaxY = Math.Max(pa.y, pb.y);
                    if (sp.y >= segMinY - 12f && sp.y <= segMaxY + 12f && PointToSegmentDistSqXZ(sp, pa, pb) <= 12f * 12f)
                    {
                        return true;
                    }
                }
                bn = node.m_nextBuildingNode;
                nodeGuard++;
            }

            // Fallback: rotated building footprint + 12 m margin for terminal bays
            Vector3 rel = sp - b.m_position;
            float cos = Mathf.Cos(-b.m_angle);
            float sin = Mathf.Sin(-b.m_angle);
            float localX = rel.x * cos - rel.z * sin;
            float localZ = rel.x * sin + rel.z * cos;
            float halfW = (b.Width * 4f) + 12f;
            float halfL = (b.Length * 4f) + 12f;
            return Mathf.Abs(localX) <= halfW && Mathf.Abs(localZ) <= halfL && Mathf.Abs(rel.y) <= 45f;
        }

        private static void RebuildStationLineLinks(Building[] bBuf)
        {
            _stationLinesByRoot.Clear();
            if (!Singleton<NetManager>.exists) return;
            NetManager nm = Singleton<NetManager>.instance;
            NetNode[] nodeBuf = nm.m_nodes.m_buffer;
            NetSegment[] segBuf = nm.m_segments.m_buffer;

            for (int r = 0; r < _tempStationRoots.Count; r++)
            {
                ushort rootId = _tempStationRoots[r];
                if (rootId == 0 || rootId >= bBuf.Length) continue;
                _tempStationMatchedLines.Clear();

                ushort compId = rootId;
                int subGuard = 0;
                while (compId != 0 && compId < bBuf.Length && subGuard < 32)
                {
                    Building comp = bBuf[compId];
                    BuildingInfo ci = comp.Info;
                    if ((comp.m_flags & Building.Flags.Created) != 0 &&
                        (comp.m_flags & Building.Flags.Deleted) == 0 &&
                        (comp.m_flags & Building.Flags.Completed) != 0 &&
                        (comp.m_flags & Building.Flags.Collapsed) == 0 &&
                        comp.m_productionRate != 0 &&
                        ci != null && ci.m_class != null &&
                        ci.m_class.m_service == ItemClass.Service.PublicTransport &&
                        ci.m_buildingAI is TransportStationAI)
                    {
                        ItemClass.SubService compSub = ci.m_class.m_subService;
                        foreach (KeyValuePair<ushort, LineTrackData> lk in _lines)
                        {
                            LineTrackData ld = lk.Value;
                            if (ld.SubService != compSub || _tempStationMatchedLines.Contains(ld.LineId)) continue;
                            List<StopStatData> stops = ld.Stops;
                            for (int s = 0; s < stops.Count; s++)
                            {
                                if (StopMatchesStationComponent(stops[s], ref comp, nodeBuf, segBuf))
                                {
                                    _tempStationMatchedLines.Add(ld.LineId);
                                    break;
                                }
                            }
                        }
                    }
                    compId = comp.m_subBuilding;
                    subGuard++;
                }

                if (_tempStationMatchedLines.Count > 0)
                {
                    List<ushort> matched = new List<ushort>(_tempStationMatchedLines.Count);
                    foreach (ushort lid in _tempStationMatchedLines) matched.Add(lid);
                    _stationLinesByRoot[rootId] = matched;
                }
            }
        }

        private static int GetBuildingCountHint()
        {
            if (!Singleton<BuildingManager>.exists) return -1;
            return Singleton<BuildingManager>.instance.m_buildingCount;
        }

        private static void ScanDepotUpkeep()
        {
            _depotMaintByBuilding.Clear();
            _depotSubByBuilding.Clear();
            _stationMaintByRootSub.Clear();
            _tempStationRoots.Clear();

            _hasScannedDepots = true;
            Building[] bBuf = Singleton<BuildingManager>.instance.m_buildings.m_buffer;
            int stationSig = 17;

            for (int i = 1; i < bBuf.Length && i <= ushort.MaxValue; i++)
            {
                Building b = bBuf[i];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & Building.Flags.Deleted) != 0) continue;
                if ((b.m_flags & Building.Flags.Completed) == 0) continue;
                if ((b.m_flags & Building.Flags.Collapsed) != 0) continue;
                if (b.m_productionRate == 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null || info.m_buildingAI == null) continue;
                if (info.m_class.m_service != ItemClass.Service.PublicTransport) continue;

                PlayerBuildingAI pai = info.m_buildingAI as PlayerBuildingAI;
                if (pai == null) continue;

                ItemClass.SubService sub = info.m_class.m_subService;
                double baseWeekCents = (double)Math.Max(0, pai.m_maintenanceCost) * 16.0;

                // Check TransportStationAI BEFORE DepotAI (TransportStationAI subclasses DepotAI)
                if (info.m_buildingAI is TransportStationAI)
                {
                    ushort rootId = GetBuildingRoot((ushort)i, bBuf);
                    int subKey = (int)sub;
                    stationSig = stationSig * 31 + i;
                    stationSig = stationSig * 31 + subKey;
                    Dictionary<int, double> bySub;
                    if (!_stationMaintByRootSub.TryGetValue(rootId, out bySub))
                    {
                        bySub = new Dictionary<int, double>();
                        _stationMaintByRootSub[rootId] = bySub;
                        _tempStationRoots.Add(rootId);
                        stationSig = stationSig * 31 + rootId;
                    }
                    double existing;
                    bySub.TryGetValue(subKey, out existing);
                    bySub[subKey] = existing + baseWeekCents;
                }
                else if (info.m_buildingAI is DepotAI)
                {
                    _depotMaintByBuilding[(ushort)i] = baseWeekCents;
                    _depotSubByBuilding[(ushort)i] = sub;
                }
            }

            int lineSig = _lines.Count;
            foreach (KeyValuePair<ushort, LineTrackData> lk in _lines)
            {
                lineSig = lineSig * 31 + lk.Value.TopologyHash;
            }
            int combinedSig = (stationSig * 397) ^ lineSig;
            if (_infraLinksDirty || combinedSig != _lastInfraLinkSig)
            {
                _infraLinksDirty = false;
                _lastInfraLinkSig = combinedSig;
                RebuildStationLineLinks(bBuf);
            }

            _lastDepotScanLineCount = _lines.Count;
            _lastDepotScanBuildingCount = GetBuildingCountHint();
        }

        private static StopStatData FindStopsNear(Vector3 pos, float maxDistMeters, float coLocatedMarginMeters, List<StopStatData> coLocatedOut)
        {
            coLocatedOut.Clear();
            float maxSq = maxDistMeters * maxDistMeters;
            float bestSq = maxSq;
            StopStatData best = null;

            int cx = Mathf.FloorToInt(pos.x / StopGridCellSize);
            int cz = Mathf.FloorToInt(pos.z / StopGridCellSize);
            int bucketCount = 0;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    List<StopStatData> bucket;
                    if (!_stopGrid.TryGetValue(GridKey(cx + dx, cz + dz), out bucket)) continue;
                    _tempNearBuckets[bucketCount++] = bucket;
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        float dSq = (bucket[i].Position - pos).sqrMagnitude;
                        if (dSq < bestSq)
                        {
                            bestSq = dSq;
                            best = bucket[i];
                        }
                    }
                }
            }

            if (best == null) return null;

            float bestDist = Mathf.Sqrt(bestSq);
            float coDist = Math.Min(maxDistMeters, bestDist + coLocatedMarginMeters);
            float coSq = coDist * coDist;

            for (int b = 0; b < bucketCount; b++)
            {
                List<StopStatData> bucket = _tempNearBuckets[b];
                for (int i = 0; i < bucket.Count; i++)
                {
                    float dSq = (bucket[i].Position - pos).sqrMagnitude;
                    if (dSq <= coSq)
                    {
                        coLocatedOut.Add(bucket[i]);
                    }
                }
            }
            return best;
        }

        private static void AdvanceDayBuckets()
        {
            _dayCounter++;
            _city.Advance();
            PresetThresholds thr = PresetThresholds.Get(Settings.Preset);

            foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
            {
                LineTrackData ld = kv.Value;

                DayBucket b;
                b.Boardings = ld.CurrentDayBoardings;
                b.DayBoardings = ld.CurrentDayDayBoardings;
                b.NightBoardings = ld.CurrentDayNightBoardings;
                b.Valid = true;

                ld.History[ld.HistoryHead] = b;
                ld.HistoryHead = (ld.HistoryHead + 1) % ld.History.Length;
                if (ld.HistoryFilled < ld.History.Length) ld.HistoryFilled++;

                ld.CurrentDayBoardings = 0;
                ld.CurrentDayDayBoardings = 0;
                ld.CurrentDayNightBoardings = 0;

                // Update noise-filtered trend detection once we have enough history
                if (ld.HistoryFilled >= Settings.MinDaysForTrend)
                {
                    int recentCount = 3;
                    int priorCount = Math.Min(7, ld.HistoryFilled - recentCount);
                    if (priorCount >= 3)
                    {
                        float recentSum = 0f;
                        float priorSum = 0f;
                        for (int r = 0; r < recentCount; r++)
                        {
                            int idx = (ld.HistoryHead - 1 - r + ld.History.Length) % ld.History.Length;
                            recentSum += ld.History[idx].Boardings;
                        }
                        for (int p = 0; p < priorCount; p++)
                        {
                            int idx = (ld.HistoryHead - 1 - recentCount - p + ld.History.Length) % ld.History.Length;
                            priorSum += ld.History[idx].Boardings;
                        }

                        float recentAvg = recentSum / recentCount;
                        float priorAvg = priorSum / priorCount;
                        float absDelta = recentAvg - priorAvg;
                        float pctDelta = priorAvg > 1f ? (absDelta / priorAvg) * 100f : 0f;

                        ld.LastTrendPrevAvg = priorAvg;
                        ld.LastTrendNowAvg = recentAvg;
                        ld.LastTrendPct = pctDelta;

                        if (pctDelta >= thr.TrendPctThreshold && absDelta >= thr.TrendAbsMinRiders)
                        {
                            ld.ConsecutiveSurgeDays++;
                            ld.ConsecutiveDropDays = 0;
                        }
                        else if (pctDelta <= -thr.TrendPctThreshold && (-absDelta) >= thr.TrendAbsMinRiders)
                        {
                            ld.ConsecutiveDropDays++;
                            ld.ConsecutiveSurgeDays = 0;
                        }
                        else
                        {
                            ld.ConsecutiveSurgeDays = 0;
                            ld.ConsecutiveDropDays = 0;
                        }
                    }
                }
            }
        }

        private static int ComputeTopologySignature(ushort firstStop, NetNode[] nodeBuf, out int stopCount, out ushort firstOut, out ushort lastOut, out bool exceedsStopLimit)
        {
            stopCount = 0;
            firstOut = 0;
            lastOut = 0;
            exceedsStopLimit = false;
            if (firstStop == 0 || firstStop >= nodeBuf.Length) return 0;

            int hash = 17;
            ushort cur = firstStop;
            int safety = 0;
            firstOut = firstStop;

            while (cur != 0 && cur < nodeBuf.Length && safety < 256)
            {
                hash = hash * 31 + cur;
                lastOut = cur;
                stopCount++;
                ushort next = TransportLine.GetNextStop(cur);
                if (next == firstStop || next == cur) break;
                cur = next;
                safety++;
            }
            exceedsStopLimit = safety >= 256 && cur != 0 && cur < nodeBuf.Length;
            return hash;
        }

        private static void PopulateLineTopology(LineTrackData ld, ushort firstStop, int hash, NetNode[] nodeBuf)
        {
            ld.TopologyHash = hash;
            _stopGridDirty = true;
            ld.StopNodes.Clear();
            ld.StopNodeToIndex.Clear();
            ld.Stops.Clear();
            ld.Legs.Clear();

            ushort cur = firstStop;
            int safety = 0;
            while (cur != 0 && cur < nodeBuf.Length && safety < 256)
            {
                ld.StopNodes.Add(cur);
                ushort next = TransportLine.GetNextStop(cur);
                if (next == firstStop || next == cur) break;
                cur = next;
                safety++;
            }

            for (int i = 0; i < ld.StopNodes.Count; i++)
            {
                ushort nodeId = ld.StopNodes[i];
                Vector3 pos = nodeBuf[nodeId].m_position;
                ld.StopNodeToIndex[nodeId] = i;

                StopStatData sd = new StopStatData();
                sd.LineId = ld.LineId;
                sd.StopNodeId = nodeId;
                sd.StopIndex = i;
                sd.Position = pos;
                sd.DistrictId = DistrictAt(pos);
                sd.Label = BuildStopLabel(i, pos);
                ld.Stops.Add(sd);
            }

            for (int i = 0; i < ld.StopNodes.Count; i++)
            {
                int nextIdx = (i + 1) % ld.StopNodes.Count;
                LegStatData leg = new LegStatData();
                leg.FromStopIdx = i;
                leg.ToStopIdx = nextIdx;
                leg.FromStopNodeId = ld.StopNodes[i];
                leg.ToStopNodeId = ld.StopNodes[nextIdx];
                float d = Vector3.Distance(ld.Stops[i].Position, ld.Stops[nextIdx].Position);
                leg.EstDistanceMeters = Math.Max(20f, d);
                leg.AvgDistanceMeters = leg.EstDistanceMeters;
                ld.Legs.Add(leg);
            }
        }

        // Called from StepFast while _lock is held. Remove transfer history and pending
        // alight records tied to a line's previous route before collecting against its new topology.
        private static void PurgeTransfersReferencingLineLocked(ushort lineId)
        {
            foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
            {
                if (kv.Key == lineId) continue;

                List<StopStatData> stops = kv.Value.Stops;
                for (int s = 0; s < stops.Count; s++)
                {
                    StopStatData sd = stops[s];
                    if (!sd.TransfersToLine.Remove(lineId)) continue;

                    float hubDay = 0f;
                    float hubNight = 0f;
                    foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                    {
                        if (tk.Value == null) continue;
                        hubDay += tk.Value.Day;
                        hubNight += tk.Value.Night;
                    }

                    sd.HubTransfersDay = hubDay;
                    sd.HubTransfersNight = hubNight;
                    sd.HubTransfersAll = hubDay + hubNight;
                }
            }

            // An alight on the old route must not become a transfer credited to the edited line.
            _tempDeadCitizens.Clear();
            foreach (KeyValuePair<uint, AlightRecord> kv in _lastAlights)
            {
                if (kv.Value.LineId == lineId) _tempDeadCitizens.Add(kv.Key);
            }
            for (int i = 0; i < _tempDeadCitizens.Count; i++)
            {
                _lastAlights.Remove(_tempDeadCitizens[i]);
            }
        }

        private static void SyncLineTopology(LineTrackData ld, ref TransportLine tl, NetNode[] nodeBuf)
        {
            ushort firstStop = tl.m_stops;
            int stopCount;
            ushort sigFirst, sigLast;
            bool exceedsStopLimit;
            int hash = ComputeTopologySignature(firstStop, nodeBuf, out stopCount, out sigFirst, out sigLast, out exceedsStopLimit);
            if (exceedsStopLimit) WarnLongStopLineOnce(ld.LineId, ld.Name);

            if (stopCount < 2) return;
            if (hash == ld.TopologyHash && ld.Stops.Count == stopCount) return;

            bool wasExisting = ld.TopologyHash != 0;
            PopulateLineTopology(ld, firstStop, hash, nodeBuf);
            ld.ResetMetricsKeepTopology();

            if (wasExisting)
            {
                PurgeTransfersReferencingLineLocked(ld.LineId);

                foreach (KeyValuePair<ushort, VehicleTrackState> kv in _vehicles)
                {
                    if (kv.Value.LineId == ld.LineId)
                    {
                        kv.Value.HasCompletedFirstStop = false;
                        kv.Value.LastStopIndex = -1;
                        kv.Value.LastStopNodeId = 0;
                        kv.Value.LastStopArrivalTick = 0u;
                        kv.Value.LastStopDepartureTick = 0u;
                        kv.Value.LegDistMeters = 0f;
                        kv.Value.LegLoadSum = 0f;
                        kv.Value.LegLoadSamples = 0;
                        kv.Value.LegMaxLoad = 0f;
                    }
                }
                if (Settings.VerboseLog)
                {
                    Debug.Log("[TransportStatisticsPlus] Route edit detected on " + ld.Name + ", rolling windows and transfer references reset.");
                }
            }
        }


        private static bool HasRemainingWaitersAtStop(StopStatData stop)
        {
            if (stop == null || stop.WaitingInstances.Count == 0 || !Singleton<CitizenManager>.exists) return false;

            // A topology edit can dirty the grid between StepSlow passes. Rebuild once before
            // this event-driven verification so the nearest-stop assignment is current.
            if (_stopGridDirty)
            {
                _stopGridDirty = false;
                RebuildStopGrid();
            }

            CitizenInstance[] instances = Singleton<CitizenManager>.instance.m_instances.m_buffer;
            for (int i = 0; i < stop.WaitingInstances.Count; i++)
            {
                ushort instanceId = stop.WaitingInstances[i];
                if (instanceId == 0 || instanceId >= instances.Length) continue;

                CitizenInstance ci = instances[instanceId];
                if ((ci.m_flags & CitizenInstance.Flags.Created) == 0 ||
                    (ci.m_flags & CitizenInstance.Flags.Deleted) != 0 ||
                    (ci.m_flags & CitizenInstance.Flags.WaitingTransport) == 0) continue;

                StopStatData nearest = FindStopsNear(ci.GetLastFramePosition(), 32f, 0f, _tempCoLocatedStops);
                if (nearest == stop)
                {
                    bool sharedCurbTie = false;
                    for (int n = 0; n < _tempCoLocatedStops.Count; n++)
                    {
                        StopStatData tied = _tempCoLocatedStops[n];
                        if (tied != stop && tied.LineId != stop.LineId)
                        {
                            sharedCurbTie = true;
                            break;
                        }
                    }
                    // If the rider is exactly equidistant from different lines' stops,
                    // their intended line is unknowable from the game state: don't guess.
                    if (!sharedCurbTie) return true;
                }
            }
            return false;
        }

        private static void ProcessVehicle(
            LineTrackData ld,
            ushort vId,
            ref Vehicle v,
            Vehicle[] vehBuf,
            NetNode[] nodeBuf,
            CitizenUnit[] unitBuf,
            Citizen[] citBuf,
            uint tick,
            bool isNight)
        {
            VehicleTrackState st;
            if (!_vehicles.TryGetValue(vId, out st))
            {
                st = new VehicleTrackState();
                st.VehicleId = vId;
                st.LineId = ld.LineId;
                st.LastPos = v.GetLastFramePosition();
                st.LastSeenTick = tick;
                _vehicles[vId] = st;
            }
            uint prevSeenTick = st.LastSeenTick;
            if (st.LineId != ld.LineId)
            {
                st = new VehicleTrackState();
                st.VehicleId = vId;
                st.LineId = ld.LineId;
                st.LastPos = v.GetLastFramePosition();
                st.LastSeenTick = tick;
                _vehicles[vId] = st;
                prevSeenTick = tick;
            }
            st.LastSeenTick = tick;
            uint vehDt = (prevSeenTick != 0u && tick > prevSeenTick) ? (tick - prevSeenTick) : 16u;

            Vector3 pos = v.GetLastFramePosition();
            float stepDist = Vector3.Distance(st.LastPos, pos);
            st.LastPos = pos;

            bool isStopped = (v.m_flags & Vehicle.Flags.Stopped) != 0;

            // Read passenger count & capacity cleanly across entire consist
            int curPax = 0;
            int maxPax = 0;
            VehicleInfo vi = v.Info;
            if (vi != null && vi.m_vehicleAI != null)
            {
                string localeKey;
                try
                {
                    vi.m_vehicleAI.GetBufferStatus(vId, ref vehBuf[vId], out localeKey, out curPax, out maxPax);
                }
                catch
                {
                    curPax = 0;
                    maxPax = 0;
                }
            }

            // Collect exact citizen IDs for boardings, revenue & transfer tracking
            _tempPaxScratch.Clear();
            CollectConsistCitizens(vId, vehBuf, unitBuf, citBuf, _tempPaxScratch);
            if (maxPax <= 0) curPax = _tempPaxScratch.Count;

            st.CurrentPax = curPax;
            st.MaxPax = maxPax;

            // Handle teleport / despawn jumps cleanly without emitting fake alights, fares, or speeds
            float impliedKmh = (vehDt > 0u && vehDt <= 300u)
                ? (stepDist / ((float)vehDt / Settings.TicksPerSimSecond)) * 3.6f
                : 0f;
            float maxImpliedKmh = ld.IsRail ? 420f : 280f;
            if (stepDist > 150f || (vehDt <= 120u && impliedKmh > maxImpliedKmh))
            {
                st.HasCompletedFirstStop = false;
                st.LastStopIndex = -1;
                st.LastStopNodeId = 0;
                st.LastStopArrivalTick = 0u;
                st.LastStopDepartureTick = 0u;
                st.LegDistMeters = 0f;
                st.LegLoadSum = 0f;
                st.LegLoadSamples = 0;
                st.LegMaxLoad = 0f;
                st.Passengers.Clear();
                foreach (uint cid in _tempPaxScratch) st.Passengers.Add(cid);
                st.HasSampledPassengers = true;
                st.WasStopped = isStopped;
                return;
            }

            // Include the final movement meters on the arrival transition tick (when WasStopped was false)
            if (st.HasCompletedFirstStop && !st.WasStopped)
            {
                st.LegDistMeters += stepDist;
            }
            if (st.HasCompletedFirstStop && !isStopped && maxPax > 0)
            {
                float lf = Mathf.Clamp01((float)curPax / (float)maxPax);
                st.LegLoadSum += lf;
                st.LegLoadSamples++;
                if (lf > st.LegMaxLoad) st.LegMaxLoad = lf;
            }

            // Detect stop arrival & departure transitions BEFORE boarding/alighting so LastStopNodeId is current
            if (isStopped && !st.WasStopped)
            {
                int stopIdx = FindMatchingStopIndex(ld, ref v, pos, nodeBuf);
                if (stopIdx >= 0)
                {
                    if (!st.HasCompletedFirstStop)
                    {
                        // Depot-run ends here! Start real telemetry from this stop onwards.
                        st.HasCompletedFirstStop = true;
                        st.LastStopIndex = stopIdx;
                        st.LastStopNodeId = ld.StopNodes[stopIdx];
                        st.LastStopArrivalTick = tick;
                        st.LegDistMeters = 0f;
                        st.LegLoadSum = 0f;
                        st.LegLoadSamples = 0;
                        st.LegMaxLoad = 0f;
                    }
                    else if (stopIdx != st.LastStopIndex)
                    {
                        // Completed a leg: record commercial speed (arrival-to-arrival incl. dwell) & load for expected consecutive leg
                        int expectedNext = (st.LastStopIndex + 1) % ld.Stops.Count;
                        if (stopIdx == expectedNext && st.LastStopArrivalTick > 0u && tick > st.LastStopArrivalTick)
                        {
                            float legSec = (float)(tick - st.LastStopArrivalTick) / Settings.TicksPerSimSecond;
                            LegStatData leg = ld.Legs[st.LastStopIndex];

                            if (legSec >= 2f && st.LegDistMeters >= 15f)
                            {
                                float speedKmh = (st.LegDistMeters / legSec) * 3.6f;
                                if (speedKmh >= 1f && speedKmh <= 350f)
                                {
                                    leg.TravelDistanceAll.Add(st.LegDistMeters);
                                    leg.TravelSecondsAll.Add(legSec);
                                    CityDayBucket mode = CityStatsData.Get(_city.Modes, (int)ld.SubService);
                                    mode.Meters += st.LegDistMeters;
                                    mode.Seconds += legSec;
                                    if (st.LegStartedNight)
                                    {
                                        leg.TravelDistanceNight.Add(st.LegDistMeters);
                                        leg.TravelSecondsNight.Add(legSec);
                                    }
                                    else
                                    {
                                        leg.TravelDistanceDay.Add(st.LegDistMeters);
                                        leg.TravelSecondsDay.Add(legSec);
                                    }

                                    leg.DistanceSamples++;
                                    if (leg.DistanceSamples == 1) leg.AvgDistanceMeters = st.LegDistMeters;
                                    else leg.AvgDistanceMeters = Mathf.Lerp(leg.AvgDistanceMeters, st.LegDistMeters, 0.25f);

                                    ld.CompletedLegsAll++;
                                    if (st.LegStartedNight) ld.CompletedLegsNight++;
                                    else ld.CompletedLegsDay++;

                                    if (Settings.VerboseLog && ld.CompletedLegsAll == 1)
                                    {
                                        Debug.Log(string.Format("[TransportStatisticsPlus] First leg sample {0}: dist={1:F1}m legSec={2:F2}s speed={3:F1}km/h", ld.Name, st.LegDistMeters, legSec, speedKmh));
                                    }
                                }
                            }

                            if (st.LegLoadSamples > 0)
                            {
                                float avgLoad = st.LegLoadSum / (float)st.LegLoadSamples;
                                leg.LoadAll.Add(avgLoad);
                                if (avgLoad > leg.PeakLoadAll) leg.PeakLoadAll = avgLoad;
                                if (st.LegMaxLoad > leg.PeakLoadAll) leg.PeakLoadAll = st.LegMaxLoad;

                                if (st.LegStartedNight)
                                {
                                    leg.LoadNight.Add(avgLoad);
                                    if (st.LegMaxLoad > leg.PeakLoadNight) leg.PeakLoadNight = st.LegMaxLoad;
                                }
                                else
                                {
                                    leg.LoadDay.Add(avgLoad);
                                    if (st.LegMaxLoad > leg.PeakLoadDay) leg.PeakLoadDay = st.LegMaxLoad;
                                }
                            }
                        }

                        st.LastStopIndex = stopIdx;
                        st.LastStopNodeId = ld.StopNodes[stopIdx];
                        st.LastStopArrivalTick = tick;
                        st.LegDistMeters = 0f;
                        st.LegLoadSum = 0f;
                        st.LegLoadSamples = 0;
                        st.LegMaxLoad = 0f;
                    }
                }
            }
            else if (!isStopped && st.WasStopped)
            {
                if (st.HasCompletedFirstStop && st.LastStopIndex >= 0 && st.LastStopIndex < ld.Stops.Count)
                {
                    StopStatData sd = ld.Stops[st.LastStopIndex];
                    st.LastStopDepartureTick = tick;
                    st.LegStartedNight = isNight;
                    st.LegDistMeters = 0f;
                    st.LegLoadSum = 0f;
                    st.LegLoadSamples = 0;
                    st.LegMaxLoad = 0f;

                    // Record departure headway (ignore duplicate wobble < 12 sim seconds from same vehicle)
                    bool isSameVehWobble = sd.LastDepartureVehicle == vId && tick >= sd.LastDepartureTickAll && (tick - sd.LastDepartureTickAll) < (uint)(12f * Settings.TicksPerSimSecond);
                    if (!isSameVehWobble)
                    {
                        if (sd.LastDepartureTickAll > 0u && tick > sd.LastDepartureTickAll)
                        {
                            float gapMin = ((float)(tick - sd.LastDepartureTickAll) / Settings.TicksPerSimSecond) / 60f;
                            if (gapMin >= 0.1f && gapMin <= 120f)
                            {
                                sd.HeadwaysAll.Add(gapMin);
                            }
                        }
                        sd.LastDepartureTickAll = tick;
                        sd.LastDepartureVehicle = vId;

                        if (isNight)
                        {
                            if (sd.LastDepartureTickNight > 0u && tick > sd.LastDepartureTickNight)
                            {
                                float gapMin = ((float)(tick - sd.LastDepartureTickNight) / Settings.TicksPerSimSecond) / 60f;
                                if (gapMin >= 0.1f && gapMin <= 120f) sd.HeadwaysNight.Add(gapMin);
                            }
                            sd.LastDepartureTickNight = tick;
                        }
                        else
                        {
                            if (sd.LastDepartureTickDay > 0u && tick > sd.LastDepartureTickDay)
                            {
                                float gapMin = ((float)(tick - sd.LastDepartureTickDay) / Settings.TicksPerSimSecond) / 60f;
                                if (gapMin >= 0.1f && gapMin <= 120f) sd.HeadwaysDay.Add(gapMin);
                            }
                            sd.LastDepartureTickDay = tick;
                        }

                        // Left-behind / overflow check: re-check the live waiter set at departure.
                        // CurrentWaiting is only a periodic snapshot and can be stale after boarding.
                        if (maxPax > 0 && curPax >= maxPax && sd.CurrentWaiting > 0 && HasRemainingWaitersAtStop(sd))
                        {
                            sd.RecentLeftBehind.Enqueue(new LeftBehindEvent(tick, isNight));
                            _city.Stranded(sd.DistrictId, false);
                            sd.LeftBehindAll++;
                            if (isNight) sd.LeftBehindNight++;
                            else sd.LeftBehindDay++;
                        }
                    }
                }
            }

            // On first observation of an existing vehicle, seed passenger set silently (no fake boardings/fares)
            if (!st.HasSampledPassengers)
            {
                st.Passengers.Clear();
                foreach (uint cid in _tempPaxScratch) st.Passengers.Add(cid);
                st.HasSampledPassengers = true;
            }
            else
            {
                bool freeTransportHere = false;
                bool checkedPolicy = false;
                int boardingArea = 0;
                int fare = ld.TicketPriceCents;

                // Newly boarded citizens
                foreach (uint cid in _tempPaxScratch)
                {
                    if (!st.Passengers.Contains(cid))
                    {
                        if (!checkedPolicy)
                        {
                            checkedPolicy = true;
                            int near = FindNearestStopIndex(ld, pos, 40f);
                            Vector3 platform = near < 0 ? pos : ld.Stops[near].Position;
                            boardingArea = DistrictAt(platform);
                            freeTransportHere = IsFreeTransportAt(platform);
                            // Read the live fare once per boarding group. Free rides retain the base fare for comparison.
                            if (!freeTransportHere && vi != null && vi.m_vehicleAI != null)
                            {
                                Vehicle copy = v;
                                try { fare = Math.Max(0, vi.m_vehicleAI.GetTicketPrice(vId, ref copy)); }
                                catch (Exception) { fare = ld.TicketPriceCents; }
                            }
                        }

                        ld.BoardingsAll++;
                        _city.Board(ld.LineId, (int)ld.SubService, boardingArea, isNight, fare, freeTransportHere);
                        ld.CurrentDayBoardings++;
                        if (isNight) { ld.BoardingsNight++; ld.CurrentDayNightBoardings++; }
                        else { ld.BoardingsDay++; ld.CurrentDayDayBoardings++; }

                        double rev = freeTransportHere ? 0.0 : fare;
                        ld.RevCentsAll += rev;
                        if (isNight) ld.RevCentsNight += rev;
                        else ld.RevCentsDay += rev;

                        // Check transfer pair (derived later from stop.TransfersToLine)
                        AlightRecord ar;
                        if (_lastAlights.TryGetValue(cid, out ar))
                        {
                            if (ar.LineId != ld.LineId)
                            {
                                uint ageTicks = tick >= ar.Tick ? (tick - ar.Tick) : uint.MaxValue;
                                uint maxTicks = (uint)(Settings.TransferMaxSimSeconds * Settings.TicksPerSimSecond);
                                float dist = Vector3.Distance(ar.Position, pos);
                                if (ageTicks <= maxTicks && dist <= Settings.TransferMaxDistMeters)
                                {
                                    // Credit the origin platform using the boarding time bucket.
                                    LineTrackData fromLine;
                                    int fromIdx;
                                    if (_lines.TryGetValue(ar.LineId, out fromLine) && fromLine.StopNodeToIndex.TryGetValue(ar.StopNodeId, out fromIdx))
                                    {
                                        StopStatData transferStop = fromLine.Stops[fromIdx];
                                        TransferStatData destData;
                                        if (!transferStop.TransfersToLine.TryGetValue(ld.LineId, out destData))
                                        {
                                            destData = new TransferStatData();
                                            transferStop.TransfersToLine.Add(ld.LineId, destData);
                                        }
                                        destData.Add(isNight);
                                        _city.Transfer(fromLine.LineId, (int)fromLine.SubService, transferStop.DistrictId);

                                        if (isNight) transferStop.HubTransfersNight += 1f;
                                        else transferStop.HubTransfersDay += 1f;
                                        transferStop.HubTransfersAll = transferStop.HubTransfersDay + transferStop.HubTransfersNight;
                                    }
                                }
                            }
                            _lastAlights.Remove(cid);
                        }
                    }
                }

                // Newly alighted citizens (require a valid stop node or nearest stop within 30 m)
                ushort alightStopNodeId = 0;
                bool resolvedAlightStop = false;
                foreach (uint cid in st.Passengers)
                {
                    if (!_tempPaxScratch.Contains(cid))
                    {
                        if (!resolvedAlightStop)
                        {
                            resolvedAlightStop = true;
                            alightStopNodeId = st.LastStopNodeId;
                            if (alightStopNodeId == 0)
                            {
                                int nearIdx = FindNearestStopIndex(ld, pos, 30f);
                                if (nearIdx >= 0) alightStopNodeId = ld.StopNodes[nearIdx];
                            }
                        }
                        if (alightStopNodeId == 0) break;

                        AlightRecord ar;
                        ar.LineId = ld.LineId;
                        ar.StopNodeId = alightStopNodeId;
                        ar.Tick = tick;
                        ar.Position = pos;
                        _lastAlights[cid] = ar;
                    }
                }

                st.Passengers.Clear();
                foreach (uint cid in _tempPaxScratch) st.Passengers.Add(cid);
            }

            st.WasStopped = isStopped;
        }

        private static int FindNearestStopIndex(LineTrackData ld, Vector3 pos, float maxDistMeters)
        {
            float bestSq = maxDistMeters * maxDistMeters;
            int bestIdx = -1;
            for (int i = 0; i < ld.Stops.Count; i++)
            {
                float dSq = (pos - ld.Stops[i].Position).sqrMagnitude;
                if (dSq < bestSq)
                {
                    bestSq = dSq;
                    bestIdx = i;
                }
            }
            return bestIdx;
        }

        private static int FindMatchingStopIndex(LineTrackData ld, ref Vehicle v, Vector3 pos, NetNode[] nodeBuf)
        {
            // Fast path: CS1 stores target stop node in m_targetBuilding on transit vehicles
            ushort targetStop = v.m_targetBuilding;
            int idx;
            if (targetStop != 0 && ld.StopNodeToIndex.TryGetValue(targetStop, out idx))
            {
                if ((pos - ld.Stops[idx].Position).sqrMagnitude < 45f * 45f)
                {
                    return idx;
                }
            }

            // Fallback: nearest stop node within 30 m
            return FindNearestStopIndex(ld, pos, 30f);
        }

        private static void CollectConsistCitizens(ushort leadId, Vehicle[] vehBuf, CitizenUnit[] unitBuf, Citizen[] citBuf, HashSet<uint> output)
        {
            ushort carId = leadId;
            int carSafety = 0;
            while (carId != 0 && carId < vehBuf.Length && carSafety < 32)
            {
                uint unitId = vehBuf[carId].m_citizenUnits;
                int unitSafety = 0;
                while (unitId != 0u && unitId < (uint)unitBuf.Length && unitSafety < 256)
                {
                    CitizenUnit u = unitBuf[unitId];
                    if ((u.m_flags & CitizenUnit.Flags.Created) != 0 && (u.m_flags & CitizenUnit.Flags.Vehicle) != 0)
                    {
                        AddIfValidCitizen(u.m_citizen0, citBuf, output);
                        AddIfValidCitizen(u.m_citizen1, citBuf, output);
                        AddIfValidCitizen(u.m_citizen2, citBuf, output);
                        AddIfValidCitizen(u.m_citizen3, citBuf, output);
                        AddIfValidCitizen(u.m_citizen4, citBuf, output);
                    }
                    unitId = u.m_nextUnit;
                    unitSafety++;
                }
                carId = vehBuf[carId].m_trailingVehicle;
                carSafety++;
            }
        }

        private static void AddIfValidCitizen(uint cid, Citizen[] citBuf, HashSet<uint> output)
        {
            if (cid == 0u || cid >= (uint)citBuf.Length) return;
            if ((citBuf[cid].m_flags & Citizen.Flags.Created) != 0)
            {
                output.Add(cid);
            }
        }

        private static bool IsFreeTransportAt(Vector3 pos)
        {
            if (!Singleton<DistrictManager>.exists) return false;
            DistrictManager dm = Singleton<DistrictManager>.instance;
            byte dId = dm.GetDistrict(pos);
            if (dId >= dm.m_districts.m_buffer.Length) return false;
            return (dm.m_districts.m_buffer[dId].m_servicePolicies & DistrictPolicies.Services.FreeTransport) != DistrictPolicies.Services.None;
        }

        private static string BuildStopLabel(int stopIdx, Vector3 pos)
        {
            string district = "";
            if (Singleton<DistrictManager>.exists)
            {
                byte dId = Singleton<DistrictManager>.instance.GetDistrict(pos);
                if (dId != 0)
                {
                    district = Singleton<DistrictManager>.instance.GetDistrictName(dId);
                }
            }
            if (!string.IsNullOrEmpty(district)) return district + " #" + (stopIdx + 1);
            return Loc.F("stop_label_fallback", (stopIdx + 1));
        }

        public static string FormatSubService(ItemClass.SubService sub)
        {
            switch (sub)
            {
                case ItemClass.SubService.PublicTransportBus: return "Bus";
                case ItemClass.SubService.PublicTransportMetro: return "Metro";
                case ItemClass.SubService.PublicTransportTrain: return "Train";
                case ItemClass.SubService.PublicTransportShip: return "Ferry";
                case ItemClass.SubService.PublicTransportPlane: return "Air";
                case ItemClass.SubService.PublicTransportTaxi: return "Taxi";
                case ItemClass.SubService.PublicTransportTram: return "Tram";
                case ItemClass.SubService.PublicTransportMonorail: return "Mono";
                case ItemClass.SubService.PublicTransportCableCar: return "Cable";
                case ItemClass.SubService.PublicTransportTrolleybus: return "Trolley";
                case ItemClass.SubService.PublicTransportTours: return "Tours";
                case ItemClass.SubService.PublicTransportPost: return "Post";
                default:
                    string s = sub.ToString();
                    return s.StartsWith("PublicTransport") ? s.Substring("PublicTransport".Length) : s;
            }
        }

        private static bool IsRailMode(ItemClass.SubService sub)
        {
            switch (sub)
            {
                case ItemClass.SubService.PublicTransportTrain:
                case ItemClass.SubService.PublicTransportMetro:
                case ItemClass.SubService.PublicTransportMonorail:
                case ItemClass.SubService.PublicTransportShip:
                case ItemClass.SubService.PublicTransportPlane:
                    return true;
                default:
                    return false;
            }
        }

        // --- Thread-safe Snapshot Builders for UI ---
        private static int RoundTransfer(float v)
        {
            return v <= 0f ? 0 : (int)(v + 0.5f);
        }

        private static void AggregateTransfersLocked(Dictionary<LinePairKey, TransferTotals> dest, HashSet<ushort> allowedLines)
        {
            dest.Clear();
            foreach (KeyValuePair<ushort, LineTrackData> lk in _lines)
            {
                if (allowedLines != null && !allowedLines.Contains(lk.Key)) continue;
                List<StopStatData> stops = lk.Value.Stops;
                for (int s = 0; s < stops.Count; s++)
                {
                    foreach (KeyValuePair<ushort, TransferStatData> tk in stops[s].TransfersToLine)
                    {
                        if (tk.Key == lk.Key || !_lines.ContainsKey(tk.Key)) continue;
                        if (allowedLines != null && !allowedLines.Contains(tk.Key)) continue;
                        LinePairKey pk = new LinePairKey(lk.Key, tk.Key);
                        TransferTotals tot;
                        dest.TryGetValue(pk, out tot);
                        tot.Day += tk.Value.Day;
                        tot.Night += tk.Value.Night;
                        dest[pk] = tot;
                    }
                }
            }
        }

        private static string BuildTransferBreakdownLocked(StopStatData sd, TimeFilter filter)
        {
            if (sd.TransfersToLine == null || sd.TransfersToLine.Count == 0)
            {
                return Loc.T("transfers_none");
            }

            List<KeyValuePair<string, int>> items = new List<KeyValuePair<string, int>>();
            foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
            {
                float rawCnt = filter == TimeFilter.Day ? tk.Value.Day : (filter == TimeFilter.Night ? tk.Value.Night : tk.Value.All);
                int cnt = RoundTransfer(rawCnt);
                if (cnt <= 0) continue;
                LineTrackData destLine;
                string destName = _lines.TryGetValue(tk.Key, out destLine) ? destLine.Name : (Loc.F("line_label_fallback", tk.Key));
                items.Add(new KeyValuePair<string, int>(destName, cnt));
            }
            if (items.Count == 0)
            {
                return Loc.T("transfers_none_filter");
            }

            items.Sort(delegate(KeyValuePair<string, int> a, KeyValuePair<string, int> b)
            {
                return b.Value.CompareTo(a.Value);
            });

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(Loc.T("transfers_to"));
            int show = Math.Min(8, items.Count);
            for (int i = 0; i < show; i++)
            {
                sb.Append("\n\u2022 ");
                sb.Append(items[i].Key);
                sb.Append(": ");
                sb.Append(items[i].Value);
            }
            if (items.Count > show)
            {
                sb.Append("\n" + Loc.F("transfers_more_lines", items.Count - show));


            }
            return sb.ToString();
        }

        private static LineSnapshot BuildLineSnapshotLocked(LineTrackData ld, TimeFilter filter, bool hasVehMgr, Vehicle[] vehBuf, bool includeDetail, List<StopPainSnapshot> stopPainOut)
        {
            LineSnapshot ls = new LineSnapshot();
            ls.LineId = ld.LineId;
            ls.ModeId = (int)ld.SubService;
            if (includeDetail)
            {
                ls.DayNumber = _dayCounter;
                ls.History = new DayBucket[ld.HistoryFilled];
                for (int h = 0; h < ld.HistoryFilled; h++)
                    ls.History[h] = ld.History[(ld.HistoryHead - ld.HistoryFilled + h + ld.History.Length) % ld.History.Length];
            }
            ls.Name = ld.Name;
            ls.ModeName = ld.ModeName;
            ls.IsRail = ld.IsRail;
            ls.Color = ld.Color;
            ls.ActiveVehicles = ld.ActiveVehicles;
            ls.StopCount = ld.Stops.Count;
            ls.FirstStopLabel = ld.Stops.Count > 0 ? ld.Stops[0].Label : "";
            ls.HasLowDaySample = (_dayCounter < 1);
            PhaseStreaks streaks = filter == TimeFilter.Day ? ld.StreaksDay : (filter == TimeFilter.Night ? ld.StreaksNight : ld.StreaksAll);
            ls.StreakOverflow = streaks.Overflow;
            ls.StreakCrowded = streaks.Crowded;
            ls.StreakBunching = streaks.Bunching;
            ls.StreakSlow = streaks.Slow;
            ls.StreakHeadway = streaks.Headway;

            float totalLen = 0f;
            if (includeDetail) _tempLegStarts.Clear();
            for (int i = 0; i < ld.Legs.Count; i++)
            {
                if (includeDetail) _tempLegStarts.Add(totalLen);
                totalLen += Math.Max(20f, ld.Legs[i].AvgDistanceMeters);
            }
            ls.TotalLengthMeters = totalLen;

            double distanceAll = 0.0, secondsAll = 0.0;
            double distanceDay = 0.0, secondsDay = 0.0;
            double distanceNight = 0.0, secondsNight = 0.0;

            float bestPeakAll = -1f, bestPeakDay = -1f, bestPeakNight = -1f;
            int peakSamplesAll = 0, peakSamplesDay = 0, peakSamplesNight = 0;
            string bestPeakLegAll = "", bestPeakLegDay = "", bestPeakLegNight = "";

            for (int i = 0; i < ld.Legs.Count; i++)
            {
                LegStatData lg = ld.Legs[i];
                string fromLabel = lg.FromStopIdx < ld.Stops.Count ? ld.Stops[lg.FromStopIdx].Label : (Loc.F("stop_label_fallback", (lg.FromStopIdx + 1)));
                string toLabel = lg.ToStopIdx < ld.Stops.Count ? ld.Stops[lg.ToStopIdx].Label : (Loc.F("stop_label_fallback", (lg.ToStopIdx + 1)));

                if (includeDetail)
                {
                    LegSnapshot lgs = new LegSnapshot();
                    lgs.FromIdx = lg.FromStopIdx;
                    lgs.ToIdx = lg.ToStopIdx;
                    lgs.FromNodeId = lg.FromStopNodeId;
                    lgs.ToNodeId = lg.ToStopNodeId;
                    lgs.FromLabel = fromLabel;
                    lgs.ToLabel = toLabel;
                    lgs.DistanceMeters = lg.AvgDistanceMeters;

                    RollingFloat loadPool = filter == TimeFilter.Day ? lg.LoadDay : (filter == TimeFilter.Night ? lg.LoadNight : lg.LoadAll);
                    float legPeak = filter == TimeFilter.Day ? lg.PeakLoadDay : (filter == TimeFilter.Night ? lg.PeakLoadNight : lg.PeakLoadAll);

                    RollingFloat distancePool = filter == TimeFilter.Day ? lg.TravelDistanceDay : (filter == TimeFilter.Night ? lg.TravelDistanceNight : lg.TravelDistanceAll);
                    RollingFloat secondsPool = filter == TimeFilter.Day ? lg.TravelSecondsDay : (filter == TimeFilter.Night ? lg.TravelSecondsNight : lg.TravelSecondsAll);
                    double legDistance = distancePool.Total();
                    double legSeconds = secondsPool.Total();
                    if (distancePool.Count > 0 && secondsPool.Count > 0 && legDistance > 0.0 && legSeconds > 0.0)
                    {
                        lgs.HasSpeed = true;
                        lgs.AvgSpeedKmh = (float)(legDistance / legSeconds * 3.6);
                    }
                    if (loadPool.Count > 0)
                    {
                        lgs.HasLoad = true;
                        lgs.AvgLoad = loadPool.Mean();
                        lgs.PeakLoad = legPeak;
                    }
                    ls.Legs.Add(lgs);
                }

                distanceAll += lg.TravelDistanceAll.Total();
                secondsAll += lg.TravelSecondsAll.Total();
                distanceDay += lg.TravelDistanceDay.Total();
                secondsDay += lg.TravelSecondsDay.Total();
                distanceNight += lg.TravelDistanceNight.Total();
                secondsNight += lg.TravelSecondsNight.Total();

                string legName = fromLabel + " \u2192 " + toLabel;
                if (lg.LoadAll.Count > 0 && lg.LoadAll.Mean() > bestPeakAll) { bestPeakAll = lg.LoadAll.Mean(); peakSamplesAll = lg.LoadAll.Count; bestPeakLegAll = legName; }
                if (lg.LoadDay.Count > 0 && lg.LoadDay.Mean() > bestPeakDay) { bestPeakDay = lg.LoadDay.Mean(); peakSamplesDay = lg.LoadDay.Count; bestPeakLegDay = legName; }
                if (lg.LoadNight.Count > 0 && lg.LoadNight.Mean() > bestPeakNight) { bestPeakNight = lg.LoadNight.Mean(); peakSamplesNight = lg.LoadNight.Count; bestPeakLegNight = legName; }
            }

            ls.HasAllSpeed = ld.CompletedLegsAll >= Settings.MinLegsForSpeed && secondsAll > 0.0;
            if (ls.HasAllSpeed) ls.AllSpeedKmh = (float)(distanceAll / secondsAll * 3.6);
            ls.HasDaySpeed = ld.CompletedLegsDay >= Settings.MinLegsForSpeed && secondsDay > 0.0;
            if (ls.HasDaySpeed) ls.DaySpeedKmh = (float)(distanceDay / secondsDay * 3.6);
            ls.HasNightSpeed = ld.CompletedLegsNight >= Settings.MinLegsForSpeed && secondsNight > 0.0;
            if (ls.HasNightSpeed) ls.NightSpeedKmh = (float)(distanceNight / secondsNight * 3.6);

            if (filter == TimeFilter.Day) { ls.HasSpeed = ls.HasDaySpeed; ls.AvgSpeedKmh = ls.DaySpeedKmh; ls.CompletedLegs = ld.CompletedLegsDay; }
            else if (filter == TimeFilter.Night) { ls.HasSpeed = ls.HasNightSpeed; ls.AvgSpeedKmh = ls.NightSpeedKmh; ls.CompletedLegs = ld.CompletedLegsNight; }
            else { ls.HasSpeed = ls.HasAllSpeed; ls.AvgSpeedKmh = ls.AllSpeedKmh; ls.CompletedLegs = ld.CompletedLegsAll; }

            ls.HasAllPeakLoad = bestPeakAll >= 0f; ls.AllPeakLoad = Math.Max(0f, bestPeakAll);
            ls.HasDayPeakLoad = bestPeakDay >= 0f; ls.DayPeakLoad = Math.Max(0f, bestPeakDay);
            ls.HasNightPeakLoad = bestPeakNight >= 0f; ls.NightPeakLoad = Math.Max(0f, bestPeakNight);
            ls.CompletedLegsAll = ld.CompletedLegsAll;
            if (filter == TimeFilter.Day) { ls.HasPeakLoad = ls.HasDayPeakLoad; ls.PeakLoad = ls.DayPeakLoad; ls.PeakLegLabel = bestPeakLegDay; ls.PeakLegLoadSamples = peakSamplesDay; }
            else if (filter == TimeFilter.Night) { ls.HasPeakLoad = ls.HasNightPeakLoad; ls.PeakLoad = ls.NightPeakLoad; ls.PeakLegLabel = bestPeakLegNight; ls.PeakLegLoadSamples = peakSamplesNight; }
            else { ls.HasPeakLoad = ls.HasAllPeakLoad; ls.PeakLoad = ls.AllPeakLoad; ls.PeakLegLabel = bestPeakLegAll; ls.PeakLegLoadSamples = peakSamplesAll; }

            float hwSumAll = 0f; int hwCntAll = 0;
            float hwSumDay = 0f; int hwCntDay = 0;
            float hwSumNight = 0f; int hwCntNight = 0;
            float cvMax = 0f; int cvCnt = 0;
            int worstPainScore = 0;
            int totalGaps = 0;
            int totalHwGapsFilter = 0;
            int totalHwGapsAll = 0;

            for (int i = 0; i < ld.Stops.Count; i++)
            {
                StopStatData sd = ld.Stops[i];
                RollingFloat hwPool = filter == TimeFilter.Day ? sd.HeadwaysDay : (filter == TimeFilter.Night ? sd.HeadwaysNight : sd.HeadwaysAll);
                int lb = filter == TimeFilter.Day ? sd.LeftBehindDay : (filter == TimeFilter.Night ? sd.LeftBehindNight : sd.LeftBehindAll);
                int br = filter == TimeFilter.Day ? sd.BoredDay : (filter == TimeFilter.Night ? sd.BoredNight : sd.BoredAll);
                float xfers = filter == TimeFilter.Day ? sd.HubTransfersDay : (filter == TimeFilter.Night ? sd.HubTransfersNight : sd.HubTransfersAll);

                ls.LeftBehind += lb;
                ls.BoredTotal += br;

                bool hasHw = hwPool.Count >= Settings.MinGapsForHeadway;
                float avgHw = hasHw ? hwPool.Mean() : 0f;
                if (hasHw) totalHwGapsFilter += hwPool.Count;

                // Bunching requires 2+ active vehicles on the line
                if (ld.ActiveVehicles >= 2 && hwPool.Count >= Settings.MinGapsForBunching)
                {
                    totalGaps += hwPool.Count;
                    float cv = hwPool.CV();
                    cvCnt++;
                    if (cv > cvMax)
                    {
                        cvMax = cv;
                        ls.WorstBunchingStopNode = sd.StopNodeId;
                        ls.WorstBunchingStopLabel = sd.Label;
                        ls.WorstBunchingPos = sd.Position;
                    }
                }

                if (sd.HeadwaysAll.Count >= Settings.MinGapsForHeadway) { hwSumAll += sd.HeadwaysAll.Mean(); hwCntAll++; totalHwGapsAll += sd.HeadwaysAll.Count; }
                if (sd.HeadwaysDay.Count >= Settings.MinGapsForHeadway) { hwSumDay += sd.HeadwaysDay.Mean(); hwCntDay++; }
                if (sd.HeadwaysNight.Count >= Settings.MinGapsForHeadway) { hwSumNight += sd.HeadwaysNight.Mean(); hwCntNight++; }

                if (includeDetail)
                {
                    StopSnapshot sds = new StopSnapshot();
                    sds.StopIndex = sd.StopIndex;
                    sds.StopNodeId = sd.StopNodeId;
                    sds.Label = sd.Label;
                    sds.Waiting = sd.CurrentWaiting;
                    sds.IsCoLocated = sd.IsCoLocated;
                    sds.HubTransfers = RoundTransfer(xfers);
                    sds.TransferBreakdown = BuildTransferBreakdownLocked(sd, filter);
                    sds.LeftBehind = lb;
                    sds.Bored = br;
                    sds.HasHeadway = hasHw;
                    sds.AvgHeadwayMin = avgHw;
                    ls.Stops.Add(sds);
                }

                int pain = lb * 5 + br * 3;
                if (pain > worstPainScore)
                {
                    worstPainScore = pain;
                    ls.WorstPainStopNode = sd.StopNodeId;
                    ls.WorstPainStopLabel = sd.Label;
                    ls.WorstPainPos = sd.Position;
                }

                if (stopPainOut != null && pain > 0)
                {
                    StopPainSnapshot sp = new StopPainSnapshot();
                    sp.LineId = ld.LineId;
                    sp.LineName = ld.Name;
                    sp.StopNodeId = sd.StopNodeId;
                    sp.StopLabel = sd.Label;
                    sp.LeftBehind = lb;
                    sp.Bored = br;
                    sp.Waiting = sd.CurrentWaiting;
                    sp.IsCoLocated = sd.IsCoLocated;
                    sp.HasHeadway = hasHw;
                    sp.AvgHeadwayMin = avgHw;
                    sp.Position = sd.Position;
                    sp.PainScore = pain;
                    stopPainOut.Add(sp);
                }
            }

            ls.TotalHeadwayGaps = totalHwGapsFilter;
            ls.TotalHeadwayGapsAll = totalHwGapsAll;
            ls.HasAllHeadway = hwCntAll > 0; if (ls.HasAllHeadway) ls.AllHeadwayMin = hwSumAll / hwCntAll;
            ls.HasDayHeadway = hwCntDay > 0; if (ls.HasDayHeadway) ls.DayHeadwayMin = hwSumDay / hwCntDay;
            ls.HasNightHeadway = hwCntNight > 0; if (ls.HasNightHeadway) ls.NightHeadwayMin = hwSumNight / hwCntNight;
            if (filter == TimeFilter.Day) { ls.HasHeadway = ls.HasDayHeadway; ls.AvgHeadwayMin = ls.DayHeadwayMin; }
            else if (filter == TimeFilter.Night) { ls.HasHeadway = ls.HasNightHeadway; ls.AvgHeadwayMin = ls.NightHeadwayMin; }
            else { ls.HasHeadway = ls.HasAllHeadway; ls.AvgHeadwayMin = ls.AllHeadwayMin; }

            ls.HasBunching = ld.ActiveVehicles >= 2 && cvCnt > 0 && totalGaps >= Settings.MinGapsForBunching;
            ls.BunchingCV = cvMax;

           double rev = filter == TimeFilter.Day ? ld.RevCentsDay : (filter == TimeFilter.Night ? ld.RevCentsNight : ld.RevCentsAll);
            double costD = filter == TimeFilter.Day ? ld.DirectCostCentsDay : (filter == TimeFilter.Night ? ld.DirectCostCentsNight : ld.DirectCostCentsAll);

            ls.HasFareboxDirect = costD >= MinFareCostCents;
            if (ls.HasFareboxDirect) ls.FareboxPctDirect = (float)((rev / costD) * 100.0);
            ls.HasFarebox = ls.HasFareboxDirect;
            ls.IsLowSampleFareboxDirect = ls.HasFareboxDirect && (_dayCounter < 1 || costD < LowSampleFareCostCents);

            ls.HasAllFareboxDirect = ld.DirectCostCentsAll >= MinFareCostCents;
            ls.HasAllFareboxFull = ld.FullCostCentsAll >= MinFareCostCents;
            if (ls.HasAllFareboxDirect) ls.AllFareboxPctDirect = (float)((ld.RevCentsAll / ld.DirectCostCentsAll) * 100.0);
            if (ls.HasAllFareboxFull) ls.AllFareboxPctFull = (float)((ld.RevCentsAll / ld.FullCostCentsAll) * 100.0);
            ls.IsLowSampleAllFareboxDirect = ls.HasAllFareboxDirect && (_dayCounter < 1 || ld.DirectCostCentsAll < LowSampleFareCostCents);
            ls.IsLowSampleAllFareboxFull = ls.HasAllFareboxFull && (_dayCounter < 1 || ld.FullCostCentsAll < LowSampleFareCostCents);

            ls.HasDayFarebox = ld.DirectCostCentsDay >= MinFareCostCents;
            if (ls.HasDayFarebox) ls.DayFareboxPctDirect = (float)((ld.RevCentsDay / ld.DirectCostCentsDay) * 100.0);
            ls.IsLowSampleDayFarebox = ls.HasDayFarebox && (_dayCounter < 1 || ld.DirectCostCentsDay < LowSampleFareCostCents);

            ls.HasDayFareboxFull = ld.FullCostCentsDay >= MinFareCostCents;
            if (ls.HasDayFareboxFull) ls.DayFareboxPctFull = (float)((ld.RevCentsDay / ld.FullCostCentsDay) * 100.0);
            ls.IsLowSampleDayFareboxFull = ls.HasDayFareboxFull && (_dayCounter < 1 || ld.FullCostCentsDay < LowSampleFareCostCents);

            ls.HasNightFarebox = ld.DirectCostCentsNight >= MinFareCostCents;
            if (ls.HasNightFarebox) ls.NightFareboxPctDirect = (float)((ld.RevCentsNight / ld.DirectCostCentsNight) * 100.0);
            ls.IsLowSampleNightFarebox = ls.HasNightFarebox && (_dayCounter < 1 || ld.DirectCostCentsNight < LowSampleFareCostCents);

            ls.HasNightFareboxFull = ld.FullCostCentsNight >= MinFareCostCents;
            if (ls.HasNightFareboxFull) ls.NightFareboxPctFull = (float)((ld.RevCentsNight / ld.FullCostCentsNight) * 100.0);
            ls.IsLowSampleNightFareboxFull = ls.HasNightFareboxFull && (_dayCounter < 1 || ld.FullCostCentsNight < LowSampleFareCostCents);

            ls.Boardings = filter == TimeFilter.Day ? ld.BoardingsDay : (filter == TimeFilter.Night ? ld.BoardingsNight : ld.BoardingsAll);
            ls.ConsecutiveSurgeDays = ld.ConsecutiveSurgeDays;
            ls.ConsecutiveDropDays = ld.ConsecutiveDropDays;
            ls.TrendPct = ld.LastTrendPct;
            ls.TrendPrevAvg = ld.LastTrendPrevAvg;
            ls.TrendNowAvg = ld.LastTrendNowAvg;

            ls.IsWarmedUp = ls.HasSpeed || ls.HasBunching || ls.LeftBehind > 0;

            if (includeDetail && hasVehMgr && totalLen > 1f && ld.Legs.Count > 0)
            {
                foreach (KeyValuePair<ushort, VehicleTrackState> vk in _vehicles)
                {
                    VehicleTrackState vst = vk.Value;
                    if (vst.LineId != ld.LineId) continue;
                    if (vst.VehicleId == 0 || vst.VehicleId >= vehBuf.Length) continue;
                    Vehicle v = vehBuf[vst.VehicleId];
                    if ((v.m_flags & Vehicle.Flags.Created) == 0 || (v.m_flags & Vehicle.Flags.Deleted) != 0) continue;

                    VehicleDotSnapshot dot = new VehicleDotSnapshot();
                    dot.VehicleId = vst.VehicleId;
                    dot.Pax = vst.CurrentPax;
                    dot.MaxPax = vst.MaxPax;
                    dot.IsDepotRun = !vst.HasCompletedFirstStop;
                    dot.IsStopped = vst.WasStopped;
                    dot.Position = vst.LastPos;

                    if (vst.HasCompletedFirstStop && vst.LastStopIndex >= 0 && vst.LastStopIndex < ld.Legs.Count)
                    {
                        float legLen = Math.Max(20f, ld.Legs[vst.LastStopIndex].AvgDistanceMeters);
                        float prog = Mathf.Clamp01(vst.LegDistMeters / legLen);
                        float along = _tempLegStarts[vst.LastStopIndex] + prog * legLen;
                        dot.NormalizedLoopPos = Mathf.Clamp01(along / totalLen);
                    }
                    else
                    {
                        dot.NormalizedLoopPos = 0f;
                    }
                    ls.VehicleDots.Add(dot);
                }
            }

            return ls;
        }

        private static void DecayMetricsIfDue(uint tick)
        {
            if (_lastPeakDecayTick == 0u || tick < _lastPeakDecayTick) _lastPeakDecayTick = tick;
            if (_lastDecayTick == 0u || tick < _lastDecayTick) _lastDecayTick = tick;
            if (_lastXferDecayTick == 0u || tick < _lastXferDecayTick) _lastXferDecayTick = tick;

            // Gently relax historical leg peaks toward recent average so fixed spikes don't stay pinned at 100%
            if (tick - _lastPeakDecayTick >= PeakDecayIntervalTicks)
            {
                _lastPeakDecayTick = tick;
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    List<LegStatData> legs = kv.Value.Legs;
                    for (int i = 0; i < legs.Count; i++)
                    {
                        LegStatData lg = legs[i];
                        lg.PeakLoadAll = RelaxPeak(lg.PeakLoadAll, lg.LoadAll);
                        lg.PeakLoadDay = RelaxPeak(lg.PeakLoadDay, lg.LoadDay);
                        lg.PeakLoadNight = RelaxPeak(lg.PeakLoadNight, lg.LoadNight);
                    }
                }
            }

            // Soft-decay fiscal rolling totals (only once safely above the low-sample floor) and bored counts
            if (tick - _lastDecayTick >= FiscalDecayIntervalTicks)
            {
                _lastDecayTick = tick;
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    LineTrackData ld = kv.Value;
                    if (ld.DirectCostCentsAll >= LowSampleFareCostCents * 2.0)
                    {
                        ld.RevCentsDay *= 0.85;
                        ld.RevCentsNight *= 0.85;
                        ld.RevCentsAll = ld.RevCentsDay + ld.RevCentsNight;

                        ld.DirectCostCentsDay *= 0.85;
                        ld.DirectCostCentsNight *= 0.85;
                        ld.DirectCostCentsAll = ld.DirectCostCentsDay + ld.DirectCostCentsNight;

                        ld.FullCostCentsDay *= 0.85;
                        ld.FullCostCentsNight *= 0.85;
                        ld.FullCostCentsAll = ld.FullCostCentsDay + ld.FullCostCentsNight;

                    }

                    List<StopStatData> stops = ld.Stops;
                    for (int i = 0; i < stops.Count; i++)
                    {
                        StopStatData sd = stops[i];
                        sd.BoredDay = (int)Math.Floor(sd.BoredDay * 0.75);
                        sd.BoredNight = (int)Math.Floor(sd.BoredNight * 0.75);
                        sd.BoredAll = sd.BoredDay + sd.BoredNight;
                    }
                }
            }

            // Slow float decay for transfer pairs so low-frequency feeders don't vanish early via Floor(x * 0.85)
            if (tick - _lastXferDecayTick >= XferDecayIntervalTicks)
            {
                _lastXferDecayTick = tick;

                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    List<StopStatData> stops = kv.Value.Stops;
                    for (int i = 0; i < stops.Count; i++)
                    {
                        StopStatData sd = stops[i];
                        _tmpRemoveUShort.Clear();
                        float hubDay = 0f;
                        float hubNight = 0f;
                        foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                        {
                            TransferStatData td = tk.Value;
                            td.Day *= 0.85f;
                            td.Night *= 0.85f;
                            td.All = td.Day + td.Night;
                            if (td.All < 0.5f) _tmpRemoveUShort.Add(tk.Key);
                            else { hubDay += td.Day; hubNight += td.Night; }
                        }
                        for (int r = 0; r < _tmpRemoveUShort.Count; r++)
                        {
                            sd.TransfersToLine.Remove(_tmpRemoveUShort[r]);
                        }
                        sd.HubTransfersDay = hubDay;
                        sd.HubTransfersNight = hubNight;
                        sd.HubTransfersAll = hubDay + hubNight;
                    }
                }
            }
        }

        private static float RelaxPeak(float peak, RollingFloat pool)
        {
            float baseVal = pool.Count > 0 ? pool.Mean() : 0f;
            float next = Mathf.Max(baseVal, peak * 0.92f);
            return next < 0.005f ? 0f : next;
        }

        public static void StageSaveData(byte[] raw)
        {
            object __lk = _lock;
            System.Threading.Monitor.Enter(__lk);
            try
            {
                _stagedSaveData = raw;
                LastSaveBytes = raw != null ? raw.Length : 0;
            }
            finally { System.Threading.Monitor.Exit(__lk); }
        }

        public static void ClearStagedSaveData()
        {
            object __lk = _lock;
            System.Threading.Monitor.Enter(__lk);
            try { _stagedSaveData = null; }
            finally { System.Threading.Monitor.Exit(__lk); }
        }

        private static ushort ClampUShort(int v)
        {
            if (v <= 0) return 0;
            if (v >= 65535) return 65535;
            return (ushort)v;
        }

        private static byte Float01ToByte(float v)
        {
            int iv = Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
            if (iv < 0) return 0;
            if (iv > 255) return 255;
            return (byte)iv;
        }

        private static bool LineHasPersistableData(LineTrackData ld)
        {
            if (ld.BoardingsAll > 0 || ld.CompletedLegsAll > 0 || ld.DirectCostCentsAll > 0.0 || ld.HistoryFilled > 0) return true;
            for (int i = 0; i < ld.Stops.Count; i++)
            {
                StopStatData sd = ld.Stops[i];
                if (sd.HeadwaysAll.Count > 0 || sd.BoredAll > 0 || sd.RecentLeftBehind.Count > 0) return true;
                foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                {
                    if (tk.Value != null && (tk.Value.Day > 0f || tk.Value.Night > 0f)) return true;
                }
            }
            for (int i = 0; i < ld.Legs.Count; i++)
            {
                if (ld.Legs[i].LoadAll.Count > 0 || ld.Legs[i].TravelDistanceAll.Count > 0) return true;
            }
            return false;
        }

        private static void WriteHeadways(System.IO.BinaryWriter bw, RollingFloat rf, int maxKeep)
        {
            rf.CopyTo(_tmpF1);
            int start = Math.Max(0, _tmpF1.Count - maxKeep);
            int cnt = _tmpF1.Count - start;
            if (cnt > 255) { start = _tmpF1.Count - 255; cnt = 255; }
            bw.Write((byte)cnt);
            for (int i = 0; i < cnt; i++)
            {
                float val = Mathf.Clamp(_tmpF1[start + i], 0f, 655.35f);
                bw.Write(ClampUShort(Mathf.RoundToInt(val * 100f)));
            }
        }

        private static bool ReadHeadways(System.IO.BinaryReader br, long chunkEnd, RollingFloat rf)
        {
            if (br.BaseStream.Position + 1 > chunkEnd) return false;
            int cnt = br.ReadByte();
            if (br.BaseStream.Position + cnt * 2 > chunkEnd) return false;
            rf.Clear();
            for (int i = 0; i < cnt; i++)
            {
                float min = br.ReadUInt16() / 100f;
                if (min >= 0.1f && min <= 120f) rf.Add(min);
            }
            return true;
        }

        private static void WriteSpeedPairs(System.IO.BinaryWriter bw, RollingFloat distRf, RollingFloat secRf, int maxKeep)
        {
            distRf.CopyTo(_tmpF1);
            secRf.CopyTo(_tmpF2);
            int n = Math.Min(_tmpF1.Count, _tmpF2.Count);
            int start = Math.Max(0, n - maxKeep);
            int cnt = n - start;
            if (cnt > 255) { start = n - 255; cnt = 255; }
            bw.Write((byte)cnt);
            for (int i = 0; i < cnt; i++)
            {
                bw.Write(ClampUShort(Mathf.RoundToInt(_tmpF1[start + i])));
                bw.Write(ClampUShort(Mathf.RoundToInt(_tmpF2[start + i] * 10f)));
            }
        }

        private static bool ReadSpeedPairs(System.IO.BinaryReader br, long chunkEnd, RollingFloat distRf, RollingFloat secRf)
        {
            if (br.BaseStream.Position + 1 > chunkEnd) return false;
            int cnt = br.ReadByte();
            if (br.BaseStream.Position + cnt * 4 > chunkEnd) return false;
            distRf.Clear();
            secRf.Clear();
            for (int i = 0; i < cnt; i++)
            {
                float m = br.ReadUInt16();
                float s = br.ReadUInt16() / 10f;
                if (m >= 15f && s >= 2f)
                {
                    distRf.Add(m);
                    secRf.Add(s);
                }
            }
            return true;
        }

        private static void WriteLoads(System.IO.BinaryWriter bw, RollingFloat rf, int maxKeep)
        {
            rf.CopyTo(_tmpF1);
            int start = Math.Max(0, _tmpF1.Count - maxKeep);
            int cnt = _tmpF1.Count - start;
            if (cnt > 255) { start = _tmpF1.Count - 255; cnt = 255; }
            bw.Write((byte)cnt);
            for (int i = 0; i < cnt; i++)
            {
                bw.Write(Float01ToByte(_tmpF1[start + i]));
            }
        }

        private static bool ReadLoads(System.IO.BinaryReader br, long chunkEnd, RollingFloat rf)
        {
            if (br.BaseStream.Position + 1 > chunkEnd) return false;
            int cnt = br.ReadByte();
            if (br.BaseStream.Position + cnt > chunkEnd) return false;
            rf.Clear();
            for (int i = 0; i < cnt; i++)
            {
                rf.Add(br.ReadByte() / 255f);
            }
            return true;
        }

        private static void WritePhaseStreaks(System.IO.BinaryWriter bw, PhaseStreaks s)
        {
            bw.Write((byte)Math.Min(255, Math.Max(0, s.Overflow)));
            bw.Write((byte)Math.Min(255, Math.Max(0, s.Crowded)));
            bw.Write((byte)Math.Min(255, Math.Max(0, s.Bunching)));
            bw.Write((byte)Math.Min(255, Math.Max(0, s.Slow)));
            bw.Write((byte)Math.Min(255, Math.Max(0, s.Headway)));
        }

        private static PhaseStreaks ReadPhaseStreaks(System.IO.BinaryReader br)
        {
            PhaseStreaks s;
            s.Overflow = br.ReadByte();
            s.Crowded = br.ReadByte();
            s.Bunching = br.ReadByte();
            s.Slow = br.ReadByte();
            s.Headway = br.ReadByte();
            return s;
        }

        public static byte[] SerializeSaveData()
        {
            if (!Loader.InGame || !Singleton<SimulationManager>.exists) return null;
            SimulationManager sm = Singleton<SimulationManager>.instance;
            uint nowTick = sm.m_currentTickIndex;
            DateTime nowGt = sm.m_currentGameTime;
            uint maxLbTicks = (uint)(Settings.LeftBehindWindowSimSeconds * Settings.TicksPerSimSecond);

            object __lk = _lock;
            System.Threading.Monitor.Enter(__lk);
            try
            {
                List<LineTrackData> toSave = new List<LineTrackData>();
                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    LineTrackData ld = kv.Value;
                    if (ld.Stops.Count > 256)
                    {
                        WarnLongStopLineOnce(ld.LineId, ld.Name);
                        continue;
                    }
                    if (ld.Stops.Count < 2 || ld.Legs.Count != ld.Stops.Count) continue;
                    if (!LineHasPersistableData(ld)) continue;
                    toSave.Add(ld);
                }
                // City history remains valid even when the last line has been removed.

                using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                using (System.IO.BinaryWriter bw = new System.IO.BinaryWriter(ms))
                using (System.IO.MemoryStream lineMs = new System.IO.MemoryStream())
                using (System.IO.BinaryWriter lw = new System.IO.BinaryWriter(lineMs))
                {
                    bw.Write(SaveMagic);
                    bw.Write(SaveFormatVersion);
                    bw.Write(nowTick);
                    bw.Write(nowGt.Ticks);
                    bw.Write(_dayCounter);
                    byte nightFlags = (byte)((_hasLastIsNight ? 1 : 0) | (_lastIsNight ? 2 : 0));
                    bw.Write(nightFlags);
                    bw.Write((_lastDecayTick != 0u && nowTick >= _lastDecayTick) ? (nowTick - _lastDecayTick) : 0u);
                    bw.Write((_lastPeakDecayTick != 0u && nowTick >= _lastPeakDecayTick) ? (nowTick - _lastPeakDecayTick) : 0u);
                    bw.Write((_lastXferDecayTick != 0u && nowTick >= _lastXferDecayTick) ? (nowTick - _lastXferDecayTick) : 0u);
                    bw.Write((ushort)Math.Min(toSave.Count, 65535));

                    int writtenLines = Math.Min(toSave.Count, 65535);
                    for (int li = 0; li < writtenLines; li++)
                    {
                        LineTrackData ld = toSave[li];
                        lineMs.SetLength(0);

                        lw.Write(ld.LineId);
                        lw.Write(ld.TopologyHash);
                        lw.Write((int)ld.SubService);
                        lw.Write((ushort)ld.Stops.Count);
                        lw.Write(ld.StopNodes[0]);
                        lw.Write(ld.StopNodes[ld.StopNodes.Count - 1]);

                        lw.Write(ld.RevCentsDay);
                        lw.Write(ld.RevCentsNight);
                        lw.Write(ld.DirectCostCentsDay);
                        lw.Write(ld.DirectCostCentsNight);
                        lw.Write(ld.FullCostCentsDay);
                        lw.Write(ld.FullCostCentsNight);
                        lw.Write(ld.BoardingsDay);
                        lw.Write(ld.BoardingsNight);
                        lw.Write(ld.CompletedLegsDay);
                        lw.Write(ld.CompletedLegsNight);

                        lw.Write(ld.CurrentDayDayBoardings);
                        lw.Write(ld.CurrentDayNightBoardings);

                        int filled = Math.Min(ld.HistoryFilled, ld.History.Length);
                        lw.Write((byte)filled);
                        int hStart = (ld.HistoryHead - filled + ld.History.Length) % ld.History.Length;
                        for (int h = 0; h < filled; h++)
                        {
                            DayBucket b = ld.History[(hStart + h) % ld.History.Length];
                            lw.Write(b.DayBoardings);
                            lw.Write(b.NightBoardings);
                        }

                        lw.Write((byte)Math.Min(255, Math.Max(0, ld.ConsecutiveSurgeDays)));
                        lw.Write((byte)Math.Min(255, Math.Max(0, ld.ConsecutiveDropDays)));
                        lw.Write(ld.LastTrendPct);
                        lw.Write(ld.LastTrendPrevAvg);
                        lw.Write(ld.LastTrendNowAvg);

                        WritePhaseStreaks(lw, ld.StreaksAll);
                        WritePhaseStreaks(lw, ld.StreaksDay);
                        WritePhaseStreaks(lw, ld.StreaksNight);

                        for (int s = 0; s < ld.Stops.Count; s++)
                        {
                            StopStatData sd = ld.Stops[s];
                            lw.Write(sd.StopNodeId);
                            lw.Write(ClampUShort(sd.BoredDay));
                            lw.Write(ClampUShort(sd.BoredNight));
                            WriteHeadways(lw, sd.HeadwaysAll, 8);
                            WriteHeadways(lw, sd.HeadwaysDay, 8);
                            WriteHeadways(lw, sd.HeadwaysNight, 8);

                            _tmpLeftBehindEvents.Clear();
                            foreach (LeftBehindEvent ev in sd.RecentLeftBehind)
                            {
                                if (nowTick >= ev.Tick && nowTick - ev.Tick <= maxLbTicks) _tmpLeftBehindEvents.Add(ev);
                            }
                            int lbStart = Math.Max(0, _tmpLeftBehindEvents.Count - 255);
                            int lbCnt = _tmpLeftBehindEvents.Count - lbStart;
                            lw.Write((byte)lbCnt);
                            for (int e = 0; e < lbCnt; e++)
                            {
                                LeftBehindEvent ev = _tmpLeftBehindEvents[lbStart + e];
                                uint ageSec = (nowTick - ev.Tick) / (uint)Settings.TicksPerSimSecond;
                                lw.Write(ClampUShort((int)ageSec));
                                lw.Write((byte)(ev.IsNight ? 1 : 0));
                            }

                            int xferCnt = 0;
                            foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                            {
                                float xDay = tk.Value != null ? tk.Value.Day : 0f;
                                float xNight = tk.Value != null ? tk.Value.Night : 0f;
                                if ((!float.IsNaN(xDay) && !float.IsInfinity(xDay) && xDay > 0f) ||
                                    (!float.IsNaN(xNight) && !float.IsInfinity(xNight) && xNight > 0f)) xferCnt++;
                            }
                            int xferLimit = Math.Min(xferCnt, 65535);
                            lw.Write((ushort)xferLimit);
                            int xferW = 0;
                            foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                            {
                                if (xferW >= xferLimit) break;
                                float xDay = tk.Value != null ? tk.Value.Day : 0f;
                                float xNight = tk.Value != null ? tk.Value.Night : 0f;
                                if (float.IsNaN(xDay) || float.IsInfinity(xDay) || xDay < 0f) xDay = 0f;
                                if (float.IsNaN(xNight) || float.IsInfinity(xNight) || xNight < 0f) xNight = 0f;
                                if (xDay <= 0f && xNight <= 0f) continue;
                                lw.Write(tk.Key);
                                lw.Write(xDay);
                                lw.Write(xNight);
                                xferW++;
                            }
                        }

                        for (int g = 0; g < ld.Legs.Count; g++)
                        {
                            LegStatData lg = ld.Legs[g];
                            lw.Write(lg.AvgDistanceMeters);
                            lw.Write(ClampUShort(lg.DistanceSamples));
                            lw.Write(Float01ToByte(lg.PeakLoadAll));
                            lw.Write(Float01ToByte(lg.PeakLoadDay));
                            lw.Write(Float01ToByte(lg.PeakLoadNight));
                            WriteSpeedPairs(lw, lg.TravelDistanceAll, lg.TravelSecondsAll, 8);
                            WriteSpeedPairs(lw, lg.TravelDistanceDay, lg.TravelSecondsDay, 6);
                            WriteSpeedPairs(lw, lg.TravelDistanceNight, lg.TravelSecondsNight, 6);
                            WriteLoads(lw, lg.LoadAll, 8);
                            WriteLoads(lw, lg.LoadDay, 6);
                            WriteLoads(lw, lg.LoadNight, 6);
                        }

                        lw.Flush();
                        int chunkLen = (int)lineMs.Length;
                        bw.Write(chunkLen);
                        bw.Write(lineMs.GetBuffer(), 0, chunkLen);
                    }

                    _city.Write(bw);
                    if (ms.Length > MaxSaveBytes) throw new InvalidDataException("Stats exceed save limit");
                    bw.Flush();
                    return ms.ToArray();
                }
            }
            finally
            {
                System.Threading.Monitor.Exit(__lk);
            }
        }

        public static int ApplyStagedSaveData()
        {
            byte[] data;
            object __lk0 = _lock;
            System.Threading.Monitor.Enter(__lk0);
            try { data = _stagedSaveData; _stagedSaveData = null; }
            finally { System.Threading.Monitor.Exit(__lk0); }

            if (data == null || data.Length < 37 || data.Length > MaxSaveBytes) return 0;
            if (!Singleton<TransportManager>.exists || !Singleton<NetManager>.exists || !Singleton<SimulationManager>.exists) return 0;

            TransportManager tm = Singleton<TransportManager>.instance;
            NetManager nm = Singleton<NetManager>.instance;
            SimulationManager sm = Singleton<SimulationManager>.instance;
            TransportLine[] lineBuf = tm.m_lines.m_buffer;
            NetNode[] nodeBuf = nm.m_nodes.m_buffer;
            uint nowTick = sm.m_currentTickIndex;
            DateTime nowGt = sm.m_currentGameTime;
            uint maxLbSec = (uint)Settings.LeftBehindWindowSimSeconds;

            int restoredCount = 0;
            bool parseCompleted = false;
            CityStatsData newCity = new CityStatsData();
            int newDayCounter = 0;
            bool newHasLastIsNight = false;
            bool newLastIsNight = false;
            uint newLastDecayTick = nowTick;
            uint newLastPeakDecayTick = nowTick;
            uint newLastXferDecayTick = nowTick;
            Dictionary<ushort, LineTrackData> newLines = new Dictionary<ushort, LineTrackData>();
            HashSet<ushort> newRestoredIds = new HashSet<ushort>();
            List<ushort> removeKeys = new List<ushort>();

            try
            {
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream(data))
                using (System.IO.BinaryReader br = new System.IO.BinaryReader(ms))
                {
                    uint magic = br.ReadUInt32();
                    ushort ver = br.ReadUInt16();
                    if (magic != SaveMagic || ver < 1 || ver > SaveFormatVersion) return 0;
                    if (ver < SaveFormatVersion)
                    {
                        Debug.Log("[TransportStatisticsPlus] Migrating saved stats from format v" + ver + " to v" + SaveFormatVersion + ".");
                    }

                    uint savedTick = br.ReadUInt32();
                    long savedGameTicks = br.ReadInt64();
                    int dayCounter = br.ReadInt32();
                    byte nightFlags = br.ReadByte();
                    uint decayAge = br.ReadUInt32();
                    uint peakDecayAge = br.ReadUInt32();
                    uint xferDecayAge = br.ReadUInt32();
                    int lineCount = br.ReadUInt16();

                    bool clockOk = true;
                    if (savedGameTicks >= DateTime.MinValue.Ticks && savedGameTicks <= DateTime.MaxValue.Ticks)
                    {
                        DateTime savedGt = new DateTime(savedGameTicks);
                        if (Math.Abs((nowGt - savedGt).TotalDays) > 3.0) clockOk = false;
                    }
                    else clockOk = false;
                    if (nowTick < savedTick || nowTick - savedTick > 36000u) clockOk = false;

                    newDayCounter = Math.Max(0, dayCounter);
                    newHasLastIsNight = (nightFlags & 1) != 0;
                    newLastIsNight = (nightFlags & 2) != 0;
                    newLastDecayTick = (clockOk && nowTick >= decayAge) ? (nowTick - decayAge) : nowTick;
                    newLastPeakDecayTick = (clockOk && nowTick >= peakDecayAge) ? (nowTick - peakDecayAge) : nowTick;
                    newLastXferDecayTick = (clockOk && nowTick >= xferDecayAge) ? (nowTick - xferDecayAge) : nowTick;

                    for (int li = 0; li < lineCount; li++)
                    {
                        // A missing chunk header or an out-of-bounds length makes the whole
                        // stream incomplete. Do not commit the valid prefix of a truncated save.
                        if (ms.Position > ms.Length - 4L)
                        {
                            throw new System.IO.InvalidDataException("Saved stats ended before line chunk " + li + " header.");
                        }

                        int chunkLen = br.ReadInt32();
                        if (chunkLen < 0 || (long)chunkLen > ms.Length - ms.Position)
                        {
                            throw new System.IO.InvalidDataException("Saved stats contain an invalid length for line chunk " + li + ".");
                        }
                        long chunkEnd = ms.Position + chunkLen;

                        if (chunkLen < 18) { ms.Position = chunkEnd; continue; }

                        ushort lineId = br.ReadUInt16();
                        int topoHash = br.ReadInt32();
                        int subInt = br.ReadInt32();
                        int stopCount = br.ReadUInt16();
                        ushort firstNode = br.ReadUInt16();
                        ushort lastNode = br.ReadUInt16();

                        if (lineId == 0 || lineId >= lineBuf.Length || stopCount < 2 || stopCount > 256)
                        {
                            ms.Position = chunkEnd;
                            continue;
                        }

                        TransportLine tl = lineBuf[lineId];
                        if ((tl.m_flags & TransportLine.Flags.Created) == 0 ||
                            (tl.m_flags & TransportLine.Flags.Temporary) != 0 ||
                            (tl.m_flags & TransportLine.Flags.Complete) == 0)
                        {
                            ms.Position = chunkEnd;
                            continue;
                        }

                        TransportInfo ti = tl.Info;
                        if (ti == null || ti.m_class == null ||
                            ti.m_class.m_service != ItemClass.Service.PublicTransport ||
                            (int)ti.m_class.m_subService != subInt)
                        {
                            ms.Position = chunkEnd;
                            continue;
                        }

                        int curStops;
                        ushort curFirst, curLast;
                        bool exceedsStopLimit;
                        int curHash = ComputeTopologySignature(tl.m_stops, nodeBuf, out curStops, out curFirst, out curLast, out exceedsStopLimit);
                        if (exceedsStopLimit) WarnLongStopLineOnce(lineId, tm.GetLineName(lineId));
                        if (curHash != topoHash || curStops != stopCount || curFirst != firstNode || curLast != lastNode)
                        {
                            ms.Position = chunkEnd;
                            continue;
                        }

                        LineTrackData ld = new LineTrackData();
                        ld.LineId = lineId;
                        ld.Name = tm.GetLineName(lineId);
                        ld.Color = tm.GetLineColor(lineId);
                        ld.SubService = ti.m_class.m_subService;
                        ld.ModeName = FormatSubService(ld.SubService);
                        ld.IsRail = IsRailMode(ld.SubService);
                        ld.TicketPriceCents = Math.Max(0, ti.m_ticketPrice);
                        ld.RawVehicleMaint = Math.Max(0, ti.m_maintenanceCostPerVehicle);
                        PopulateLineTopology(ld, tl.m_stops, curHash, nodeBuf);

                        if (ms.Position + 80 > chunkEnd) { ms.Position = chunkEnd; continue; }

                        ld.RevCentsDay = Math.Max(0.0, br.ReadDouble());
                        ld.RevCentsNight = Math.Max(0.0, br.ReadDouble());
                        ld.RevCentsAll = ld.RevCentsDay + ld.RevCentsNight;

                        ld.DirectCostCentsDay = Math.Max(0.0, br.ReadDouble());
                        ld.DirectCostCentsNight = Math.Max(0.0, br.ReadDouble());
                        ld.DirectCostCentsAll = ld.DirectCostCentsDay + ld.DirectCostCentsNight;

                        ld.FullCostCentsDay = Math.Max(0.0, br.ReadDouble());
                        ld.FullCostCentsNight = Math.Max(0.0, br.ReadDouble());
                        ld.FullCostCentsAll = ld.FullCostCentsDay + ld.FullCostCentsNight;

                        ld.BoardingsDay = Math.Max(0, br.ReadInt32());
                        ld.BoardingsNight = Math.Max(0, br.ReadInt32());
                        ld.BoardingsAll = ld.BoardingsDay + ld.BoardingsNight;

                        ld.CompletedLegsDay = Math.Max(0, br.ReadInt32());
                        ld.CompletedLegsNight = Math.Max(0, br.ReadInt32());
                        ld.CompletedLegsAll = ld.CompletedLegsDay + ld.CompletedLegsNight;

                        ld.CurrentDayDayBoardings = Math.Max(0, br.ReadInt32());
                        ld.CurrentDayNightBoardings = Math.Max(0, br.ReadInt32());
                        ld.CurrentDayBoardings = ld.CurrentDayDayBoardings + ld.CurrentDayNightBoardings;

                        if (ms.Position + 1 > chunkEnd) { ms.Position = chunkEnd; continue; }
                        int filled = br.ReadByte();
                        if (ms.Position + filled * 8 > chunkEnd) { ms.Position = chunkEnd; continue; }
                        ld.HistoryHead = 0;
                        ld.HistoryFilled = 0;
                        int keepFrom = Math.Max(0, filled - ld.History.Length);
                        for (int h = 0; h < filled; h++)
                        {
                            int db = Math.Max(0, br.ReadInt32());
                            int nb = Math.Max(0, br.ReadInt32());
                            if (h >= keepFrom)
                            {
                                DayBucket b;
                                b.DayBoardings = db;
                                b.NightBoardings = nb;
                                b.Boardings = db + nb;
                                b.Valid = true;
                                ld.History[ld.HistoryHead] = b;
                                ld.HistoryHead = (ld.HistoryHead + 1) % ld.History.Length;
                                ld.HistoryFilled++;
                            }
                        }

                        int streakBytes = ver >= 2 ? 15 : 5;
                        if (ms.Position + 14 + streakBytes > chunkEnd) { ms.Position = chunkEnd; continue; }
                        ld.ConsecutiveSurgeDays = br.ReadByte();
                        ld.ConsecutiveDropDays = br.ReadByte();
                        ld.LastTrendPct = br.ReadSingle();
                        ld.LastTrendPrevAvg = br.ReadSingle();
                        ld.LastTrendNowAvg = br.ReadSingle();
                        ld.StreaksAll = ReadPhaseStreaks(br);
                        if (ver >= 2)
                        {
                            ld.StreaksDay = ReadPhaseStreaks(br);
                            ld.StreaksNight = ReadPhaseStreaks(br);
                        }
                        else
                        {
                            ld.StreaksDay.Reset();
                            ld.StreaksNight.Reset();
                        }

                        bool lineOk = true;
                        for (int s = 0; s < ld.Stops.Count; s++)
                        {
                            if (ms.Position + 6 > chunkEnd) { lineOk = false; break; }
                            StopStatData sd = ld.Stops[s];
                            ushort sNode = br.ReadUInt16();
                            if (sNode != sd.StopNodeId) { lineOk = false; break; }
                            sd.BoredDay = br.ReadUInt16();
                            sd.BoredNight = br.ReadUInt16();
                            sd.BoredAll = sd.BoredDay + sd.BoredNight;
                            if (!ReadHeadways(br, chunkEnd, sd.HeadwaysAll) ||
                                !ReadHeadways(br, chunkEnd, sd.HeadwaysDay) ||
                                !ReadHeadways(br, chunkEnd, sd.HeadwaysNight))
                            {
                                lineOk = false;
                                break;
                            }

                            if (ms.Position + 1 > chunkEnd) { lineOk = false; break; }
                            int lbCnt = br.ReadByte();
                            if (ms.Position + lbCnt * 3 > chunkEnd) { lineOk = false; break; }
                            sd.RecentLeftBehind.Clear();
                            sd.LeftBehindDay = 0;
                            sd.LeftBehindNight = 0;
                            sd.LeftBehindAll = 0;
                            for (int e = 0; e < lbCnt; e++)
                            {
                                uint ageSec = br.ReadUInt16();
                                bool isNightEv = br.ReadByte() != 0;
                                if (!clockOk || ageSec > maxLbSec) continue;
                                uint ageTicks = ageSec * (uint)Settings.TicksPerSimSecond;
                                if (nowTick < ageTicks) continue;
                                sd.RecentLeftBehind.Enqueue(new LeftBehindEvent(nowTick - ageTicks, isNightEv));
                                sd.LeftBehindAll++;
                                if (isNightEv) sd.LeftBehindNight++;
                                else sd.LeftBehindDay++;
                            }

                            if (ms.Position + 2 > chunkEnd) { lineOk = false; break; }
                            int xferCnt = br.ReadUInt16();
                            int xferRecordBytes = ver >= 3 ? 10 : 6;
                            if (ms.Position + xferCnt * xferRecordBytes > chunkEnd) { lineOk = false; break; }
                            for (int x = 0; x < xferCnt; x++)
                            {
                                ushort toLine = br.ReadUInt16();
                                float xDay = ver >= 3 ? br.ReadSingle() : br.ReadUInt16();
                                float xNight = ver >= 3 ? br.ReadSingle() : br.ReadUInt16();
                                if (float.IsNaN(xDay) || float.IsInfinity(xDay) ||
                                    float.IsNaN(xNight) || float.IsInfinity(xNight)) continue;
                                xDay = Math.Max(0f, xDay);
                                xNight = Math.Max(0f, xNight);
                                if (toLine == 0 || toLine == lineId || (xDay <= 0f && xNight <= 0f)) continue;
                                TransferStatData td = new TransferStatData();
                                td.Day = xDay;
                                td.Night = xNight;
                                td.All = xDay + xNight;
                                sd.TransfersToLine[toLine] = td;
                            }
                        }

                        if (lineOk)
                        {
                            for (int g = 0; g < ld.Legs.Count; g++)
                            {
                                if (ms.Position + 9 > chunkEnd) { lineOk = false; break; }
                                LegStatData lg = ld.Legs[g];
                                float avgDist = br.ReadSingle();
                                int dSamples = br.ReadUInt16();
                                if (avgDist >= 15f && avgDist <= 65000f) lg.AvgDistanceMeters = avgDist;
                                lg.DistanceSamples = dSamples;
                                lg.PeakLoadAll = br.ReadByte() / 255f;
                                lg.PeakLoadDay = br.ReadByte() / 255f;
                                lg.PeakLoadNight = br.ReadByte() / 255f;

                                if (!ReadSpeedPairs(br, chunkEnd, lg.TravelDistanceAll, lg.TravelSecondsAll) ||
                                    !ReadSpeedPairs(br, chunkEnd, lg.TravelDistanceDay, lg.TravelSecondsDay) ||
                                    !ReadSpeedPairs(br, chunkEnd, lg.TravelDistanceNight, lg.TravelSecondsNight) ||
                                    !ReadLoads(br, chunkEnd, lg.LoadAll) ||
                                    !ReadLoads(br, chunkEnd, lg.LoadDay) ||
                                    !ReadLoads(br, chunkEnd, lg.LoadNight))
                                {
                                    lineOk = false;
                                    break;
                                }
                            }
                        }

                        ms.Position = chunkEnd;
                        if (lineOk)
                        {
                            newLines[lineId] = ld;
                            newRestoredIds.Add(lineId);
                            restoredCount++;
                        }
                    }

                    // Format v2 always writes the now-unused transfer footer. Format v3 omits it.
                    // Keep the v1/v2 readers so existing cities continue to migrate cleanly.
                    if (ver == 2)
                    {
                        if (ms.Position > ms.Length - 2L)
                        {
                            throw new System.IO.InvalidDataException("Saved stats are missing the transfer footer.");
                        }

                        int pairCnt = br.ReadUInt16();
                        if (pairCnt > MaxSavedTransfers)
                        {
                            throw new System.IO.InvalidDataException("Saved stats transfer footer exceeds the supported pair limit.");
                        }

                        long footerBytes = (long)pairCnt * 8L;
                        if (footerBytes > ms.Length - ms.Position)
                        {
                            throw new System.IO.InvalidDataException("Saved stats transfer footer is truncated.");
                        }
                        ms.Position += footerBytes;

                        if (ms.Position != ms.Length)
                        {
                            throw new System.IO.InvalidDataException("Saved stats contain unexpected trailing data.");
                        }
                    }
                    else if (ver == 1 && ms.Position <= ms.Length - 2L)
                    {
                        // Preserve the permissive v1 migration path while still rejecting a
                        // footer whose declared records extend beyond the available data.
                        int pairCnt = br.ReadUInt16();
                        long footerBytes = (long)pairCnt * 8L;
                        if (footerBytes > ms.Length - ms.Position)
                        {
                            throw new System.IO.InvalidDataException("Legacy saved stats transfer footer is truncated.");
                        }
                        ms.Position += footerBytes;
                    }
                    if (ver == 4) newCity = CityStatsData.Read(br);
                    if (ver >= 3 && ms.Position != ms.Length)
                    {
                        throw new System.IO.InvalidDataException("Transport saved stats contain unexpected trailing data.");
                    }

                    // Drop outgoing stop transfers pointing to lines that weren't restored & recompute totals
                    foreach (KeyValuePair<ushort, LineTrackData> kv in newLines)
                    {
                        List<StopStatData> stops = kv.Value.Stops;
                        for (int s = 0; s < stops.Count; s++)
                        {
                            StopStatData sd = stops[s];
                            removeKeys.Clear();
                            float hubDay = 0f;
                            float hubNight = 0f;
                            foreach (KeyValuePair<ushort, TransferStatData> tk in sd.TransfersToLine)
                            {
                                if (!newRestoredIds.Contains(tk.Key)) removeKeys.Add(tk.Key);
                                else { hubDay += tk.Value.Day; hubNight += tk.Value.Night; }
                            }
                            for (int r = 0; r < removeKeys.Count; r++)
                            {
                                sd.TransfersToLine.Remove(removeKeys[r]);
                            }
                            sd.HubTransfersDay = hubDay;
                            sd.HubTransfersNight = hubNight;
                            sd.HubTransfersAll = hubDay + hubNight;
                        }
                    }

                    parseCompleted = true;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TransportStatisticsPlus] Corrupt or incompatible saved stats skipped: " + ex.Message);
            }

            if (!parseCompleted)
            {
                return 0;
            }

            object __lk = _lock;
            System.Threading.Monitor.Enter(__lk);
            try
            {
                _city = newCity;
                _dayCounter = newDayCounter;
                _lastGameTime = nowGt;
                _lastDayOfYear = nowGt.DayOfYear;
                _hasLastIsNight = newHasLastIsNight;
                _lastIsNight = newLastIsNight;
                _lastDecayTick = newLastDecayTick;
                _lastPeakDecayTick = newLastPeakDecayTick;
                _lastXferDecayTick = newLastXferDecayTick;
                _lines = newLines;
                ClearStopGrid();
                _stopGridDirty = true;
                _infraLinksDirty = true;
                LastRestoredLineCount = restoredCount;
            }
            finally
            {
                System.Threading.Monitor.Exit(__lk);
            }

            return restoredCount;
        }

        public static LineSnapshot BuildLineSnapshot(ushort lineId, TimeFilter filter, out int dayIndex)
        {
            dayIndex = 0;
            bool hasVehMgr = Singleton<VehicleManager>.exists;
            Vehicle[] vehBuf = hasVehMgr ? Singleton<VehicleManager>.instance.m_vehicles.m_buffer : null;
            LineSnapshot result = null;

            { object __lk = _lock; System.Threading.Monitor.Enter(__lk); try {
                dayIndex = _dayCounter;
                LineTrackData ld;
                if (_lines.TryGetValue(lineId, out ld))
                {
                    result = BuildLineSnapshotLocked(ld, filter, hasVehMgr, vehBuf, true, null);
                }
            } finally { System.Threading.Monitor.Exit(__lk); } }

            return result;
        }

        public static FullSnapshot BuildSnapshot(TimeFilter filter)
        {
            FullSnapshot snap = new FullSnapshot();
            bool hasVehMgr = Singleton<VehicleManager>.exists;
            Vehicle[] vehBuf = hasVehMgr ? Singleton<VehicleManager>.instance.m_vehicles.m_buffer : null;

            { object __lk = _lock; System.Threading.Monitor.Enter(__lk); try {
                snap.CurrentDayIndex = _dayCounter;
                snap.Filter = filter;

                foreach (KeyValuePair<ushort, LineTrackData> kv in _lines)
                {
                    snap.Lines.Add(BuildLineSnapshotLocked(kv.Value, filter, hasVehMgr, vehBuf, false, snap.StopPain));
                }

                snap.Lines.Sort(delegate(LineSnapshot a, LineSnapshot b)
                {
                    return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                });

                AggregateTransfersLocked(_tempTransferTotals, null);
                foreach (KeyValuePair<LinePairKey, TransferTotals> kv in _tempTransferTotals)
                {
                    LineTrackData fLine;
                    LineTrackData tLine;
                    if (!_lines.TryGetValue(kv.Key.FromLine, out fLine)) continue;
                    if (!_lines.TryGetValue(kv.Key.ToLine, out tLine)) continue;

                    float rawCount = filter == TimeFilter.Day ? kv.Value.Day : (filter == TimeFilter.Night ? kv.Value.Night : (kv.Value.Day + kv.Value.Night));
                    int count = RoundTransfer(rawCount);
                    if (count <= 0) continue;

                    TransferSnapshot ts = new TransferSnapshot();
                    ts.FromLineId = kv.Key.FromLine;
                    ts.ToLineId = kv.Key.ToLine;
                    ts.FromName = fLine.Name;
                    ts.ToName = tLine.Name;
                    ts.Count = count;
                    snap.TopTransfers.Add(ts);
                }
                snap.TopTransfers.Sort(delegate(TransferSnapshot a, TransferSnapshot b)
                {
                    return b.Count.CompareTo(a.Count);
                });
                if (snap.TopTransfers.Count > 25) snap.TopTransfers.RemoveRange(25, snap.TopTransfers.Count - 25);

                snap.StopPain.Sort(delegate(StopPainSnapshot a, StopPainSnapshot b)
                {
                    return b.PainScore.CompareTo(a.PainScore);
                });
                if (snap.StopPain.Count > 30) snap.StopPain.RemoveRange(30, snap.StopPain.Count - 30);
            } finally { System.Threading.Monitor.Exit(__lk); } }

            return snap;
        }
    }

    // =========================================================================
    // 8. MAYOR'S VIEW — TONE-MATCHED, NON-REPETITIVE BRIEFING ENGINE
    // =========================================================================
    public class MayorNote
    {
        public ushort LineId;
        public int Severity; // 0=Positive/Info, 1=Advisor, 2=Irritated, 3=Angry
        public string BadgeText;
        public Color BadgeColor;
        public string Quote;
        public string Tooltip;
    }

    public static class QuoteEngine
    {
        // Keep priority order, then stop evaluating this line after its second note.
        private static bool RecordIssue(List<MayorNote> notes, ref MayorNote primary, MayorNote next)
        {
            if (primary == null)
            {
                primary = next;
                notes.Add(next);
                return false;
            }
            primary.Tooltip += "\n" + Loc.F("tip_note_also", next.BadgeText, next.Tooltip);
            return true;
        }

        public static List<MayorNote> GenerateNotes(FullSnapshot snap)
        {
            List<MayorNote> notes = new List<MayorNote>();
            PresetThresholds thr = PresetThresholds.Get(Settings.Preset);

            for (int i = 0; i < snap.Lines.Count; i++)
            {
                LineSnapshot ls = snap.Lines[i];
                if (!ls.IsWarmedUp) continue;

                MayorNote primary = null;
                int seedBase = (ls.LineId * 73856093) ^ (snap.CurrentDayIndex * 19349663);

                // 1) Left behind
                if (ls.LeftBehind >= 3 && (ls.StreakOverflow >= 2 || ls.LeftBehind >= 5))
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 3;
                    n.BadgeText = Loc.T("badge_full");
                    n.BadgeColor = new Color32(224, 78, 72, 255);
                    string stopName = string.IsNullOrEmpty(ls.WorstPainStopLabel) ? Loc.T("fallback_busiest_stop") : ls.WorstPainStopLabel;
                    n.Quote = Pick(Strings.LeftBehindLines, seedBase + 11)
                        .Replace("{line}", ls.Name)
                        .Replace("{stop}", stopName);
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_full"),
                        ls.LeftBehind, ls.BoredTotal, ls.Name, ls.StreakOverflow);
                    if (RecordIssue(notes, ref primary, n)) continue;
                }

                // 2) Sustained crowding
                if (ls.HasPeakLoad && ls.PeakLoad >= thr.PeakLoadWarn && ls.PeakLegLoadSamples >= 3 && ls.StreakCrowded >= 3)
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 3;
                    n.BadgeText = Loc.T("badge_packed");
                    n.BadgeColor = new Color32(224, 118, 56, 255);
                    string legLabel = string.IsNullOrEmpty(ls.PeakLegLabel) ? Loc.T("fallback_peak_stretch") : ls.PeakLegLabel;
                    n.Quote = Pick(Strings.CrowdLines, seedBase + 23)
                        .Replace("{line}", ls.Name)
                        .Replace("{leg}", legLabel)
                        .Replace("{load}", Mathf.RoundToInt(ls.PeakLoad * 100f).ToString());
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_packed"),
                        ls.PeakLoad * 100f, thr.PeakLoadWarn * 100f, ls.PeakLegLoadSamples, ls.StreakCrowded);
                    if (RecordIssue(notes, ref primary, n)) continue;
                }

                // 3) Bunching
                if (ls.ActiveVehicles >= 2 && ls.HasBunching && ls.BunchingCV > thr.MaxBunchingCV && ls.TotalHeadwayGaps >= 8 && ls.StreakBunching >= 3)
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 2;
                    n.BadgeText = Loc.T("badge_bunching");
                    n.BadgeColor = new Color32(235, 185, 58, 255);
                    string stopName = string.IsNullOrEmpty(ls.WorstBunchingStopLabel) ? Loc.T("fallback_mid_route") : ls.WorstBunchingStopLabel;
                    n.Quote = Pick(Strings.BunchLines, seedBase + 37)
                        .Replace("{line}", ls.Name)
                        .Replace("{stop}", stopName)
                        .Replace("{cv}", ls.BunchingCV.ToString("F2"));
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_bunching"),
                        ls.BunchingCV, stopName, thr.MaxBunchingCV, ls.StreakBunching);
                    if (RecordIssue(notes, ref primary, n)) continue;
                }

                // 4) Slow corridor
                float minSpd = ls.IsRail ? thr.MinRailSpeedKmh : thr.MinRoadSpeedKmh;
                if (ls.HasSpeed && ls.CompletedLegs >= 6 && ls.AvgSpeedKmh < minSpd && ls.StreakSlow >= 3)
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 2;
                    n.BadgeText = Loc.T("badge_slow");
                    n.BadgeColor = new Color32(215, 150, 75, 255);
                    n.Quote = Pick(Strings.SlowLines, seedBase + 41)
                        .Replace("{line}", ls.Name)
                        .Replace("{spd}", Strings.FormatSpeed(ls.AvgSpeedKmh));
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_slow"),
                        Strings.FormatSpeed(ls.AvgSpeedKmh), Strings.FormatSpeed(minSpd), ls.StreakSlow);
                    if (RecordIssue(notes, ref primary, n)) continue;
                }

                // 5) Long headway
                if (ls.HasHeadway && ls.TotalHeadwayGaps >= 6 && ls.AvgHeadwayMin > thr.MaxHeadwayMin && ls.StreakHeadway >= 3)
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 2;
                    n.BadgeText = Loc.T("badge_long_wait");
                    n.BadgeColor = new Color32(190, 165, 95, 255);
                    string stopName = string.IsNullOrEmpty(ls.FirstStopLabel) ? Loc.T("fallback_its_stops") : ls.FirstStopLabel;
                    n.Quote = Pick(Strings.HeadwayLines, seedBase + 53)
                        .Replace("{line}", ls.Name)
                        .Replace("{stop}", stopName)
                        .Replace("{hw}", ls.AvgHeadwayMin.ToString("F1"));
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_long_wait"),
                        ls.AvgHeadwayMin, thr.MaxHeadwayMin, ls.StreakHeadway);
                    if (RecordIssue(notes, ref primary, n)) continue;
                }

                // 6) Multi-day ridership trends (calendar-day totals only apply under Time: All)
                if (snap.Filter == TimeFilter.All)
                {
                    if (ls.ConsecutiveSurgeDays >= 2)
                    {
                        MayorNote n = new MayorNote();
                        n.LineId = ls.LineId;
                        n.Severity = 1;
                        n.BadgeText = Loc.T("badge_up");
                        n.BadgeColor = new Color32(90, 185, 224, 255);
                        n.Quote = Pick(Strings.SurgeLines, seedBase + 67)
                            .Replace("{line}", ls.Name)
                            .Replace("{pct}", Mathf.RoundToInt(Mathf.Abs(ls.TrendPct)).ToString())
                            .Replace("{prev}", Mathf.RoundToInt(ls.TrendPrevAvg).ToString())
                            .Replace("{now}", Mathf.RoundToInt(ls.TrendNowAvg).ToString());
                        n.Tooltip = string.Format(
                            Loc.T("tip_note_up"),
                            ls.TrendPct, ls.ConsecutiveSurgeDays);
                        if (RecordIssue(notes, ref primary, n)) continue;
                    }
                    if (ls.ConsecutiveDropDays >= 2)
                    {
                        MayorNote n = new MayorNote();
                        n.LineId = ls.LineId;
                        n.Severity = 1;
                        n.BadgeText = Loc.T("badge_down");
                        n.BadgeColor = new Color32(150, 155, 195, 255);
                        n.Quote = Pick(Strings.DropLines, seedBase + 71)
                            .Replace("{line}", ls.Name)
                            .Replace("{pct}", Mathf.RoundToInt(Mathf.Abs(ls.TrendPct)).ToString())
                            .Replace("{prev}", Mathf.RoundToInt(ls.TrendPrevAvg).ToString())
                            .Replace("{now}", Mathf.RoundToInt(ls.TrendNowAvg).ToString());
                        n.Tooltip = string.Format(
                            Loc.T("tip_note_down"),
                            ls.TrendPct, ls.ConsecutiveDropDays);
                        if (RecordIssue(notes, ref primary, n)) continue;
                    }
                }

                // 7) Farebox highlights
                if (snap.CurrentDayIndex >= 1 && ls.HasFarebox && !ls.IsLowSampleFareboxDirect)
                {
                    float fb = ls.FareboxPctDirect;
                    if (fb >= thr.FiscalHighPct && ls.Boardings >= 30)
                    {
                        MayorNote n = new MayorNote();
                        n.LineId = ls.LineId;
                        n.Severity = 1;
                        n.BadgeText = Loc.T("badge_high_rev");
                        n.BadgeColor = new Color32(86, 189, 130, 255);
                        n.Quote = Pick(Strings.FiscalGoodLines, seedBase + 83)
                            .Replace("{line}", ls.Name)
                            .Replace("{fb}", Mathf.RoundToInt(fb).ToString());
                        n.Tooltip = string.Format(Loc.T("tip_note_high_rev"), fb);
                        if (RecordIssue(notes, ref primary, n)) continue;
                    }
                    if (fb <= thr.FiscalLowPct && ls.ActiveVehicles > 0 && ls.Boardings >= 15)
                    {
                        MayorNote n = new MayorNote();
                        n.LineId = ls.LineId;
                        n.Severity = 1;
                        n.BadgeText = Loc.T("badge_low_rev");
                        n.BadgeColor = new Color32(165, 135, 200, 255);
                        n.Quote = Pick(Strings.FiscalLowLines, seedBase + 89)
                            .Replace("{line}", ls.Name)
                            .Replace("{fb}", Mathf.RoundToInt(fb).ToString());
                        n.Tooltip = string.Format(Loc.T("tip_note_low_rev"), fb);
                        if (RecordIssue(notes, ref primary, n)) continue;
                    }
                }

                // 8) Steady / no issues
                if (primary == null && ls.HasHeadway && ls.TotalHeadwayGaps >= 6 && ls.HasSpeed && ls.CompletedLegs >= 6 &&
                    ls.AvgHeadwayMin <= thr.MaxHeadwayMin &&
                    (!ls.HasBunching || ls.BunchingCV <= thr.MaxBunchingCV * 0.85f) &&
                    ls.AvgSpeedKmh >= minSpd)
                {
                    MayorNote n = new MayorNote();
                    n.LineId = ls.LineId;
                    n.Severity = 0;
                    n.BadgeText = Loc.T("badge_steady");
                    n.BadgeColor = new Color32(86, 189, 114, 255);
                    string stopName = string.IsNullOrEmpty(ls.FirstStopLabel) ? Loc.T("fallback_its_corridor") : ls.FirstStopLabel;
                    n.Quote = Pick(Strings.PraiseLines, seedBase + 97)
                        .Replace("{line}", ls.Name)
                        .Replace("{hw}", ls.AvgHeadwayMin.ToString("F1"))
                        .Replace("{spd}", Strings.FormatSpeed(ls.AvgSpeedKmh))
                        .Replace("{stop}", stopName);
                    n.Tooltip = string.Format(
                        Loc.T("tip_note_steady"),
                        ls.AvgHeadwayMin, Strings.FormatSpeed(ls.AvgSpeedKmh), ls.HasBunching ? ls.BunchingCV.ToString("F2") : Loc.T("cmp_warming_up"));
                    notes.Add(n);
                }
            }

            notes.Sort(delegate(MayorNote a, MayorNote b)
            {
                int cmp = b.Severity.CompareTo(a.Severity);
                if (cmp != 0) return cmp;
                return a.LineId.CompareTo(b.LineId);
            });

            return notes;
        }

        private static string Pick(string[] pool, int seed)
        {
            uint s = (uint)seed;
            s = (s ^ 61u) ^ (s >> 16);
            s *= 9u;
            s = s ^ (s >> 4);
            s *= 0x27d4eb2du;
            s = s ^ (s >> 15);
            return pool[(int)(s % (uint)pool.Length)];
        }
    }
    // =========================================================================
    // 9. UNIFIEDUI (UUI) RUNTIME REFLECTION BRIDGE (ZERO HARD DEPENDENCIES)
    // =========================================================================
    public static class UUIBridge
    {
        public static bool IsRegistered = false;
        private static object _uuiButtonObj = null;
        private static UIComponent _uuiButton = null;
        private static System.Reflection.PropertyInfo _uuiActiveProp = null;
        private static System.Reflection.MethodInfo _uuiActiveMethod = null;
        private static bool _syncingUui = false;
        private static Texture2D _iconTexture = null;

        public static void TryRegister()
        {
            IsRegistered = false;
            _uuiButtonObj = null;
            _uuiButton = null;
            _uuiActiveProp = null;
            _uuiActiveMethod = null;
            _syncingUui = false;

            try
            {
                Type helpersType = FindType("UnifiedUILib.Helpers.UUIHelpers");
                if (helpersType == null) helpersType = FindType("UnifiedUI.Helpers.UUIHelpers");
                if (helpersType == null)
                {
                    Debug.Log("[TransportStatisticsPlus] UUI not detected (neither UnifiedUILib.Helpers.UUIHelpers nor UnifiedUI.Helpers.UUIHelpers found).");
                    return;
                }

                if (_iconTexture != null) { UnityEngine.Object.Destroy(_iconTexture); _iconTexture = null; }
                _iconTexture = CreateIconTexture();
                Texture2D icon = _iconTexture;
                Action<bool> onToggle = delegate(bool active)
                {
                    if (_syncingUui || StatsWindowUI.IsVisible == active) return;
                    StatsWindowUI.SetVisible(active);
                };

                System.Reflection.MethodInfo[] methods = helpersType.GetMethods(
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                for (int i = 0; i < methods.Length; i++)
                {
                    System.Reflection.MethodInfo m = methods[i];
                    if (m.Name != "RegisterCustomButton") continue;

                    System.Reflection.ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length >= 5 &&
                        ps[0].ParameterType == typeof(string) &&
                        ps[1].ParameterType == typeof(string) &&
                        ps[2].ParameterType == typeof(string) &&
                        ps[3].ParameterType == typeof(Texture2D) &&
                        ps[4].ParameterType == typeof(Action<bool>))
                    {
                        object[] args = new object[ps.Length];
                        args[0] = Strings.ModName;
                        args[1] = "Transport";
                        args[2] = Strings.ModName;
                        args[3] = icon;
                        args[4] = onToggle;

                        // .NET 3.5-safe optional parameter filling (no ParameterInfo.HasDefaultValue)
                        for (int p = 5; p < ps.Length; p++)
                        {
                            object defVal = null;
                            bool hasDef = false;
                            try
                            {
                                object raw = ps[p].DefaultValue;
                                if (raw != DBNull.Value && !(raw is System.Reflection.Missing))
                                {
                                    defVal = raw;
                                    hasDef = true;
                                }
                            }
                            catch { }

                            if (hasDef) args[p] = defVal;
                            else if (ps[p].ParameterType.IsValueType) args[p] = Activator.CreateInstance(ps[p].ParameterType);
                            else args[p] = null;
                        }

                        object res = m.Invoke(null, args);
                        _uuiButtonObj = res;
                        _uuiButton = res as UIComponent;
                        CacheActiveSetter(res);
                        IsRegistered = true;
                        Debug.Log("[TransportStatisticsPlus] Registered UUI button via " + helpersType.FullName + ".RegisterCustomButton (" + ps.Length + " params).");
                        return;
                    }
                }
                Debug.LogWarning("[TransportStatisticsPlus] Found " + helpersType.FullName + " but no matching RegisterCustomButton overload was found.");
                for (int i = 0; i < methods.Length; i++)
                {
                    if (methods[i].Name == "RegisterCustomButton")
                    {
                        System.Reflection.ParameterInfo[] mps = methods[i].GetParameters();
                        string sig = "";
                        for (int k = 0; k < mps.Length; k++) sig += (k > 0 ? ", " : "") + mps[k].ParameterType.Name;
                        Debug.Log("[TransportStatisticsPlus] Available overload: RegisterCustomButton(" + sig + ")");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log("[TransportStatisticsPlus] UUI reflection fallback (hotkey/corner button still active): " + ex.Message);
            }
        }

        private static void CacheActiveSetter(object btnObj)
        {
            _uuiActiveProp = null;
            _uuiActiveMethod = null;
            if (btnObj == null)
            {
                Debug.Log("[TransportStatisticsPlus] UUI button handle is null; active-state sync disabled.");
                return;
            }

            Type t = btnObj.GetType();
            System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;

            string[] propNames = new string[] { "IsPressed", "IsActive", "Pressed", "Active", "isPressed", "isActive" };
            for (int i = 0; i < propNames.Length; i++)
            {
                System.Reflection.PropertyInfo pi = t.GetProperty(propNames[i], flags);
                if (pi != null && pi.PropertyType == typeof(bool) && pi.CanWrite && pi.GetSetMethod(false) != null)
                {
                    _uuiActiveProp = pi;
                    Debug.Log("[TransportStatisticsPlus] UUI button type: " + t.FullName + " (active property: " + pi.Name + ")");
                    return;
                }
            }

            string[] methodNames = new string[] { "SetIsPressed", "SetIsActive", "SetPressed", "SetActive" };
            for (int i = 0; i < methodNames.Length; i++)
            {
                System.Reflection.MethodInfo mi = t.GetMethod(methodNames[i], flags, null, new Type[] { typeof(bool) }, null);
                if (mi != null)
                {
                    _uuiActiveMethod = mi;
                    Debug.Log("[TransportStatisticsPlus] UUI button type: " + t.FullName + " (active method: " + mi.Name + ")");
                    return;
                }
            }

            System.Text.StringBuilder members = new System.Text.StringBuilder();
            System.Reflection.PropertyInfo[] props = t.GetProperties(flags);
            for (int i = 0; i < props.Length; i++)
            {
                if (props[i].PropertyType != typeof(bool)) continue;
                if (members.Length > 0) members.Append(", ");
                members.Append(props[i].Name);
                members.Append(props[i].CanWrite ? "{set}" : "{get}");
            }
            System.Reflection.MethodInfo[] meths = t.GetMethods(flags);
            for (int i = 0; i < meths.Length; i++)
            {
                System.Reflection.ParameterInfo[] mps = meths[i].GetParameters();
                if (mps.Length == 1 && mps[0].ParameterType == typeof(bool))
                {
                    if (members.Length > 0) members.Append(", ");
                    members.Append(meths[i].Name);
                    members.Append("(bool)");
                }
            }
            Debug.Log("[TransportStatisticsPlus] UUI button type: " + t.FullName + " (no active-state setter matched; bool members: " + (members.Length > 0 ? members.ToString() : "none") + ")");
        }

        public static void SyncActiveState(bool active)
        {
            if (!IsRegistered || _uuiButtonObj == null || _syncingUui) return;
            if (_uuiActiveProp == null && _uuiActiveMethod == null) return;

            _syncingUui = true;
            try
            {
                if (_uuiActiveProp != null)
                {
                    if (_uuiActiveProp.CanRead)
                    {
                        try
                        {
                            object cur = _uuiActiveProp.GetValue(_uuiButtonObj, null);
                            if (cur is bool && (bool)cur == active) return;
                        }
                        catch { }
                    }
                    _uuiActiveProp.SetValue(_uuiButtonObj, active, null);
                }
                else if (_uuiActiveMethod != null)
                {
                    _uuiActiveMethod.Invoke(_uuiButtonObj, new object[] { active });
                }
            }
            catch (Exception ex)
            {
                if (Settings.VerboseLog)
                {
                    Debug.LogWarning("[TransportStatisticsPlus] Failed to sync UUI active state: " + ex.Message);
                }
            }
            finally
            {
                _syncingUui = false;
            }
        }

        public static void Unregister()
        {
            if (_uuiButton != null)
            {
                try { UnityEngine.Object.Destroy(_uuiButton.gameObject); }
                catch { }
                _uuiButton = null;
            }
            _uuiButtonObj = null;
            _uuiActiveProp = null;
            _uuiActiveMethod = null;
            _syncingUui = false;
            if (_iconTexture != null)
            {
                try { UnityEngine.Object.Destroy(_iconTexture); }
                catch { }
                _iconTexture = null;
            }
            IsRegistered = false;
        }

        private static Texture2D CreateIconTexture()
        {
            Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            Color32 bg = new Color32(28, 36, 48, 255);
            Color32 b1 = new Color32(92, 165, 224, 255);
            Color32 b2 = new Color32(86, 189, 114, 255);
            Color32 b3 = new Color32(235, 192, 68, 255);
            Color32 b4 = new Color32(224, 78, 72, 255);
            Color32 white = new Color32(240, 244, 248, 255);

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    tex.SetPixel(x, y, bg);
                }
            }
            // Three vertical stat bars + route line accent
            FillRect(tex, 5, 6, 5, 10, b1);
            FillRect(tex, 13, 6, 5, 17, b2);
            FillRect(tex, 21, 6, 5, 18, b3);
            FillRect(tex, 4, 26, 24, 2, b4);
            FillRect(tex, 12, 25, 4, 4, white);
            tex.Apply();
            return tex;
        }

        private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color32 c)
        {
            for (int y = y0; y < y0 + h && y < 32; y++)
            {
                for (int x = x0; x < x0 + w && x < 32; x++)
                {
                    tex.SetPixel(x, y, c);
                }
            }
        }

        private static Type FindType(string fullName)
        {
            System.Reflection.Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length; i++)
            {
                if (asms[i] == null) continue;
                Type t = asms[i].GetType(fullName, false);
                if (t != null) return t;
            }
            return null;
        }
    }

    // =========================================================================
    // 10. STANDALONE AUTOLAYOUT UI (ZERO OVERLAP WITH VANILLA / IPT4)
    // =========================================================================
    public static class StatsWindowUI
    {
        private const float WinWidth = 860f;
        private static float WinHeight
        {
            get { return Settings.Large ? Mathf.Clamp(UIView.GetAView().GetScreenResolution().y - 40f, 560f, 760f) : 560f; }
        }
        private const float InnerWidth = 836f;

        private static UIPanel _root;
        private static UIButton _fallbackBtn;
        private static bool _fallbackMouseDown = false;
        private static bool _fallbackDragged = false;
        private static Vector2 _fallbackDownScreenPos = Vector2.zero;

        private static UIButton _btnCity;
        private static UIButton _btnMayor;
        private static UIButton _btnAnalyst;
        private static UIButton _btnPreset;
        private static UIButton _btnFilter;
        private static UILabel _statusLabel;
        private static UIPanel _subTabBar;
        private static UIPanel _columnHeaderBar;
        private static UIPanel _bodyWrap;
        private static UIScrollablePanel _bodyScroll;
        private static UIScrollbar _scrollbar;
        private static UISlicedSprite _scrollTrack;

        private static MainTab _tab = MainTab.Mayor;
        private static AnalystSubTab _subTab = AnalystSubTab.Lines;
        private static ushort _selectedLineId = 0; // 0 = list view, >0 = Line Drill-Down
        private static MainTab _lastRenderedTab = MainTab.Mayor;
        private static AnalystSubTab _lastRenderedSubTab = AnalystSubTab.Lines;
        private static ushort _lastRenderedLineId = 0;


        public static bool IsVisible
        {
            get { return _root != null && _root.isVisible; }
        }

        public static void Create()
        {
            Destroy();
            UIView view = UIView.GetAView();
            if (view == null) return;

            // Optional draggable floating button (fallback when UUI isn't active)
            _fallbackBtn = view.AddUIComponent(typeof(UIButton)) as UIButton;
            _fallbackBtn.name = "TSP_FallbackToggle";
            _fallbackBtn.text = "TS+";
            _fallbackBtn.tooltip = Loc.F("tip_fallback_btn", Strings.ModName);
            _fallbackBtn.size = new Vector2(50f, 28f);
            Vector2 resFb = view.GetScreenResolution();
            float fbX = Settings.HasFallbackPos ? Settings.FallbackBtnX : 12f;
            float fbY = Settings.HasFallbackPos ? Settings.FallbackBtnY : (resFb.y - 120f);
            fbX = Mathf.Clamp(fbX, 0f, Mathf.Max(0f, resFb.x - _fallbackBtn.width));
            fbY = Mathf.Clamp(fbY, 0f, Mathf.Max(0f, resFb.y - _fallbackBtn.height));
            _fallbackBtn.relativePosition = new Vector3(fbX, fbY);
            StyleButton(_fallbackBtn, false);

            _fallbackBtn.eventMouseDown += OnFallbackMouseDown;

            _fallbackBtn.eventMouseMove += OnFallbackMouseMove;

            _fallbackBtn.eventMouseUp += OnFallbackMouseUp;

            _fallbackBtn.eventClick += OnFallbackClick;

            // Main draggable window
            _root = view.AddUIComponent(typeof(UIPanel)) as UIPanel;
            _root.name = "TSP_MainWindow";
            _root.backgroundSprite = "MenuPanel2";
            _root.size = new Vector2(WinWidth, WinHeight);
            Vector2 resWin = view.GetScreenResolution();
            float winX = Settings.HasWindowPos ? Settings.WindowX : Math.Max(20f, (resWin.x - WinWidth) * 0.5f);
            float winY = Settings.HasWindowPos ? Settings.WindowY : Math.Max(40f, (resWin.y - WinHeight) * 0.45f);
            winX = Mathf.Clamp(winX, 0f, Mathf.Max(0f, resWin.x - WinWidth));
            winY = Mathf.Clamp(winY, 0f, Mathf.Max(0f, resWin.y - WinHeight));
            _root.relativePosition = new Vector3(winX, winY);
            _root.autoLayout = true;
            _root.autoLayoutDirection = LayoutDirection.Vertical;
            _root.autoLayoutPadding = new RectOffset(12, 12, 4, 4);
            _root.clipChildren = true;
            _root.isVisible = false;

            // Header bar (draggable)
            UIPanel header = _root.AddUIComponent<UIPanel>();
            header.size = new Vector2(InnerWidth, 32f);
            header.autoSize = false;

            UIDragHandle drag = header.AddUIComponent<UIDragHandle>();
            drag.target = _root;
            drag.size = new Vector2(InnerWidth - 36f, 32f);
            drag.relativePosition = Vector3.zero;

            UILabel title = header.AddUIComponent<UILabel>();
            title.text = Strings.ModName + "  " + Strings.ModVersion;
            title.textScale = 1.0f;
            title.textColor = new Color32(235, 240, 248, 255);
            title.relativePosition = new Vector3(4f, 6f);
            title.isInteractive = false;

            UIButton closeBtn = header.AddUIComponent<UIButton>();
            closeBtn.text = "X";
            closeBtn.size = new Vector2(28f, 26f);
            closeBtn.relativePosition = new Vector3(InnerWidth - 28f, 2f);
            StyleButton(closeBtn, false);
            closeBtn.eventClick += OnCloseButtonClick;

            // Controls bar
            UIPanel controls = _root.AddUIComponent<UIPanel>();
            controls.size = new Vector2(InnerWidth, 30f);
            controls.autoLayout = true;
            controls.autoLayoutDirection = LayoutDirection.Horizontal;
            controls.autoLayoutPadding = new RectOffset(0, 4, 0, 0);

            _btnMayor = MakeBtn(controls, Strings.TabMayor, 90f, 28f, Strings.TipMayorTab, OnMayorTabClick);
            _btnAnalyst = MakeBtn(controls, Strings.TabAnalyst, 82f, 28f, Strings.TipAnalystTab, OnAnalystTabClick);
            _btnCity = MakeBtn(controls, Loc.T("tab_city"), 66, 28, Loc.T("tip_city_tab"), delegate
            {
                _selectedLineId = 0; _tab = MainTab.City; RequestRefresh();
            });
            _btnPreset = MakeBtn(controls, "", 130f, 28f, "", OnPresetClick);
            _btnFilter = MakeBtn(controls, "", 92f, 28f, Strings.TipTimeFilter, OnFilterClick);
            MakeBtn(controls, Strings.BtnRefresh, 68f, 28f, Strings.TipRefresh, OnRefreshClick);

            _statusLabel = controls.AddUIComponent<UILabel>();
            _statusLabel.autoSize = false;
            _statusLabel.size = new Vector2(240f, 28f);
            _statusLabel.verticalAlignment = UIVerticalAlignment.Middle;
            _statusLabel.textAlignment = UIHorizontalAlignment.Right;
            _statusLabel.textScale = 0.72f;
            _statusLabel.textColor = new Color32(180, 195, 210, 255);
            _statusLabel.text = Loc.T("status_ready");

            // Sub-tab / back strip (rebuilt contextually)
            _subTabBar = _root.AddUIComponent<UIPanel>();
            _subTabBar.size = new Vector2(InnerWidth, 28f);
            _subTabBar.autoLayout = true;
            _subTabBar.autoLayoutDirection = LayoutDirection.Horizontal;
            _subTabBar.autoLayoutPadding = new RectOffset(0, 6, 0, 0);

            // Column header strip (used by Analyst sub-tabs)
            _columnHeaderBar = _root.AddUIComponent<UIPanel>();
            _columnHeaderBar.size = new Vector2(InnerWidth, 24f);
            _columnHeaderBar.backgroundSprite = "EmptySprite";
            _columnHeaderBar.color = new Color32(32, 38, 48, 220);
            _columnHeaderBar.autoLayout = true;
            _columnHeaderBar.autoLayoutDirection = LayoutDirection.Horizontal;
            _columnHeaderBar.autoLayoutPadding = new RectOffset(2, 2, 2, 2);

            // Body container with manual positioning so scrollbar never drifts across height changes
            _bodyWrap = _root.AddUIComponent<UIPanel>();
            _bodyWrap.size = new Vector2(InnerWidth, 390f);
            _bodyWrap.autoLayout = false;

            _bodyScroll = _bodyWrap.AddUIComponent<UIScrollablePanel>();
            _bodyScroll.relativePosition = Vector3.zero;
            _bodyScroll.size = new Vector2(InnerWidth - 18f, 390f);
            _bodyScroll.clipChildren = true;
            _bodyScroll.autoLayout = true;
            _bodyScroll.autoLayoutDirection = LayoutDirection.Vertical;
            _bodyScroll.autoLayoutPadding = new RectOffset(0, 0, 2, 2);
            _bodyScroll.scrollWheelAmount = 48;
            _bodyScroll.freeScroll = false;
            _bodyScroll.backgroundSprite = "EmptySprite";
            _bodyScroll.color = new Color32(20, 24, 30, 160);

            _scrollbar = _bodyWrap.AddUIComponent<UIScrollbar>();
            _scrollbar.relativePosition = new Vector3(InnerWidth - 12f, 0f);
            _scrollbar.size = new Vector2(12f, 390f);
            _scrollbar.orientation = UIOrientation.Vertical;
            _scrollbar.incrementAmount = 48f;
            _scrollbar.minValue = 0f;
            _scrollbar.maxValue = 390f;
            _scrollbar.scrollSize = 390f;
            _scrollbar.value = 0f;

            _scrollTrack = _scrollbar.AddUIComponent<UISlicedSprite>();
            _scrollTrack.relativePosition = Vector3.zero;
            _scrollTrack.size = new Vector2(12f, 390f);
            _scrollTrack.spriteName = "EmptySprite";
            _scrollTrack.color = new Color32(30, 34, 42, 220);
            _scrollbar.trackObject = _scrollTrack;

            UISlicedSprite thumb = _scrollTrack.AddUIComponent<UISlicedSprite>();
            thumb.relativePosition = Vector3.zero;
            thumb.size = new Vector2(12f, 40f);
            thumb.spriteName = "EmptySprite";
            thumb.color = new Color32(105, 122, 145, 245);
            _scrollbar.thumbObject = thumb;

            _bodyScroll.verticalScrollbar = _scrollbar;
            WireWheel(_bodyScroll);
            WireWheel(_bodyWrap);

            UpdateFallbackButtonVisibility();
            RequestRefresh();
        }

                private static void OnCloseButtonClick(UIComponent c, UIMouseEventParameter p) { SetVisible(false); }
        private static void OnMayorTabClick() { _selectedLineId = 0; _tab = MainTab.Mayor; RequestRefresh(); }
        private static void OnAnalystTabClick() { _selectedLineId = 0; _tab = MainTab.Analyst; RequestRefresh(); }
        private static void OnPresetClick() { Settings.Preset = (PresetType)(((int)Settings.Preset + 1) % 3); Settings.Save(); StatsCollector.ResetStreaks(); RequestRefresh(); }
        private static void OnFilterClick() { Settings.Filter = (TimeFilter)(((int)Settings.Filter + 1) % 3); Settings.Save(); RequestRefresh(); }
        private static void OnRefreshClick() { RequestRefresh(); }

        private static void OnSubLinesClick() { _subTab = AnalystSubTab.Lines; RequestRefresh(); }
        private static void OnSubTransfersClick() { _subTab = AnalystSubTab.Transfers; RequestRefresh(); }
        private static void OnSubStopPainClick() { _subTab = AnalystSubTab.StopPain; RequestRefresh(); }
        private static void OnBackClick() { _selectedLineId = 0; RequestRefresh(); }

        private static Vector3 _fallbackStartRelPos;

        private sealed class MutableStopFocusBinder
        {
            public ushort NodeId;
            public Vector3 Pos;
            public void Run() { if (NodeId != 0) FocusStop(NodeId, Pos); }
        }

        private sealed class MutableVehicleFocusBinder
        {
            public ushort VehicleId;
            public Vector3 Pos;
            public void OnClick(UIComponent c, UIMouseEventParameter p) { if (VehicleId != 0) FocusVehicle(VehicleId, Pos); }
        }

        private sealed class DrillDownCache
        {
            public UIPanel[] Spark = new UIPanel[14];
            public bool Valid;
            public ushort LineId;
            public int LegCount;
            public int StopCount;
            public UILabel TitleLabel;
            public UIButton BtnPain;
            public UIButton BtnBunch;
            public MutableStopFocusBinder PainBinder = new MutableStopFocusBinder();
            public MutableStopFocusBinder BunchBinder = new MutableStopFocusBinder();
            public UIPanel StripCard;
            public float StripBarX;
            public float StripBarY;
            public float StripBarW;
            public UIPanel[] SegPanels;
            public UIPanel[] TickPanels;
            public List<UIPanel> DotMarkers = new List<UIPanel>();
            public List<MutableVehicleFocusBinder> DotBinders = new List<MutableVehicleFocusBinder>();
            public UILabel[] CmpSpd;
            public UILabel[] CmpHw;
            public UILabel[] CmpLoad;
            public UILabel[] CmpRec;
            public UILabel[][] StopCells;

            public void Invalidate()
            {
                Valid = false;
                LineId = 0;
                LegCount = 0;
                StopCount = 0;
                TitleLabel = null;
                BtnPain = null;
                BtnBunch = null;
                StripCard = null;
                SegPanels = null;
                TickPanels = null;
                DotMarkers.Clear();
                DotBinders.Clear();
                CmpSpd = null;
                CmpHw = null;
                CmpLoad = null;
                CmpRec = null;
                StopCells = null;
            }

            public bool IsValidFor(LineSnapshot ls)
            {
                return Valid && ls != null && LineId == ls.LineId &&
                       SegPanels != null && SegPanels.Length == ls.Legs.Count &&
                       StopCells != null && StopCells.Length == ls.Stops.Count;
            }
        }

        private static readonly DrillDownCache _ddCache = new DrillDownCache();

        private static void TsplusSetTooltip(UIComponent comp, string tip)
        {
            if (comp == null) return;
            string next = tip ?? string.Empty;
            if (comp.tooltip != next) comp.tooltip = next;
        }

        private static void SetTextIfChanged(UILabel lbl, string text)
        {
            if (lbl != null && lbl.text != text) lbl.text = text;
        }

        private static void SetColorIfChanged(UIComponent comp, Color col)
        {
            if (comp == null) return;
            Color32 cur = comp.color;
            Color32 nxt = col;
            if (cur.r != nxt.r || cur.g != nxt.g || cur.b != nxt.b || cur.a != nxt.a) comp.color = col;
        }

        private static void SetTextColorIfChanged(UILabel lbl, Color col)
        {
            if (lbl == null) return;
            Color32 cur = lbl.textColor;
            Color32 nxt = col;
            if (cur.r != nxt.r || cur.g != nxt.g || cur.b != nxt.b || cur.a != nxt.a) lbl.textColor = col;
        }

        private static void HideComponentTooltip(UIComponent c)
        {
            if (c == null) return;
            try
            {
                UIComponent tb = c.tooltipBox;
                if (tb != null && tb.isVisible) tb.isVisible = false;
            }
            catch { }
        }

        private static void WireWheel(UIComponent c)
        {
            if (c == null) return;
            c.eventMouseWheel += TsplusForwardWheel;
        }

        private static float ComputeBodyContentHeight()
        {
            if (_bodyScroll == null) return 0f;
            float h = 0f;
            int padY = _bodyScroll.autoLayoutPadding.top + _bodyScroll.autoLayoutPadding.bottom;
            for (int i = 0; i < _bodyScroll.childCount; i++)
            {
                UIComponent ch = _bodyScroll.components[i];
                if (ch != null && ch.isVisible) h += ch.height + padY;
            }
            return h;
        }

        private static float GetMaxScrollY()
        {
            if (_bodyScroll == null) return 0f;
            float maxY = 0f;
            if (_scrollbar != null && _scrollbar.maxValue > _scrollbar.scrollSize)
            {
                maxY = _scrollbar.maxValue - _scrollbar.scrollSize;
            }
            float est = Mathf.Max(0f, ComputeBodyContentHeight() - _bodyScroll.height);
            return Mathf.Max(maxY, est);
        }

        private static void TsplusForwardWheel(UIComponent c, UIMouseEventParameter p)
        {
            if (p == null || p.used) return;
            if (_bodyScroll == null || !_bodyScroll.isVisible) return;
            float delta = p.wheelDelta;
            if (Mathf.Approximately(delta, 0f)) return;

            float notches = Mathf.Abs(delta) >= 1f ? Mathf.Clamp(delta, -5f, 5f) : (delta > 0f ? 1f : -1f);
            float step = _bodyScroll.scrollWheelAmount > 0f ? _bodyScroll.scrollWheelAmount : 48f;
            float maxY = GetMaxScrollY();
            float nextY = Mathf.Clamp(_bodyScroll.scrollPosition.y - notches * step, 0f, maxY);

            _bodyScroll.scrollPosition = new Vector2(0f, nextY);
            if (_scrollbar != null) _scrollbar.value = nextY;
            p.Use();
        }
        private static void OnFallbackMouseDown(UIComponent c, UIMouseEventParameter p) { if ((p.buttons & UIMouseButton.Left) == 0) return; _fallbackMouseDown = true; _fallbackDragged = false; _fallbackDownScreenPos = p.position; if (_fallbackBtn != null) _fallbackStartRelPos = _fallbackBtn.relativePosition; }
        private static void OnFallbackMouseMove(UIComponent c, UIMouseEventParameter p)
        {
            if (!_fallbackMouseDown || _fallbackBtn == null) return;
            if ((p.buttons & UIMouseButton.Left) == 0) { _fallbackMouseDown = false; return; }
            Vector2 d = p.position - _fallbackDownScreenPos;
            if (!_fallbackDragged && d.magnitude < 5f) return;
            _fallbackDragged = true;
            UIView view = UIView.GetAView();
            if (view == null) return;
            Vector2 s = view.GetScreenResolution();
            float scaleX = s.x / Mathf.Max(1f, (float)Screen.width);
            float scaleY = s.y / Mathf.Max(1f, (float)Screen.height);
            float nx = Mathf.Clamp(_fallbackStartRelPos.x + d.x * scaleX, 0f, Mathf.Max(0f, s.x - _fallbackBtn.width));
            float ny = Mathf.Clamp(_fallbackStartRelPos.y - d.y * scaleY, 0f, Mathf.Max(0f, s.y - _fallbackBtn.height));
            _fallbackBtn.relativePosition = new Vector3(nx, ny, 0f);
        }
        private static void OnFallbackMouseUp(UIComponent c, UIMouseEventParameter p)
        {
            _fallbackMouseDown = false;
            if (_fallbackDragged && _fallbackBtn != null)
            {
                Settings.FallbackBtnX = _fallbackBtn.relativePosition.x;
                Settings.FallbackBtnY = _fallbackBtn.relativePosition.y;
                Settings.HasFallbackPos = true;
                Settings.Save();
            }
        }
        private static void OnFallbackClick(UIComponent c, UIMouseEventParameter p) { if (_fallbackDragged) { _fallbackDragged = false; return; } if (_root != null) SetVisible(!_root.isVisible); }

        private sealed class LineSelectBinder
        {
            private readonly ushort _lineId;
            public LineSelectBinder(ushort lineId) { _lineId = lineId; }
            public void Run() { _selectedLineId = _lineId; RequestRefresh(); }
            public void OnClick(UIComponent c, UIMouseEventParameter p) { Run(); }
        }
        private sealed class LineInfoBinder
        {
            private readonly ushort _lineId;
            public LineInfoBinder(ushort lineId) { _lineId = lineId; }
            public void Run()
            {
                if (_lineId == 0 || !Singleton<TransportManager>.exists || !Singleton<NetManager>.exists) return;
                try
                {
                    TransportLine[] lines = Singleton<TransportManager>.instance.m_lines.m_buffer;
                    if (_lineId >= lines.Length) return;
                    TransportLine line = lines[_lineId];
                    if ((line.m_flags & TransportLine.Flags.Created) == 0) return;

                    InstanceID iid = default(InstanceID);
                    iid.TransportLine = _lineId;
                    Vector3 pos = Vector3.zero;
                    NetNode[] nodes = Singleton<NetManager>.instance.m_nodes.m_buffer;
                    if (line.m_stops != 0 && line.m_stops < nodes.Length)
                    {
                        pos = nodes[line.m_stops].m_position;
                    }
                    WorldInfoPanel.Show<PublicTransportWorldInfoPanel>(pos, iid);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[TransportStatisticsPlus] Failed to open line info: " + ex.Message);
                }
            }
        }

        private sealed class StopFocusBinder
        {
            private readonly ushort _nodeId;
            private readonly Vector3 _pos;
            public StopFocusBinder(ushort nodeId, Vector3 pos) { _nodeId = nodeId; _pos = pos; }
            public void Run() { FocusStop(_nodeId, _pos); }
        }
        private sealed class NodeFocusBinder
        {
            private readonly ushort _nodeId;
            public NodeFocusBinder(ushort nodeId) { _nodeId = nodeId; }
            public void Run()
            {
                if (Singleton<NetManager>.exists && _nodeId != 0 && _nodeId < Singleton<NetManager>.instance.m_nodes.m_buffer.Length)
                {
                    NetNode n = Singleton<NetManager>.instance.m_nodes.m_buffer[_nodeId];
                    if ((n.m_flags & NetNode.Flags.Created) != 0)
                        FocusStop(_nodeId, n.m_position);
                }
            }
        }
        private sealed class ActionClickBinder
        {
            private readonly Action _action;
            private readonly bool _consume;
            public ActionClickBinder(Action action, bool consume) { _action = action; _consume = consume; }
            public void OnClick(UIComponent c, UIMouseEventParameter p)
            {
                if (_consume) { if (p.used) return; p.Use(); }
                if (_action != null) _action();
            }
        }

        public static void Destroy()
        {
            ReleaseSearchFocus();
            _searchField = null;
            _ddCache.Invalidate();
            Array.Clear(_ddCache.Spark, 0, 14);
            if (_root != null)
            {
                HideComponentTooltip(_root);
                UnityEngine.Object.Destroy(_root.gameObject);
                _root = null;
            }
            if (_fallbackBtn != null)
            {
                UnityEngine.Object.Destroy(_fallbackBtn.gameObject);
                _fallbackBtn = null;
            }
            _query = ""; _mode = _page = 0;
            _rows.Clear(); _matches.Clear(); _pills = null; _headers = null; _pageLabel = null; _btnCity = null;
            _btnMayor = null;
            _btnAnalyst = null;
            _btnPreset = null;
            _btnFilter = null;
            _statusLabel = null;
            _subTabBar = null;
            _columnHeaderBar = null;
            _bodyWrap = null;
            _bodyScroll = null;
            _scrollbar = null;
            _scrollTrack = null;
            _selectedLineId = 0;
            _fallbackMouseDown = false;
            _fallbackDragged = false;
        }

        public static void SavePositions()
        {
            UIView view = UIView.GetAView();
            Vector2 res = view != null ? view.GetScreenResolution() : Vector2.zero;
            bool hasRes = view != null && res.x > 0f && res.y > 0f;
            bool changed = false;
            if (_fallbackBtn != null)
            {
                float fbX = _fallbackBtn.relativePosition.x;
                float fbY = _fallbackBtn.relativePosition.y;
                if (hasRes)
                {
                    fbX = Mathf.Clamp(fbX, 0f, Mathf.Max(0f, res.x - _fallbackBtn.width));
                    fbY = Mathf.Clamp(fbY, 0f, Mathf.Max(0f, res.y - _fallbackBtn.height));
                    _fallbackBtn.relativePosition = new Vector3(fbX, fbY, 0f);
                }
                Settings.FallbackBtnX = fbX;
                Settings.FallbackBtnY = fbY;
                Settings.HasFallbackPos = true;
                changed = true;
            }
            if (_root != null)
            {
                float wx = _root.relativePosition.x;
                float wy = _root.relativePosition.y;
                if (hasRes)
                {
                    wx = Mathf.Clamp(wx, 0f, Mathf.Max(0f, res.x - _root.width));
                    wy = Mathf.Clamp(wy, 0f, Mathf.Max(0f, res.y - _root.height));
                    _root.relativePosition = new Vector3(wx, wy, 0f);
                }
                Settings.WindowX = wx;
                Settings.WindowY = wy;
                Settings.HasWindowPos = true;
                changed = true;
            }
            if (changed) Settings.Save();
        }

        public static void UpdateFallbackButtonVisibility()
        {
            if (_fallbackBtn == null) return;
            _fallbackBtn.isVisible = Settings.ShowFallbackButton && !UUIBridge.IsRegistered;
        }

        public static void ToggleWindow()
        {
            SetVisible(!IsVisible);
        }

        public static void SetVisible(bool vis)
        {
            if (_root == null) return;
            if (!vis) { ReleaseSearchFocus(); HideComponentTooltip(_root); SavePositions(); }
            _root.isVisible = vis;
            UUIBridge.SyncActiveState(vis);
            if (vis)
            {
                _root.BringToFront();
                RequestRefresh();
            }
        }
        public static bool IsLineDetailActive() { return _root != null && _root.isVisible && _selectedLineId != 0; }

        public static void RequestRefresh()
        {
            Threading.ResetUiAccum();
            RefreshIfNeeded(true);
        }

        public static void RefreshIfNeeded(bool immediate)
        {
            if (_root == null || (!_root.isVisible && !immediate)) return;
            if (!_root.isVisible) return;

            StyleButton(_btnCity, _tab == MainTab.City && _selectedLineId == 0);
            bool cityOverview = _tab == MainTab.City && _selectedLineId == 0;
            _btnFilter.isVisible = !cityOverview;
            _btnPreset.isVisible = !cityOverview;
            StyleButton(_btnMayor, _tab == MainTab.Mayor && _selectedLineId == 0);
            StyleButton(_btnAnalyst, _tab == MainTab.Analyst && _selectedLineId == 0);

            _btnPreset.text = Loc.F("label_preset", PresetThresholds.Get(Settings.Preset).Name);
            TsplusSetTooltip(_btnPreset, Strings.PresetTooltip(Settings.Preset));
            StyleButton(_btnPreset, false);

            _btnFilter.text = Loc.F("label_time", (Settings.Filter == TimeFilter.Day ? Strings.FilterDay : (Settings.Filter == TimeFilter.Night ? Strings.FilterNight : Strings.FilterAll)));
            StyleButton(_btnFilter, false);



            bool viewChanged =
                _lastRenderedTab != _tab ||
                _lastRenderedSubTab != _subTab ||
                _lastRenderedLineId != _selectedLineId;

            if (_selectedLineId != 0)
            {
                int dayIdx;
                LineSnapshot target = StatsCollector.BuildLineSnapshot(_selectedLineId, Settings.Filter, out dayIdx);
                if (target != null)
                {
                    SetTextIfChanged(_statusLabel, Loc.F("status_line_detail", dayIdx, dayIdx < 1 ? "*" : ""));
                    TsplusSetTooltip(_statusLabel, dayIdx < 1 ? Loc.T("tip_status_settling") : Loc.T("tip_status_saved"));

                    if (!viewChanged && _ddCache.IsValidFor(target))
                    {
                        UpdateDrillDownInPlace(target);
                        return;
                    }

                    Vector2 savedDd = viewChanged ? Vector2.zero : _bodyScroll.scrollPosition;
                    _ddCache.Invalidate();
                    ClearChildren(_subTabBar);
                    ClearChildren(_columnHeaderBar);
                    ClearChildren(_bodyScroll);

                    _bodyScroll.autoLayout = false;
                    RenderDrillDown(target);
                    _lastRenderedTab = _tab;
                    _lastRenderedSubTab = _subTab;
                    _lastRenderedLineId = _selectedLineId;
                    SyncScrollbarMetrics(savedDd);
                    return;
                }
                _selectedLineId = 0;
                viewChanged = true;
            }

            FullSnapshot snap = _tab == MainTab.City ? StatsCollector.CitySnapshot() : StatsCollector.BuildSnapshot(Settings.Filter);
            SetTextIfChanged(_statusLabel, Loc.F("status_lines_overview", snap.Lines.Count, snap.CurrentDayIndex, snap.CurrentDayIndex < 1 ? "*" : ""));
            TsplusSetTooltip(_statusLabel, snap.CurrentDayIndex < 1 ? Loc.T("tip_status_settling") : Loc.T("tip_status_saved"));

            Vector2 savedScroll = viewChanged ? Vector2.zero : _bodyScroll.scrollPosition;
            _ddCache.Invalidate();
            ClearChildren(_subTabBar);
            ClearChildren(_columnHeaderBar);
            ClearChildren(_bodyScroll);

            // Pause vertical autoLayout while adding rows to avoid O(N^2) Colossal UI relayouts
            _bodyScroll.autoLayout = false;
            if (_tab == MainTab.Mayor)
            {
                RenderMayorView(snap);
            }
            else if (_tab == MainTab.City) RenderCity(snap);
            else
            {
                RenderAnalystView(snap);
            }
            _lastRenderedTab = _tab;
            _lastRenderedSubTab = _subTab;
            _lastRenderedLineId = _selectedLineId;

            SyncScrollbarMetrics(savedScroll);
        }

        private static void SetBodyHeight(float h)
        {
            h += WinHeight - 560f;
            if (_bodyWrap != null) _bodyWrap.size = new Vector2(InnerWidth, h);
            if (_bodyScroll != null) { _bodyScroll.relativePosition = Vector3.zero; _bodyScroll.size = new Vector2(InnerWidth - 18f, h); }
            if (_scrollbar != null) { _scrollbar.relativePosition = new Vector3(InnerWidth - 12f, 0f); _scrollbar.size = new Vector2(12f, h); _scrollbar.Invalidate(); }
            if (_scrollTrack != null) { _scrollTrack.relativePosition = Vector3.zero; _scrollTrack.size = new Vector2(12f, h); _scrollTrack.Invalidate(); }
        }

        private static void SyncScrollbarMetrics(Vector2 saved)
        {
            if (_bodyScroll == null) return;
            _bodyScroll.autoLayout = true;
            _bodyScroll.Invalidate();
            float contentH = ComputeBodyContentHeight();
            float viewH = _bodyScroll.height;
            float maxY = Mathf.Max(0f, contentH - viewH);
            if (_scrollbar != null)
            {
                _scrollbar.minValue = 0f;
                _scrollbar.maxValue = Mathf.Max(viewH, contentH);
                _scrollbar.scrollSize = viewH;
                float clampedY = Mathf.Clamp(saved.y, 0f, maxY);
                _bodyScroll.scrollPosition = new Vector2(0f, clampedY);
                _scrollbar.value = clampedY;
                _scrollbar.Invalidate();
            }
            else
            {
                _bodyScroll.scrollPosition = new Vector2(0f, Mathf.Clamp(saved.y, 0f, maxY));
            }
        }

        // --- MAYOR'S VIEW ---
        private static int _metric, _span = 14;
        private static string[] Metrics { get { return new string[] { Loc.T("chart_metric_boardings"), Loc.T("chart_metric_net_profit"), Loc.T("chart_metric_transfers"), Loc.T("chart_metric_left_behind") }; } }
        private static readonly Color[] Palette = {
            new Color32(93,201,240,255), new Color32(255,176,91,255), new Color32(138,205,122,255),
            new Color32(187,143,239,255), new Color32(249,125,133,255), new Color32(89,209,187,255),
            new Color32(240,219,117,255), new Color32(153,168,240,255) };

        private static UIPanel CityRow(float height)
        {
            UIPanel p = _bodyScroll.AddUIComponent<UIPanel>();
            p.size = new Vector2(810, height);
            p.autoLayout = false;
            p.backgroundSprite = "EmptySprite";
            p.color = new Color32(30, 38, 49, 225);
            WireWheel(p);
            return p;
        }

        private static UIPanel Block(UIPanel parent, float x, float y, float w, float h, Color color, string tip)
        {
            UIPanel p = parent.AddUIComponent<UIPanel>();
            p.backgroundSprite = "EmptySprite";
            p.size = new Vector2(w, h);
            p.relativePosition = new Vector3(x, y);
            p.color = color;
            p.isInteractive = true;
            TsplusSetTooltip(p, tip);
            WireWheel(p);
            return p;
        }

        private static UILabel Caption(UIPanel parent, string value, float x, float y, float width, Color color, string tip)
        {
            UILabel l = AddCell(parent, value, width, UIHorizontalAlignment.Left, color, tip);
            l.relativePosition = new Vector3(x, y);
            l.isInteractive = true;
            return l;
        }

        private static void Heading(string title, string tip)
        {
            UIPanel p = CityRow(28);
            p.color = new Color32(43, 62, 80, 255);
            Caption(p, title, 9, 3, 792, Palette[0], tip).textScale = 0.81f;
        }

        private static string Money(double cents) { return (cents / 100).ToString("N2"); }
        private static string Ratio(double a, double b) { return b > 0 ? (100 * a / b).ToString("F1") + "%" : "—"; }
        private static string Per(double cents, long riders) { return riders > 0 ? Money(cents / riders) : "—"; }

        private static void FinanceRow(string name, CityDayBucket b)
        {
            UIPanel p = CityRow(25);
            string[] values = b == null
                ? new string[] { Loc.T("finance_col_period"), Loc.T("finance_col_fares"), Loc.T("finance_col_forgone"), Loc.T("finance_col_vehicles"), Loc.T("finance_col_infra"), Loc.T("finance_col_net"), Loc.T("finance_col_veh_pct"), Loc.T("finance_col_full_pct"), Loc.T("finance_col_fare_pax"), Loc.T("finance_col_net_pax") }
                : new string[] { name, Money(b.Revenue), Money(b.ForgoneRevCents), Money(b.Vehicles), Money(b.Infra),
                    Money(b.Net), Ratio(b.Revenue,b.Vehicles), Ratio(b.Revenue,b.Cost), Per(b.Revenue,b.Riders), Per(b.Net,b.Riders) };
            string[] tips = { Loc.T("tip_finance_period"), Loc.T("tip_finance_fares"),
                Loc.T("tip_finance_forgone"), Loc.T("tip_finance_vehicles"), Loc.T("tip_finance_infra"),
                Loc.T("tip_finance_net"), Loc.T("tip_finance_veh_pct"), Loc.T("tip_finance_full_pct"),
                Loc.T("tip_finance_fare_pax"), Loc.T("tip_finance_net_pax") };
            float x = 7;
            for (int i = 0; i < values.Length; i++)
            {
                float width = i == 0 ? 70 : i <= 5 ? 90 : 69;
                Color ink = b == null ? MutedCol() : (i == 5 || i == 9) ? (b.Net < 0 ? BadRed() : GoodGreen()) : TextCol();
                Caption(p, values[i], x, 1, width - 2, ink, tips[i] + "\n" + values[i]).textScale = 0.68f;
                x += width;
            }
        }

        private static void RenderCity(FullSnapshot snap)
        {
            _subTabBar.isVisible = true;
            _columnHeaderBar.isVisible = false;
            SetBodyHeight(422);
            CityStatsData c = snap.City;
            _statusLabel.text = Loc.F("status_city_day", c.Days + 1);
            _statusLabel.tooltip = Loc.T("tip_city_day");
            string exportDir = ColossalFramework.IO.DataLocation.localApplicationData;
            MakeBtn(_subTabBar, Loc.T("btn_export_csv"), 123, 24,
                Loc.F("tip_export_csv", exportDir), ExportCsv);
            UILabel exportLocation = AddCell(_subTabBar, Loc.F("csv_folder", exportDir), 660,
                UIHorizontalAlignment.Left, MutedCol(), Loc.F("tip_csv_folder", exportDir));
            exportLocation.textScale = 0.68f;
            exportLocation.isInteractive = true;
            int vehicles = 0, left = 0, bored = 0, active = 0;
            float length = 0;
            foreach (LineSnapshot l in snap.Lines)
            {
                if (l.ActiveVehicles > 0) active++;
                vehicles += l.ActiveVehicles; length += l.TotalLengthMeters;
                left += l.LeftBehind; bored += l.BoredTotal;
                CityStatsData.Get(c.Modes, l.ModeId);
            }
            CityDayBucket all = c.Lifetime;
            Heading(Loc.T("city_network_heading"), Loc.T("tip_city_network"));
            UIPanel network = CityRow(100);
            Caption(network, Loc.F("city_active_lines", active), 9, 2, 190, TextCol(), Loc.T("tip_city_active_lines"));
            Caption(network, Loc.F("city_vehicles", vehicles), 208, 2, 185, TextCol(), Loc.T("tip_city_vehicles"));
            Caption(network, Loc.F("city_route_length", Strings.FormatDistance(length)), 402, 2, 195, TextCol(), Loc.T("tip_city_route_length"));
            Caption(network, Loc.F("city_onboard", snap.Onboard.ToString("N0")), 607, 2, 195, TextCol(), Loc.T("tip_city_onboard"));
            Caption(network, Loc.F("city_lifetime_boardings", all.Riders.ToString("N0")), 9, 26, 255, TextCol(), Loc.T("tip_city_lifetime_boardings"));
            Caption(network, Loc.F("city_day_night", all.Day.ToString("N0"), all.Night.ToString("N0")), 276, 26, 245, TextCol(), Loc.T("tip_city_day_night"));
            Caption(network, Loc.F("city_transfer_share", all.Transfers.ToString("N0"), Ratio(all.Transfers, all.Riders)), 530, 26, 270, TextCol(), Loc.T("tip_city_transfer_share"));
            Caption(network, Loc.F("city_today_boardings", c.Today.Riders.ToString("N0")), 9, 50, 180, TextCol(), Loc.T("tip_city_today_boardings"));
            Caption(network, Loc.F("city_yesterday_boardings", (c.Days > 0 ? c.History[0].Riders.ToString("N0") : "—")), 208, 50, 180, TextCol(), Loc.T("tip_city_yesterday_boardings"));
            Caption(network, Loc.F("city_avg_boardings", (c.Days > 0 ? ((double)c.Recent(7).Riders / Math.Min(7, c.Days)).ToString("N1") : "—")), 402, 50, 390, TextCol(), Loc.T("tip_city_avg_boardings"));
            Caption(network, Loc.F("city_waiting_issues", left.ToString("N0"), bored.ToString("N0")), 9, 74, 780, WarnAmber(),
                Loc.T("tip_city_waiting_issues"));
            Heading(Loc.T("city_finances_heading"), Loc.T("tip_city_finances"));
            FinanceRow("", null); FinanceRow(Loc.T("finance_lifetime"), all); FinanceRow(Loc.T("finance_today"), c.Today);
            FinanceRow(Loc.T("finance_last_14d"), c.Recent(14));
            Chart(c);
            ModeCard(snap);
            DistrictCard(DistrictRows(c));
            Leaders(snap);
        }

        private static double PlotValue(CityDayBucket b)
        {
            if (_metric == 1) return b.Net / 100;
            if (_metric == 2) return b.Transfers;
            if (_metric == 3) return b.Left;
            return b.Riders;
        }

        private static void Chart(CityStatsData c)
        {
            Heading(Loc.T("chart_heading"), Loc.T("tip_chart_heading"));
            UIPanel controls = CityRow(56);
            Caption(controls, Loc.T("chart_statistic"), 8, 2, 120, MutedCol(), Loc.T("tip_chart_statistic"));
            for (int i = 0; i < Metrics.Length; i++)
            {
                int index = i;
                UIButton button = MakeBtn(controls, Metrics[i], 112, 24, Loc.F("tip_chart_metric", Metrics[i].ToLowerInvariant()), delegate
                {
                    _metric = index; RequestRefresh();
                });
                button.relativePosition = new Vector3(130 + i * 118, 1);
                StyleButton(button, _metric == i);
            }
            Caption(controls, Loc.T("chart_range"), 8, 29, 120, MutedCol(), Loc.T("tip_chart_range"));
            UIButton days14 = MakeBtn(controls, Loc.T("chart_days_14"), 90, 24, Loc.T("tip_chart_days_14"), delegate { _span = 14; RequestRefresh(); });
            days14.relativePosition = new Vector3(130, 28);
            StyleButton(days14, _span == 14);
            UIButton days30 = MakeBtn(controls, Loc.T("chart_days_30"), 90, 24, Loc.T("tip_chart_days_30"), delegate { _span = 30; RequestRefresh(); });
            days30.relativePosition = new Vector3(226, 28);
            StyleButton(days30, _span == 30);
            Caption(controls, Loc.F("chart_selection", Metrics[_metric], _span) +
                (_metric == 0 ? " • " + Loc.T("chart_day_night_legend") : ""), 328, 29, 470, TextCol(),
                Loc.T("tip_chart_selection")).textScale = 0.65f;
            UIPanel chart = CityRow(116);
            int n = Math.Min(c.Days, _span);
            if (n == 0) { Caption(chart, Loc.F("chart_empty", Metrics[_metric].ToLowerInvariant()), 12, 42, 780, MutedCol(), ""); return; }
            double lo = 0, hi = 0;
            for (int i = 0; i < n; i++)
            {
                double v = PlotValue(c.History[i]);
                lo = Math.Min(lo, v); hi = Math.Max(hi, v);
            }
            double scale = 84 / Math.Max(0.01, hi - lo);
            float zero = 90 + (float)(lo * scale), pitch = 786f / _span;
            Block(chart, 12, zero, 786, 1, MutedCol(), "");
            for (int i = 0; i < n; i++)
            {
                CityDayBucket b = c.History[i];
                double v = PlotValue(b);
                string tip = Loc.F("tip_chart_bar", c.Days - i, Metrics[_metric], v.ToString(_metric == 1 ? "N2" : "N0"));
                if (_metric == 0) tip += "\n" + Loc.F("city_day_night", b.Day, b.Night);
                float x = 12 + (_span - i - 1) * pitch;
                float h = (float)(Math.Abs(v) * scale), w = pitch - 4;
                if (_metric == 0 && b.Night > 0)
                {
                    float night = (float)(b.Night * scale);
                    Block(chart, x, zero - h, w, night, Palette[3], tip);
                    h = (float)(b.Day * scale);
                }
                if (h > 0 || v == 0)
                    Block(chart, x, v < 0 ? zero : zero - Math.Max(2, h), w, Math.Max(2, h),
                        v < 0 ? BadRed() : v == 0 ? MutedCol() : Palette[0], tip);
                if (i % 5 == 0 || (i == n - 1 && i % 5 >= 2))
                    Caption(chart, (c.Days - i).ToString(), Math.Min(x, 756f), 92, 54, MutedCol(), tip).textScale = 0.62f;
            }
        }

        private static void ModeCard(FullSnapshot snap)
        {
            Heading(Loc.T("city_modes_heading"), Loc.T("tip_city_modes"));
            CityStatsData c = snap.City;
            UIPanel bar = CityRow(22);
            List<int> ids = new List<int>(c.Modes.Keys);
            ids.Sort();
            float x = 8;
            int k = 0;
            foreach (int id in ids)
            {
                CityDayBucket b = c.Modes[id];
                int lines = 0, vehicles = 0;
                foreach (LineSnapshot l in snap.Lines)
                    if (l.ModeId == id) { lines++; vehicles += l.ActiveVehicles; }
                Color ink = Palette[k++ % Palette.Length];
                string mode = Loc.Mode(StatsCollector.FormatSubService((ItemClass.SubService)id));
                string share = Ratio(b.Riders, c.Lifetime.Riders);
                float w = 794f * b.Riders / Math.Max(1L, c.Lifetime.Riders);
                if (w > 0) Block(bar, x, 4, w, 14, ink, mode + "  " + share);
                x += w;
                UIPanel p = CityRow(46);
                Caption(p, mode + "    " + share, 8, 1, 170, ink, Loc.F("tip_mode_share", mode));
                Caption(p, Loc.F("city_mode_totals", lines, vehicles, b.Riders.ToString("N0"),
                    (b.Seconds > 0 ? Strings.FormatSpeed((float)(3.6 * b.Meters / b.Seconds)) : "—")), 180, 1, 625, TextCol(), Loc.T("tip_mode_speed"));
                string finances = Loc.F("city_mode_finances", Money(b.Revenue), Money(b.Cost), Money(b.Net), Ratio(b.Revenue, b.Cost));
                Caption(p, finances, 8, 22, 796, MutedCol(), finances + "\n" + Loc.F("city_mode_cost_breakdown", Money(b.Vehicles), Money(b.Infra)));
            }
        }

        private class AreaRow
        {
            public byte Id;
            public string Name;
            public int Population;
            public Vector3 Position;
            public DistrictSample Sample;
            public CityDayBucket Total;
            public void Focus()
            {
                if (ToolsModifierControl.cameraController == null) return;
                InstanceID target = new InstanceID();
                target.District = Id;
                ToolsModifierControl.cameraController.SetTarget(target, Position, true);
            }
        }

        private static List<AreaRow> DistrictRows(CityStatsData c)
        {
            List<AreaRow> rows = new List<AreaRow>();
            if (!Singleton<DistrictManager>.exists) return rows;
            DistrictManager dm = Singleton<DistrictManager>.instance;
            for (int i = 1; i < dm.m_districts.m_buffer.Length && i < 256; i++)
            {
                District d = dm.m_districts.m_buffer[i];
                if ((d.m_flags & District.Flags.Created) == 0) continue;
                AreaRow row = new AreaRow();
                row.Id = (byte)i; row.Name = dm.GetDistrictName(row.Id);
                row.Population = (int)d.m_populationData.m_finalCount;
                row.Position = d.m_nameLocation;
                DistrictTotals totals = c.Area(i);
                row.Total = totals.Total; row.Sample = totals.Rolling();
                rows.Add(row);
            }
            return rows;
        }

        private static void Highlight(string title, string name, string value, string tip, Action click)
        {
            UIPanel p = CityRow(26);
            Caption(p, title, 9, 2, 220, MutedCol(), tip).isInteractive = false;
            Caption(p, TruncateText(name, 250, 0.72f), 230, 2, 250, Palette[0], tip).isInteractive = false;
            Caption(p, value, 485, 2, 320, TextCol(), tip).isInteractive = false;
            p.isInteractive = true;
            TsplusSetTooltip(p, name + "\n" + tip);
            ForwardClick(p, click);
        }

        private static void DistrictCard(List<AreaRow> rows)
        {
            string sample = Loc.T("tip_district_sample");
            Heading(Loc.T("city_district_heading"), sample);
            string[] titles = { Loc.T("district_most_car"), Loc.T("district_most_transit"), Loc.T("district_busiest"), Loc.T("district_busiest_per_1000"),
                Loc.T("district_best_hub"), Loc.T("district_most_stranded"), Loc.T("district_best_farebox"), Loc.T("district_worst_farebox") };
            for (int k = 0; k < titles.Length; k++)
            {
                AreaRow winner = null;
                double best = double.NegativeInfinity;
                string value = "", tip = "";
                foreach (AreaRow row in rows)
                {
                    CityDayBucket b = row.Total;
                    DistrictSample s = row.Sample;
                    double score;
                    string label, detail;
                    if (k < 2)
                    {
                        if (row.Population < 200 || s.Trips < 25) continue;
                        int count = k == 0 ? s.Car : s.Transit;
                        double rate = 1000.0 * count / row.Population;
                        score = (double)count / s.Trips;
                        label = Loc.F("district_trip_rate", Ratio(count, s.Trips), rate.ToString("N1"));
                        detail = sample + "\n" + Loc.F("tip_district_trip_sample", s.Car, s.Transit, row.Population);
                    }
                    else if (k < 4)
                    {
                        if (b.Riders == 0 || (k == 3 && row.Population < 1)) continue;
                        score = k == 2 ? b.Riders : 1000.0 * b.Riders / row.Population;
                        label = k == 2 ? b.Riders.ToString("N0") : Loc.F("district_per_1000", score.ToString("N1"));
                        detail = Loc.T("tip_district_boardings");
                    }
                    else if (k == 4)
                    {
                        if (b.Transfers == 0) continue;
                        score = b.Transfers; label = Loc.F("district_transfer_count", b.Transfers);
                        detail = Loc.T("tip_district_transfers");
                    }
                    else if (k == 5)
                    {
                        score = s.Left + s.Bored;
                        if (score == 0) continue;
                        label = Loc.F("district_waiting_issues", s.Left, s.Bored);
                        detail = Loc.T("tip_district_waiting_issues");
                    }
                    else
                    {
                        if (b.Cost <= 0) continue;
                        score = (k == 6 ? 1 : -1) * b.Revenue / b.Cost;
                        label = Ratio(b.Revenue, b.Cost);
                        detail = Loc.T("tip_district_farebox");
                    }
                    if (score <= best) continue;
                    winner = row; best = score; value = label; tip = detail;
                }
                if (winner != null) Highlight(titles[k], winner.Name, value, tip, winner.Focus);
                else Caption(CityRow(26), Loc.F("district_insufficient", titles[k]), 9, 2, 790, MutedCol(), k < 2 ? sample : Loc.T("tip_district_no_qualifying"));
            }
        }

        private static void Leaders(FullSnapshot snap)
        {
            Heading(Loc.T("city_leaders_heading"), Loc.T("tip_city_leaders"));
            string[] titles = { Loc.T("leader_ridden_lifetime"), Loc.T("leader_ridden_today"), Loc.T("leader_profitable"), Loc.T("leader_subsidy"),
                Loc.T("leader_fastest"), Loc.T("leader_slowest"), Loc.T("leader_transfers") };
            CityStatsData c = snap.City;
            for (int i = 0; i < titles.Length; i++)
            {
                LineSnapshot winner = null;
                double best = double.NegativeInfinity;
                string value = "";
                foreach (LineSnapshot l in snap.Lines)
                {
                    CityDayBucket b = CityStatsData.Get(i == 1 ? c.TodayLines : c.Lines, l.LineId);
                    double score;
                    string label;
                    if (i <= 1) { score = b.Riders; label = Loc.F("leader_boardings", b.Riders); }
                    else if (i <= 3) { score = i == 2 ? b.Net : -b.Net; label = Money(b.Net); }
                    else if (i <= 5)
                    {
                        if (!l.HasSpeed) continue;
                        score = i == 4 ? l.AvgSpeedKmh : -l.AvgSpeedKmh;
                        label = Strings.FormatSpeed(l.AvgSpeedKmh);
                    }
                    else { score = b.Transfers; label = Loc.F("leader_outgoing", b.Transfers); }
                    if ((i != 5 && score <= 0) || score <= best) continue;
                    winner = l; best = score; value = label;
                }
                if (winner != null) Highlight(titles[i], winner.Name, value,
                    i == 4 || i == 5 ? Strings.TipColSpeed : i == 1 ? Loc.T("finance_today") : Loc.T("tip_leader_lifetime"),
                    new LineSelectBinder(winner.LineId).Run);
                else Caption(CityRow(26), Loc.F("leader_no_qualifying", titles[i]), 9, 2, 790, MutedCol(), "");
            }
        }

        private static string CsvName(string name)
        {
            name = name ?? "";
            string trimmed = name.TrimStart();
            if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0) name = "'" + name;
            return "\"" + name.Replace("\"", "\"\"") + "\"";
        }

        private static string CsvTotals(CityDayBucket b)
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0},{1},{2},{3},{4:F2},{5:F2},{6:F2},{7:F2},{8:F2}", b.Riders, b.Day, b.Night, b.Transfers,
                b.Revenue / 100, b.ForgoneRevCents / 100, b.Vehicles / 100, b.Infra / 100, b.Net / 100);
        }

        private static void ExportCsv()
        {
            try
            {
                FullSnapshot snap = StatsCollector.CitySnapshot();
                CityStatsData c = snap.City;
                string dir = ColossalFramework.IO.DataLocation.localApplicationData;
                Directory.CreateDirectory(dir);
                const string totals = "boardings,day,night,transfers,revenue,forgone,vehicle_upkeep,infra_upkeep,net";
                using (StreamWriter w = new StreamWriter(Path.Combine(dir, "lines.csv"), false, System.Text.Encoding.UTF8))
                {
                    w.WriteLine("id,name,mode,vehicles,stops,length_m,speed_kmh,left_rolling,bored_rolling,today," + totals);
                    foreach (LineSnapshot l in snap.Lines)
                        w.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                            "{0},{1},{2},{3},{4},{5:F1},{6},{7},{8},{9},{10}", l.LineId, CsvName(l.Name), CsvName(l.ModeName),
                            l.ActiveVehicles, l.StopCount, l.TotalLengthMeters,
                            l.HasSpeed ? l.AvgSpeedKmh.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) : "",
                            l.LeftBehind, l.BoredTotal, CityStatsData.Get(c.TodayLines, l.LineId).Riders, CsvTotals(CityStatsData.Get(c.Lines, l.LineId))));
                }
                using (StreamWriter w = new StreamWriter(Path.Combine(dir, "districts.csv"), false, System.Text.Encoding.UTF8))
                {
                    w.WriteLine("id,name,residents,car_14d,transit_14d,left_14d,bored_14d," + totals);
                    foreach (AreaRow a in DistrictRows(c))
                        w.WriteLine(a.Id + "," + CsvName(a.Name) + "," + a.Population + "," + a.Sample.Car + "," + a.Sample.Transit +
                            "," + a.Sample.Left + "," + a.Sample.Bored + "," + CsvTotals(a.Total));
                }
                using (StreamWriter w = new StreamWriter(Path.Combine(dir, "city_daily_history.csv"), false, System.Text.Encoding.UTF8))
                {
                    w.WriteLine("day_number,complete,left_behind,bored," + totals);
                    for (int i = Math.Min(30, c.Days); i >= 0; i--)
                    {
                        CityDayBucket b = i == 0 ? c.Today : c.History[i - 1];
                        w.WriteLine((c.Days + 1 - i) + "," + (i == 0 ? "0" : "1") + "," + b.Left + "," + b.Bored + "," + CsvTotals(b));
                    }
                }
                _statusLabel.text = Loc.T("status_csv_saved");
                TsplusSetTooltip(_statusLabel, dir);
            }
            catch (Exception ex)
            {
                _statusLabel.text = Loc.T("status_csv_failed");
                TsplusSetTooltip(_statusLabel, ex.Message);
                Debug.LogWarning("[TransportStatisticsPlus] CSV export: " + ex.Message);
            }
        }

        private static void RenderMayorView(FullSnapshot snap)
        {
            _subTabBar.isVisible = true;
            UILabel hint = _subTabBar.AddUIComponent<UILabel>();
            hint.autoSize = false;
            hint.size = new Vector2(InnerWidth - 10f, 24f);
            hint.verticalAlignment = UIVerticalAlignment.Middle;
            hint.textScale = 0.76f;
            hint.textColor = new Color32(180, 195, 212, 255);
            hint.text = snap.Filter == TimeFilter.All
                ? Loc.T("summary_hint")
                : Loc.T("summary_hint_filtered");

            _columnHeaderBar.isVisible = false;
            SetBodyHeight(422f);

            List<MayorNote> notes = QuoteEngine.GenerateNotes(snap);
            if (notes.Count == 0)
            {
                AddEmptyMessage(Loc.T("summary_empty"));
                return;
            }

            for (int i = 0; i < notes.Count; i++)
            {
                MayorNote note = notes[i];
                LineSnapshot ls = FindLine(snap, note.LineId);

                UIPanel card = _bodyScroll.AddUIComponent<UIPanel>();
                card.width = InnerWidth - 26f;
                card.autoSize = false;
                card.backgroundSprite = "EmptySprite";
                card.color = (i % 2 == 0) ? new Color32(34, 40, 50, 225) : new Color32(30, 35, 44, 225);
                TsplusSetTooltip(card, note.Tooltip);

                UILabel badge = card.AddUIComponent<UILabel>();
                badge.autoSize = false;
                badge.size = new Vector2(78f, 22f);
                badge.backgroundSprite = "EmptySprite";
                badge.color = note.BadgeColor;
                badge.text = note.BadgeText;
                badge.textScale = 0.65f;
                badge.textColor = new Color32(16, 20, 26, 255);
                badge.textAlignment = UIHorizontalAlignment.Center;
                badge.verticalAlignment = UIVerticalAlignment.Middle;
                badge.relativePosition = new Vector3(8f, 9f);
                badge.isInteractive = false;

                UILabel lineTag = card.AddUIComponent<UILabel>();
                lineTag.autoSize = false;
                lineTag.size = new Vector2(78f, 16f);
                lineTag.text = ls != null ? Loc.Mode(ls.ModeName) : "";
                lineTag.textScale = 0.62f;
                lineTag.textColor = new Color32(165, 180, 200, 255);
                lineTag.textAlignment = UIHorizontalAlignment.Center;
                lineTag.relativePosition = new Vector3(8f, 32f);
                lineTag.isInteractive = false;

                UILabel body = card.AddUIComponent<UILabel>();
                body.autoSize = false;
                body.wordWrap = true;
                body.textScale = 0.80f;
                body.width = card.width - 108f;
                body.text = note.Quote;
                body.autoHeight = true;
                body.textColor = new Color32(236, 240, 245, 255);
                body.relativePosition = new Vector3(96f, 10f);
                body.isInteractive = false;
                body.Invalidate();

                card.height = Math.Max(52f, body.height + 20f);

                WireWheel(card);
                ushort clickedLine = note.LineId;
                card.eventClick += new LineSelectBinder(clickedLine).OnClick;
            }
        }

        // --- ANALYST VIEW ---
        private static void RenderAnalystView(FullSnapshot snap)
        {
            _subTabBar.isVisible = true;
            _columnHeaderBar.isVisible = true;
            SetBodyHeight(390f);

            UIButton bLines = MakeBtn(_subTabBar, Strings.SubLines, 90f, 24f, Strings.TipAnalystTab, OnSubLinesClick);
            UIButton bTrans = MakeBtn(_subTabBar, Strings.SubTransfers, 96f, 24f, Strings.TipTransfers, OnSubTransfersClick);
            UIButton bPain = MakeBtn(_subTabBar, Strings.SubStopPain, 114f, 24f, Strings.TipStopPain, OnSubStopPainClick);
            StyleButton(bLines, _subTab == AnalystSubTab.Lines);
            StyleButton(bTrans, _subTab == AnalystSubTab.Transfers);
            StyleButton(bPain, _subTab == AnalystSubTab.StopPain);

            if (_subTab == AnalystSubTab.Lines) RenderAnalystLines(snap);
            else if (_subTab == AnalystSubTab.Transfers) RenderAnalystTransfers(snap);
            else RenderAnalystStopPain(snap);
        }

        private static readonly string[] Modes = { "All", "Bus", "Tram", "Metro", "Train", "Other" };
        private static readonly float[] Widths = { 212, 62, 84, 76, 78, 80, 92, 78 };
        private static int _mode, _sort, _page;
        private static bool _descending;
        private static string _query = "";
        // Include the navigation row and the scroll panel's top and bottom padding.
        private static int LinesPerPage
        {
            get { return Math.Max(1, Mathf.FloorToInt((390f + WinHeight - 560f - 30f) / 30f)); }
        }
        private static readonly List<LineRow> _rows = new List<LineRow>();
        private static readonly List<LineSnapshot> _matches = new List<LineSnapshot>();
        private static UILabel _pageLabel;
        private static UITextField _searchField;
        private static UIButton[] _pills;
        private static UILabel[] _headers;
        private static string[] _titles { get { return new string[] { Strings.ColLine, Strings.ColMode, Strings.ColSpeed,
            Strings.ColHeadway, Strings.ColBunching, Strings.ColPeakLoad, Strings.ColLeftBehind, Strings.ColFarebox }; } }

        private class LineRow
        {
            public UIPanel Panel, Swatch;
            public UILabel[] Cells = new UILabel[8];
            public ushort Id;
            public void Open() { _selectedLineId = Id; RequestRefresh(); }
            public void Set(int i, string text, Color color, string tip)
            {
                SetTextIfChanged(Cells[i], text);
                SetTextColorIfChanged(Cells[i], color);
                TsplusSetTooltip(Cells[i], tip);
            }
        }

        private static LineRow NewLineRow()
        {
            LineRow row = new LineRow();
            UIPanel p = row.Panel = CityRow(26);
            p.color = _rows.Count % 2 == 0 ? new Color32(32, 37, 46, 215) : new Color32(27, 32, 40, 215);
            row.Swatch = Block(p, 4, 7, 10, 12, TextCol(), "");
            row.Swatch.isInteractive = false;
            float x = 2;
            for (int i = 0; i < 8; i++)
            {
                float inset = i == 0 ? 16 : 0;
                UILabel l = row.Cells[i] = AddCell(p, "", Widths[i] - inset,
                    i == 0 ? UIHorizontalAlignment.Left : i == 1 ? UIHorizontalAlignment.Center : UIHorizontalAlignment.Right,
                    TextCol(), "");
                l.relativePosition = new Vector3(x + inset, 2);
                l.isInteractive = true;
                ForwardClick(l, row.Open);
                x += Widths[i] + 4;
            }
            ForwardClick(p, row.Open);
            _rows.Add(row);
            return row;
        }

        private static double SortValue(LineSnapshot l)
        {
            switch (_sort)
            {
                case 2: return l.HasSpeed ? l.AvgSpeedKmh : double.NaN;
                case 3: return l.HasHeadway ? l.AvgHeadwayMin : double.NaN;
                case 4: return l.HasBunching ? l.BunchingCV : double.NaN;
                case 5: return l.HasPeakLoad ? l.PeakLoad : double.NaN;
                case 6: return l.LeftBehind;
                default: return l.HasFarebox ? l.FareboxPctDirect : double.NaN;
            }
        }

        private static int CompareLines(LineSnapshot a, LineSnapshot b)
        {
            int result;
            if (_sort < 2)
                result = string.Compare(_sort == 0 ? a.Name : a.ModeName, _sort == 0 ? b.Name : b.ModeName, StringComparison.OrdinalIgnoreCase);
            else
            {
                double x = SortValue(a), y = SortValue(b);
                if (double.IsNaN(x) != double.IsNaN(y)) return double.IsNaN(x) ? 1 : -1;
                result = x.CompareTo(y);
            }
            return result == 0 ? a.LineId.CompareTo(b.LineId) : (_descending ? -result : result);
        }

        private static void RenderAnalystLines(FullSnapshot snap)
        {
            _rows.Clear();
            _pills = new UIButton[Modes.Length];
            for (int i = 0; i < Modes.Length; i++)
            {
                int index = i;
                _pills[i] = MakeBtn(_subTabBar, Loc.Mode(Modes[i]), 51, 24, Loc.T("tip_filter_mode"), delegate
                {
                    _mode = index; _page = 0; ShowPage(snap);
                });
            }
            AddCell(_subTabBar, Loc.T("label_search"), 48, UIHorizontalAlignment.Right, MutedCol(), Loc.T("tip_search_label"));
            UITextField search = _subTabBar.AddUIComponent<UITextField>();
            _searchField = search;
            search.size = new Vector2(115, 24);
            search.normalBgSprite = "TextFieldPanel";
            search.hoveredBgSprite = "TextFieldPanelHovered";
            search.focusedBgSprite = "TextFieldPanelHovered";
            search.isInteractive = true;
            search.canFocus = true;
            search.readOnly = false;
            search.builtinKeyNavigation = true;
            search.selectionSprite = "EmptySprite";
            search.selectionBackgroundColor = new Color32(0, 172, 234, 255);
            search.color = new Color32(255, 255, 255, 255);
            search.textColor = new Color32(20, 25, 30, 255);
            search.textScale = 0.8f;
            search.padding = new RectOffset(5, 5, 4, 2);
            search.tooltip = Loc.T("tip_search_field");
            search.text = _query;
            search.eventTextChanged += delegate(UIComponent sender, string value)
            {
                if (_subTabBar == null || search.parent != _subTabBar) return;
                _query = value; _page = 0; ShowPage(snap);
            };
            search.eventKeyDown += delegate(UIComponent sender, UIKeyEventParameter p)
            {
                if (p.keycode == KeyCode.Return || p.keycode == KeyCode.KeypadEnter || p.keycode == KeyCode.Escape)
                {
                    p.Use();
                    search.Unfocus();
                }
            };
            _headers = new UILabel[8];
            string[] tips = { Loc.T("tip_line_name"), Loc.T("tip_transit_mode"), Strings.TipColSpeed, Strings.TipColHeadway,
                Strings.BunchingTooltip(), Strings.PeakLoadTooltip(), Strings.TipColLeftBehind, Strings.TipColFarebox };
            for (int i = 0; i < 8; i++)
            {
                int col = i;
                UILabel h = _headers[i] = AddColHeader(_titles[i], Widths[i],
                    i == 0 ? UIHorizontalAlignment.Left : i == 1 ? UIHorizontalAlignment.Center : UIHorizontalAlignment.Right,
                    tips[i] + "\n" + Loc.T("tip_sort"));
                h.isInteractive = true;
                ForwardClick(h, delegate
                {
                    _descending = _sort == col && !_descending;
                    _sort = col; _page = 0; ShowPage(snap);
                });
            }
            UIPanel nav = CityRow(26);
            UIButton previous = MakeBtn(nav, "<", 44, 24, Loc.T("tip_previous_page"), delegate { _page--; ShowPage(snap); });
            previous.relativePosition = new Vector3(4, 1);
            _pageLabel = Caption(nav, "", 58, 1, 675, TextCol(), "");
            _pageLabel.isInteractive = false;
            UIButton next = MakeBtn(nav, ">", 44, 24, Loc.T("tip_next_page"), delegate { _page++; ShowPage(snap); });
            next.relativePosition = new Vector3(762, 1);
            ShowPage(snap);
        }

        private static void ShowPage(FullSnapshot snap)
        {
            _bodyScroll.autoLayout = false;
            for (int i = 0; i < Modes.Length; i++) StyleButton(_pills[i], _mode == i);
            for (int i = 0; i < 8; i++)
            {
                _headers[i].text = _titles[i] + (i == _sort ? (_descending ? " ▼" : " ▲") : "");
                _headers[i].textScale = i == _sort ? 0.63f : 0.70f;
            }
            _matches.Clear();
            foreach (LineSnapshot line in snap.Lines)
            {
                int mode = Array.IndexOf(Modes, line.ModeName);
                if (_mode != 0 && _mode != (mode < 0 ? 5 : mode)) continue;
                if (line.Name.IndexOf(_query, StringComparison.OrdinalIgnoreCase) < 0 && !line.LineId.ToString().Contains(_query)) continue;
                _matches.Add(line);
            }
            _matches.Sort(CompareLines);
            int pageSize = LinesPerPage;
            int pages = Math.Max(1, (_matches.Count + pageSize - 1) / pageSize);
            _page = Math.Max(0, Math.Min(_page, pages - 1));
            _pageLabel.text = _matches.Count == 0 ? Loc.T("empty_matching_lines") :
                Loc.F("status_page", _page + 1, pages, _matches.Count);
            PresetThresholds thr = PresetThresholds.Get(Settings.Preset);
            for (int i = 0; i < pageSize; i++)
            {
                int index = _page * pageSize + i;
                if (index >= _matches.Count)
                {
                    if (i < _rows.Count) _rows[i].Panel.isVisible = false;
                    continue;
                }
                LineSnapshot ls = _matches[index];
                LineRow row = i < _rows.Count ? _rows[i] : NewLineRow();
                row.Panel.isVisible = true;
                row.Id = ls.LineId;
                row.Swatch.color = ls.Color;
                row.Set(0, TruncateText(ls.Name, 194f, 0.72f), TextCol(), ls.Name + "\n" + Loc.T("tip_line_details"));
                row.Set(1, Loc.Mode(ls.ModeName), ls.Color, Loc.F("tip_mode_cell", ls.ActiveVehicles, ls.StopCount));
                float minSpd = ls.IsRail ? thr.MinRailSpeedKmh : thr.MinRoadSpeedKmh;
                Color spdCol = !ls.HasSpeed ? MutedCol() : (ls.AvgSpeedKmh < minSpd ? WarnAmber() : GoodGreen());
                string spdText = ls.HasSpeed ? (Strings.FormatSpeed(ls.AvgSpeedKmh) + (ls.CompletedLegs < 6 ? "*" : "")) : "—";
                row.Set(2, spdText, spdCol, ls.HasSpeed ? Strings.TipColSpeed : Strings.TipWarmupSpeed);

                Color hwCol = !ls.HasHeadway ? MutedCol() : (ls.AvgHeadwayMin > thr.MaxHeadwayMin ? WarnAmber() : TextCol());
                string hwText = ls.HasHeadway ? (Loc.F("unit_min_short", ls.AvgHeadwayMin) + (ls.TotalHeadwayGaps < 6 ? "*" : "")) : "—";
                row.Set(3, hwText, hwCol, ls.HasHeadway ? Strings.TipColHeadway : Strings.TipWarmupHeadway);

                Color bCol = !ls.HasBunching ? MutedCol() : (ls.BunchingCV > thr.MaxBunchingCV ? BadRed() : GoodGreen());
                string bText = ls.HasBunching ? (ls.BunchingCV.ToString("F2") + (ls.TotalHeadwayGaps < 8 ? "*" : "")) : "—";
                string bTip = ls.HasBunching ? Strings.BunchingTooltip() : (ls.ActiveVehicles < 2 ? Loc.T("tip_single_vehicle_bunching") : Strings.TipWarmupBunching);
                row.Set(4, bText, bCol, bTip);

                Color pkCol = !ls.HasPeakLoad ? MutedCol() : (ls.PeakLoad >= 0.95f ? BadRed() : (ls.PeakLoad >= 0.70f ? WarnAmber() : GoodGreen()));
                string pkTip = Strings.PeakLoadTooltip();
                row.Set(5, ls.HasPeakLoad ? (Mathf.RoundToInt(ls.PeakLoad * 100f) + "%") : "—", pkCol, ls.HasPeakLoad ? (Loc.F("tip_busiest_stretch", ls.PeakLegLabel, pkTip)) : pkTip);

                Color lbCol = ls.LeftBehind > 0 ? BadRed() : MutedCol();
                row.Set(6, ls.LeftBehind.ToString(), lbCol, Strings.TipColLeftBehind);

                float fbVal = ls.FareboxPctDirect;
                bool fbLow = ls.IsLowSampleFareboxDirect;
                Color fbCol = !ls.HasFarebox ? MutedCol() : (fbVal >= thr.FiscalHighPct ? GoodGreen() : (fbVal <= thr.FiscalLowPct ? WarnAmber() : TextCol()));
                string fbText = ls.HasFarebox ? (Mathf.RoundToInt(fbVal) + "%" + (fbLow ? "*" : "")) : "—";
                row.Set(7, fbText, fbCol, Strings.TipColFarebox);

            }
            for (int i = pageSize; i < _rows.Count; i++) _rows[i].Panel.isVisible = false;
            SyncScrollbarMetrics(Vector2.zero);
        }

        private static void RenderAnalystTransfers(FullSnapshot snap)
        {
            // Widths + 4 * (2+2) = 776 + 16 = 792 <= 810
            AddColHeader(Loc.T("col_from_line"), 290f, UIHorizontalAlignment.Left, Strings.TipTransfers);
            AddColHeader("→", 36f, UIHorizontalAlignment.Center, "");
            AddColHeader(Loc.T("col_to_line"), 290f, UIHorizontalAlignment.Left, Strings.TipTransfers);
            AddColHeader(Loc.T("col_transfers"), 160f, UIHorizontalAlignment.Right, Strings.TipTransfers);

            if (snap.TopTransfers.Count == 0)
            {
                AddEmptyMessage(Loc.T("empty_transfers"));
                return;
            }

            for (int i = 0; i < snap.TopTransfers.Count; i++)
            {
                TransferSnapshot ts = snap.TopTransfers[i];
                UIPanel row = _bodyScroll.AddUIComponent<UIPanel>();
                row.size = new Vector2(InnerWidth - 26f, 26f);
                row.backgroundSprite = "EmptySprite";
                row.color = (i % 2 == 0) ? new Color32(32, 37, 46, 215) : new Color32(27, 32, 40, 215);
                row.autoLayout = true;
                row.autoLayoutDirection = LayoutDirection.Horizontal;
                row.autoLayoutPadding = new RectOffset(2, 2, 2, 2);

                Action openFromLine = new LineSelectBinder(ts.FromLineId).Run;
                Action openToLine = new LineSelectBinder(ts.ToLineId).Run;
                AddTruncatedCell(row, ts.FromName, 290f, UIHorizontalAlignment.Left, TextCol(), ts.FromName + "\n" + Loc.T("tip_origin_line"), openFromLine);
                AddCell(row, "→", 36f, UIHorizontalAlignment.Center, MutedCol(), "");
                AddTruncatedCell(row, ts.ToName, 290f, UIHorizontalAlignment.Left, TextCol(), ts.ToName + "\n" + Loc.T("tip_dest_line"), openToLine);
                AddCell(row, ts.Count.ToString(), 160f, UIHorizontalAlignment.Right, new Color32(92, 185, 224, 255), "");
                WireWheel(row);
            }
        }

        private static void RenderAnalystStopPain(FullSnapshot snap)
        {
            // Widths + 6 * (2+2) = 760 + 24 = 784 <= 810
            AddColHeader(Loc.T("col_line"), 175f, UIHorizontalAlignment.Left, "");
            AddColHeader(Loc.T("col_stop"), 205f, UIHorizontalAlignment.Left, Loc.T("tip_stop_row_jump_header"));
            AddColHeader(Loc.T("col_left_behind"), 100f, UIHorizontalAlignment.Right, Strings.TipColLeftBehind);
            AddColHeader(Loc.T("col_bored"), 80f, UIHorizontalAlignment.Right, Loc.T("tip_stop_col_bored"));
            AddColHeader(Loc.T("col_waiting"), 80f, UIHorizontalAlignment.Right, Loc.T("tip_stop_col_waiting"));
            AddColHeader(Loc.T("cmp_row_headway"), 115f, UIHorizontalAlignment.Right, Strings.TipColHeadway);

            if (snap.StopPain.Count == 0)
            {
                AddEmptyMessage(Loc.T("empty_problem_stops"));
                return;
            }

            for (int i = 0; i < snap.StopPain.Count; i++)
            {
                StopPainSnapshot sp = snap.StopPain[i];
                UIPanel row = _bodyScroll.AddUIComponent<UIPanel>();
                row.size = new Vector2(InnerWidth - 26f, 26f);
                row.backgroundSprite = "EmptySprite";
                row.color = (i % 2 == 0) ? new Color32(32, 37, 46, 215) : new Color32(27, 32, 40, 215);
                row.autoLayout = true;
                row.autoLayoutDirection = LayoutDirection.Horizontal;
                row.autoLayoutPadding = new RectOffset(2, 2, 2, 2);

                ushort nId = sp.StopNodeId;
                Vector3 pos = sp.Position;
                Action focusAction = new StopFocusBinder(nId, pos).Run;

                AddTruncatedCell(row, sp.LineName, 175f, UIHorizontalAlignment.Left, TextCol(), sp.LineName, focusAction);
                string stopText = sp.IsCoLocated ? (Loc.F("stop_shared_curb", sp.StopLabel)) : sp.StopLabel;
                string stopTip = sp.IsCoLocated
                    ? (sp.StopLabel + "\n" + Loc.F("tip_shared_curb", StatsCollector.SharedCurbDistanceMeters))
                    : (sp.StopLabel + "\n" + Loc.T("tip_stop_row_jump"));
                AddTruncatedCell(row, stopText, 205f, UIHorizontalAlignment.Left, TextCol(), stopTip, focusAction);
                ForwardClick(AddCell(row, sp.LeftBehind.ToString(), 100f, UIHorizontalAlignment.Right, sp.LeftBehind > 0 ? BadRed() : MutedCol(), ""), focusAction);
                ForwardClick(AddCell(row, sp.Bored.ToString(), 80f, UIHorizontalAlignment.Right, sp.Bored > 0 ? WarnAmber() : MutedCol(), ""), focusAction);
                ForwardClick(AddCell(row, sp.Waiting.ToString(), 80f, UIHorizontalAlignment.Right, TextCol(), ""), focusAction);
                ForwardClick(AddCell(row, sp.HasHeadway ? (Loc.F("unit_min_short", sp.AvgHeadwayMin)) : "—", 115f, UIHorizontalAlignment.Right, TextCol(), ""), focusAction);

                WireWheel(row);
                row.eventClick += new ActionClickBinder(focusAction, true).OnClick;
            }
        }

        // --- LINE DRILL-DOWN (BUILT ONCE, UPDATED IN PLACE ON AUTO-REFRESH) ---
        private static void RenderDrillDown(LineSnapshot ls)
        {
            _subTabBar.isVisible = true;
            _columnHeaderBar.isVisible = false;
            SetBodyHeight(422f);

            MakeBtn(_subTabBar, Strings.BtnBack, 72f, 24f, Loc.T("tip_btn_back"), OnBackClick);

            UILabel lineTitle = _subTabBar.AddUIComponent<UILabel>();
            lineTitle.autoSize = false;
            lineTitle.size = new Vector2(400f, 24f);
            lineTitle.verticalAlignment = UIVerticalAlignment.Middle;
            lineTitle.textScale = 0.88f;
            lineTitle.textColor = new Color32(238, 244, 250, 255);
            lineTitle.wordWrap = false;
            lineTitle.clipChildren = true;

            ushort openLineId = ls.LineId;
            MakeBtn(_subTabBar, Loc.T("btn_line_info"), 100f, 24f, Loc.T("tip_btn_line_info"), new LineInfoBinder(openLineId).Run);

            UIButton btnPain = MakeBtn(_subTabBar, Loc.T("btn_worst_stop"), 106f, 24f, Loc.T("tip_btn_worst_stop"), _ddCache.PainBinder.Run);
            UIButton btnBunch = MakeBtn(_subTabBar, Loc.T("btn_bunching_spot"), 120f, 24f, Loc.T("tip_btn_bunching_spot"), _ddCache.BunchBinder.Run);

            UIPanel spark = CityRow(48);
            Caption(spark, Loc.T("line_history_heading"), 8, 12, 170, TextCol(), Loc.T("tip_line_history"));
            for (int i = 0; i < 14; i++)
                _ddCache.Spark[i] = Block(spark, 182 + i * 44, 42, 38, 2, GoodGreen(), "");

            // 1) Heat-Map Strip Card
            UIPanel stripCard = _bodyScroll.AddUIComponent<UIPanel>();
            stripCard.size = new Vector2(InnerWidth - 26f, 108f);
            stripCard.backgroundSprite = "EmptySprite";
            stripCard.color = new Color32(30, 36, 46, 235);
            TsplusSetTooltip(stripCard, Strings.TipStripLegend);
            WireWheel(stripCard);

            UILabel stripTitle = stripCard.AddUIComponent<UILabel>();
            stripTitle.text = Loc.T("strip_title");
            stripTitle.textScale = 0.72f;
            stripTitle.textColor = new Color32(195, 210, 226, 255);
            stripTitle.relativePosition = new Vector3(12f, 8f);
            TsplusSetTooltip(stripTitle, Strings.TipStripLegend);
            WireWheel(stripTitle);

            float barX = 16f;
            float barY = 52f;
            float barW = stripCard.width - 32f;
            float barH = 22f;

            float totalLen = Math.Max(1f, ls.TotalLengthMeters);
            float[] segWidths = new float[ls.Legs.Count];
            float rawWidthSum = 0f;
            for (int i = 0; i < ls.Legs.Count; i++)
            {
                float frac = Math.Max(20f, ls.Legs[i].DistanceMeters) / totalLen;
                float w = Math.Max(4f, frac * barW);
                segWidths[i] = w;
                rawWidthSum += w;
            }
            float segScale = (rawWidthSum > barW && rawWidthSum > 0f) ? (barW / rawWidthSum) : 1f;
            float cursorX = barX;

            UIPanel[] segPanels = new UIPanel[ls.Legs.Count];
            UIPanel[] tickPanels = new UIPanel[ls.Legs.Count];
            for (int i = 0; i < ls.Legs.Count; i++)
            {
                float segW = segWidths[i] * segScale;
                if (i == ls.Legs.Count - 1) segW = Math.Max(2f, (barX + barW) - cursorX);

                UIPanel seg = stripCard.AddUIComponent<UIPanel>();
                seg.backgroundSprite = "EmptySprite";
                seg.size = new Vector2(Math.Max(2f, segW - 1f), barH);
                seg.relativePosition = new Vector3(cursorX, barY);
                WireWheel(seg);
                segPanels[i] = seg;

                UIPanel tick = stripCard.AddUIComponent<UIPanel>();
                tick.backgroundSprite = "EmptySprite";
                tick.size = new Vector2(2f, barH + 8f);
                tick.relativePosition = new Vector3(cursorX - 1f, barY - 4f);
                tick.color = new Color32(235, 240, 248, 220);
                WireWheel(tick);
                tickPanels[i] = tick;

                cursorX += segW;
            }

            float lx = 16f;
            lx = AddLegendLabel(stripCard, Loc.T("legend_load"), lx, 84f, 36f);
            lx = AddLegendSwatch(stripCard, LoadToColor(false, 0f), Loc.T("legend_no_data"), lx, 84f, 48f);
            lx = AddLegendSwatch(stripCard, LoadToColor(true, 0.20f), "<35%", lx, 84f, 36f);
            lx = AddLegendSwatch(stripCard, LoadToColor(true, 0.50f), "35-70%", lx, 84f, 44f);
            lx = AddLegendSwatch(stripCard, LoadToColor(true, 0.80f), "70-95%", lx, 84f, 44f);
            lx = AddLegendSwatch(stripCard, LoadToColor(true, 0.98f), "95%+", lx, 84f, 36f);
            lx = AddLegendLabel(stripCard, "|  Vehicles:", lx + 4f, 84f, 66f);
            lx = AddLegendSwatch(stripCard, new Color32(245, 248, 252, 255), Loc.T("legend_moving"), lx, 84f, 44f);
            lx = AddLegendSwatch(stripCard, WarnAmber(), Loc.T("legend_boarding"), lx, 84f, 54f);
            AddLegendSwatch(stripCard, BadRed(), Loc.T("legend_full"), lx, 84f, 32f);

            // 2) Day vs Night Comparison Card (split cleanly into 4 rows)
            UIPanel cmpCard = _bodyScroll.AddUIComponent<UIPanel>();
            cmpCard.size = new Vector2(InnerWidth - 26f, 148f);
            cmpCard.backgroundSprite = "EmptySprite";
            cmpCard.color = new Color32(30, 36, 46, 225);
            cmpCard.autoLayout = true;
            cmpCard.autoLayoutDirection = LayoutDirection.Vertical;
            cmpCard.autoLayoutPadding = new RectOffset(8, 8, 2, 2);
            WireWheel(cmpCard);

            UILabel cmpTitle = cmpCard.AddUIComponent<UILabel>();
            cmpTitle.autoSize = false;
            cmpTitle.size = new Vector2(cmpCard.width - 16f, 18f);
            cmpTitle.verticalAlignment = UIVerticalAlignment.Middle;
            cmpTitle.text = Loc.T("cmp_title");
            cmpTitle.textScale = 0.78f;
            cmpTitle.textColor = new Color32(220, 230, 242, 255);
            WireWheel(cmpTitle);

            AddComparisonRowCells(cmpCard, Loc.T("cmp_col_metric"), Loc.T("filter_day"), Loc.T("filter_night"), Loc.T("filter_all"), true, "");
            UILabel[] cmpSpd  = AddComparisonRowCells(cmpCard, Loc.T("cmp_row_speed"), "", "", "", false, "");
            UILabel[] cmpHw   = AddComparisonRowCells(cmpCard, Loc.T("cmp_row_headway"), "", "", "", false, "");
            UILabel[] cmpLoad = AddComparisonRowCells(cmpCard, Loc.T("cmp_row_peak_load"), "", "", "", false, "");
            UILabel[] cmpRec  = AddComparisonRowCells(cmpCard, Loc.T("cmp_row_farebox"), "", "", "", false, Strings.TipColFarebox);

            // 3) Per-Stop List
            UILabel stopHeader = _bodyScroll.AddUIComponent<UILabel>();
            stopHeader.autoSize = false;
            stopHeader.size = new Vector2(InnerWidth - 26f, 22f);
            stopHeader.verticalAlignment = UIVerticalAlignment.Bottom;
            stopHeader.textScale = 0.76f;
            stopHeader.textColor = new Color32(195, 210, 226, 255);
            stopHeader.text = Loc.T("stops_heading");
            WireWheel(stopHeader);

            UILabel[][] stopCells = new UILabel[ls.Stops.Count][];
            for (int i = 0; i < ls.Stops.Count; i++)
            {
                StopSnapshot ss = ls.Stops[i];
                UIPanel row = _bodyScroll.AddUIComponent<UIPanel>();
                row.size = new Vector2(InnerWidth - 26f, 26f);
                row.backgroundSprite = "EmptySprite";
                row.color = (i % 2 == 0) ? new Color32(34, 40, 50, 210) : new Color32(28, 33, 42, 210);
                row.autoLayout = true;
                row.autoLayoutDirection = LayoutDirection.Horizontal;
                row.autoLayoutPadding = new RectOffset(2, 2, 2, 2);

                ushort nodeId = ss.StopNodeId;
                Action focusStop = new NodeFocusBinder(nodeId).Run;

                UILabel[] cells = new UILabel[6];
                cells[0] = AddTruncatedCell(row, ss.Label, 220f, UIHorizontalAlignment.Left, TextCol(), ss.Label + "\n" + Loc.F("tip_stop_index_jump", ss.StopIndex + 1), focusStop);
                cells[1] = AddCell(row, "", 105f, UIHorizontalAlignment.Left, TextCol(), Strings.TipColHeadway);
                cells[2] = AddCell(row, "", 95f, UIHorizontalAlignment.Left, TextCol(), Loc.T("tip_stop_col_waiting"));
                cells[3] = AddCell(row, "", 120f, UIHorizontalAlignment.Left, MutedCol(), Strings.TipColLeftBehind);
                cells[4] = AddCell(row, "", 95f, UIHorizontalAlignment.Left, MutedCol(), Loc.T("tip_stop_col_bored_short"));
                cells[5] = AddCell(row, "", 125f, UIHorizontalAlignment.Right, new Color32(92, 185, 224, 255), "");
                for (int c = 1; c < 6; c++) ForwardClick(cells[c], focusStop);

                WireWheel(row);
                row.eventClick += new ActionClickBinder(focusStop, true).OnClick;
                stopCells[i] = cells;
            }

            _ddCache.LineId = ls.LineId;
            _ddCache.LegCount = ls.Legs.Count;
            _ddCache.StopCount = ls.Stops.Count;
            _ddCache.TitleLabel = lineTitle;
            _ddCache.BtnPain = btnPain;
            _ddCache.BtnBunch = btnBunch;
            _ddCache.StripCard = stripCard;
            _ddCache.StripBarX = barX;
            _ddCache.StripBarY = barY;
            _ddCache.StripBarW = barW;
            _ddCache.SegPanels = segPanels;
            _ddCache.TickPanels = tickPanels;
            _ddCache.CmpSpd = cmpSpd;
            _ddCache.CmpHw = cmpHw;
            _ddCache.CmpLoad = cmpLoad;
            _ddCache.CmpRec = cmpRec;
            _ddCache.StopCells = stopCells;
            _ddCache.Valid = true;

            UpdateDrillDownInPlace(ls);
        }

        private static void UpdateDrillDownInPlace(LineSnapshot ls)
        {
            if (!_ddCache.IsValidFor(ls)) return;

            int peak = 1;
            foreach (DayBucket bucket in ls.History) peak = Math.Max(peak, bucket.Boardings);
            for (int i = 0; i < 14; i++)
            {
                int index = ls.History.Length - 14 + i;
                UIPanel bar = _ddCache.Spark[i];
                int value = index < 0 ? 0 : ls.History[index].Boardings;
                float height = Math.Max(2f, 38f * value / peak);
                bar.size = new Vector2(38, height);
                bar.relativePosition = new Vector3(182 + i * 44, 43 - height);
                bar.color = index < 0 ? MutedCol() : GoodGreen();
                TsplusSetTooltip(bar, index < 0 ? Loc.T("line_history_empty") : Loc.F("tip_line_history_day", ls.DayNumber - 14 + i + 1, value));
            }
            string fullTitle = Loc.F("line_detail_title", ls.Name, Loc.Mode(ls.ModeName), ls.ActiveVehicles, Strings.FormatDistance(ls.TotalLengthMeters));
            SetTextIfChanged(_ddCache.TitleLabel, TruncateText(fullTitle, 400f, 0.88f));
            TsplusSetTooltip(_ddCache.TitleLabel, fullTitle);

            _ddCache.PainBinder.NodeId = ls.WorstPainStopNode;
            _ddCache.PainBinder.Pos = ls.WorstPainPos;
            if (_ddCache.BtnPain != null) _ddCache.BtnPain.isVisible = (ls.WorstPainStopNode != 0);

            _ddCache.BunchBinder.NodeId = ls.WorstBunchingStopNode;
            _ddCache.BunchBinder.Pos = ls.WorstBunchingPos;
            if (_ddCache.BtnBunch != null) _ddCache.BtnBunch.isVisible = (ls.ActiveVehicles >= 2 && ls.WorstBunchingStopNode != 0);

            for (int i = 0; i < ls.Legs.Count; i++)
            {
                LegSnapshot lg = ls.Legs[i];
                UIPanel seg = _ddCache.SegPanels[i];
                SetColorIfChanged(seg, LoadToColor(lg.HasLoad, lg.AvgLoad));
                TsplusSetTooltip(seg, string.Format(
                    Loc.T("tip_seg_fmt"),
                    lg.FromLabel,
                    lg.ToLabel,
                    Strings.FormatDistance(lg.DistanceMeters),
                    lg.HasLoad ? (Mathf.RoundToInt(lg.AvgLoad * 100f) + "%") : Loc.T("cmp_no_data"),
                    lg.HasLoad ? (Mathf.RoundToInt(lg.PeakLoad * 100f) + "%") : "\u2014",
                    lg.HasSpeed ? Strings.FormatSpeed(lg.AvgSpeedKmh) : Loc.T("cmp_no_data")));

                if (i < ls.Stops.Count)
                {
                    StopSnapshot ss = ls.Stops[i];
                    TsplusSetTooltip(_ddCache.TickPanels[i], string.Format(
                        Loc.T("tip_tick_fmt"),
                        ss.Label,
                        ss.HasHeadway ? (Loc.F("unit_min", ss.AvgHeadwayMin)) : Loc.T("cmp_warming_up"),
                        ss.Waiting, ss.LeftBehind, ss.Bored));
                }
            }

            // Reuse vehicle dot markers in place (zero Destroy/AddUIComponent churn)
            int activeDotIdx = 0;
            for (int i = 0; i < ls.VehicleDots.Count; i++)
            {
                VehicleDotSnapshot dot = ls.VehicleDots[i];
                if (dot.IsDepotRun) continue;

                UIPanel marker;
                MutableVehicleFocusBinder binder;
                if (activeDotIdx < _ddCache.DotMarkers.Count)
                {
                    marker = _ddCache.DotMarkers[activeDotIdx];
                    binder = _ddCache.DotBinders[activeDotIdx];
                }
                else
                {
                    marker = _ddCache.StripCard.AddUIComponent<UIPanel>();
                    marker.backgroundSprite = "EmptySprite";
                    marker.size = new Vector2(10f, 10f);
                    WireWheel(marker);
                    binder = new MutableVehicleFocusBinder();
                    marker.eventClick += binder.OnClick;
                    _ddCache.DotMarkers.Add(marker);
                    _ddCache.DotBinders.Add(binder);
                }

                float dx = _ddCache.StripBarX + Mathf.Clamp01(dot.NormalizedLoopPos) * _ddCache.StripBarW - 5f;
                marker.relativePosition = new Vector3(dx, _ddCache.StripBarY - 16f);
                bool isFull = dot.MaxPax > 0 && dot.Pax >= dot.MaxPax;
                SetColorIfChanged(marker, isFull ? BadRed() : (dot.IsStopped ? (Color)WarnAmber() : (Color)(new Color32(245, 248, 252, 255))));
                binder.VehicleId = dot.VehicleId;
                binder.Pos = dot.Position;
                TsplusSetTooltip(marker, string.Format(
                    Loc.T("tip_vehicle_fmt"),
                    dot.VehicleId, dot.IsStopped ? Loc.T("vehicle_boarding") : Loc.T("vehicle_moving"), dot.Pax, dot.MaxPax));
                marker.isVisible = true;
                activeDotIdx++;
            }
            for (int i = activeDotIdx; i < _ddCache.DotMarkers.Count; i++)
            {
                UIPanel extra = _ddCache.DotMarkers[i];
                if (extra.isVisible)
                {
                    HideComponentTooltip(extra);
                    extra.isVisible = false;
                }
            }

            // Comparison rows (4 distinct rows, clear wording)
            SetTextIfChanged(_ddCache.CmpSpd[0], ls.HasDaySpeed ? Strings.FormatSpeed(ls.DaySpeedKmh) : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpSpd[1], ls.HasNightSpeed ? Strings.FormatSpeed(ls.NightSpeedKmh) : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpSpd[2], ls.HasAllSpeed ? (Strings.FormatSpeed(ls.AllSpeedKmh) + (ls.CompletedLegsAll < 6 ? "*" : "")) : Loc.T("cmp_warming_up"));

            SetTextIfChanged(_ddCache.CmpHw[0], ls.HasDayHeadway ? (Loc.F("unit_min", ls.DayHeadwayMin)) : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpHw[1], ls.HasNightHeadway ? (Loc.F("unit_min", ls.NightHeadwayMin)) : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpHw[2], ls.HasAllHeadway ? (Loc.F("unit_min", ls.AllHeadwayMin) + (ls.TotalHeadwayGapsAll < 6 ? "*" : "")) : Loc.T("cmp_warming_up"));

            SetTextIfChanged(_ddCache.CmpLoad[0], ls.HasDayPeakLoad ? (Mathf.RoundToInt(ls.DayPeakLoad * 100f) + "%") : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpLoad[1], ls.HasNightPeakLoad ? (Mathf.RoundToInt(ls.NightPeakLoad * 100f) + "%") : Loc.T("cmp_collecting"));
            SetTextIfChanged(_ddCache.CmpLoad[2], ls.HasAllPeakLoad ? (Loc.F("cmp_busiest_stretch_pct", Mathf.RoundToInt(ls.AllPeakLoad * 100f))) : Loc.T("cmp_warming_up"));

            string dayRec = FormatFareboxPair(ls.HasDayFarebox, ls.DayFareboxPctDirect, ls.IsLowSampleDayFarebox,
                                              ls.HasDayFareboxFull, ls.DayFareboxPctFull, ls.IsLowSampleDayFareboxFull);
            string nightRec = FormatFareboxPair(ls.HasNightFarebox, ls.NightFareboxPctDirect, ls.IsLowSampleNightFarebox,
                                                ls.HasNightFareboxFull, ls.NightFareboxPctFull, ls.IsLowSampleNightFareboxFull);
            string allRec = FormatFareboxPair(ls.HasAllFareboxDirect, ls.AllFareboxPctDirect, ls.IsLowSampleAllFareboxDirect,
                                              ls.HasAllFareboxFull, ls.AllFareboxPctFull, ls.IsLowSampleAllFareboxFull);
            SetTextIfChanged(_ddCache.CmpRec[0], dayRec);
            SetTextIfChanged(_ddCache.CmpRec[1], nightRec);
            SetTextIfChanged(_ddCache.CmpRec[2], allRec);

            // Per-stop cells updated in place
            for (int i = 0; i < ls.Stops.Count; i++)
            {
                StopSnapshot ss = ls.Stops[i];
                UILabel[] cells = _ddCache.StopCells[i];
                SetTextIfChanged(cells[0], TruncateText(ss.Label, 220f, 0.72f));
                TsplusSetTooltip(cells[0].parent, ss.Label + "\n" + Loc.F("tip_stop_index_jump", ss.StopIndex + 1));
                SetTextIfChanged(cells[1], Loc.F("lbl_headway", (ss.HasHeadway ? (Loc.F("unit_min_short", ss.AvgHeadwayMin)) : "\u2014")));
                SetTextIfChanged(cells[2], Loc.F("lbl_waiting", ss.Waiting));
                SetTextIfChanged(cells[3], Loc.F("lbl_left_behind", ss.LeftBehind));
                SetTextColorIfChanged(cells[3], ss.LeftBehind > 0 ? BadRed() : MutedCol());
                SetTextIfChanged(cells[4], Loc.F("lbl_bored", ss.Bored));
                SetTextColorIfChanged(cells[4], ss.Bored > 0 ? WarnAmber() : MutedCol());
                SetTextIfChanged(cells[5], Loc.F("lbl_transfers", ss.HubTransfers));
                string xferTip = (string.IsNullOrEmpty(ss.TransferBreakdown) ? Loc.T("transfers_none") : ss.TransferBreakdown) +
                    "\n\n" + Strings.TipTransfers;
                TsplusSetTooltip(cells[5], xferTip);
            }
        }
        // --- UI HELPERS ---
        private static float AddLegendLabel(UIPanel parent, string text, float x, float y, float w)
        {
            UILabel l = parent.AddUIComponent<UILabel>();
            l.autoSize = false;
            l.size = new Vector2(w, 16f);
            l.text = text;
            l.textScale = 0.64f;
            l.textColor = new Color32(175, 190, 208, 255);
            l.verticalAlignment = UIVerticalAlignment.Middle;
            l.relativePosition = new Vector3(x, y);
            l.isInteractive = false;
            return x + w + 2f;
        }

        private static float AddLegendSwatch(UIPanel parent, Color c, string text, float x, float y, float labelW)
        {
            UIPanel box = parent.AddUIComponent<UIPanel>();
            box.backgroundSprite = "EmptySprite";
            box.color = c;
            box.size = new Vector2(9f, 9f);
            box.relativePosition = new Vector3(x, y + 3f);
            box.isInteractive = false;
            return AddLegendLabel(parent, text, x + 12f, y, labelW) + 4f;
        }

        private static void ForwardClick(UIComponent child, Action onClick)
        {
            if (child == null || onClick == null) return;
            child.eventClick += new ActionClickBinder(onClick, true).OnClick;
        }

        private static UILabel[] AddComparisonRowCells(UIPanel parent, string c0, string c1, string c2, string c3, bool isHeader, string tip)
        {
            UIPanel row = parent.AddUIComponent<UIPanel>();
            row.size = new Vector2(parent.width - 16f, 20f);
            row.autoLayout = true;
            row.autoLayoutDirection = LayoutDirection.Horizontal;
            row.autoLayoutPadding = new RectOffset(2, 2, 0, 0);
            WireWheel(row);
            Color col = isHeader ? (Color)(new Color32(175, 192, 210, 255)) : (Color)(TextCol());
            AddCell(row, c0, 140f, UIHorizontalAlignment.Left, col, tip);
            UILabel l1 = AddCell(row, c1, 210f, UIHorizontalAlignment.Left, col, tip);
            UILabel l2 = AddCell(row, c2, 210f, UIHorizontalAlignment.Left, col, tip);
            UILabel l3 = AddCell(row, c3, 218f, UIHorizontalAlignment.Left, col, tip);
            return new UILabel[] { l1, l2, l3 };
        }

        private static string FormatFareboxPair(bool hasDir, float dirPct, bool dirLow, bool hasFull, float fullPct, bool fullLow)
        {
            if (!hasDir && !hasFull) return Loc.T("cmp_collecting");
            string dStr = hasDir ? (Mathf.RoundToInt(dirPct) + "%" + (dirLow ? "*" : "")) : "\u2014";
            string fStr = hasFull ? (Mathf.RoundToInt(fullPct) + "%" + (fullLow ? "*" : "")) : "\u2014";
            return Loc.F("cmp_with_depots", dStr, fStr);
        }

        private static UIButton MakeBtn(UIPanel parent, string text, float w, float h, string tooltip, Action onClick)
        {
            UIButton b = parent.AddUIComponent<UIButton>();
            b.size = new Vector2(w, h);
            b.text = text;
            b.tooltip = tooltip;
            StyleButton(b, false);
            b.eventClick += new ActionClickBinder(onClick, false).OnClick;
            return b;
        }

        private static void StyleButton(UIButton b, bool active)
        {
            if (b == null) return;
            b.normalBgSprite = "ButtonMenu";
            b.hoveredBgSprite = "ButtonMenuHovered";
            b.pressedBgSprite = "ButtonMenuPressed";
            b.disabledBgSprite = "ButtonMenuDisabled";
            b.textScale = 0.72f;
            b.color = active ? new Color32(82, 150, 210, 255) : new Color32(68, 78, 92, 255);
            b.textColor = active ? new Color32(255, 255, 255, 255) : new Color32(225, 232, 240, 255);
        }

        private static UILabel AddColHeader(string text, float w, UIHorizontalAlignment align, string tip)
        {
            UILabel l = _columnHeaderBar.AddUIComponent<UILabel>();
            l.autoSize = false;
            l.size = new Vector2(w, 20f);
            l.text = text;
            l.textScale = 0.70f;
            l.textColor = new Color32(180, 196, 214, 255);
            l.textAlignment = align;
            l.verticalAlignment = UIVerticalAlignment.Middle;
            l.tooltip = tip;
            return l;
        }

        private static string TruncateText(string text, float maxWidthPx, float textScale)
        {
            if (string.IsNullOrEmpty(text)) return "";
            float avail = Math.Max(8f, maxWidthPx - 6f);
            float basePx = 8.2f * textScale;
            float total = 0f;
            for (int i = 0; i < text.Length; i++)
            {
                total += CharWidthFactor(text[i]) * basePx;
                if (total > avail)
                {
                    float ellipsisPx = 3f * 0.55f * basePx;
                    float budget = Math.Max(0f, avail - ellipsisPx);
                    float used = 0f;
                    int end = 0;
                    while (end < text.Length)
                    {
                        float w = CharWidthFactor(text[end]) * basePx;
                        if (used + w > budget) break;
                        used += w;
                        end++;
                    }
                    if (end > 0 && char.IsHighSurrogate(text[end - 1])) end--;
                    return end > 0 ? (text.Substring(0, end).TrimEnd() + "...") : "...";
                }
            }
            return text;
        }

        private static float CharWidthFactor(char c)
        {
            if (c >= '\u2E80') return 1.75f;
            if (c == 'W' || c == 'M' || c == 'm' || c == 'w' || c == '@' || c == '%') return 1.45f;
            if (c == 'i' || c == 'l' || c == 'I' || c == '1' || c == '.' || c == ',' || c == ':' || c == ';' || c == '!' || c == ' ' || c == '|' || c == 'f' || c == 't' || c == 'r' || c == 'j') return 0.55f;
            if (char.IsUpper(c)) return 1.15f;
            return 0.90f;
        }

        private static UILabel AddTruncatedCell(UIPanel row, string fullText, float w, UIHorizontalAlignment align, Color col, string tip, Action onClick)
        {
            UIPanel cell = row.AddUIComponent<UIPanel>();
            cell.size = new Vector2(w, 22f);
            cell.autoSize = false;
            cell.clipChildren = true;
            if (!string.IsNullOrEmpty(tip)) TsplusSetTooltip(cell, tip);
            WireWheel(cell);
            if (onClick != null) ForwardClick(cell, onClick);

            UILabel lbl = cell.AddUIComponent<UILabel>();
            lbl.autoSize = false;
            lbl.size = new Vector2(w, 22f);
            lbl.relativePosition = Vector3.zero;
            lbl.text = TruncateText(fullText, w, 0.72f);
            lbl.textScale = 0.72f;
            lbl.textColor = col;
            lbl.textAlignment = align;
            lbl.verticalAlignment = UIVerticalAlignment.Middle;
            lbl.wordWrap = false;
            lbl.isInteractive = false;
            return lbl;
        }

        private static UILabel AddCell(UIPanel row, string text, float w, UIHorizontalAlignment align, Color col, string tip)
        {
            UILabel l = row.AddUIComponent<UILabel>();
            l.autoSize = false;
            l.size = new Vector2(w, 22f);
            l.text = text;
            l.textScale = 0.72f;
            l.textColor = col;
            l.textAlignment = align;
            l.verticalAlignment = UIVerticalAlignment.Middle;
            l.wordWrap = false;
            l.clipChildren = true;
            if (!string.IsNullOrEmpty(tip)) l.tooltip = tip;
            WireWheel(l);
            return l;
        }

        private static void AddEmptyMessage(string msg)
        {
            UILabel l = _bodyScroll.AddUIComponent<UILabel>();
            l.autoSize = false;
            l.wordWrap = true;
            l.autoHeight = true;
            l.width = InnerWidth - 40f;
            l.padding = new RectOffset(14, 14, 18, 18);
            l.text = msg;
            l.textScale = 0.80f;
            l.textColor = new Color32(185, 198, 214, 255);
        }

        private static void HideTooltipsRecursive(UIComponent c)
        {
            if (c == null) return;
            HideComponentTooltip(c);
            for (int i = 0; i < c.childCount; i++)
            {
                HideTooltipsRecursive(c.components[i]);
            }
        }

        private static void ClearChildren(UIComponent parent)
        {
            if (parent == null) return;
            if (parent == _subTabBar)
            {
                ReleaseSearchFocus();
                _searchField = null;
            }
            if (parent == _bodyScroll)
            {
                _rows.Clear(); _matches.Clear();
                _pills = null; _headers = null; _pageLabel = null;
                Array.Clear(_ddCache.Spark, 0, _ddCache.Spark.Length);
            }
            HideTooltipsRecursive(parent);
            while (parent.childCount > 0)
            {
                UIComponent child = parent.components[0];
                parent.RemoveUIComponent(child);
                child.isVisible = false;
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }

        private static void ReleaseSearchFocus()
        {
            if (_searchField != null && _searchField.hasFocus) _searchField.Unfocus();
        }

        private static LineSnapshot FindLine(FullSnapshot snap, ushort lineId)
        {
            for (int i = 0; i < snap.Lines.Count; i++)
            {
                if (snap.Lines[i].LineId == lineId) return snap.Lines[i];
            }
            return null;
        }

        private static void FocusStop(ushort nodeId, Vector3 pos)
        {
            if (ToolsModifierControl.cameraController == null || nodeId == 0) return;
            InstanceID id = new InstanceID();
            id.NetNode = nodeId;
            ToolsModifierControl.cameraController.SetTarget(id, pos, true);
        }

        private static void FocusVehicle(ushort vehicleId, Vector3 pos)
        {
            if (ToolsModifierControl.cameraController == null || vehicleId == 0) return;
            InstanceID id = new InstanceID();
            id.Vehicle = vehicleId;
            ToolsModifierControl.cameraController.SetTarget(id, pos, true);
        }

        private static Color LoadToColor(bool hasData, float load)
        {
            if (!hasData) return new Color32(105, 112, 125, 255);
            if (load < 0.35f) return new Color32(92, 165, 224, 255);
            if (load < 0.70f) return new Color32(86, 189, 114, 255);
            if (load < 0.95f) return new Color32(235, 192, 68, 255);
            return new Color32(224, 78, 72, 255);
        }

        private static Color TextCol() { return new Color32(230, 236, 242, 255); }
        private static Color MutedCol() { return new Color32(145, 158, 174, 255); }
        private static Color GoodGreen() { return new Color32(92, 200, 125, 255); }
        private static Color WarnAmber() { return new Color32(240, 195, 78, 255); }
        private static Color BadRed() { return new Color32(235, 92, 84, 255); }
    }
}
