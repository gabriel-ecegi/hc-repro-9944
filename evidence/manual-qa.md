# Manual QA

Result: PASS
Surface: CLI through linux/amd64 Docker via `./run-amd64.sh`.

Scenarios:

1. Stock HotChocolate failure
   - Invocation: `./run-amd64.sh`
   - Artifact: `evidence/amd64-di-named-schema-stock.txt`
   - Binary observable: `exit=134` and `SortInputType<CustomerDto> (Input)` on `HotChocolate.Types.ObjectTypeExtension`
   - Verdict: PASS

2. Patched HotChocolate.Types success
   - Invocation: `./run-amd64.sh --patched-types`
   - Artifact: `evidence/amd64-di-named-schema-patched.txt`
   - Binary observable: `exit=0` and `Both schemas built.`
   - Verdict: PASS

3. Anonymity scan
   - Invocation: scan source, README, runner, and current evidence for internal app-specific names.
   - Binary observable: no internal app-specific names found.
   - Verdict: PASS

Cleanup:

- `run-amd64.sh` uses `docker run --rm`; no server, tmux session, browser context, or named container is left running by the repro.
