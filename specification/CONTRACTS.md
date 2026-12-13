# ECMM-MFC — Contract Specification

**Version:** 0.1.2  
**Status:** Draft  
**Scope:** Language-independent module contracts

## 1. Purpose

This document defines the minimum requirements governing communication between ECMM-MFC business modules.

Contracts establish stable interaction boundaries while preserving implementation autonomy.

The contract system must remain lightweight, explicit, and verifiable.

ECMM-MFC does not require a custom communication framework, mediator, event bus, or serialization mechanism for ordinary module interactions.

## 2. Contract Principles

### 2.1 Explicit Exposure

A module exposes capabilities through identifiable public contracts.

Implementation details remain internal.

A type being publicly accessible at the programming-language level does not automatically make it part of the module's published contract.

### 2.2 Minimal Surface

Contracts should expose only the capabilities and information required by consumers.

Contracts must not expose internal implementation details solely for convenience.

### 2.3 Consumer Independence

Consumers must not require knowledge of a provider's internal classes, persistence mechanisms, or implementation patterns.

Consumers depend on the published contract rather than the implementation.

### 2.4 Contract Ownership

Every published contract must have an identifiable owning module.

The owning module is responsible for maintaining the contract and evaluating changes affecting its consumers.

### 2.5 Proportional Complexity

Contract complexity must reflect actual interaction requirements.

ECMM-MFC does not require a separate interface, DTO, adapter, mapper, or service for every internal operation.

Abstractions are introduced when they protect a meaningful boundary.

## 3. Contract Contents

A published contract may contain:

- Capability interfaces.
- Request models.
- Response models.
- Published value types.
- Error definitions.
- Explicitly published events.
- Compatibility requirements.

Not every contract requires every category.

A contract containing one interface may be sufficient.

### 3.1 Capability Interfaces

Capability interfaces describe operations available to consumers.

They must not expose private implementation types.

Example:

```text
InventoryContract
    GetAvailability(productId)
    Reserve(productId, quantity)
```

This is conceptual notation, not a required programming-language interface.

### 3.2 Request and Response Models

Request and response models define information exchanged across module boundaries.

They should contain only information necessary for the interaction.

They must not expose internal persistence entities or implementation-specific state.

Dedicated transfer models are required only when existing types cannot safely represent the published contract.

### 3.3 Published Value Types

Immutable value types may be exposed when they represent stable contractual concepts.

Published value types must not contain hidden dependencies on internal implementation details.

### 3.4 Error Definitions

Contracts must define expected failure outcomes when those outcomes affect consumers.

Examples include:

- Invalid request.
- Resource not found.
- Business rule rejection.
- Conflict.
- Operation unavailable.

The representation of errors is implementation-specific.

ECMM-MFC does not require a universal result wrapper or custom exception hierarchy.

## 4. Contract-Based Communication

Cross-module interactions must use published contracts.

### 4.1 Synchronous Communication

Direct synchronous calls are permitted.

A consumer may invoke a provider's published capability interface.

The provider retains responsibility for its internal implementation.

### 4.2 Asynchronous Communication

Asynchronous communication is optional.

When used, messages or events crossing module boundaries must have identifiable published contracts.

ECMM-MFC does not require an event bus.

### 4.3 Dependency Direction

A module may depend on another module's published contract when the resulting module dependency graph remains acyclic.

Consumers must not depend on provider internals.

Modules must not introduce reverse dependencies solely to simplify communication.

### 4.4 Cross-Module Workflows

A workflow involving multiple modules must have an identifiable coordinating responsibility.

Coordination may be performed by an application service or another explicitly designated component.

Coordination must respect published contracts and data ownership.

ECMM-MFC does not mandate a mediator, saga framework, or orchestration engine.

The application host must not become the default location for business workflow coordination.

## 5. Contract Compatibility

Published contracts must be evaluated for compatibility when modified.

### 5.1 Compatible Changes

A change may be compatible when existing consumers can continue operating without modification and previously guaranteed behaviour remains valid.

Examples may include:

- Adding a new independent capability.
- Adding an optional field with defined default behaviour.
- Extending supported inputs without changing existing semantics.

Compatibility depends on the language, representation, and consumer expectations.

Adding a method to an existing interface is not automatically compatible.

### 5.2 Breaking Changes

Changes are breaking when existing consumers must change or previously guaranteed behaviour is invalidated.

Examples include:

- Removing an operation.
- Changing an operation's meaning.
- Removing a required response field.
- Changing a published type incompatibly.
- Strengthening preconditions.
- Weakening guaranteed postconditions.

Breaking changes require evaluation of affected consumers.

### 5.3 Contract Versioning

ECMM-MFC does not require independent semantic versioning for every module contract.

Contract versions may be introduced when multiple contract generations must coexist or compatibility requirements justify them.

Within a statically composed application, coordinated contract changes may be acceptable when all affected consumers are updated and verified together.

### 5.4 Consumer Impact

Changes to published contracts must identify affected consumers.

Verification must demonstrate that affected interactions remain correct.

Internal implementation changes preserving published behaviour do not require contract version changes.

## 6. Contract Testing

Published contracts must have verification appropriate to their responsibilities.

Verification may include:

- Unit tests.
- Consumer/provider contract tests.
- Integration tests.
- Architectural dependency tests.

### 6.1 Behavioural Verification

Tests should verify observable contractual behaviour rather than private implementation details.

Expected results, failure outcomes, and relevant business invariants should be covered.

### 6.2 Structural Verification

Architectural tests must detect forbidden dependencies on module internals wherever technically feasible.

Structural verification does not replace behavioural testing.

### 6.3 Contract Change Verification

Changes affecting published behaviour must include appropriate test updates.

Breaking changes must not be accepted without verification of affected consumers.

## 7. Error Handling

Expected business failures must be distinguishable from unexpected technical failures when consumers need to respond differently.

Error contracts should communicate sufficient information for consumers to make appropriate decisions.

Internal implementation details, stack traces, credentials, and sensitive infrastructure information must not be exposed through published error responses.

### 7.1 Failure Propagation

Modules must not silently convert unexpected failures into successful outcomes.

Failures may be translated at contract boundaries when the translation preserves meaningful failure semantics.

### 7.2 Recovery Responsibility

A module is responsible for recovery within its owned operations.

Cross-module recovery requires explicit coordination when an operation spans multiple ownership boundaries.

ECMM-MFC does not prescribe a universal rollback mechanism.

## 8. Data Ownership and Contracts

Modules retain ownership of their business data.

Consumers must use authorized contracts to request modifications to another module's owned data.

### 8.1 Reads

A provider may expose read capabilities through published contracts.

Consumers must not rely on private persistence structures.

### 8.2 Writes

A provider controls modifications to its owned data.

Consumers must not bypass published modification capabilities through direct persistence access.

### 8.3 Transactions

ECMM-MFC does not mandate a particular transaction strategy.

Transactions spanning multiple modules require explicit consideration of consistency, failure handling, and ownership.

A shared database transaction does not eliminate module ownership boundaries.

## 9. Contract Evolution

Contract evolution should follow this sequence:

1. Identify the required change.
2. Determine affected consumers.
3. Evaluate compatibility.
4. Update the published contract.
5. Update provider implementation.
6. Update affected consumers.
7. Execute relevant verification.

This sequence describes required considerations, not a mandatory approval ceremony for every modification.

Internal changes that do not affect published contracts remain under developer control.

## 10. Explicit Non-Requirements

ECMM-MFC does not require:

- A custom contract runtime.
- A universal service interface.
- A mediator for every interaction.
- An event bus.
- A DTO for every internal entity.
- Independent versioning of every contract.
- A universal result wrapper.
- A custom exception hierarchy.
- Mandatory asynchronous communication.
- A particular serialization format.
- A specific API documentation generator.
- A particular dependency injection framework.

Such mechanisms may be introduced when justified by actual requirements.

## 11. Acceptance Criteria

An ECMM-MFC implementation satisfies this specification when:

1. Published module capabilities are identifiable.
2. Contract ownership is explicit.
3. Consumers do not depend on provider internals.
4. Cross-module interactions respect dependency direction.
5. Contract types do not expose private implementation details.
6. Expected failure outcomes are defined where necessary.
7. Contract changes can be evaluated for consumer impact.
8. Relevant contractual behaviour is verified.
9. Data ownership is preserved across module interactions.
10. Ordinary contract usage does not require unnecessary infrastructure.

## 12. Guiding Principle

> Contracts define what modules promise to each other, not how they fulfill those promises.