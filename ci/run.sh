#!/usr/bin/env bash
# usage: run.sh <signed apk> <output folder>
# Runs every case in its own app process on the booted emulator, takes pictures and reads the open clock
apk="$1"
output="$2"
package="com.example.timepickerformatrepro"
mkdir -p "$output"
[ -n "$apk" ] || { echo "No signed APK found."; exit 1; }

timeout 300 adb install -r "$apk" || { sleep 10; timeout 300 adb install -r "$apk"; } || exit 1
{ echo "API $(adb shell getprop ro.build.version.sdk | tr -d '\r')"; adb shell getprop ro.build.fingerprint | tr -d '\r'; } | tee "$output/device.txt"

# The device asks for a 24-hour clock, so a clock with AM and PM comes from the app
previousClock=$(adb shell settings get system time_12_24 | tr -d '\r')
restoreClock() {
    if [ "$previousClock" = null ]; then
        adb shell settings delete system time_12_24
    else
        adb shell settings put system time_12_24 "$previousClock"
    fi
}
trap restoreClock EXIT
adb shell settings put system time_12_24 24
adb logcat -G 16M

for case in default HH-mm H-mm culture-es-ES HH-mm-ss workaround-es-ES; do
    log="$output/$case.log"
    adb logcat -c
    # Streamed to the file, because a dump of the whole buffer can be cut off on a busy emulator
    adb logcat -v threadtime > "$log" &
    logcat=$!
    adb shell am start -W -S -n "$package/.MainActivity" --es case "$case" > /dev/null

    pictured=" "
    deadline=$((SECONDS + 120))
    while [ $SECONDS -lt $deadline ]; do
        for step in $(grep -a "REPRO $case STEP " "$log" | awk '{print $NF}' | tr -d '\r'); do
            [[ "$pictured" == *" $step "* ]] && continue
            pictured+="$step "
            sleep 1
            adb exec-out screencap -p > "$output/$case-$step.png"
            if [ "$step" = clock ]; then
                screen="$output/$case-clock.xml"
                adb shell rm -f /sdcard/screen.xml
                timeout 60 adb shell uiautomator dump /sdcard/screen.xml && adb pull /sdcard/screen.xml "$screen" > /dev/null
                shows() { grep -qsE "$1" "$screen" && echo true || echo false; }
                echo "REPRO $case screen clockOpen=$(shows 'android:id/timePicker|material_timepicker') amPm=$(shows 'android:id/am_label|material_clock_period_am_button|text="AM"')" | tee -a "$output/facts.txt"
            fi
        done
        grep -aqE "REPRO $case (DONE|FAILED)|E AndroidRuntime: +Process: $package," "$log" && break
        sleep 0.5
    done
    sleep 1
    kill $logcat 2> /dev/null
    grep -a " I REPRO " "$log" | sed 's/^.* I REPRO *: //' | tee -a "$output/facts.txt"
    grep -a "E AndroidRuntime" "$log" | head -30 | tee -a "$output/facts.txt"
    adb shell am force-stop "$package"
done
