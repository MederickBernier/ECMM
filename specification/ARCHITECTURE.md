# ECMM-MFC — Architecture Specification

**Version:** 0.1.1  
**Status:** Draft  
**Scope:** Language-independent architectural structure

## 1. Purpose

This document defines the minimum structural requirements for an ECMM-MFC application.

The architecture establishes module boundaries, dependency rules, composition responsibilities, and implementation freedom.

It deliberately avoids prescribing internal implementation patterns that do not affect architectural integrity.

The mandatory guarantees are defined in `ECMM-MFC.md`. Their verification mechanisms are specified separately in `INVARIANTS.md`.

## 2. Architectural Model

An ECMM-MFC application consists of three conceptual elements:

1. Application Host
2. Business Modules
3. Shared Technical Infrastructure

Architectural verification is a development-time responsibility rather than a required runtime component.

### 2.1 Conceptual Structure

```text
                  APPLICATION HOST
                (Composition Root)
                         |
            +------------+------------+
            |            |            |
            v            v            v
         MODULE A      MODULE B      MODULE C
            |            |            |
            +------------+------------+
                         |
                         v
              SHARED INFRASTRUCTURE
```

The diagram illustrates application composition and permitted access to shared infrastructure.

It does not imply that every business module depends on shared infrastructure.

Cross-module dependencies are permitted only through explicitly exposed contracts and must remain acyclic.

## 3. Application Host

The application host is responsible for initializing and composing the application.

### Responsibilities

- Application entry points.
- Configuration initialization.
- Dependency composition.
- Infrastructure initialization.
- Application startup and termination.

### Constraints

The host must not contain domain-specific business logic.

The host may reference module contracts and implementation types where necessary for application composition.

Such implementation references must remain within the designated composition boundary.

The host must not become an unrestricted intermediary for business operations.

## 4. Business Modules

A business module represents an identifiable business capability or responsibility.

Examples include:

- Inventory
- Operations
- Reporting
- Billing
- Customer Management

These are illustrative examples, not mandatory modules.

### 4.1 Minimum Module Structure

Every business module must expose a distinguishable public contract boundary and an internal implementation boundary.

Conceptually:

```text
module/
├── contract/
└── internal/
```

These boundaries may be represented through packages, namespaces, assemblies, projects, or other language-supported mechanisms.

The physical directory structure is implementation-specific.

### 4.2 Contract Boundary

The contract boundary defines capabilities available to external consumers.

It may contain:

- Public interfaces.
- Request and response models.
- Contract-specific value types.
- Explicitly published events, when required.
- Contract-level error definitions.

Contracts should expose the minimum information necessary for consumers to use a module's capabilities.

### 4.3 Internal Boundary

The internal boundary contains implementation details not intended for external module access.

Developers may organize internal code according to domain complexity.

Possible internal structures include:

- Domain models.
- Application services.
- Repositories.
- Infrastructure adapters.
- Internal utilities.

None of these structures is mandatory.

### 4.4 Module Ownership

Each business component must have one identifiable owning module.

Ownership determines responsibility for implementation, maintenance, and architectural evolution.

Shared ownership must not be used to bypass module boundaries.

## 5. Dependency Rules

### 5.1 Permitted Dependencies

The following dependencies are permitted:

| Source | Target | Condition |
|---|---|---|
| Application Host | Module Contract | Permitted |
| Application Host | Module Implementation | Composition only |
| Application Host | Shared Infrastructure | Permitted |
| Module Internal | Own Contract | Permitted |
| Module Internal | Own Internal | Permitted |
| Module Internal | Other Module Contract | Permitted if acyclic |
| Module Internal | Shared Infrastructure | Permitted |
| Module Contract | Shared Contract Types | Permitted when necessary |
| Shared Infrastructure | Shared Infrastructure | Permitted |

A contract may depend on stable, explicitly shared technical types when necessary.

### 5.2 Forbidden Dependencies

The following dependencies are forbidden:

| Source | Target | Reason |
|---|---|---|
| Module A | Module B Internal | Violates module isolation |
| Module Contract | Own Internal | Reverses contract boundary |
| Module Contract | Other Module Internal | Exposes implementation coupling |
| Shared Infrastructure | Business Module | Reverses infrastructure dependency |
| Business Module | Application Host | Reverses composition dependency |
| Module A | Module B | Forbidden when dependency creates a cycle |

### 5.3 Dependency Graph

The module dependency graph must remain acyclic.

For example:

```text
Reporting -> Operations -> Inventory
```

This is permitted when dependencies target public contracts.

The following is forbidden:

```text
Reporting -> Operations
     ^           |
     |           v
     +-------- Inventory
```

The dependency cycle prevents independent reasoning about module relationships.

### 5.4 Dependency Direction

Dependency direction must be explicit and verifiable.

A module may depend on another module's published contract without obtaining access to its internal implementation.

Dependencies must not be introduced solely to bypass an established architectural boundary.

## 6. Cross-Module Communication

Modules communicate through explicitly exposed contracts.

Permitted communication mechanisms may include:

- Direct interface calls.
- Contract-defined request/response operations.
- Explicitly defined asynchronous messages.
- Contract-defined events.

ECMM-MFC does not require a specific communication mechanism.

### 6.1 Direct Communication

Direct communication is permitted when:

1. The consumer depends on a public contract.
2. The provider retains control over its internal implementation.
3. The dependency does not introduce a module cycle.
4. The interaction preserves data ownership.

### 6.2 Asynchronous Communication

Asynchronous communication is optional.

When used, messages and events must have identifiable ownership and published contracts.

An event bus must not be introduced merely to avoid ordinary interface dependencies.

### 6.3 Contract Stability

Published contracts represent agreements between modules.

Changes affecting consumers must be evaluated for compatibility.

Internal refactoring that preserves published behaviour does not require architectural approval.

## 7. Data Ownership

Each business dataset must have an identifiable owning module.

The owning module controls authorized modifications to its data.

Other modules must not directly modify that data without an explicitly authorized contract.

### 7.1 Storage Independence

ECMM-MFC does not require:

- One database per module.
- One schema per module.
- A specific ORM.
- A repository abstraction.
- A specific persistence technology.

Multiple modules may use the same physical database.

Physical storage sharing does not eliminate logical ownership boundaries.

### 7.2 Cross-Module Reads

Cross-module reads must respect declared ownership and published access contracts.

Direct access to another module's private persistence representation is not permitted merely because the database is shared.

Read models or explicitly published data access contracts may be introduced when justified.

### 7.3 Cross-Module Writes

A module must not directly modify another module's owned data.

Modifications must be performed through an authorized contract or an explicitly documented shared ownership arrangement.

Shared ownership arrangements require architectural review because they weaken independent module responsibility.

## 8. Shared Technical Infrastructure

Shared technical infrastructure contains reusable technical capabilities.

Examples include:

- Logging.
- Configuration abstractions.
- Technical diagnostics.
- Serialization utilities.
- Common infrastructure interfaces.

### Constraints

Shared infrastructure must not depend on business modules.

It must not contain business rules owned by identifiable modules.

It must not provide unrestricted access to module internals.

Shared infrastructure should remain small and cohesive.

A utility must not be moved into shared infrastructure solely because multiple modules could potentially use it.

## 9. Composition Root

Every ECMM-MFC application must have an identifiable composition root.

The composition root is responsible for connecting module contracts to their implementations.

It may reference implementation details required for dependency construction.

### Constraints

- Composition must remain centralized or explicitly delegated from the composition root.
- Business modules must not depend on the application host.
- Modules must not construct another module's private implementation.
- Runtime module discovery is not required.
- Custom dependency injection containers are not required.

Static composition is sufficient.

## 10. Physical Deployment

ECMM-MFC follows a modular monolith deployment model.

The application is deployed as one logical application unit.

Examples include:

- A .NET executable.
- A Java executable JAR.
- A containerized application.

The application may contain multiple compiled assemblies, JARs, or internal build projects.

Separate build artifacts do not imply independent service deployment.

Modules are not required to support runtime loading or unloading.

## 11. Architectural Evolution

Architectural boundaries may evolve when justified by functional or technical requirements.

Changes affecting public contracts, dependency direction, module ownership, or shared infrastructure responsibilities require architectural evaluation.

Internal implementation changes that preserve architectural guarantees remain under developer control.

Architectural verification must be updated when an approved architectural change modifies an enforceable rule.

## 12. Architectural Non-Requirements

ECMM-MFC does not mandate:

- A custom application kernel.
- Runtime module registration.
- Dynamic plugin loading.
- A module lifecycle state machine.
- A specific dependency injection framework.
- Mandatory event-driven communication.
- Mandatory CQRS.
- Mandatory hexagonal architecture.
- Mandatory repositories.
- A fixed number of internal layers.
- A fixed number of classes per module.
- Separate physical projects for every module.

These mechanisms may be introduced when justified by application requirements.

## 13. Architectural Acceptance Criteria

An ECMM-MFC implementation satisfies this specification when:

1. Every business component has an identifiable module owner.
2. Every module has a distinguishable public contract and internal implementation boundary.
3. Cross-module dependencies target published contracts.
4. The module dependency graph is acyclic.
5. Shared infrastructure does not depend on business modules.
6. Application composition occurs through an identifiable composition root.
7. Business modules do not depend on the application host.
8. Data ownership boundaries are defined and respected.
9. Architectural violations can be detected through identified verification mechanisms.
10. Ordinary internal development does not require modification of the architectural foundation.

## 14. Guiding Principle

> Modules own their implementation. Contracts define their relationships. The composition root assembles the application. Architectural verification protects the boundaries.