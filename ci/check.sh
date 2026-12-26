#!/usr/bin/env bash
# usage: check.sh <output folder of run.sh>
# Passes only when the bug shows, the controls are right and the workaround works
facts="$1/facts.txt"
failures=0

# Sets text and expected from the case's line for the stage
read_stage() {
    local line
    line=$(grep -a "^REPRO $1 stage=$2 " "$facts" | head -1)
    text=$(sed -n 's/.* text="\([^"]*\)".*/\1/p' <<< "$line")
    expected=$(sed -n 's/.* expected="\([^"]*\)".*/\1/p' <<< "$line")
}

report() {
    local verdict=PASS
    [ "$1" = 0 ] || { verdict=FAIL; failures=$((failures + 1)); }
    echo "$verdict $2: text=\"$text\" expected=\"$expected\""
}

# usage: check_bug <culture> <stage> <English text>
check_bug() {
    read_stage "Slash_$1" "$2"
    [ "$text" = "$3" ] && [ -n "$expected" ] && [ "$expected" != "$3" ]
    report $? "bug shows, Slash_$1 $2"
}

# usage: check_right <case> <stage> <English day name>
check_right() {
    read_stage "$1" "$2"
    [ -n "$text" ] && [ "$text" = "$expected" ] && [[ "$text" != "$3"* ]]
    report $? "text is right, $1 $2"
}

for culture in fr-FR de-DE; do
    check_bug "$culture" shown "Fri 02/Jan/2026"
    check_bug "$culture" changed "Wed 04/Mar/2026"
    for kind in Dash Workaround; do
        check_right "${kind}_$culture" shown Fri
        check_right "${kind}_$culture" changed Wed
    done
done

echo "$failures failed"
[ "$failures" = 0 ]
