# Inverse Kinematics Lab review — December 3, 2026

Scope: three bounded planar IK contact jobs in browser JavaScript and native C#, with a saved IKLab scene. Native acceptance covers the Unity Editor, per the user’s instruction to skip exported players. No new public page or deployment is claimed.

## Actual checks

- All 199 repository Node tests pass. New checks cover two-bone length preservation across the full reach annulus and both bend sides, coincident/boundary targets, separate sole contact orientation, unreachable legs, CCD link lengths/local stops across a target grid, reproducibility, bounded budgets and rejected invalid inputs.
- Normal and mirror production static builds pass with 22 project routes; TypeScript passes.
- Compiled C# model: 4,902 assertions pass using the installed Unity Mono compiler/runtime.
- Executed C#/JavaScript comparison: 60 cases, maximum absolute difference 2.220446049250313e−15. CSV and parity.json are retained. Reproduction driver: scripts/ik-parity.cs.
- Actual Unity 6000.5.2f1 menu validation: IK_MODELS_PASS 4902 pure assertions plus 300 actual Unity quaternion chain comparisons. Saved-scene validation finds one controller and no missing scripts.
- IK_PLAY_PASS 21 scenario checks at both 900×650 and 1920×1080. Checks cover manual starts, geometry acceptance, completion, repeatable rejection, stale result clearing, menus blocking solving and unapplied acceptance rejection.
- Physically completed handle, ground-contact and tool tasks; stepped all eight tool sweeps with pointer/keyboard controls; repeated the slope failure and retry. Tested stage target placement and five-centimetre arrows. Actual IK → Spring → IK scene switching returns to a paused design preview. Saved scene/configuration using Unity’s normal Save Project action; all 22 scenes are registered on disk.
- Native review found a legacy-input stage-click failure. Replaced it with bounded OnGUI pointer handling; actual final click maps to (1.00,1.05) m and the right arrow advances x to 1.05 m. Refined flat control colors and primary text contrast, and corrected the ground illustration’s normal offset. Compact/desktop layouts were inspected; long explanations scroll.
- Browser checked default acceptance, opposite bend rejection, 30° flat-sole failure (+12.5/−12.5 cm), orientation repair, solver timeline (50.42 cm initial tip gap versus .02 cm final), stale evidence clearing, pointer/keyboard input and 390/1280 layouts. Mobile document scrollWidth equals innerWidth=390. Captured warning/error log empty. Stills and snapshots are retained.

## Evidence and boundaries

The first sandboxed CLI batch attempt stalled before project import and was stopped. It is not counted as passing Unity validation. Unity was then opened through Hub, imported and validated through its real menu/Play controls. The raw CLI launch log contains local licensing metadata and is excluded from the source commit. Extracted validation verdicts are in native-checks.txt.

The two-bone solver has rigid links and a planar bend sign, without anatomical limits or grasp rotation. Ground contact uses an infinite plane, without physics queries, gait or balance. CCD is a bounded local solver: the identical-start 80-sweep comparison is not proof of global optimality or reachability. No obstacle, torque or speed constraints are simulated.

Existing 21 Portfoliobox URLs remain registered. IK’s native public page has not been created; its explicit pendingNativePages entry preserves the local project href instead of pointing at a nonexistent page. Provision its wrapper and register the agreed custom-domain route during an approved publication.

No animated capture, LinkedIn/YouTube posting, exported-player check, domain change, publication or merge occurred. Unity was left in Edit mode on IKLab. Temporary preview server stopped after QA. Feature branch feat/inverse-kinematics-lab is prepared for review; merge/publication require separate approval.
