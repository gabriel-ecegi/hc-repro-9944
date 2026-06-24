# HotChocolate SortInputType DI Repro

Minimal anonymized repro for a HotChocolate `SortInputType<T>` completion failure with stock `HotChocolate.Types` `16.1.3` on `linux/amd64`.

This repro is intentionally shaped like a small framework/app integration:

- one `ServiceCollection`,
- two named schemas registered in the same DI container,
- schema build through `IRequestExecutorProvider`,
- a reusable framework helper that registers the same query extension for both schemas,
- a collection field using parameterless `.UseSorting()`.

It does **not** construct or register `SortInputType<T>` manually.

## Run

Stock HotChocolate:

```sh
./run-amd64.sh
```

Expected result:

```text
Building api-a through IRequestExecutorProvider
Building api-b through IRequestExecutorProvider
HotChocolate.SchemaException
Unable to resolve type reference `SortInputType<CustomerDto> (Input)`.
(HotChocolate.Types.ObjectTypeExtension)
```

Patched `HotChocolate.Types`:

```sh
./run-amd64.sh --patched-types
```

Expected result:

```text
Building api-a through IRequestExecutorProvider
Building api-b through IRequestExecutorProvider
Both schemas built.
```

## Why This Repro Exists

The important part is not a hand-written sort type. The sort input type is convention-derived by HotChocolate from:

```csharp
d.Field("customers")
    .Resolve(GetCustomers())
    .UseProjection()
    .UseFiltering()
    .UseSorting();
```

The failure happens when the second named schema is built and HotChocolate reaches the already-initialized type-system path for the shared query extension. On stock `16.1.3`, that path can leave the newly registered type without the dependency edges needed by name completion, so `SortInputType<CustomerDto>` is completed before its dependency is resolvable.

The patched `HotChocolate.Types` reruns dependency registration for the already-initialized path, so both named schemas build successfully.

## What This Does Not Claim

This is not a full production app clone. It keeps only the pieces needed to show the same HotChocolate registration/completion path:

- DI named schemas,
- `IRequestExecutorProvider`,
- reusable framework-level extension registration,
- parameterless `.UseSorting()`,
- no application entity names or schema names.
