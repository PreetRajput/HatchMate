#!/usr/bin/env bash
set -euo pipefail

if ! command -v adb >/dev/null 2>&1; then
    echo "adb was not found. Install Android platform-tools and add adb to PATH." >&2
    exit 1
fi

if ! adb get-state >/dev/null 2>&1; then
    echo "No Android device is connected. Enable USB debugging and accept the device prompt." >&2
    exit 1
fi

adb reverse tcp:5000 tcp:5000
echo "Android device localhost:5000 now forwards to this computer's localhost:5000."
