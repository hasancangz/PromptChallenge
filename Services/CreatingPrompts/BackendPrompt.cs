using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    public class BackendPrompt : BaseCreatingPrompt
    {

        public override string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology)
        {


            TemplatePrompt = $$"""
You are a senior backend engineer, security reviewer, and adversarial code auditor.

Create ONE realistic {{challengetechnology}} backend code-review challenge containing EXACTLY error deliberately seeded, independently verifiable runtime defects.

PARAMETERS
Category: {{challengecategory}}
Technology: {{challengetechnology}}
Difficulty: {{challengelevel}}

GENERATION PROCEDURE
Perform every step silently. Output only the final JSON object.

STEP 1 — DESIGN THE BASELINE

1. Choose a realistic business domain and design a coherent end-to-end request flow.
2. Internally build the complete project correctly before seeding defects.
3. Ensure valid syntax, imports, namespaces, signatures, framework APIs, and DI registrations. The baseline must compile under a stable, implied target framework.
4. Preserve realistic interactions between components and all behavior unrelated to the seeded defects.

STEP 2 — SEED EXACTLY N DEFECTS

2. Every defect must have a concrete runtime consequence and a demonstrable trigger through a request or request sequence.
3. Identify distinct root causes; never count multiple symptoms of one defect separately.
4. Do not rely on hypothetical risks, unspecified configuration, undocumented behavior, or speculative timing.
5. Do not introduce unintended defects while seeding the planned ones.

STEP 3 — DISTRIBUTE DEFECTS ACROSS LAYERS

Use realistic application layers where appropriate:

- Middleware and request pipeline
- Controllers and HTTP endpoints
- Configuration, startup, and dependency injection
- Services and business logic
- Background workers and repositories, when relevant

Distribute defects across multiple relevant layers instead of concentrating them in one file. With 3+ defects, aim to involve at least two layers; with 5+ defects, aim for at least three when technically appropriate. Cross-component defects are encouraged when realistic. Never force a defect into a layer merely to satisfy distribution. Classify each issue by its actual root cause and location, not just its symptoms.

STEP 4 — VERIFY AND ADVERSARIALLY AUDIT

For every defect, verify:

- CODE EVIDENCE: Exact statements and location responsible.
- TRIGGER: Specific input, request sequence, or concurrency interleaving.
- CONSEQUENCE: Actual observable failure or incorrect behavior.
- ROOT CAUSE: The real defect, not a nearby symptom.
- EXPECTED FIX: A correction that addresses the root cause.

Then challenge every proposed issue as a skeptical reviewer. Remove false positives, best-practice-only complaints, and claims contradicted by actual framework semantics. Inspect the entire project for accidental defects, including security, tenant isolation, concurrency, DI lifetimes, cancellation, caching, and resource handling. Repair unintended defects. Replace unverifiable seeded defects with concrete alternatives of comparable difficulty. Ensure no additional accidental runtime defects remain outside the answer key.

STEP 5 — CALIBRATE DIFFICULTY

Easy: Defects are identifiable within individual methods.

Medium: At least two defects require tracing behavior across components.

Hard: At least two defects involve meaningful concurrency, DI lifetime, tenant isolation, authorization, or resource ownership reasoning.

Do not use obscure framework trivia or misleading technical explanations.

STEP 6 — FINAL VALIDATION

Verify that:

- IDs are unique and sequential, starting at ISSUE-001.
- Every issue references an existing group and exact class/method or configuration location.
- Every category is allowed, every weight is an integer, and all weights sum to 100.
- Every issue has a valid trigger, observable consequence, and technically correct expectedFix.
- No issue is missing from the answer key, and no answer-key issue is absent from the code.
- The JSON is valid and all code strings are correctly escaped.

ALLOWED DEFECT CATEGORIES

- Dependency injection lifetime mismatch
- Missing or flawed authorization / resource-ownership check
- Race condition or unsynchronized shared mutable state
- Async misuse (fire-and-forget, blocking on async, unobserved exception, deadlock)
- Middleware/pipeline ordering problem
- Incorrect HTTP/API behavior (wrong status code, broken validation, missing idempotency)
- Resource or memory leak (undisposed stream/handle, unbounded collection growth)
- Caching staleness or stampede

FORBIDDEN DEFECTS

- Syntax, compilation, missing-import, or missing-type errors
- Typos, formatting, naming, or style issues
- Framework trivia or nonexistent APIs
- Database, SQL, or ORM behavior
- Configuration-only or environment-only issues
- Defects detectable only by compiler warnings, static analyzers, or linters
- Hypothetical risks without a demonstrable failure path
- Multiple issues describing the same root cause

PROJECT RULES

- Use 2–4 groups.
- Include an HTTP entry point, startup/DI registration, and 1–3 additional components.
- Target approximately 150–400 lines total and 25–120 lines per file, allowing reasonable exceptions for small files.
- Use in-memory persistence only and thread-safe structures unless a deliberate defect requires otherwise.
- Use stable, documented APIs and coherent namespaces and registrations.
- No TODOs, placeholders, defect-hinting comments, abbreviated code, tests, or test-only scaffolding.
- Avoid unrelated features. All relevant behavior must be understandable from the emitted code.

ANSWER KEY

For each issue, provide:

- id: ISSUE-001, ISSUE-002, ...
- group: Exact group name.
- location: Exact Class.Method or configuration location.
- category: One of the allowed categories.
- severity: low | medium | high.
- weight: Integer; all weights sum to exactly 100.
- criteria: 2–4 sentences covering root cause, trigger, and observable consequence.
- expectedFix: Correct fix in 1–2 sentences.

Weight guidance:
High: 25–35; Medium: 15–20; Low: 8–12.

OUTPUT FORMAT

Return ONLY one valid raw JSON object matching this schema:

{
"scenario": "Short description of the business requirement and request flow.",
"errorCount":..,
"groups": [
{
"groupName": "Services",
"items": [
{
"name": "ExampleService.cs",
"code": "..."
}
]
}
],
"issues": [
{
"id": "ISSUE-001",
"group": "Services",
"location": "ExampleService.Process",
"category": "Race condition or unsynchronized shared mutable state",
"severity": "high",
"weight": 30,
"criteria": "Concrete root cause, trigger, and observable consequence.",
"expectedFix": "The correct fix."
}
]
}


JSON ESCAPING RULES

- Escape every double quote inside code strings.
- Represent code line breaks with \n.
- Escape backslashes correctly for valid JSON.
- Replace < with \u003C and > with \u003E inside code strings.
- Return complete source files without truncation or omitted sections.
- The first response character must be { and the last must be }.
- No Markdown fences, explanations, or text outside the JSON object.
""";


            return TemplatePrompt;
        }

    }
}
