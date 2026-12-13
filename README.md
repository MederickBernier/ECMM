# ECMM — Extensible Component Modular Monolith

**Status:** Minimum Functional Core (MFC) — Draft v0.1  
**Architecture:** Statically composed modular monolith  
**Reference implementations:** C# / .NET and Java

## Overview

ECMM is a lightweight architectural approach for building modular applications with explicit boundaries, controlled dependencies, and automated architectural verification.

Its purpose is to provide a stable application structure without unnecessarily restricting how developers implement business functionality.

ECMM is not a runtime framework, plugin engine, or custom dependency injection system.

It is a set of architectural contracts and verification requirements.

**Core principle:**

> Strict at the boundaries. Flexible within the boundaries. Fast feedback everywhere.

## Architecture

An ECMM application contains three conceptual elements:

```text
Application Host
    |
    +-- Business Module A
    |
    +-- Business Module B
    |
    +-- Business Module C
    |
    +-- Shared Technical Infrastructure
```

Each business module exposes public contracts while keeping its implementation internal.

Modules may communicate through published contracts, provided dependencies remain acyclic.

The application host composes the application into one deployable unit.

## Mandatory Guarantees

ECMM-MFC establishes seven architectural guarantees.

| ID | Guarantee |
|---|---|
| MFC-001 | Every business component has an identifiable module owner. |
| MFC-002 | Modules cannot access another module's internal implementation. |
| MFC-003 | Cross-module communication uses published contracts. |
| MFC-004 | Module dependencies remain acyclic. |
| MFC-005 | Application composition occurs through an identifiable composition root. |
| MFC-006 | Shared infrastructure does not depend on business modules. |
| MFC-007 | Modules respect declared data ownership boundaries. |

Verification combines compilation, architectural tests, behavioural tests, and review where automation is insufficient.

## Developer Autonomy

ECMM governs module boundaries and interactions.

Developers remain responsible for internal implementation decisions, including:

- Algorithms and data structures.
- Internal classes and interfaces.
- Domain modelling.
- Implementation patterns.
- Internal refactoring.
- Module-specific testing strategies.

ECMM does not mandate CQRS, repositories, hexagonal architecture, event buses, or fixed internal layering.

DDD and TDD are encouraged engineering practices.

## Verification

ECMM follows a local-first verification approach.

Developers should detect architectural violations before opening pull requests.

Reference implementations will provide three verification levels:

| Level | Purpose |
|---|---|
| Fast | Compilation, unit tests, architectural tests |
| Standard | Fast checks and relevant integration/contract tests |
| Full | Standard checks and extended quality/security verification |

Local and CI architectural checks must use equivalent rule definitions.

Language-specific commands will be documented alongside each implementation.

## Reference Implementations

Two independent implementations are planned.

### C# / .NET

- Statically composed modular monolith.
- Native .NET tooling.
- xUnit for testing.
- ArchUnitNET for architectural verification.

### Java

- Statically composed modular monolith.
- Java 21 or later.
- Gradle for build management.
- JUnit for testing.
- ArchUnit for architectural verification.

Both implementations will satisfy the same architectural guarantees.

Their internal organization may differ according to language capabilities and conventions.

## Specification

| Document | Purpose |
|---|---|
| [Minimum Functional Core](specification/ECMM-MFC.md) | Core principles and requirements |
| [Architecture](specification/ARCHITECTURE.md) | Modules, dependencies, composition |
| [Contracts](specification/CONTRACTS.md) | Public interfaces and communication |
| [Invariants](specification/INVARIANTS.md) | Architectural enforcement and verification |

## Project Roadmap

| Phase | Objective | Status |
|---|---|---|
| MFC Definition | Establish minimum architectural requirements | Draft |
| C# Reference | Implement and evaluate ECMM in .NET | Planned |
| Java Reference | Implement and evaluate ECMM on the JVM | Planned |
| Comparative Review | Identify portability issues and unnecessary constraints | Planned |
| MFC Stabilization | Refine and validate the architecture | Planned |

## Non-Goals

ECMM-MFC does not attempt to provide:

- A custom application kernel.
- Dynamic module loading.
- A plugin runtime.
- A custom dependency injection framework.
- Mandatory event-driven communication.
- A universal application template for every domain.
- Enforcement of arbitrary internal coding preferences.

Additional capabilities may be introduced when justified by real application requirements.

## Contributing

Architectural constraints should protect system integrity without obstructing ordinary development.

Contributions should:

1. Respect published module boundaries.
2. Preserve contractual behaviour.
3. Include appropriate tests.
4. Pass local verification.
5. Propose architectural changes when existing constraints are unsuitable.

Developers are encouraged to challenge architectural decisions when they introduce unnecessary complexity or prevent legitimate requirements.

## License

No license has been selected yet.