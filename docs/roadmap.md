\# Roadmap — Vpet Digimon



\## 🎯 Project Goal

Create a complete Digimon-style virtual pet with evolution, interaction, and lifecycle systems.



\---



\## ✅ Completed Systems



\### Core Architecture

\- DigiPet controller implemented

\- Dynamic prefab instantiation system

\- ScriptableObject (Digievolucoes) for evolution data



\### Evolution

\- Basic evolution system working

\- Model swapping per stage



\### Birth Scene

\- Egg animation sequence

\- Egg shaking

\- Cracked egg transition

\- Fragmented egg with physics (Cell Fracture)



\### Evolution Effect

\- Smoke explosion effect

\- Sound integration (boom-digievolucao.wav)



\### Interaction

\- Feeding system (hand-follow + bite effect)

\- Affection system (gesture-based)



\### Visual Systems

\- Eye blinking (texture swap)

\- Video system (VideoControlador + fade)



\### UI

\- Chat bubble system (needs alert)



\### Camera

\- Dynamic follow camera



\---



\## 🚧 In Progress



\- Improve feeding system (multiple foods)

\- Improve affection responsiveness

\- Refactor systems for modularity



\---



\## 🔜 Planned Systems (High Priority)



\### 🧠 Core Gameplay

\- Hunger system

\- Bathroom system

\- Mood system

\- Status system (centralized)



\### 🧬 Evolution

\- Conditional evolution (based on stats)



\### 💾 Persistence

\- Save and load system



\---



\## 🔜 Planned Systems (Medium Priority)



\### 🤖 Behavior

\- Autonomous behavior system

\- Idle / random actions

\- Priority system (needs > idle)



\### 🧠 Architecture

\- Finite State Machine (FSM)

\- Event system for decoupling



\---



\## 🔜 Planned Systems (Low Priority)



\### 🎨 Polish

\- Improved particles

\- Better animations

\- UI improvements



\### 📱 Optimization

\- Mobile performance optimization

\- UI scaling improvements



\---



\## ⚠️ Constraints (DO NOT BREAK)



\- All animations must happen in the SAME scene

\- Models must be dynamically instantiated

\- Evolution must use ScriptableObjects

\- Do not hardcode digimon data



\---



\## 📌 Development Rules



\- Always follow existing architecture

\- Keep systems modular

\- Avoid tight coupling between systems

\- Prefer reusable components



\---



\## 🧠 Notes for AI Agents



Before implementing any feature:

1\. Read AGENTS.md

2\. Read relevant docs/ files

3\. Understand current system

4\. Do NOT rewrite unrelated code



\---



\## 🚀 Future Vision



\- Multiple digimon types

\- Branching evolutions

\- Player interaction depth

\- Full lifecycle simulation

