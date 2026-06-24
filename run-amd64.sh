#!/usr/bin/env bash
set -euo pipefail

repo_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
dotnet_args='dotnet restore; dotnet run --no-restore'

if [[ "${1:-}" == "--patched-types" ]]; then
  dotnet_args='dotnet restore -p:UsePatchedTypes=true; dotnet run --no-restore -p:UsePatchedTypes=true'
fi

docker run --rm --platform linux/amd64 \
  -v "$repo_dir:/src" \
  -w /src \
  mcr.microsoft.com/dotnet/sdk:10.0 \
  bash -lc "$dotnet_args"
