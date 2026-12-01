# Landing actions — actual browser review, December 1

The user found that prediction-only choices felt identical. Replaced them with explicit actions: Show a bounce sets damping ratio0.25 and starts playback; Land without a bounce sets ratio1.00 and starts playback. The same initial position, velocity, target and natural frequency are retained. Nothing runs on page load. These supersede the earlier prediction-selection flow recorded in Coordinate acceptance history.

Actual browser checks on the final production build:

- Show a bounce selects Bouncy and starts playback, reporting44.4%peakovershoot. At manual timeline0.54s the position is1.44 against target1.
- Land without a bounce selects Critical and starts playback, reporting0.0%overshoot. At the same0.54s the position is0.83.
- Rapid bounce→land→Replay resets the clock and retains the critical setup; fixed an existing replay-while-playing effect restart issue with an explicit run counter.
- Reset time returns position/time to0 and pauses. Manual inspection remains available.
-390×844check had contentwidth390 matching viewport; captured warning/error log empty. Viewport override reset.
- Production static/TypeScript build passed. Temporary preview stopped.

The reduced-motion code chooses the same0.54scomparisonmoment and does not start animation. The actual OS reduced-motion preference was not toggled during this review; no native accessibility preference test is claimed. Browser screenshot/DOM evidence is retained here. The public18-project release still has the old controls until separate publication approval.
