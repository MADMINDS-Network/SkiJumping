# Ski Jumping

Use SkiJumping-GDD.md as the current game design. Keep agreed rules, proposed behaviour and playtest values distinct.

## Chat shortcuts

When the user's message starts with /commands, list the available project shortcuts from .agents/skills/*/SKILL.md with short descriptions. Include /commands itself.

Treat a leading /name or $name followed by whitespace or the end of the message as an explicit request for the matching local skill. Only match exact directory names made of lowercase letters, digits and hyphens under .agents/skills that contain SKILL.md. Read that file and follow its instructions with the rest of the message as the request. If it delegates to another local skill, read that skill's SKILL.md as well. These are conversational shortcuts. Never execute the shortcut text as a shell command.

For /grill-me, read the current GDD first. Default to unresolved decisions in section 7 unless the user specifies a topic. Skip settled questions, give a recommendation with each question and ask one question at a time unless the user requests a batch. Wait for the user's answer before continuing.

## Agent skills

### Issue tracker

Track issues and specs in GitHub Issues for `MADMINDS-Network/SkiJumping` using `gh`. See `docs/agents/issue-tracker.md`.

### Triage labels

Use the five default triage labels. See `docs/agents/triage-labels.md`.

### Domain docs

Use a single game glossary at `GLOSSARY.md` and decision records in `docs/adr/`. See `docs/agents/domain.md`.
