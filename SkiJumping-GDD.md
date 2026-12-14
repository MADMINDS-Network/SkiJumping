# Ski Jumping | Game design document

**Prototype v0.2 | 14 December 2026 | Mobile | K120 / H135**

The player holds a phone sideways, tilts it to keep a ski jumper balanced and uses one thumb to time take-off and landing. The aim is to fly as far as possible while keeping enough control to land a clean telemark. A long jump with a fall can lose to a shorter, better-executed jump.

Sections 1–6 describe the agreed prototype rules. Section 7 lists values to tune during the first playtest. Section 8 gives the checks to run after each change.

## 1. First playable build

| Element | Scope |
|---|---|
| Target device | Google Pixel 11 Pro, landscape, two-handed grip |
| Hill | One hill with a fixed starting gate, K-point at 120 m and H-point at 135 m |
| Conditions | Repeatable wind across attempts, with a stronger effect in flight |
| Controls | Left/right phone tilt and one bottom-centre action button |
| Camera | Front view at the gate, steady view from behind the jumper during play |
| Results | Distance, judge marks, total score, one coaching cue and **Retry** |

The first playtest should establish whether players can identify what cost them distance or style points and deliberately improve on their next attempt. Retry returns directly to the gate. Hill selection, training menus, competition rounds and standings belong to the full-game design.

## 2. What the player sees and does

| Phase | Player action | Screen feedback |
|---|---|---|
| Gate | Hold the phone comfortably and tap to start early, or wait | Front view and yellow countdown from 30 to 10 seconds |
| Calibration | Hold the phone comfortably for 1-2 seconds | Rear view with **Hold steady** while the game sets neutral tilt |
| Inrun | Tilt left or right to keep the ball centred | Rear view, right-side balance gauge and full bottom bar |
| Take-off | Tap **Jump** once as the bar empties | Balance ball freezes when **Jump** appears |
| Flight | Make small tilt corrections to maintain a stable V | Ball restarts in the centre and responds to airborne forces |
| Approach | Tap **Land** to bring the skis together | Ball freezes when **Land** appears. The vertical bar tracks proximity to the snow even without a tap |
| Landing | Tap the same button once more near the snow for a telemark | Skier's stance shows the resulting landing quality |
| Results | Review the jump and tap **Retry** | Score breakdown and one specific correction |

### Gate

A tap during the yellow countdown or the clock reaching 10 seconds turns the light green. Switch to the rear camera and enter calibration. The start tap belongs to the gate only.

### Calibration

Show **Hold steady** for 1-2 seconds while the skier stays at the gate. Sample the comfortable two-handed grip as neutral, retain it throughout the attempt and begin the inrun automatically. Repeat calibration on each retry.

### Balance and camera

The ball has weight. Small disturbances move it away from centre, and it keeps moving briefly as the player corrects. The player learns to ease off before crossing the centre. Wind acts on the ball even when the phone is steady. Use the same wind conditions on each retry so players can compare their inputs.

Keep the camera steady. Show instability through the athlete's hands, torso and skis. At an inrun edge, the hands wobble and the torso pitches forward. The player can recover. A fall off the side of the ramp is outside this build.

**Freezing the ball** keeps its visible position and clears sideways velocity. **Starting flight** resets both position and sideways velocity to zero. The phone's calibrated neutral remains the same. This lets inrun mistakes affect launch speed while giving the player a fresh balance challenge in the air.

## 3. Inrun and take-off

The skier accelerates automatically. Time spent away from the centre reduces speed, so a last-second correction cannot restore all the speed already lost. At the take-off prompt, freeze balance and give the player a single timing task.

Keep the horizontal bar full for roughly the first 90% of the inrun. Drain it rapidly on the final approach. The ideal press is in the last **0.1% to 0.0%** of fill, including the instant it first reaches zero. Once empty, the bar stays empty. Elapsed time past that instant distinguishes late presses from perfect ones.

| Input | Consequence |
|---|---|
| Early | Take-off power falls gradually as the press moves further ahead of the ideal moment |
| Perfect | Full take-off power for the speed earned on the inrun |
| Late but accepted | Power falls more steeply than for an equally early press. The skier still opens into a V |
| No accepted press | The skier slides off the lip with parallel skis and immediately enters the abandoned-jump sequence |

Score timing from when the player presses, independent of the frame that redraws the bar. A single press commits the take-off. Holding or tapping again cannot improve it.

### Abandoned jump

Keep the ball frozen. Switch directly to **Land** and give the player one quick chance to save the jump. A timely tap produces a low, two-foot crouch. A late or missing tap produces a fall. Skip V-style flight and the telemark attempt. Measure distance at first contact. Only the landing counts towards style marks (section 6).

## 4. Flight

After an accepted take-off, the skis open into a V. Reactivate tilt with the ball centred. Wind has a stronger effect here than on the ramp. A steady flight earns better style marks. Corrections remain possible after a brief excursion to either edge.

If the ball stays pinned to one edge for **about one continuous second**, one ski dips, the V collapses and the jumper rolls sideways into a fall. Moving off the edge before the threshold clears the timer. Separate brief contacts do not accumulate. Once the crash starts, the skier falls to the slope and receives distance and style marks.

When **Land** appears during controlled flight, freeze the ball and stop the edge timer. The player now judges height and ski position.

## 5. Landing

Place a plain vertical proximity bar beside the balance gauge on the right. It fills continuously as the gap to the snow closes, whether or not the player taps **Land**. The first tap reduces lift and speeds up the descent, so the bar fills faster. The skier's animation shows whether the skis are still closing or already parallel.

**First tap — close the skis.** Tapping high above the slope gives the skier time to prepare but sacrifices speed, lift and distance. Waiting preserves the glide and leaves less time for the skis to close. Ignore taps during the closing animation.

**Second tap — attempt a telemark.** The skis must already be together when the low-altitude timing window opens. The player gets one attempt. A successful tap produces a staggered stance with one ski forward and the rear knee bent.

| State at approach or contact | Outcome |
|---|---|
| Skis ready when the window opens and second tap timed correctly | Clean telemark, highest landing quality |
| Skis ready in time but second tap made too early or omitted | Controlled two-foot landing. An early attempt consumes the chance |
| Skis ready when the window opens and second tap arrives after it closes but before touchdown | Controlled two-foot landing |
| Skis finish closing after the window opens but before contact | Low, two-foot crouch |
| No first tap during a normal approach | Skis stay in a V and the skier falls on contact |
| Skis still closing at first contact | Fall |
| Missed take-off | Use the one-tap abandoned-jump rule in section 3 |

The first tap trades distance for preparation time. The second rewards precision. A tap ignored during ski closure does not consume the telemark attempt.

## 6. Scoring and feedback

**Total score = distance points + the three retained judge marks.** Display scores to exactly one decimal place.

### Distance points

Measure every jump at first snow contact, including falls. Round once to the nearest **0.5 m**. Use this distance to calculate points and check the K and H thresholds.

| K120 distance | Distance points | Example |
|---|---|---|
| Up to and including 120.0 m | 0.5 × distance | 20.0 m earns 10.0 points |
| Above 120.0 m | 60.0 + 1.8 × (distance − 120.0) | 130.0 m earns 78.0 points |

The K-point earns 60.0 distance points. Crossing the H-point changes landing marks only. Distance points continue to rise at 1.8 per metre.

### Shared base mark

After an accepted take-off, all five judges start from the same **base mark out of 20.0**. Add up to 10.0 points for flight and up to 10.0 for landing.

**Flight.** Measure the ball's distance from centre on a scale from 0 at the centre to 1 at either edge. A deviation to the left costs as much as the same deviation to the right. Average this distance over time while the player controls the flight. Start when tilt resumes and stop when **Land** appears or a crash begins.

**Flight points = 10 × (1 − average distance from centre).** Keep full precision through the flight, then round once to the nearest **0.5 point**, with halfway values rounded up. A 25% average gives 7.5 points. A 12.5% average gives 8.75, rounded to 9.0.

**Landing.** Use the standard points for the shared base mark. The bonus applies only beyond H, after each judge has assessed the technique.

| Landing outcome | Standard points | Bonus above 135.0 m | Beyond H with no technique adjustment |
|---|---:|---:|---:|
| Clean telemark | 10.0 | +0.0 | 10.0 |
| Controlled two-foot landing | 7.0 | +1.0 | 8.0 |
| Low two-foot crouch | 4.0 | +2.0 | 6.0 |
| Fall | 0.0 | +2.0 | 2.0 |

### Individual marks

The judges have fixed preferences. For flight, judge 1 is strict and judge 4 is forgiving. For landing, judge 2 is strict and judge 5 is forgiving. Judge 3 keeps both categories unchanged. Identical performances earn identical marks.

**Assess technique first.** Each specialist uses their own thresholds for the rounded flight points or standard landing points. Strict judges can subtract 0.5 or 1.0 and forgiving judges can add 0.5 or 1.0. Any judge can leave the score unchanged. Adjust only the relevant category and keep it within 0.0–10.0.

**Apply distance second.** Add the two categories and adjust each judge's mark once.

| Measured distance | Adjustment per judge |
|---|---|
| Below K | Subtract 0.5 for every started 10 m short of 120.0 m. A jump of 110.0–119.5 m loses 0.5, 100.0–109.5 m loses 1.0, and so on |
| K through H, inclusive | No adjustment from 120.0 through 135.0 m |
| Beyond H | Add the landing bonus from 135.5 m onwards |

**Count three marks.** Limit each final mark to **0.0–20.0**. Drop one highest and one lowest mark, even when marks tie. Add the remaining three to the distance points.

**Abandoned jump exception.** Skip flight scoring and the short-jump deduction. A saved crouch earns 4.0 per judge and a fall earns 0.0. At 20.0 m, both earn 10.0 distance points. The save adds 12.0 style points for a total of 22.0. The fall totals 10.0.

### Worked jump

At **135.5 m**, a jumper averages **12.5%** off-centre and lands in a **low crouch**. The shared base is 9.0 for flight plus 4.0 for landing. Each judge adds the same 2.0 bonus after assessing technique. The individual adjustments below are illustrative.

| Judge | Technique adjustment | Calculation | Mark |
|---|---|---|---:|
| 1 · Strict on flight | Flight unchanged | 9.0 + 4.0 + 2.0 | 15.0 |
| 2 · Strict on landing | Landing −0.5 | 9.0 + 3.5 + 2.0 | 14.5 |
| 3 · Balanced | Both unchanged | 9.0 + 4.0 + 2.0 | 15.0 |
| 4 · Forgiving on flight | Flight +0.5 | 9.5 + 4.0 + 2.0 | 15.5 |
| 5 · Forgiving on landing | Landing +1.0 | 9.0 + 5.0 + 2.0 | 16.0 |

Drop 14.5 and 16.0. The remaining marks give 15.0 + 15.0 + 15.5 = **45.5** style points. Distance earns 60.0 + 1.8 × 15.5 = **87.9** points. The result is **133.4**.

### Results

Show one actionable cue alongside the result. For example, “Late take-off. Tap just as the bar empties.” If the skis were still moving at contact, use “Skis still closing. Tap Land earlier.” Keep **Retry** immediately available.

## 7. First playtest tuning

### Judging and distance

- **Judge thresholds** — tune each specialist separately. A proposed starting point for judge 1 is no change at 9.0–10.0 flight points, −0.5 at 7.0–8.5 and −1.0 below 7.0. Set the other specialists' thresholds during testing.
- **Flight** — start with the linear calculation in section 6. Compare short wobbles with sustained imbalance. For falls between K and H, use roughly 7.0–10.0 per judge after an excellent flight and 1.0–3.0 after a disastrous flight as guides.
- **Landing and hill** — start with H135 and the landing values in section 6. Record how often skilled players exceed H. Check that a clean telemark still rewards earlier preparation, especially on long jumps.

### Values to tune on the phone

- **Tilt** — neutral tolerance, sensitivity, inertia, disturbance strength and speed lost off-centre.
- **Take-off** — drain duration, practical timing tolerance around zero, late cutoff and early versus late power loss. Verify that the ideal press is achievable at the device's frame rate.
- **Flight** — wind response and the continuous edge threshold, starting at about one second.
- **Landing** — height at which **Land** appears, ski-closing duration, telemark window and abandoned-jump save time.

## 8. Playtest checks

### Jump sequence

| Trial | Expected behaviour |
|---|---|
| Hold the phone at a comfortable angle, then start by tap and by countdown on separate runs | Both switch to the rear view on green, show Hold steady for 1-2 seconds and start automatically with the new neutral tilt |
| Spend half the inrun off-centre, then recover | Speed is lower than on a centred run. The flight ball starts centred with no sideways drift |
| Press just early, at zero and equally late with matching speed | The perfect attempt launches strongest. The late attempt loses more power than the early one |
| Skip Jump, then try saving once and missing once | Both attempts skip V-style flight. The crouch earns 12.0 style points and the fall earns 0.0, regardless of distance |
| Touch an edge briefly twice, then hold it continuously on a separate flight | Brief contacts allow recovery. Sustained imbalance triggers the roll and fall |
| Tap during ski closure, then time a valid telemark | The intermediate tap is ignored and the valid attempt still works |
| Have the skis ready when the window opens. Tap before the window, after it closes but before contact, or skip the second tap on separate runs | All three give a controlled two-foot landing. An early tap uses up the attempt |
| Close the skis progressively later across three runs | A telemark is first possible, then only a crouch, then a fall |
| Skip both landing taps after a normal take-off | The bar fills to touchdown and the skier falls with skis in a V |
| Tap **Retry** and repeat the same inputs and timing with the same grip | The attempt starts at the gate with fresh calibration, timers, inputs and balance. The same performance earns the same five marks |

### Scoring checks with fixed inputs

| Trial | Expected behaviour |
|---|---|
| Score 20.0, 120.0 and 120.5 m | Award 10.0, 60.0 and 60.9 distance points respectively |
| Spend half the flight 25% left of centre and half 25% right | Flight earns 7.5. The frozen ball's position during approach leaves that score unchanged |
| Average 12.5% off-centre, then repeat with a longer flight and the same average | Both earn 9.0 before judge adjustments. Time after a crash begins or **Land** appears has no effect |
| Make first contact at 119.8, 135.2 and 135.3 m | The measured distances are 120.0, 135.0 and 135.5 m. None incurs a deduction. Only the last earns a bonus for a controlled two-foot landing |
| Score perfect technique at 109.5, 110.0, 119.5 and 120.0 m | Maximum marks are 19.0, 19.5, 19.5 and 20.0 respectively |
| Compare all four landings at 135.0 and 135.5 m with the same flight and technique adjustments | Each judge gains 0.0 for telemark, 1.0 for controlled two-foot, 2.0 for crouch or 2.0 for a fall |
| Give a flight specialist a +1.0 adjustment on 9.5 flight points | Flight stops at 10.0. Landing points stay unchanged |
| Fall at 90.0 m with 1.0 point after technique adjustments | A 1.5 deduction leaves a 0.0 mark. The jump keeps its 45.0 distance points |
| Supply tied marks of 17.0, 17.0, 18.0, 19.0 and 19.0 | Drop one 17.0 and one 19.0. The three remaining marks contribute 54.0 |
| Check addition at 126.5 m with supplied marks of 17.5, 18.0, 18.0, 18.5 and 19.0 | Keep 18.0 + 18.0 + 18.5. The total is 71.7 + 54.5 = 126.2 |
| Reproduce the worked jump using its example adjustments | Drop 14.5 and 16.0. The result reads 133.4 |
