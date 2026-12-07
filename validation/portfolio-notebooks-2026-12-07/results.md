# Portfoliobox experiment-card briefs — December7,2026

Prepared on `feat/portfolio-experiment-notebooks`, isolated worktree `outputs/portfoliobox-polish-source`, from local `origin/main` at a986695. This is an unpublished source/design review. No Portfoliobox content, saved admin page, public artifact, domain or navigation setting was changed.

## User-visible change

Every experiment card keeps its distinct mechanism artwork, practical applications and existing destination. The generic “What will I learn?” disclosure becomes three compact, independently operated brief choices:

- **Try a change:** one useful tuning action.
- **Read the evidence:** the named comparison to inspect.
- **Find the limit:** the actual stress/failure lesson.

Only the chosen brief opens. Selecting it again closes it; other cards retain independent choices. Uses existing project-specific guidance, semantic buttons/controlled regions, visible focus,14px controls,16px explanation text and minimum44px targets. Mobile choices stack. No dependency, timer, requestAnimationFrame loop, extra simulation or external service was added.

The existing Experience & Skills consolidation, Contact source-repository link, degree-free About wording, custom-domain route registry, project artwork and learning paths remain intact. Admin was observed read-only in native Chrome, already logged in:four navigation items and **21live experiments**. No duplicate career page was created.

## Executed checks

- Production **mirror static build passed**,22project routes.
- TypeScript check passed.
- All **199 existing Node tests passed**, zero failures,3387.418ms. This branch is based on merged source; the200-test count on the separate IK-guidance branch is not this run.
- Static audit:22prepared project entries,66 notebook buttons,97unique DOM ids, all aria-controls references resolve. Contact points to `github.com/pritchoudhary/unity-engineering-lab`; About keeps Game Development and omits B.A.
- Actual native Chrome desktop review opened/switches all three brief types, verified two cards can hold different brief types, and tested Enter to collapse / Space to reopen. Suggested moving-target search produced two results.
- Actual Chrome DevTools responsive viewport **390×844**:single-column cards, stacked controls and wrapped explanation remained within the captured viewport. Physically selected each of Try/Read/Limit in the mobile view. Initial width-entry attempts briefly produced90/1; neither is reported as the390px result. The field was explicitly corrected and observed as390.
- Actual **1280×800** responsive viewport:two-column cards, controls and expanded limit brief reviewed. No overlap or horizontal overflow was observed in these captured card regions. This is not an exhaustive whole-site accessibility/layout audit.
- Browser Console showed a nonfatal repeated unused CSS preload warning for the existing Career-page stylesheet `606c2b6825058f4f.css`. No application error was observed in the inspected console interval. Do not call this a clean-console result or assume real-world latency/FPS.
- Temporary localhost3091server respondedHTTP200 and was stopped with the owned terminal session's Ctrl-C after checks. The preview tab was closed, DevTools exited, and Chrome returned to the untouched Portfoliobox admin.

IAB/direct browser providers were unavailable in this child session; browser review used the native Chrome app through the authorized exclusive computer-use slot. No native Unity action occurred.

## Payload evidence

Same-source before/after mirror builds; gzip level9 of homepage HTML plus its statically referenced JS/CSS:

| | Gzip bytes |
|---|---:|
| Baseline |238248|
| Candidate |239990|
| Change |+1742|

`baseline-assets.json` and `candidate-assets.json` identify each measured file. This excludes dynamic route prefetches and Portfoliobox parent resources. It is a reproducible artifact-size comparison, **not measured browser transfer, input latency, FPS or a zero-lag guarantee**. No new dependencies were installed; existing workspace dependencies were reused for the build.

Raw actual browser captures remain locally in sibling `outputs/portfoliobox-notebook-review-2026-12-07/` (`desktop-comparison-and-limit.png`, `desktop-1280-limit.png`, `mobile-390-limit.png` and matching AX state files). They include browser chrome, so they are intentionally not committed to the public source repository. No admin-state dump was saved to the public branch.

## Release boundary

The prepared source has22merged implementations; the public portfolio still has21. IK has no registered native public wrapper and remains in `pendingNativePages`. **Do not publish this entire22-project mirror without explicit approval for that release.** A release limited to the existing21projects can apply this bounded card change to the verified21-project release source instead. Any approved future artifact must retain the previous release's immutable `_next/static` assets during the cache transition, as documented in PUBLISHING.md. The normal Portfoliobox embed architecture and custom domain remain unchanged.

Current milestone does not complete the larger gallery/experiment art direction or measured performance plan. Next:owner design review, then exact-scope release approval and actual embedded-site QA before publication.
