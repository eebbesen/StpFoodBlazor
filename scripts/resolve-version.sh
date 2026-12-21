#!/bin/sh
# Prints the MinVer version (e.g. 0.11.1-alpha.0.2) for the commit being built.
# Docker builds, including Render's, have no git history, so this clones the public
# repo's history (commits and tags only, no file contents) and runs minver against it.
#
# Inputs (all optional):
#   MINVER_VERSION     use this version as-is
#   RENDER_GIT_COMMIT  commit to version (Render sets this); defaults to the tip of the default branch
#   REPO_URL           repository to clone
set -eu

if [ -n "${MINVER_VERSION:-}" ]; then
    echo "$MINVER_VERSION"
    exit 0
fi

repo_url="${REPO_URL:-https://github.com/eebbesen/StpFoodBlazor.git}"
commit="${RENDER_GIT_COMMIT:-}"
work="$(mktemp -d)"
tools="$(mktemp -d)"

git clone --quiet --filter=blob:none --no-checkout "$repo_url" "$work" >&2
if [ -n "$commit" ]; then
    git -C "$work" fetch --quiet --filter=blob:none origin "$commit" >&2
    # Point HEAD at the commit without checking out any files
    git -C "$work" update-ref --no-deref HEAD "$commit"
fi

dotnet tool install --tool-path "$tools" minver-cli --version 8.0.0 >&2
"$tools/minver" "$work" --verbosity error
