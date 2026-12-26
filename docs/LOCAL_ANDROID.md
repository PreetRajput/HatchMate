# Local Android development

HatchMate uses the local API at `http://localhost:5000/` by default. No deployed
API URL is required.

Connect the physical Android device over USB, enable USB debugging, start the
backend on the computer, and run:

```bash
./scripts/connect-android-local.sh
```

The script runs:

```bash
adb reverse tcp:5000 tcp:5000
```

That makes `localhost:5000` inside the Android app forward to `localhost:5000`
on the development computer. Keep the USB connection active while testing.

If the device is not connected over USB, localhost cannot reach the computer.
In that case, set the optional `api_base_url` preference to the computer's LAN
address, for example `http://192.168.1.25:5000/`, and allow port 5000 through
the firewall.
