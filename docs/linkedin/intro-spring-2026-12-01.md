# LinkedIn introduction — Spring Physics Lab

Draft for manual copy/paste. Not posted or scheduled. This supersedes the older launch draft’s “rebuilding my portfolio” framing. Keep the product name **Unity Engineering Lab**; AI is the opening context, not the lab’s name.

## Post

In a world where AI can generate code in seconds, it’s easy to move faster than our understanding.

Getting something to run is one step. Understanding why it behaves that way—and what happens when the requirements change—takes more exploration.

I wanted to build something that helps developers get into those details of Unity through practical, interactive examples.

That’s the idea behind Unity Engineering Lab.

The first project I’m sharing is Spring Physics Lab. One principle, several very different jobs:

• A suspension responding to a bump in the road.
• A menu highlight changing direction before its transition finishes.
• A camera following a target that suddenly turns around.

Small changes to stiffness and damping can change the result considerably. Less bounce might help one task while making another feel slow or unresponsive.

In the lab, you can change the inputs, compare a reference, pause and inspect the result, and try a small challenge. Each example also explains where the approach helps and where its assumptions stop being useful.

I’ll keep building more studies and sharing the decisions, trade-offs and failure cases behind them.

Try it: https://www.pritishchoudhary.com/engineeringlab

Which Unity system would you like to understand more deeply?

#Unity #GameDevelopment #GamePhysics

## Three GIF captions

1. **Suspension — Same bump. Different damping.** Watch the body response, then compare the acceleration evidence. Less bounce does not tell the whole story.
2. **Interface — The destination changed mid-move.** The highlight is redirected at 0.75 s. Compare how two damping choices handle the interruption.
3. **Camera — The target turned around. Did the camera?** The runner reverses at 1.5 s. Compare the delay and tracking error under the same target motion.

## Actual media — captured December 1

Three captioned GIFs and corresponding MP4s are ready in [the media folder](media/spring-intro-2026-12-01/README.md):

- [Suspension GIF](media/spring-intro-2026-12-01/suspension.gif) / [MP4](media/spring-intro-2026-12-01/suspension.mp4): Weak500 versus Balanced1800 N·s/m, same80mmroad/speed.
- [Interface GIF](media/spring-intro-2026-12-01/interface.gif) / [MP4](media/spring-intro-2026-12-01/interface.mp4): dampingratio0.30versus1.00, stiffness55fixed.
- [Camera GIF](media/spring-intro-2026-12-01/camera.gif) / [MP4](media/spring-intro-2026-12-01/camera.mp4): stiffness15versus25, dampingratio0.70fixed.
- [Combined introduction video](media/spring-intro-2026-12-01/spring-introduction.mp4).

Frames come from the actual browser lessons' manual timeline controls at matching simulation moments, then were cropped/captioned and encoded with holds. They are browser JavaScript demonstrations, not native Unity or WebGL footage, and playback is not performance evidence. Exact settings, source/file hashes and limits are recorded in the capture manifest. No LinkedIn/YouTube post or upload has occurred.
