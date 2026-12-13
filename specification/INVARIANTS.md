# ECMM-MFC — Architectural Invariants

**Version:** 0.1.3  
**Status:** Draft  
**Scope:** Language-independent architectural verification

## 1. Purpose

This document defines the mandatory architectural invariants of ECMM-MFC and the requirements for verifying them.

Architectural invariants protect module boundaries, dependency integrity, composition responsibilities, and data ownership.

Verification must prioritize early detection, reproducibility, and actionable feedback.

The objective is to prevent architectural degradation without unnecessarily restricting implementation autonomy.

## 2. Verification Principles

### 2.1 Local-First Enforcement

Mandatory architectural checks must be executable locally.

Developers must not depend on CI to discover ordinary architectural violations.

CI must independently execute the same mandatory checks.

### 2.2 Deterministic Results

Given the same source revision, dependencies, configuration, and verification environment, architectural checks must produce equivalent pass/fail results.

Verification must not depend on external mutable state unless explicitly required and controlled.

### 2.3 Actionable Failures

A failed architectural check should identify:

- The violated invariant.
- The offending component or dependency.
- The reason for the restriction.
- The expected architectural relationship.
- A practical remediation direction.

Failure messages should reference the relevant architectural rule where possible.

### 2.4 Proportional Enforcement

Mandatory blocking rules must protect identifiable architectural guarantees.

Engineering preferences must not become blocking architectural rules without demonstrated justification.

### 2.5 Verification Transparency

Every mandatory invariant must have an identified verification mechanism.

Limitations of automated verification must be documented.

A rule must not be described as automatically enforced when its verification depends on manual inspection.

## 3. Verification Categories

ECMM-MFC recognizes four verification categories.

### 3.1 Compilation Verification

Compilation verifies language-level accessibility, type compatibility, and supported dependency constraints.

Compilation alone does not guarantee architectural correctness.

### 3.2 Static Architectural Verification

Static architectural verification examines structural relationships between components.

Examples include:

- Package dependencies.
- Namespace dependencies.
- Assembly references.
- Module dependency cycles.
- Forbidden implementation access.
- Dependency direction.

Reference implementations may use ArchUnit, ArchUnitNET, or equivalent mechanisms.

### 3.3 Behavioural Verification

Behavioural verification examines observable application behaviour.

Examples include:

- Contract compliance.
- Business invariants.
- Error propagation.
- Data ownership behaviour.
- Cross-module interactions.

Behavioural verification may use unit, contract, or integration tests.

### 3.4 Review-Based Verification

Some architectural properties cannot be completely established through automated tests.

Examples include:

- Correct business capability ownership.
- Appropriateness of module boundaries.
- Semantic correctness of published contracts.
- Hidden coupling through shared persistence.
- Unnecessary architectural complexity.

Review-based verification must identify the responsible review process.

Review-based checks must not be represented as automated guarantees.

## 4. Mandatory Architectural Invariants

### MFC-001 — Module Identification

**Requirement**

Every business component must belong to one identifiable business module.

**Violation**

A business component exists without an identifiable owning module, or ownership is ambiguous.

**Verification**

- Static architectural verification for recognized module locations.
- Review for semantic ownership correctness.

**Enforcement**

Automated checks must reject business components located outside recognized module boundaries, except explicitly designated application-host or shared-infrastructure components.

Semantic ownership remains review-based.

### MFC-002 — Internal Isolation

**Requirement**

A module must not directly depend on another module's internal implementation.

**Violation**

A component references an implementation type belonging to another module outside an explicitly authorized composition boundary.

**Verification**

- Compiler accessibility where supported.
- Static architectural dependency tests.

**Enforcement**

Blocking.

Authorized composition references must be explicitly scoped.

### MFC-003 — Contract-Based Communication

**Requirement**

Cross-module interactions must occur through published contracts.

**Violation**

A module accesses another module through unpublished implementation types, private interfaces, or unauthorized internal entry points.

**Verification**

- Static architectural tests.
- Contract and integration tests where necessary.

**Enforcement**

Blocking for statically detectable violations.

Behavioural contract compliance must be covered by appropriate tests.

### MFC-004 — Acyclic Dependencies

**Requirement**

The module dependency graph must remain acyclic.

**Violation**

Two or more business modules form a dependency cycle.

**Verification**

- Static architectural dependency graph analysis.

**Enforcement**

Blocking.

Dependency analysis must use the declared module boundaries and published dependency relationships.

### MFC-005 — Controlled Composition

**Requirement**

Application-level dependency composition must occur through an identifiable composition root.

**Violation**

Business modules directly construct another module's private implementation or depend on the application host.

**Verification**

- Static architectural tests.
- Compilation constraints where applicable.
- Review of composition responsibilities.

**Enforcement**

Blocking for detectable forbidden dependencies.

Composition organization beyond the minimum boundary requirements remains implementation-specific.

### MFC-006 — Infrastructure Independence

**Requirement**

Shared technical infrastructure must not depend on business modules.

**Violation**

Shared technical infrastructure references business-specific module contracts or implementations.

**Verification**

- Static architectural dependency tests.

**Enforcement**

Blocking.

Infrastructure abstractions may be consumed by business modules without creating reverse dependencies.

### MFC-007 — Data Ownership

**Requirement**

A module must not directly modify another module's owned data except through an explicitly authorized contract.

**Violation**

A module bypasses an owning module's authorized modification boundary.

**Verification**

- Persistence access restrictions where supported.
- Integration tests.
- Static analysis of recognized persistence access patterns.
- Review where automated verification is insufficient.

**Enforcement**

Blocking when an unauthorized write is reliably detected.

Unverified ownership paths must be explicitly identified rather than assumed safe.

## 5. Verification Matrix

| Invariant | Static | Behavioural | Review | Blocking |
|---|---|---|---|---|
| MFC-001 | Partial | No | Yes | Static violations |
| MFC-002 | Yes | Optional | Optional | Yes |
| MFC-003 | Partial | Yes | Optional | Detectable violations |
| MFC-004 | Yes | No | Optional | Yes |
| MFC-005 | Partial | Optional | Yes | Detectable violations |
| MFC-006 | Yes | No | Optional | Yes |
| MFC-007 | Partial | Yes | Yes | Verified violations |

The matrix describes required verification coverage, not a claim that any particular tool provides complete enforcement.

## 6. Local Verification

Every reference implementation must provide a documented local verification entry point.

### 6.1 Fast Verification

Fast verification must include:

1. Compilation.
2. Unit tests.
3. Static architectural tests.

Fast verification should avoid unnecessary external infrastructure.

### 6.2 Standard Verification

Standard verification must include:

1. Fast verification.
2. Relevant contract tests.
3. Relevant integration tests.

Integration tests requiring external services must use documented, reproducible test dependencies.

### 6.3 Full Verification

Full verification may include:

- Extended integration tests.
- Security analysis.
- Dependency vulnerability checks.
- Static code analysis.
- Coverage reporting.
- Additional project-specific quality gates.

Known mandatory security requirements must not be deferred solely because they are outside the minimum architectural core.

### 6.4 Verification Entry Points

Each reference implementation must provide stable commands for:

- Fast verification.
- Standard verification.
- Full verification.

Command names and tooling may differ between languages.

The purpose and coverage of each verification level must remain documented.

## 7. CI Verification

CI must execute the mandatory architectural checks using the same underlying verification definitions as local development.

CI may additionally execute checks that are impractical during ordinary local development.

### 7.1 Parity

Mandatory architectural rules must not exist exclusively in CI.

Local and CI verification must use equivalent rule definitions.

### 7.2 Environment Consistency

Build tools, dependencies, and relevant runtime versions should be pinned or otherwise controlled.

Environment-dependent differences must be documented.

### 7.3 Failure Behaviour

Mandatory verification failures must cause the corresponding CI quality gate to fail.

CI must not silently ignore architectural violations.

### 7.4 Pull Request Feedback

CI failures should identify the failed verification stage and provide access to relevant diagnostic output.

Architectural violations should be distinguishable from infrastructure failures and unrelated test failures.

## 8. Architectural Rule Changes

Architectural rules may evolve when justified by legitimate requirements.

A proposed change should identify:

1. The affected invariant.
2. The architectural problem.
3. The proposed modification.
4. The expected impact.
5. The required verification changes.

Approved changes must update the relevant specification and verification rules together.

Ordinary internal implementation changes do not require architectural review when existing invariants remain satisfied.

## 9. Exceptions and Suppressions

ECMM-MFC does not encourage unrestricted architectural rule suppression.

An exception to a mandatory invariant must be:

- Explicit.
- Narrowly scoped.
- Justified.
- Reviewable.
- Traceable to an architectural decision.

Temporary exceptions should include a removal condition.

Broad exclusions that silently disable architectural verification are prohibited.

An exception must not be introduced merely to make a failing build pass.

## 10. Architectural Test Quality

Architectural verification code is production-relevant engineering infrastructure.

It must be:

- Maintained.
- Reviewed.
- Deterministic.
- Understandable.
- Executable locally.

### 10.1 Positive Verification

Tests must accept valid architectural relationships.

### 10.2 Negative Verification

Reference implementations must demonstrate that deliberately introduced violations are detected.

Negative verification scenarios should cover:

- Cross-module internal access.
- Forbidden dependency cycles.
- Reverse infrastructure dependencies.
- Unauthorized host dependencies.
- Invalid composition access.

Data ownership violations require representative scenarios appropriate to the selected persistence mechanism.

### 10.3 False Positives

Architectural rules producing recurring false positives must be investigated.

Rules should be refined rather than routinely suppressed.

## 11. Developer Experience

Architectural verification should minimize unnecessary development friction.

Developers should be able to:

1. Understand applicable boundaries.
2. Implement features within their module.
3. Run verification locally.
4. Receive actionable failure information.
5. Correct violations without opening a pull request.
6. Submit changes with reasonable confidence in CI success.

The architecture must not require developer interaction with its maintainer for ordinary implementation decisions.

## 12. Acceptance Criteria

The invariant specification is satisfied when:

1. All seven mandatory invariants have identified verification mechanisms.
2. Statically enforceable boundaries are covered by automated tests.
3. Local verification executes mandatory architectural checks.
4. CI executes equivalent architectural checks.
5. Deliberately introduced structural violations are detected.
6. Verification limitations are documented.
7. Architectural failures provide actionable diagnostic information.
8. Legitimate rule changes can be introduced without unrestricted suppressions.
9. Developers can implement ordinary features without modifying architectural verification infrastructure.

## 13. Guiding Principle

> Architectural invariants should prevent structural mistakes early, explain failures clearly, and remain invisible during correct ordinary development.