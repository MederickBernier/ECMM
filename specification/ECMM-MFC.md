# ECMM — Minimum Functional Core

**Version:** 0.1.0  
**Status:** Draft  
**Scope:** Language-independent architectural specification

## 1. Purpose

ECMM (Extensible Component Modular Monolith) is an architectural approach for developing maintainable applications through explicit module boundaries, controlled dependencies, and automated architectural verification.

The Minimum Functional Core (MFC) defines the smallest set of requirements necessary to preserve architectural integrity without unnecessarily restricting implementation choices.

ECMM-MFC is intended to support independently developed business modules within a statically composed, deployable application.

Its primary objectives are:

- Establish clear architectural boundaries.
- Preserve developer autonomy within modules.
- Prevent unintended coupling between business domains.
- Detect architectural violations during local development.
- Provide reproducible verification through CI.
- Allow architectural complexity to evolve according to demonstrated requirements.

## 2. Core Philosophy

ECMM follows five principles.

### 2.1 Strict Boundaries, Flexible Implementation

Architectural constraints govern interactions between modules rather than the internal implementation of their business logic.

Developers retain responsibility for algorithms, internal structures, and implementation patterns, provided established contracts and invariants remain satisfied.

### 2.2 Local-First Verification

Architectural violations should be detectable before changes are submitted for integration.

The same architectural verification rules must execute locally and within CI.

CI provides independent confirmation rather than serving as the primary debugging environment.

### 2.3 Explicit Contracts

Cross-module interactions must occur through declared public contracts.

Modules must not depend on another module's private implementation.

Public contracts should expose capabilities without unnecessarily exposing implementation details.

### 2.4 Proportional Complexity

Architectural mechanisms must address identifiable requirements.

ECMM does not mandate abstraction layers, design patterns, or infrastructure components solely for structural uniformity.

A module containing three classes is as valid as a module containing thirty, provided both satisfy the architectural requirements.

### 2.5 Controlled Evolution

Architectural rules may evolve when justified by functional, technical, or operational requirements.

Developers may propose changes to architectural constraints.

Architectural evolution must preserve system integrity and be accompanied by corresponding verification updates.

## 3. Minimum Architectural Model

An ECMM-MFC application contains three conceptual elements.

### 3.1 Application Host

The application host is responsible for:

- Application startup.
- Configuration initialization.
- Static module composition.
- Dependency wiring.
- Application entry points.

The host must not become the central location for business logic.

### 3.2 Business Modules

Business modules encapsulate identifiable business capabilities.

Each module must provide:

- A defined responsibility.
- An identifiable architectural boundary.
- Explicit contracts for capabilities exposed to other modules.
- Internal implementation hidden from unrelated modules.

Modules may use different internal implementation patterns according to their requirements.

### 3.3 Shared Technical Infrastructure

Shared infrastructure provides reusable technical capabilities where necessary.

Examples include:

- Logging.
- Configuration abstractions.
- Technical diagnostics.
- Common infrastructure interfaces.

Shared infrastructure must not contain business logic belonging to an identifiable business module.

A shared component must not become an unrestricted communication mechanism between modules.

## 4. Mandatory Architectural Guarantees

Every conforming ECMM-MFC implementation must provide the following guarantees.

**MFC-001 — Module Identification**

Every business component must belong to an identifiable business module.

**MFC-002 — Internal Isolation**

A module must not directly depend on another module's internal implementation.

**MFC-003 — Contract-Based Communication**

Cross-module communication must occur through explicitly exposed contracts.

**MFC-004 — Acyclic Dependencies**

The module dependency graph must not contain cycles.

**MFC-005 — Controlled Composition**

Application-level dependency composition must be performed through an identifiable composition root.

**MFC-006 — Infrastructure Independence**

Shared technical infrastructure must not depend on business modules.

**MFC-007 — Data Ownership**

A module must not directly modify another module's owned data except through an explicitly authorized contract.

These guarantees establish the minimum architectural boundaries.

Their detailed interpretation and verification requirements are defined in `INVARIANTS.md`.

## 5. Developer Autonomy

ECMM-MFC distinguishes architectural responsibilities from implementation responsibilities.

Architecture governance applies to:

- Module boundaries.
- Cross-module contracts.
- Dependency direction.
- System-wide invariants.
- Shared infrastructure responsibilities.
- Architectural verification requirements.

Developers retain autonomy over:

- Internal algorithms.
- Private classes and interfaces.
- Internal design patterns.
- Domain-specific abstractions.
- Internal data structures.
- Refactoring within module boundaries.

Developers may challenge architectural constraints when they create demonstrable technical or functional problems.

Architectural governance must not require approval for ordinary implementation decisions that remain within established boundaries.

## 6. Development Practices

### 6.1 Domain-Driven Design

ECMM encourages domain-oriented decomposition and explicit business responsibilities.

It does not require every module to implement the complete set of tactical DDD patterns.

Domain complexity determines the appropriate modelling approach.

### 6.2 Test-Driven Development

ECMM encourages test-driven development as a means of defining and validating expected behaviour.

Tests should verify observable behaviour, business invariants, and contractual expectations.

ECMM does not prescribe a particular internal testing structure beyond what is necessary to verify its architectural guarantees.

### 6.3 Automated Architectural Verification

Architectural rules must be verified automatically wherever technically feasible.

Verification mechanisms may differ between implementation languages.

Rules that cannot be reliably verified through static analysis must identify an alternative verification mechanism.

## 7. Local-First Verification

Every reference implementation must provide a documented local verification entry point.

The verification process must include:

1. Compilation.
2. Unit tests.
3. Architectural tests.

Additional integration, security, and quality checks may be included according to project requirements.

CI must execute equivalent mandatory architectural checks.

A successful local verification must provide reasonable confidence that the corresponding CI checks will pass in an equivalent environment.

## 8. Explicit Non-Requirements

ECMM-MFC does not require:

- Dynamic module loading.
- Runtime plugin discovery.
- Custom module lifecycle engines.
- Custom dependency injection frameworks.
- Mandatory event buses.
- Mandatory CQRS.
- Mandatory repository patterns.
- Mandatory hexagonal architecture.
- Mandatory domain event systems.
- Mandatory ORM usage.
- A particular logging framework.
- A particular dependency injection library.
- Identical internal implementations across programming languages.

These mechanisms may be introduced when justified by application requirements.

They are not prerequisites for ECMM-MFC conformance.

## 9. Language Independence

ECMM-MFC defines architectural properties rather than language-specific implementation structures.

A conforming implementation may use:

- C# and .NET.
- Java and the JVM.
- Other languages capable of satisfying the architectural guarantees.

Implementation mechanisms may differ while preserving equivalent architectural behaviour.

## 10. Reference Implementations

ECMM-MFC will initially be evaluated through two independent reference applications:

1. C# / .NET.
2. Java.

Both applications will implement the same functional requirements and architectural guarantees.

The reference applications will be used to evaluate:

- Architectural portability.
- Developer experience.
- Verification reliability.
- Contract usability.
- Architectural restrictions.
- Unnecessary implementation complexity.

Differences between implementations must not automatically be interpreted as architectural violations.

## 11. Acceptance Criteria

ECMM-MFC v1.0 may be considered stable when:

1. The architectural guarantees are clearly defined.
2. Each mandatory guarantee has an identified verification mechanism.
3. Both reference implementations satisfy the guarantees.
4. Local verification can detect deliberately introduced architectural violations.
5. CI independently executes the mandatory checks.
6. Developers can implement ordinary features without modifying the architectural foundation.
7. Legitimate architectural changes can be proposed and evaluated without requiring workarounds.
8. The architecture demonstrates practical value without imposing unnecessary implementation complexity.

## 12. Guiding Principle

> ECMM establishes the boundaries necessary to preserve system integrity while leaving developers free to determine how best to implement business capabilities within those boundaries.

The architecture must support development rather than obstruct it.