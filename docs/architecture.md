\# Architecture — Vpet Digimon



\## 🎯 Overview



This project is a Unity 3D virtual pet game inspired by Digimon.



The architecture is designed to be:

\- Modular

\- Scalable

\- Data-driven

\- Compatible with dynamic model instantiation



\---



\## 🧩 Core Structure



\### Main Controller



\*\*DigiPet (central script)\*\*



Responsibilities:

\- Controls evolution

\- Manages current Digimon state

\- Handles system integration (feeding, affection, etc.)

\- Spawns and replaces models



\---



\### Model Structure



Each Digimon is instantiated dynamically:



Root GameObject (DigiPet)

└── Model Holder (empty child)

&#x20;    └── Active Digimon Model (instantiated prefab)



Rules:

\- Never modify models directly in scene

\- Always instantiate prefabs

\- Always destroy old model on evolution



\---



\## 🧬 Data Layer



\### ScriptableObject: Digievolucoes



Purpose:

\- Define all evolution stages



Each entry contains:

\- Stage ID

\- Prefab reference

\- Materials

\- Animations (optional)



Rules:

\- No hardcoded evolution logic

\- All evolution data must come from ScriptableObjects



\---



\## 🔄 System Architecture



All systems must be modular and independent.



Each system:

\- Has its own script

\- Communicates via DigiPet (or event system in future)

\- Should NOT directly depend on other systems



\---



\### Current Systems



\#### Evolution System

\- Triggered by DigiPet

\- Replaces model

\- Applies new materials



\#### Feeding System

\- Spawns food object

\- Syncs with hand animation

\- Controls consumption effect



\#### Affection System

\- Detects gesture input

\- Works within defined interaction area



\#### Eye Blink System

\- Handles texture swapping

\- Works per model/material



\#### Chat Bubble System

\- Displays needs

\- Time-based visibility



\#### Video System

\- Controlled by VideoControlador

\- Uses CanvasGroup for fade



\#### Camera System

\- Follows Digimon

\- Smooth tracking



\---



\## 🔗 Communication Flow



Current:

\- DigiPet acts as central orchestrator



Future:

\- Event-driven system (recommended)



Example (future):



FeedingSystem → Event → DigiPet → MoodSystem updates



\---



\## 🎮 State Management (Planned)



Future system:



Finite State Machine (FSM)



Possible states:

\- Idle

\- Walking

\- Eating

\- Evolving

\- Interacting



Rules:

\- Only one main state active at a time

\- Transitions controlled by DigiPet



\---



\## 💾 Persistence Layer (Planned)



Will store:

\- Evolution stage

\- Stats (hunger, mood, etc.)

\- Current state



Recommended:

\- JSON or PlayerPrefs (initial)

\- Expand later if needed



\---



\## ⚠️ Constraints (Critical Rules)



\- All animations occur in the SAME scene

\- Models are always dynamically instantiated

\- No hardcoded Digimon data

\- Systems must remain modular

\- DigiPet must remain the central controller



\---



\## 🧱 Design Principles



\### 1. Modularity

Each system must be isolated.



\### 2. Scalability

New Digimon and evolutions should be easy to add.



\### 3. Data-driven

Use ScriptableObjects instead of hardcoded values.



\### 4. Reusability

Systems should work across all Digimon forms.



\---



\## 🚫 Anti-Patterns (DO NOT DO)



\- Direct references between systems

\- Hardcoding evolution logic

\- Editing instantiated models directly

\- Mixing UI logic with gameplay logic



\---



\## 🧠 Notes for AI Agents



Before modifying any system:

1\. Identify the responsible system

2\. Check if DigiPet should control it

3\. Avoid breaking dynamic instantiation

4\. Preserve ScriptableObject usage



\---



\## 🚀 Future Improvements



\- Event system for decoupling

\- FSM for behavior control

\- Better separation of concerns

\- Dependency injection (optional)



