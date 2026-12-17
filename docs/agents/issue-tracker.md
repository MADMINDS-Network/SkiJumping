# GitHub Issues

Publish issues and specs to `MADMINDS-Network/SkiJumping` using `gh` from this checkout.
Before the first issue creation in a session, run `gh repo view --json nameWithOwner`.
If the target differs, confirm it with the user before filing anything.

**PRs as a request surface: no.**

## Working with issues

- Create with `gh issue create --title "..." --body-file -` and supply the body on standard input.
- Read with `gh issue view <n> --json number,title,body,labels,comments`.
- List with `gh issue list --state open` and filter with `--label` as needed.
- Change labels with `gh issue edit <n> --add-label "..."` or `--remove-label "..."`.
- Explain a resolution with `gh issue comment <n> --body "..."` before `gh issue close <n>`.
- For an ambiguous number, try `gh pr view <n>` first, then `gh issue view <n>`.

## Relationships

- Use `gh issue create --parent <parent>` or `gh issue edit <parent> --add-sub-issue <child>`.
- Use `gh issue create --blocked-by <n>` or `gh issue edit <child> --add-blocked-by <n>`.
- Check open blockers with `gh api 'repos/{owner}/{repo}/issues/<n>' --jq .issue_dependencies_summary.blocked_by`.
  Work is unblocked when every blocker is closed.
- If native relationships are unavailable, put `Part of #<parent>` or `Blocked by: #<n>` at the top of the child body.

## Wayfinding

Use one `wayfinder:map` issue with notes, decisions and open questions.
Link child issues and label each `wayfinder:research`, `wayfinder:prototype`, `wayfinder:grilling` or `wayfinder:task`.
If sub-issues are unavailable, maintain a task list on the map.
Choose the first open, unassigned child in map order with no open blockers.
Claim it with `gh issue edit <n> --add-assignee @me`.
On resolution, comment, close the child and add a short decision with a link to the map's decision log.
