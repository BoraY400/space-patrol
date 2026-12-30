SPACE PATROL
SENG216 Introduction to Game Design & Development - Milestone 3

GROUP MEMBERS
Bora Yaman
Emre Güven
Yasin Mirza Bozkurt
Kerem Elmacı
Samet Coşkun

UNITY VERSION
6000.6.7f1 (Universal Render Pipeline)

REPOSITORY
https://github.com/BoraY400/space-patrol

DESCRIPTION
You work at the checkpoint of a space station. Some of the arriving humans are
aliens in disguise. Compare each suspect's story with the health report and the
handbook, use your limited examinations, and decide who gets in.

HOW TO RUN
Windows build: extract the whole zip, then open SpacePatrol.exe.
Unity project: open the folder in Unity 6000.6.7f1, open
Assets/Scenes/MainMenu.unity and press Play.

CONTROLS
Mouse          Tablet, examinations, questions and desk buttons
Tab            Raise or lower the tablet
Mouse click    Skip an entrance, arrest or exit scene
Green button   Let the suspect in
Red button     Raise the alarm

HOW TO WIN
Finish 5 shifts with 4 suspects each. You start with 3 lives. Every finished
shift gives 1 life back, up to 5.

HOW TO LOSE
Every wrong decision costs 1 life. The game ends when no lives are left.
An alien you let in also sabotages the next shift.

EXTERNAL ASSETS
Microsoft Rocketbox avatars and animations (MIT License)
https://github.com/microsoft/Microsoft-Rocketbox
Barlow and Barlow Condensed fonts (SIL Open Font License)
https://github.com/jpt/barlow
IBM Plex Mono font (SIL Open Font License)
https://github.com/IBM/plex
Unity 6 project template files (Assets/Welcome, Assets/Settings)
https://unity.com

USE OF GENERATIVE AI
We used Claude (Anthropic) as a production tool.
Our work: the game idea, the systems, the game flow, the gameplay ideas and the
choice of new features. We played the results, evaluated them and asked for
changes.
Claude's work: the first HTML prototype and the C# code, written from our system
and flow ideas, the 3D scene design, the character design and animation setup,
the examination images and the sounds. The human characters are based on
Microsoft Rocketbox avatars.
Claude also helped draft this file and the design summary.

KNOWN LIMITATIONS
There is no pause menu, and no way back to the main menu during a shift.
There is no music. Sound effects are generated in code.
A full run may take longer than 10 minutes.
The first 2D version is still in the project as SampleScene and is not part of
the build.
