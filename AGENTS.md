\# AGENTS.md — Vpet Digimon



\## Project Overview

This is a Unity 3D virtual pet game inspired by Digimon.



Core features:

\- Evolution system (multi-stage)

\- Interactive pet (feeding, affection, needs)

\- Animated transitions (birth, evolution)

\- Mobile-first experience



\---



\## Architecture



\- Unity 3D (Perspective Camera)

\- Main controller: DigiPet

\- Uses ScriptableObjects (Digievolucoes) to define:

&#x20; - Evolution stages

&#x20; - Prefabs

&#x20; - Materials



Pet structure:

\- Root GameObject

&#x20; - Child empty object (model holder)

&#x20; - Models instantiated dynamically



\---



\## Core Systems



\### Evolution

\- Controlled by DigiPet

\- Destroys old model and instantiates new one

\- Updates materials and animations



\### Birth Scene

\- Single scene animation

\- Sequence:

&#x20; 1. Egg appears

&#x20; 2. Shake twice

&#x20; 3. Swap to cracked egg

&#x20; 4. Spawn broken egg + Digimon

&#x20; 5. Jump animation

&#x20; 6. Egg fragments (physics)



\### Evolution Effect

\- Smoke explosion (Digimon Adventure style)

\- Sound: boom-digievolucao.wav

\- Happens in same scene



\---



\## Interaction Systems



\### Feeding

\- Food appears near hand

\- Follows hand movement

\- Disappears in parts (bite effect)



\### Affection

\- Gesture-based input (movement between points)

\- Works inside egg area



\### Needs (Chat Bubble)

\- Appears above head (right side)

\- Visible for 3 seconds

\- Reappears every 10 seconds until resolved



\---



\## Visual Systems



\### Eye Blinking

\- Texture swap system

\- Different textures per evolution stage



\### Video System

\- Controlled by VideoControlador

\- Uses CanvasGroup for fade

\- Mobile:

&#x20; - Full width

&#x20; - Maintain aspect ratio



\---



\## Camera



\- Perspective camera

\- Follows pet dynamically

\- Pet moves automatically



\---



\## Constraints



\- All animations happen in the SAME scene

\- Models are always instantiated dynamically

\- Each evolution has different materials and animations



\---



\## Coding Guidelines



\- Keep logic modular (one system per script)

\- Avoid hardcoding references (use ScriptableObjects)

\- Prefer reusable systems (feeding, affection, etc.)



\---



\## What NOT to break



\- DigiPet evolution flow

\- Dynamic instantiation system

\- ScriptableObject structure



\---



\## Future Systems (Planned)



\- Bathroom system

\- Mood system

\- Status system (happy, sick, etc.)

\- Conditional evolutions

\- Save system



