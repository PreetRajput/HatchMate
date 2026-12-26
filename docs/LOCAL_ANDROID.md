# Local Android development

HatchMate uses the development computer's LAN address,
`http://192.168.1.3:5000/`, by default. No deployed API URL is required.

The backend binds to `0.0.0.0:5000`, which means it accepts connections on the
computer's network interfaces. The phone must call the computer's actual LAN
address, not `localhost`, `127.0.0.1`, or `0.0.0.0`.

For Wi-Fi testing:

1. Connect the phone and computer to the same Wi-Fi network.
2. Start the backend on the computer.
3. Open `http://192.168.1.3:5000/health` in the phone's browser.
4. Allow inbound TCP port 5000 through the computer firewall if it does not load.

If the computer's LAN address changes, set the optional `api_base_url` preference
to the new address, for example `http://192.168.1.25:5000/`.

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

USB reverse forwarding is an alternative when Wi-Fi access is unavailable; it
is not required for the LAN setup above.
