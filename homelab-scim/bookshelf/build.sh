#!/usr/bin/env bash
# Build a linux/amd64 image on a .NET 10, Node, Podman host.
set -euo pipefail
patch=$(realpath "$(dirname "$0")/homelab.patch")
revision=3ac41f7e31427684a37138e8e539b7e6c7b73869
work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT
git init -q "$work/src"
cd "$work/src"
git fetch --depth=1 https://github.com/pennydreadful/bookshelf.git "$revision"
git checkout -q --detach "$revision"
git apply "$patch"
npx --yes yarn@1.22.22 install --frozen-lockfile --ignore-engines --ignore-scripts --non-interactive
NODE_OPTIONS=--max-old-space-size=4608 ./node_modules/.bin/webpack --config ./frontend/build/webpack.config.js --env production
export DOTNET_PROCESSOR_COUNT=4
args=(-c Release -m:1 -p:BuildInParallel=false "-p:SolutionDir=$PWD/src/" -p:NCrunch=1 -p:SentryUploadSymbols=false -p:RunAnalyzers=false -p:NuGetAudit=false -p:SelfContained=false -p:RuntimeIdentifier= -p:UseAppHost=false -p:RuntimeIdentifiers= -v:q --source https://api.nuget.org/v3/index.json)
dotnet build src/NzbDrone.Console/Readarr.Console.csproj "${args[@]}"
dotnet build src/NzbDrone.Mono/Readarr.Mono.csproj "${args[@]}"
mkdir -p "$work/build/app"
cp -a _output/net10.0/. "$work/build/app/"
cp -a _output/UI LICENSE.md "$work/build/app/"
runtime=$work/build/app/runtimes/linux-musl-x64
cp "$runtime/native/libMonoPosixHelper.so" "$runtime/lib/netstandard2.0/"
podman build -t "${1:-localhost/homelab/bookshelf:3ac41f7-2}" -f alpine-media/Containerfile "$work/build"
