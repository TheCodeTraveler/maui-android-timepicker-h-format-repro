#!/usr/bin/env bash
# usage: check.sh <facts.txt of run.sh> <UseMaterial3: false or true>
# BUG: the bug shows. CONTROL: a 24-hour clock opens. FIX: what the workaround must do.
facts="$1"
material3="$2"
failed=0

# usage: expect <description> <case> <amPm on the open clock> <text the app's line must contain>...
expect() {
    local description="$1" case="$2" amPm="$3" line text result=OK
    shift 3
    grep -aqxF "REPRO $case screen clockOpen=true amPm=$amPm" "$facts" || result=FAIL
    grep -aq "^REPRO $case DONE" "$facts" || result=FAIL
    line=$(grep -a "^REPRO $case format=" "$facts" | tail -1 | tr -d '\r')
    for text in "$@" "handler=$handler" "deviceUses24HourClock=True"; do
        [[ "$line " == *" $text "* ]] || result=FAIL
    done
    echo "$result $description ($case, AM/PM on the clock: $amPm)"
    [ "$result" = OK ] || failed=1
}

if [ "$material3" = true ]; then
    handler=TimePickerHandler2
else
    handler=TimePickerHandler
fi

expect "CONTROL: the default Format follows the device" default false "format=t"
expect "CONTROL: HH:mm opens a 24-hour clock" HH-mm false "format=HH:mm" "fieldText=19:05"
expect "BUG: H:mm shows 19:05 and opens a clock with AM and PM" H-mm true "format=H:mm" "fieldText=19:05"
expect "BUG: the es-ES short time pattern does the same" culture-es-ES true "format=H:mm" "fieldText=19:05"
if [ "$material3" = true ]; then
    expect "BUG: with Material 3, HH:mm:ss opens a clock with AM and PM" HH-mm-ss true "format=HH:mm:ss" "fieldText=19:05:00"
else
    expect "CONTROL: with Material 2, HH:mm:ss opens a 24-hour clock" HH-mm-ss false "format=HH:mm:ss" "fieldText=19:05:00"
fi
expect "FIX: the workaround opens a 24-hour clock" workaround-es-ES false "format=HH:mm" "fieldText=19:05"

exit "$failed"
