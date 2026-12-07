# AutoHealth

A Unity 2020.3.16f1 sample of a capped life system with automatic recovery, a life menu and seasonal daily rewards.

## Open the project

1. Open this repository root in Unity Hub using **2020.3.16f1**.
2. Open `Assets/Scenes/SampleScene.unity` (included in Build Settings) and enter Play Mode.
3. Claim the daily reward, then open the heart menu. Use lives, recover one after 20 seconds, or use **Refill** to restore the cap immediately.

Lives, the next recovery deadline and the daily claim are saved in PlayerPrefs. The demo uses device UTC for recovery and the local calendar for rewards; the save is local, not a secure or server-authoritative economy. Recovery can catch up after leaving the app, but never exceeds the configured cap. The same or an earlier calendar date cannot be claimed again. The reward sequence resets on March 1, June 1, September 1 and December 1.

## Tests

With .NET 8 installed, run the dependency-free logic suite:

```sh
dotnet run --project Tests/AutoHealth.LogicTests.csproj
```

Manual Unity smoke checks:

- Open and close the life menu repeatedly, including during animation. No old popup or backdrop should reappear.
- Use lives down to zero, including quickly clicking the control. The counter should never become negative.
- Wait for the next life and confirm that the open menu switches to the right state without reopening a closed menu.
- Use **Refill** both before and during recovery. Confirm `FULL` and no delayed overfill.
- Spend two lives, stop the scene, wait, and enter Play Mode again. Recovery should catch up from the saved deadline.
- Claim a reward, then enter Play Mode again on the same device date. The same-day reward should not reopen.

The original Unity version and third-party project assets are unchanged. Generated files already tracked by the repository were not removed in this gameplay change; the ignore rules are for new generated files.
