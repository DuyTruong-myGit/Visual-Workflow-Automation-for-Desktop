# Architecture

UI (WPF)
↓
Application
↓
Workflow Engine
↓
Input Services (Mouse/Keyboard/Clipboard)
↓
Infrastructure (Windows API)

## Layers
- UI: Presentation only
- Core: Models & Contracts
- Engine: Workflow execution
- Infrastructure: Native APIs
- Persistence: JSON configuration
