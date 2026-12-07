# IK practical guidance repair — December 3, 2026

Problem: user could not tell what IK Lab was doing in Unity or the browser. The existing solver evidence did not establish that the first interaction explained its purpose.

The opening now describes an everyday task: a character needs to reach a cupboard handle. It explains that the person chooses the destination while IK calculates the joint bends. A visible starting arm, body/cupboard props and shoulder/elbow/hand labels connect the controls to that job. Foot and robot tasks describe their distinct purpose. Contextual actions and results replace generic Solve/Contact wording; fine tuning and geometry stay available after the basic task.

Starting poses preserve actual segment lengths; the robot preview uses the same joint-limited seed as the solve. This matters because a changing-length preview would undermine the explanation. The core solved equations are unchanged.

Validation actually run:

- All 200 Node tests pass; added preview length/seed coverage. Normal/mirror production builds and TypeScript pass.
- Real Unity Editor model validation: 4,909 pure assertions plus 300 Unity quaternion-chain comparisons. The existing 21 Play checks pass at 900×650 and 1920×1080; the final shared-preview helper was also rerun at desktop size.
- Native review reused the existing isolated `inverse-kinematics-source/unity` Editor project, on review/ik-practical-guidance. Both changed scripts match this source byte for byte (native-source.json). Actual menu verdicts are in native-checks.txt. The Editor is in Edit mode after checks.
- Physically reached the handle and loaded the far-handle case. The latter leaves 91.55 cm of hand gap and explains that the arm cannot grow longer. Checked collapsed tuning, fixed body/handle context and both compact/desktop presentation. A review caught Shift+Space triggering the old Space action; modifier-key guards were added and actual retest preserved the initial task state.
- Browser checked all three contextual actions and plain-language results, a far-handle failure, mobile action at 390px with scrollWidth=390, and empty captured warning/error log. Removed overlapping bottom scene captions and enlarged object labels. Advanced solver and geometry disclosure remains available.

The native props are stylised planar illustrations, not a humanoid avatar or finger-grasp simulation. Existing IK limits and reference policies remain. No new experiment is counted, no public page was provisioned, no source merge/publication/export or social posting occurred for this repair. PR #21 itself was already merged with explicit user approval.
