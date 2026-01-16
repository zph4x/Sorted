REFORMULATED OBJECTIVE  
Decompose the reviewed GCM Shop Editor specification into executable development phases and atomic coding tasks, enabling parallelized, unambiguous implementation aligned with the defined architecture and binary protocol.

---

LOGICAL STRUCTURE OF THE SOLUTION  

The project is executed in strictly ordered phases, each decomposed into atomic, testable tasks.  
No task spans multiple responsibilities.  
No phase overlaps unresolved dependencies.

Phases follow architectural layers and risk order: binary integrity → core logic → services → UI → database → hardening.

---

FINAL VERSION READY FOR USE  

PHASE 0 — PROJECT INITIALIZATION & GOVERNANCE  
Goal: Establish a controlled, reproducible development baseline.

- Create `Sorted.sln` with .NET Framework 4.5.2 target
- Configure solution-wide AnyCPU build (x86 override documented if required)
- Add projects: Core, Infrastructure, Application, UI, Tests
- Enforce namespace structure exactly as specified
- Configure Git repository with `.gitignore` for Visual Studio
- Enable XML documentation generation for all projects
- Add global exception handler scaffold in UI project
- Add logging utility placeholder (`error.log` writer)

---

PHASE 1 — CORE DOMAIN MODEL  
Goal: Lock data contracts and constants before any I/O logic.

- Define `Item` entity with explicit typed properties for every mapped field
- Define all required Enums (`GCITEM_KIND`, `EMONEYTYPE`, Characters, etc.)
- Create `ItemOffsets` static class
  - Define RECORD_SIZE = 935
  - Define HEADER_SIZE = 0x08
  - Define every FieldOffset constant listed in the specification
- Add unit tests validating offset arithmetic formulas
- Freeze Core project API (no further breaking changes allowed)

---

PHASE 2 — BINARY I/O ENGINE  
Goal: Guarantee binary correctness and reversibility.

- Implement `Endianness` utility (Big↔Little conversion)
- Implement `ItemReader : IDisposable`
  - Load file into MemoryStream
  - Implement `ReadInt32BE`
  - Implement `ReadByte`
  - Implement fixed-length UTF-16LE string reader with null trimming
  - Parse header and validate item count vs file length
  - Read single item by index
  - Read full item list
- Implement `ItemWriter : IDisposable`
  - Verify write permissions
  - Implement in-place field writing using Seek
  - Implement safe bulk save via `.tmp` file + atomic replace
  - Zero unused string buffer bytes on write
- Write tests:
  - Header parsing
  - Last-item offset alignment
  - Round-trip read → write → read equivalence

---

PHASE 3 — DATA ACCESS & REPOSITORIES  
Goal: Isolate persistence mechanics.

- Implement `IDataBase` interface
- Implement `DataBase` (SqlClient-based)
  - Connection validation with 3s timeout
  - Command execution abstraction
- Implement file repository abstraction for `.stg` handling
- Add integration tests using mock streams and mock DB connections

---

PHASE 4 — APPLICATION SERVICES  
Goal: Centralize business logic with no UI dependencies.

- Implement `SearchService`
  - Dictionary-based ID lookup
  - LINQ-based cached filtering
  - Bitmask filtering logic
  - Async execution via Task
- Implement `ExportService`
  - Coordinate file read → SQL generation
- Implement `SqlGenerator`
  - Batched INSERT generation (100 records per GO)
  - String escaping (`'` → `''`)
  - Configurable output path
- Add tests validating:
  - Bitmask correctness
  - SQL syntax validity
  - GO batching frequency

---

PHASE 5 — CONFIGURATION & SECURITY  
Goal: Secure, deterministic configuration handling.

- Implement `ConfigService` singleton
- Define `Configs.xml` schema
- Implement DPAPI encryption for connection strings
- Implement first-run credential capture
- Implement legacy fallback (Hidden attribute)
- Add tests for encrypted/decrypted round-trip

---

PHASE 6 — USER INTERFACE (WINFORMS)  
Goal: High-performance, non-blocking UI.

- Implement `SortEditor` main form
  - MenuStrip wiring
  - Filter GroupBox controls
  - Virtual-mode DataGridView with fixed column widths
- Implement `ItemEditor` form
  - BindingSource-based binding
  - Field validation rules enforced
- Implement `DatabaseTools` form
  - ProgressBar
  - Cancel button with CancellationTokenSource
- Implement Presenter layer logic
  - UI-thread marshaling
  - Control disabling during async operations

---

PHASE 7 — ASYNC, CONCURRENCY & STABILITY  
Goal: Eliminate UI freezes and race conditions.

- Replace all Thread usage with async/await
- Implement IProgress<int> reporting from services
- Enforce cancellation propagation
- Add stress tests:
  - >10,000 items load
  - Concurrent search during load

---

PHASE 8 — VALIDATION, HARDENING & ACCEPTANCE  
Goal: Prove correctness against explicit criteria.

- Execute full Binary Integrity checklist
- Execute Memory Leak tests (50 open/close cycles)
- Execute SQL scripts in SSMS
- Validate duplicate detection tool
- Validate character bitmask filtering
- Freeze codebase
- Tag release v2.0

---

VALIDATION CHECKLIST  

- [ ] All phases completed in order with no skipped dependencies  
- [ ] Every task maps to a single responsibility  
- [ ] No magic numbers outside `ItemOffsets`  
- [ ] Binary read/write is reversible and aligned  
- [ ] UI remains responsive under load  
- [ ] SQL output executes without modification  
- [ ] Configuration data is not stored in plain text  
- [ ] Tests cover critical paths  

---

CHECKLIST  
Clarity ✓  
Consistency ✓  
Efficiency ✓  
Reusability ✓  
