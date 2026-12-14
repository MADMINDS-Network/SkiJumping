# Ski Jumping

A 3D mobile ski jumping game. Tilt the phone to balance the jumper and use one thumb to time take-off and landing.

The first playable build will cover one K120 / H135 hill, from the starting gate to the score breakdown and **Retry**. The project is currently in design.

## Project guide

- [Game design document](SkiJumping-GDD.md) covers the agreed mechanics, values to tune in section 7 and playtest checks in section 8.
- [Project instructions](AGENTS.md) explain the chat shortcuts. Type `/commands` in chat to list them.

## Working from a fresh checkout

The project pins its agent skills in [skills-lock.json](skills-lock.json). To restore the shortcuts on another machine with Node.js and npm, run this in the project root.

```sh
npx skills@1.10.1 install --frozen-lockfile
```

Git LFS handles binary source assets listed in [.gitattributes](.gitattributes). The gameplay reference clip at `reference/jump.mp4` stays local.
