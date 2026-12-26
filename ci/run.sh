#!/usr/bin/env bash
# usage: run.sh <Repro.app> <output folder>
# Runs every case in its own app on a new simulator, keeps the log lines and takes pictures
app="$1"
output="$2"
bundle="com.example.datepickerformatculturerepro"
mkdir -p "$output"
[ -n "$app" ] || { echo "No app found."; exit 1; }

device=$(xcrun simctl create repro com.apple.CoreSimulator.SimDeviceType.iPhone-17-Pro com.apple.CoreSimulator.SimRuntime.iOS-27-2) || exit 1
trap 'xcrun simctl delete "$device"' EXIT
xcrun simctl bootstatus "$device" -b > /dev/null
xcrun simctl install "$device" "$app" || exit 1
xcrun simctl getenv "$device" SIMULATOR_RUNTIME_VERSION | tee "$output/ios-version.txt"

for case in Slash_fr-FR Dash_fr-FR Workaround_fr-FR Slash_de-DE Dash_de-DE Workaround_de-DE; do
    log="$output/$case.log"
    : > "$log"
    SIMCTL_CHILD_REPRO_CASE=$case xcrun simctl launch --console --terminate-running-process "$device" "$bundle" > "$log" 2>&1 &
    launch=$!
    pictured=" "
    for _ in $(seq 1 450); do
        kill -0 $launch 2> /dev/null || break
        # iOS puts the time and the process name before each line that the app writes
        for step in $(grep -a "REPRO $case STEP " "$log" | awk '{print $NF}' | tr -d '\r'); do
            if [[ "$pictured" != *" $step "* ]]; then
                xcrun simctl io "$device" screenshot "$output/$case-$step.png"
                pictured+="$step "
            fi
        done
        sleep 0.2
    done
    if kill -0 $launch 2> /dev/null; then
        echo "REPRO $case TIMEOUT" >> "$log"
        xcrun simctl terminate "$device" "$bundle"
    fi
    wait $launch
    grep -a "REPRO $case " "$log" | sed "s/^.*REPRO $case /REPRO $case /" | tr -d '\r' | tee -a "$output/facts.txt"
done
cp ~/Library/Logs/DiagnosticReports/Repro* "$output/" 2> /dev/null
exit 0
