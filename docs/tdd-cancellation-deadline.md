TDD Cycle Evidence — Cancellation Deadline Boundary

Work Item / Requirement ID: SCRUM-11 / REQ-11 (24-Hour Cancellation Deadline TDD Exercise; historical branch/commits used placeholder `SCRUM-XX`)

Contributor: Ahmet Bozkurt

Branch: feat/SCRUM-XX-cancellation-deadline

Rule Tested: A viewing appointment can only be cancelled at least 24 hours before its scheduled start time (evaluated deterministically via IClock).

1. RED Phase

Revision: 44444f1

Commit Message: test(SCRUM-XX): add failing TDD tests for 24-hour cancellation deadline

Files Added:

src/RealEstate.Core/IClock.cs

src/RealEstate.Core/CancellationPolicy.cs

tests/RealEstate.Tests/CancellationDeadlineTests.cs

Why Red Demonstrates Missing Behavior:

The solution compiled cleanly and all 4 tests in CancellationDeadlineTests executed. The 2 negative/boundary tests (CanCancel_WhenLessThan24HoursBeforeViewing_ReturnsFalse and CanCancel_WhenViewingAlreadyStarted_ReturnsFalse) failed with Assert.False() Failure (Expected: False, Actual: True) because CancellationPolicy.CanCancel had not implemented the 24-hour deadline check yet.

Command & Test Output:

$ dotnet test --filter CancellationDeadlineTests

[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 9.0.2)
[xUnit.net 00:00:00.41] Discovering: RealEstate.Tests
[xUnit.net 00:00:00.44] Discovered: RealEstate.Tests
[xUnit.net 00:00:00.45] Starting: RealEstate.Tests
[xUnit.net 00:00:00.61] RealEstate.Tests.CancellationDeadlineTests.CanCancel_WhenViewingAlreadyStarted_ReturnsFalse [FAIL]
[xUnit.net 00:00:00.61] Assert.False() Failure
[xUnit.net 00:00:00.61] Expected: False
[xUnit.net 00:00:00.61] Actual: True
[xUnit.net 00:00:00.62] RealEstate.Tests.CancellationDeadlineTests.CanCancel_WhenLessThan24HoursBeforeViewing_ReturnsFalse [FAIL]
[xUnit.net 00:00:00.62] Assert.False() Failure
[xUnit.net 00:00:00.62] Expected: False
[xUnit.net 00:00:00.62] Actual: True
[xUnit.net 00:00:00.62] Finished: RealEstate.Tests

Test summary: total: 4; failed: 2; succeeded: 2; skipped: 0; duration: 1.7s

2. GREEN Phase

Revision: af66717

Commit Message: feat(SCRUM-XX): implement 24-hour cancellation deadline rule

Change: Implemented viewingStartUtc - \_clock.UtcNow >= TimeSpan.FromHours(24) inside CancellationPolicy.CanCancel to satisfy all 4 test cases (including the exact 24-hour boundary).

Command & Test Output:

$ dotnet test --filter CancellationDeadlineTests

[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 9.0.2)
[xUnit.net 00:00:00.09] Discovering: RealEstate.Tests
[xUnit.net 00:00:00.11] Discovered: RealEstate.Tests
[xUnit.net 00:00:00.12] Starting: RealEstate.Tests
[xUnit.net 00:00:00.16] Finished: RealEstate.Tests
RealEstate.Tests passed (0.9s)

Test summary: total: 4; failed: 0; succeeded: 4; skipped: 0; duration: 0.9s

3. REFACTOR Phase

Revision: d74f039

Commit Message: refactor(SCRUM-XX): make cancellation notice window configurable with validation

Change: Replaced the hardcoded 24-hour value with DefaultMinimumNotice and an optional minimumNotice constructor parameter with guard validation (ArgumentNullException / ArgumentOutOfRangeException). This keeps behavior unchanged while preparing the policy for Sprint 2's cancellation-deadline change challenge.

Full Regression Check (dotnet test):

$ dotnet test

[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 9.0.2)
[xUnit.net 00:00:00.11] Discovering: RealEstate.Tests
[xUnit.net 00:00:00.15] Discovered: RealEstate.Tests
[xUnit.net 00:00:00.15] Starting: RealEstate.Tests
[xUnit.net 00:00:00.25] Finished: RealEstate.Tests
RealEstate.Tests passed (1.0s)

Test summary: total: 10; failed: 0; succeeded: 10; skipped: 0; duration: 1.0s
