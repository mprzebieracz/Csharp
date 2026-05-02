# C# Course Solutions (Jagiellonian University)

This repository contains my solutions to selected programming problems from the C# course at Jagiellonian University.

Each directory contains one independent task focused on a specific topic (algorithms, LINQ, persistence, async/concurrency, parsing, or tree processing).

## Repository Structure

- `Async Jobs/Jobs.cs`
- `Concurrent Sieve/Program.cs`
- `Connected Components LINQ/Main.cs`
- `Parsing Expressions/Program.cs`
- `Persistent Queue/Queue.cs`
- `Tree Traversal/Tree.cs`

## Implemented Tasks

### 1) Async Jobs
**File:** `Async Jobs/Jobs.cs`

Implements asynchronous scheduling with dependency constraints:
- Accepts an array of jobs and dependency pairs `(a, b)` meaning job `a` must finish before job `b`.
- Builds a dependency graph and in-degree counts.
- Starts all currently available jobs (in-degree `0`) concurrently.
- Uses continuation callbacks to unlock dependent jobs when prerequisites finish.
- Completes when all jobs have finished.

Main idea: topological execution of a DAG with async task orchestration.

### 2) Concurrent Sieve
**File:** `Concurrent Sieve/Program.cs`

Implements a parallel prime-prefix-sum solver for multiple queries:
- Reads queries asking for the sum of all primes `<= n`.
- Computes base primes up to `sqrt(N)` and their prefix sums.
- Splits range `(sqrt(N), N]` into blocks.
- Uses a segmented sieve per block and processes blocks with `Parallel.For`.
- Computes block-local prefix sums for query values and combines them with previous block sums.

Main idea: segmented sieve + parallel block processing for fast multi-query prime sums.

### 3) Connected Components (LINQ)
**File:** `Connected Components LINQ/Main.cs`

Implements connected-component grouping with a strongly functional/LINQ style:
- Reads multiple test cases.
- Initializes each vertex as a singleton set.
- For each edge, merges all sets that contain either endpoint.
- Produces:
  - number of connected components,
  - sizes of components sorted descending.
- Prints one summary line per test case.

Main idea: set merging expressed primarily through chained LINQ transformations.

### 4) Parsing Expressions
**File:** `Parsing Expressions/Program.cs`

Implements an arithmetic expression evaluator:
- Parses infix expressions with integers, parentheses, and operators `+ - * /`.
- Converts infix to Reverse Polish Notation (RPN) using a stack-based precedence algorithm.
- Evaluates RPN with a value stack.
- Uses checked arithmetic for overflow-sensitive operations.
- Prints `Error` when parsing/evaluation fails.

Main idea: Shunting-yard-like conversion followed by stack evaluation.

### 5) Persistent Queue
**File:** `Persistent Queue/Queue.cs`

Implements an immutable queue based on a persistent finger-tree structure:
- Provides `EmptyQueue<T>()` entry point.
- Defines specialized representations for small queues (`0`, `1`, `2` elements).
- Uses recursive middle structure with `Node<T>` blocks.
- Supports persistent `Push`, `Pop`, `Front`, and `IsEmpty` behavior.
- Operations return new structures without mutating existing versions.

Main idea: purely functional queue with structural sharing.

### 6) Tree Traversal
**File:** `Tree Traversal/Tree.cs`

Implements generic depth-first traversal for trees:
- Works on nodes implementing `INode<T>` with `Children`.
- Performs iterative DFS using an explicit stack of child enumerators.
- Yields nodes in pre-order (node before descendants).
- Carefully disposes enumerators (normal flow and exceptional flow).

Main idea: lazy pre-order traversal with robust iterator resource management.

## Notes

- These are problem-oriented implementations from coursework.
- The style intentionally varies between tasks depending on the assignment constraints (e.g., LINQ-heavy, iterative, async).
- Some tasks are focused on algorithmic ideas rather than full application scaffolding.
