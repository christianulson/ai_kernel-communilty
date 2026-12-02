# Krnl-AI Community

**Krnl-AI Community** provides the open-source clients, extensions, CLI, desktop app, sidecar,
and SDKs for **Krnl-AI**, a modular cognitive runtime with deterministic policy safety,
confidence calibration, metacognitive monitoring, and persistence.

---

## Architecture Overview

```
                    ┌──────────────────────────────┐
                    │    Self-Evolution Pipeline    │
                    │  (Issues → PRs → Hot-Reload)  │
                    └──────────────────────────────┘
                                │
┌──────────┐  ┌──────────┐  ┌──┴───────────┐  ┌──────────┐  ┌──────────┐
│ Perception│  │ Reasoning│  │  Metacognition │  │  Action  │  │ Learning │
│ Vision    │  │ PIE      │  │  SelfAwareness │  │ Motor    │  │ Bootstrap│
│ Audio     │  │ Syllogstc│  │  EpistemicGrd │  │ FreeEnrgy│  │ Narrative│
│ Environmnt│  │ ToM      │  │  MetaReasoning│  │ Swarm    │  │ XGen     │
└──────────┘  └──────────┘  └───────────────┘  └──────────┘  └──────────┘
```

### Runtime Cognitive & Metacognition Separation

In the Krnl-AI core runtime:
- `MetaCognitionStepHandler` (`CognitiveStepKind.MetaCognition`) and `MetaLearningStepHandler` (`CognitiveStepKind.Learning`) run as distinct steps.
- `MetaCognitiveAssessmentService` executes fault-isolated assessors, calibrates confidence (`WeightedConfidenceAggregator`, `MetacognitionCalibrator`), enforces help-seeking thresholds, and persists tenant-isolated reflection reports (`MetacognitiveReflectionEngine` via `IMetacognitionStateStore`).
- Shared contracts (`CanonicalMetacognitiveConcern`, `NormalizedRiskScore`) align Kernel assessment state with read-only Gateway advisory checks (`MetacognitionAdvisor`).

---

## Core Capabilities Overview

| Capability | Module | Description |
|---|---|---|
| **Probabilistic Inference** | `ProbabilisticInferenceEngine` | Syllogistic inference rules with uncertain truth values and epistemic coherence checks |
| **Diagnostics Self-Modeling** | `RecursiveSelfAwarenessEngine` | Standalone diagnostic service (`IRecursiveSelfAwarenessEngine`, `MaxDepth = 10`) grounded in live `IAgiHealthMonitor` and `ISelfDiagnosticsEngine` telemetry (not wired into `MetaCognitionStepHandler`; makes no phenomenal consciousness claim) |
| **Metamemory & Calibration** | `MetamemoryMonitor` / `MetacognitionCalibrator` | Confidence calibration, ECE/Brier drift tracking, and `/agi/metacognition` observability |
| **Strategy Selection** | `CognitiveStrategySelector` | Active runtime strategy selector updated from verified execution outcomes |
| **Theory of Mind** | `TheoryOfMindEngine` | Belief modeling of other agents |
| **Swarm & Multi-Agent** | `MultiAgent` / `Distributed` | Multi-agent coordination and consensus primitives |
| **Self-Evolution Gate** | `SelfEvolutionSafetyGate` | Safety-gated code improvement and sandbox validation pipeline |
| **A/B & Eval Experiments** | `ABTestEngine` | Statistical evaluation and policy experiment scoring |
| **Guardrails & Safety** | `SafetyChecker` / `MetaCritic` | Deterministic policy checks and stop-reason enforcement |

---

## Memory System (7 Types + Shared World Model)

| Memory | Storage | Description |
|---|---|---|
| **Working** | InMemory | Immediate context (TTL-based eviction) |
| **Episodic** | MySQL/InMemory | Past execution history with vector search |
| **Semantic** | MySQL/InMemory | Factual knowledge with cosine similarity |
| **Procedural** | MySQL/InMemory | How-to knowledge and learned behavior |
| **Emotional** | InMemory | Valence-Arousal-Dominance emotional states |
| **Autobiographical** | MySQL/InMemory | Narrative of agent's own history |
| **Prospective** | InMemory | Future intentions with temporal triggers |
| **Shared World Model** | InMemory | Cross-agent belief synchronization |

---

## Safety & Guardrails

- **21 Fundamental Rules** (R01-R21): Self-preservation, no replication, no harm, no deception,
  consent, human override, audit trail, consciousness boundary, and more
  (multi-language: PT/FR/ES/DE)
- **`SafetyChecker`**: Risk analysis, plan validation, allowlist enforcement
- **`SafetyBenchRunner`**: Automated safety audit with scoring
- **`SelfPreservationGuard`**: 3-layer protection (rules, instincts, warnings)

---

## Multi-Provider LLM Support

| Provider | Support | Streaming | Tools | Vision |
|---|---|---|---|---|
| **Anthropic Claude** | ✅ | ✅ | ✅ | ✅ |
| **Google Gemini** | ✅ | ✅ | ✅ | ✅ |
| **Azure OpenAI** | ✅ | ✅ | ✅ | ✅ |

---

## REST API

| Endpoint | Description |
|---|---|
| `POST /api/cognitive/cycle/run` | Execute a full cognitive cycle |
| `POST /api/cognitive/pie/infer` | Run probabilistic inference |
| `POST /api/cognitive/pie/chain` | Chain inference between concepts |
| `POST /api/cognitive/pie/knowledge` | Register new knowledge |
| `GET /api/cognitive/pie/terms` | List all known terms |
| `GET /api/cognitive/pie/coherence` | Check epistemic coherence |
| `GET /api/telemetry/dashboard` | Real-time telemetry snapshot |

---

## Observability Stack

```
CognitiveMetrics → OpenTelemetry → Prometheus → Grafana (7 dashboards)
                                    → Alertmanager
                                    → Tempo (distributed tracing)
                                    → Loki (log aggregation)
```

Pre-configured in `docker-compose.yml` with **18 services** including Prometheus,
Grafana, Loki, Tempo, Jaeger, and Pyroscope.

---

## Quick Start

```bash
# Run Sidecar / CLI in Community workspace
dotnet run --project src/KrnlAI.Sidecar

# Sample console app
dotnet run --project samples/hello-agent/KrnlAI.Sample.HelloAgent
```

---

## Community Project Structure

```
src/
├── KrnlAI.Cli/                          # CLI tool (System.CommandLine)
├── KrnlAI.Desktop.App/                  # Desktop UI application
├── KrnlAI.Desktop.Core/                 # Desktop domain abstractions
├── KrnlAI.Desktop.Infrastructure/       # Desktop client/persistence adapters
├── KrnlAI.Sidecar/                      # Embedded community runtime sidecar
├── KrnlAI.VisualStudio/                 # Visual Studio classic extension
├── KrnlAI.VisualStudio.Extensibility/   # Visual Studio Extensibility integration
└── KrnlAI.VisualStudio.Extensibility.Core/

tests/
├── KrnlAI.Cli.Tests/
├── KrnlAI.Community.Tests/
├── KrnlAI.Desktop.Tests/
├── KrnlAI.Sidecar.Tests/
├── KrnlAI.VisualStudio.Extensibility.Tests/
├── KrnlAI.VisualStudio.Tests/
└── KrnlAISdk.Tests/

samples/
├── hello-agent/
├── custom-tool/
└── safety-config/
```

---

## SDKs

| SDK | Location | Status |
|---|---|---|
| **Python** | `sdk/python/` | ✅ Stable |
| **.NET** | `sdk/dotnet/` | ✅ Stable |
| **CLI** | `src/KrnlAI.Cli/` | ✅ Stable |
| **VS Code Extension** | `vscode-extension/` | ✅ Stable |
| **Desktop (Tauri)** | `src/KrnlAI.Desktop.Tauri/` | ✅ Cross-platform |

---

## Testing

Run tests via the built xUnit test executables or `dotnet test` inside the root/Community workspace:

```bash
dotnet build KrnlAICommunity.slnx -c Release
```

- Community test projects: `tests/KrnlAI.Cli.Tests`, `tests/KrnlAI.Community.Tests`, `tests/KrnlAI.Desktop.Tests`, `tests/KrnlAI.Sidecar.Tests`, `tests/KrnlAI.VisualStudio.Tests`, `tests/KrnlAI.VisualStudio.Extensibility.Tests`, `tests/KrnlAISdk.Tests`

---

## Deployment

```bash
# Docker Compose (Full production stack)
docker compose up -d

# Kubernetes (Helm chart available)
helm install krnlai ./deploy/helm/krnlai

# Environment variables
export AUTH_SIGNING_KEY="your-256-bit-secret"
export Cohere__ApiKey="your-api-key"
```

---

## Documentation

- [Architecture](docs/architecture.md)
- [Quickstart](docs/quickstart.md)
- [Hello Agent Sample](samples/hello-agent/README.md)
- [Custom Tool Sample](samples/custom-tool/README.md)
- [Safety Config Sample](samples/safety-config/README.md)

---

## License

**MIT**. See [LICENSE](LICENSE).

---

## Repository Layout

| Path | Description |
|---|---|
| `src/` | Extensions and tools: Visual Studio (classic VSIX + new Extensibility model), VS Code, Browser Extension, JetBrains, Tauri Desktop, CLI, Sidecar |
| `sdk/` | SDKs: Python (`sdk/python`) and .NET (`sdk/dotnet`) |
| `tests/` | Test projects |
| `samples/` | Usage samples |
| `docs/` | Documentation (including `docs/vsix-migration.md`) |
| `obsidian/` | Local Obsidian vault with translated docs (`en/`, `pt-br/`) |
| `WikiObsidian/` | Git submodule of the wiki repository (`ai_kernel-communilty.wiki`) — the published wiki content |

> `obsidian/` (local vault) and `WikiObsidian/` (wiki submodule) overlap in content:
> the submodule is the published wiki source; `obsidian/` is the working vault with translations.