# Portfoliobox publishing

Last reviewed: November 24, 2026.

The public portfolio remains at https://www.pritishchoudhary.com/ on the existing Portfoliobox account. Engineering Lab is the start page. The user explicitly authorized publication and the full website redesign, with the portfolio restricted to Unity Engineering Lab and Portfolio/Resume removed from navigation.

## Architecture and public routes

Portfoliobox serves the domain, native header/navigation and page descriptions. Each current page embeds its corresponding static app from the free GitHub Pages site. This preserves working controls and the repository's design without changing DNS, buying hosting or cancelling Portfoliobox.

| Navigation | Portfoliobox route | Embedded app route |
| --- | --- | --- |
| Engineering Lab | / and /engineeringlab | https://pritchoudhary.github.io/ |
| About | /about | https://pritchoudhary.github.io/about/ |
| Experience | /experience | https://pritchoudhary.github.io/experience/ |
| Skills | /capabilities | https://pritchoudhary.github.io/skills/ |
| Contact | /connect | https://pritchoudhary.github.io/contact/ |

The public static-artifact repository is https://github.com/pritchoudhary/pritchoudhary.github.io. Commit `1d9f921` deployed successfully through GitHub Pages and was verified inside Portfoliobox. The source and Unity project are now public in unity-engineering-lab, following the user’s explicit November 24 visibility request. Only compiled browser output ships to the static-artifact repository, with `.nojekyll`; no resume PDF, phone/email, native Unity assets, private documentation, source maps or local paths are included.

The previous Portfolio and Resume menu entries were removed. Old About Me, Work Experience, Skills and Contact links were replaced with the rebuilt pages above. Existing old pages and project assets were preserved; this is navigation retirement, not permanent deletion. The old repository archive is no longer displayed as portfolio content. Existing LinkedIn/GitHub links remain available through the new Contact page. Legacy social, share, follow, like and RSS widgets were switched off, retaining saved values.

## Classic editor findings

Source HTML keeps supported markup and inline styles but strips script elements and event handlers. A public slider probe moved without updating its output; it did not execute JavaScript. That probe page was repurposed as Engineering Lab, so there is no separate throwaway test page. The editor exposes global CSS/JavaScript options but its CSS panel says “Contact support to use this feature.” No support message, upgrade or purchase was made.

Use the normal Source editor to edit embeds. Preserve a page's existing VERIFY marker if present; do not copy that marker to another page. The saved wrappers for the new profile pages are in validation/portfolio-rebuild-2026-11-24/portfoliobox-wrappers.json. Portfoliobox adds its own marker to newly saved pages.

The native style uses the Wide → Left menu layout, a plain #f7f6f0 background, Open Sans navigation/desktop logo and zero letter spacing. Native heading/paragraph/navigation colors are #25372d. Links, active navigation and hover use #a13618 (content-link hover uses dark green). The separate mobile logo is dark green and the mobile menu surface is light. The former #4fcf8d active color had 1.82:1 calculated contrast on this background; its replacement has 6.35:1, and dark green has 11.66:1. These are color-pair calculations, not a full accessibility certification.

## Reproducing a browser release

From the source checkout, run:

```sh
SITE_ORIGIN=https://pritchoudhary.github.io LAB_EMBED_MIRROR=1 npm run build
npm run typecheck
npm test
```

Audit `out/` before copying it to the generated-artifact repository. Keep that repository's `.git`, replace generated files from `out/`, retain `.nojekyll`, commit and push. Never copy the entire source checkout. Confirm the GitHub Pages build is `built` at the pushed commit, then check the actual Portfoliobox routes and at least one live experiment.

The mirror build uses its own origin for metadata and `noindex, follow`; the Portfoliobox domain is the public entry point. Portfoliobox controls the outer page metadata and sharing appearance. The app social-preview image does not establish that Portfoliobox's own Open Graph image has been updated. Four LinkedIn drafts are prepared for manual copy/paste in docs/linkedin; none has been posted or scheduled.

## Actual validation and limits

November 24: production static build, TypeScript and all 61 existing tests pass. The five app pages were checked at desktop/mobile widths; no horizontal overflow was observed. The live parent site was checked at 1280 px and 390 px. All five native routes opened the correct content, desktop active links used the dark rust color, and the mobile menu opened and navigated to About. Live Steering's 2 m preset produced 0.02 m overshoot, 5.27 s settling and a completed challenge while the address remained on the user's domain. Final browser warning/error log was empty. Actual stills and JSON results are in validation/portfolio-rebuild-2026-11-24.

Portfoliobox embeds have their own scrolling and an explicit full-window fallback link. The platform strips the supplied iframe title attribute, and its native mobile menu lacks a normal button accessibility role; keyboard/accessibility remediation remains a platform limitation to review. It determines mobile mode at load, so responsive QA reloads after viewport changes. A full accessibility audit, performance audit and the outer site's social sharing image are not claimed complete. Legacy URLs remain reachable because content was retained.

No new native Unity, player or WebGL validation occurred during this publishing work. These remain JavaScript browser lessons with separately documented native Unity implementations. No YouTube footage was recorded, and no content was uploaded or posted externally beyond the authorized portfolio publication.

An earlier private, unpublished Sites draft and separate source checkout exist, but they were not deployed or connected to this domain. Continue on Portfoliobox unless the user changes this preference.

## November 24 accelerated content batch

The source now contains ten browser projects, the revised Lumos/TIMS career facts, and the Contact source-repository destination. The current native studio work is separate from the browser release. The planned creative teaching/performance redesign is described in EXPERIENCE-REDESIGN.md; do not report planned budgets as measured embedded-site performance. Actual artifact commit and live checks are recorded in PROGRESS.md when the release completes.

The ten-project content update is now published: generated-artifact commit c48fab4 reports built, source commit 2c1c62c passed GitHub validation. Portfoliobox's native count and About/Experience descriptions were updated. Live custom-domain checks verified the new lesson, current role and private source-repository Contact destination. See validation/ten-project-release-2026-11-24. The source repository is still private; making it public was not performed.

The user subsequently authorized changing unity-engineering-lab itself to public, and GitHub reported isPrivate=false. Source visibility now differs from the earlier publishing checkpoints. The compiled-artifact repository remains the browser deployment source. Contact/footer copy identifies the source as public. No Portfoliobox/domain migration or paid service was added.


## Current playable introduction release — November 24

Source implementation 097d3ec passed GitHub validation. Generated artifact 65a61f4 was confirmed built by GitHub Pages, then checked on the actual Portfoliobox domain. The homepage now includes the playable spring introduction; the full spring suite opens on request and the three system studies calculate in a worker. The Contact source link and public-source copy were checked live. See validation/public-experience-2026-11-24/results.md for actual desktop/mobile results and screenshots. Temporary local preview servers were stopped. Earlier private-source statements above describe historical checkpoints; the source is now public.

## December1 — approved13-project release

PRs7/8 merged after passing checks with explicit user approval. Source merge a1ab220 produced audited static artifact a664cf0; GitHub Pages reported built. Actual custom-domain Chrome review showed13projects, working FSM and Utility AI inputs, and About education without the degree title. All13hosted routes returnedHTTP200. Release evidence is retained in sibling outputs/lab-release-2026-12-01. Navigation Cost Field Debugger subsequently merged through approved PR9 at6e862f2; this does not itself publish a14thproject.


## December 1 — Noise merged, terrain reviewed

User approved PR10 merge; source squash ad90496 includes reviewed project15. Project16 terrain is now browser/Editor reviewed on its feature branch. The live static artifact remains a664cf0 with13projects; new source merges do not deploy the mirror. Portfoliobox discovery/wrapper preparation is isolated in sibling outputs/portfoliobox-next for review.


## December 1 — Terrain and discovery merged; regions reviewed

Explicit approval merged PR11 ataf30765 and PR12 atf00050a. Source includes16projects plus practical-question discovery. Project17 Regions is now browser/Editor reviewed on its feature branch. Static mirror remains a664cf0 with13live projects. No new publication, admin mutation or domain change occurred.


## December 1 — sixteen live, eighteen merged

The approved16-project artifact6f3290e was published fromf00050a and verified through the actual Portfoliobox domain (see sibling outputs/lab-release-16-2026-12-01). PR13merged32341bb adds Regions; PR14mergede2ff9f9 adds Dungeon. Those source merges do not deploy the static mirror. An isolated18-project artifact is prepared frome2ff9f9; publication requires explicit approval for that concrete update. Project19/WFC and new homepage learning paths remain feature-branch review work.


User deferred18-project publication after reviewing the concrete release option. Prepared output remains sibling `lab-release-18-source/out`, with audit in `lab-release-18-2026-12-01/audit.json`. It is not deployed. Live mirror remains6f3290e/16projects.

## December1 — eighteen-project release published with approval

The user subsequently explicitly authorized publication. Audited18-project artifact61400cf173f89091e41951c68b0d891bf58172bc published; Pages reportedbuiltatthatcommit. Actual custom-domain browser showed18experiments and functioning Dungeon109/109floorcells,39steps. Evidence remains sibling `lab-release-18-2026-12-01/release.md`. This supersedes the deferred status above. PR15subsequently merged73ba60cwithspecificapproval; WFC and learning paths remain unpublished because the approved concrete artifact contains18projects. No DNS or Portfoliobox admin changes.


## December1 — twenty-project publication

Following explicit user approval, source24687f556cf8a387fd585fbf9f3eccb7bf487bcc produced the approved20-project mirror. Generated artifactcb798b2642545ab0509edf3aa2e933c63d87564f was pushed and GitHub Pages reported built. Actual custom-domain review showed20projects and working distinct landing actions: Show a bounce produced44.4% overshoot; Land without a bounce produced0%. All20 project routes returnedHTTP200. Mobile390px review found no horizontal overflow. No DNS or Portfoliobox admin migration occurred.

Quaternion/project21 remains a separate review change and is excluded from that deployed build. Current totals21reviewed/20merged/20live do not authorize another deployment. No LinkedIn/YouTube upload occurred.

## December 1 — Direct experiment pages

All 21 current experiments now have native Portfoliobox pages using the user-selected `/unityengineeringlab-<compactslug>` format. Their public titles and exact embed sources were checked through the browser. See [Experiment URLs](EXPERIMENT-URLS.md). The route-navigation source change is prepared separately; until its reviewed mirror build is published, existing app cards retain the old iframe-only navigation. No DNS change or migration occurred.


## December 10 — 30-project release

The user authorized the five merged December8systems for publication. Source release wiring adds Behavior Tree Debugger, Blackboard & Knowledge Store, GOAP Planner, Reservation Scheduler and Task Allocation to the gallery and standard project template. Five matching Portfoliobox embed pages were created with custom-domain lab-prefixed routes, metadata and no main-menu entry. The release process remains audited static output → generated-artifact PR → successful Pages deployment → actual parent-domain checks. Do not infer deployment from source merge alone. Final release status belongs in the publication evidence.


December10 release result: artifact PR3 merged/deployed at67059ef8b00d47af528ae84df154ba48878af405, successful Pages run48468785250 and built status at that commit. Actual custom-domain homepage confirms30lessons; all five new direct pages and representative embedded controls were exercised. Gallery search and parent-domain navigation work. See validation/release-30-2026-12-10/public-browser-checks.json. No DNS or hosting changes; preview stopped. Native validation remains separately scoped.


## December 14 — 35-project release

Source implementation PR35 and route wiring PR36 merged after passing checks with explicit publication approval. Five new native Portfoliobox pages use `/unityengineeringlab-influencemap`, `-tacticalcover`, `-squadcoordination`, `-gridfieldofview` and `-hexgrid`, with appropriate metadata, corresponding embeds and no extra header-menu entries. Each wrapper preserves its own VERIFY marker and uses a viewport-height iframe outside the editable text block; homepage stamp is release35-20261214.

Compiled artifact PR4 deployed as0ba99d83790ffce49d6837c0dbe490655660d805; Pages run49255210016 succeeded and the API reports built at that commit. Actual custom-domain review confirms35experiments, all15new applications at desktop/mobile widths, gallery search/parent navigation and working existing Spring comparison controls. See validation/release-35-2026-12-14. Keep fresh test tabs for different viewport sizes to avoid stale embedded renderer widths. No DNS/hosting change or native/export validation.
