#!/usr/bin/env bash
# Mix and match: an application gets the Backports asset of its own framework, while the libraries
# it references were compiled, as DLLs, against the assets of older ones. Packs Backports into a
# local feed, builds two such libraries (A and B) per framework, then builds and runs a host per
# combination below, which passes polyfilled values (Index, Range, ValueTuple, ReadOnlySpan) from one
# library into the other and checks every side sees the same runtime type.
#
#   run.sh core        hosts on .NET (Core), runnable anywhere
#   run.sh framework   hosts on .NET Framework; NETFX_RUNNER (e.g. wine) prefixes the .exe off Windows
#   run.sh all         both
set -euo pipefail

set_name=${1:-all}
# Git Bash on Windows: hand dotnet C:/... paths, not /c/... ones.
here=$(cd "$(dirname "$0")" && { pwd -W 2>/dev/null || pwd; })
root=$(cd "$here/../.." && { pwd -W 2>/dev/null || pwd; })
work="$here/out"
version=0.0.0-mixandmatch

# host  library-A  library-B
core_matrix="
netcoreapp3.1 netstandard2.0 netstandard2.1
netcoreapp3.1 netcoreapp3.1  netstandard2.0
net5.0  netstandard2.0 netcoreapp3.1
net5.0  net5.0         netstandard2.1
net6.0  netstandard2.0 netcoreapp3.1
net6.0  net6.0         net5.0
net7.0  netstandard2.1 net6.0
net7.0  net7.0         netstandard2.0
net8.0  netstandard2.0 netstandard2.0
net8.0  netstandard2.1 netstandard2.0
net8.0  netcoreapp3.1  netstandard2.0
net8.0  net6.0         netstandard2.0
net8.0  net7.0         netcoreapp3.1
net8.0  net8.0         netstandard2.0
net10.0 netstandard2.0 netstandard2.0
net10.0 netstandard2.1 netstandard2.0
net10.0 netcoreapp3.1  netstandard2.0
net10.0 net5.0         netstandard2.0
net10.0 net6.0         netstandard2.0
net10.0 net7.0         netstandard2.1
net10.0 net8.0         netcoreapp3.1
net10.0 net9.0         netstandard2.0
net10.0 net10.0        netstandard2.0
net9.0  netstandard2.0 net8.0
net9.0  net9.0         netcoreapp3.1
net11.0 net10.0        netstandard2.0
net11.0 net8.0         netcoreapp3.1
"
framework_matrix="
net35   net20          net20
net40   net20          net35
net40   net40          net20
net462  net20          net35
net462  net40          net45
net462  net45          net461
net462  net462         net20
net48   net20          net20
net48   net35          net20
net48   net40          net20
net48   net45          net20
net48   net46          net35
net48   net461         net40
net48   net462         net45
net48   net47          net20
net48   net471         net45
net48   net472         net20
net48   net48          net45
net48   netstandard2.0 net20
net48   netstandard2.0 net45
"
case "$set_name" in
  core) matrix=$core_matrix ;;
  framework) matrix=$framework_matrix ;;
  all) matrix="$core_matrix$framework_matrix" ;;
  *) echo "usage: $0 core|framework|all" >&2; exit 2 ;;
esac

rm -rf "$work"
mkdir -p "$work/feed"
echo "::group::pack Backports $version"
dotnet pack "$root/Backports/Backports.csproj" --configuration Release --output "$work/feed" -p:Version=$version --nologo
echo "::endgroup::"

# No node reuse: a reused MSBuild node keeps the build files of the previous run's package, which has
# the very same version.
common=(--configuration Release --nologo -v:q -nodeReuse:false -p:BackportsVersion=$version
        -p:RestorePackagesPath="$work/packages" -p:RestoreAdditionalProjectSources="$work/feed")

# Builds, and fails on a dependency's "doesn't support <framework>" warning: what Backports pins must
# build cleanly on every framework it targets.
checked_build() { # log project args...
  local log=$1; shift
  dotnet build "$@" 2>&1 | tee "$log" >&2
  [ "${PIPESTATUS[0]}" -eq 0 ] || return 1
  if grep "doesn't support" "$log" >&2; then
    echo "a dependency warns that it does not support this framework" >&2
    return 1
  fi
}

library() { # side framework -> path of the built DLL
  local out="$work/lib-$1-$2"
  if [ ! -f "$out/MixLib.$1.dll" ]; then
    checked_build "$out.log" "$here/Library/Library.csproj" "${common[@]}" -p:Side=$1 -p:Tfm=$2 \
      -p:BaseIntermediateOutputPath="$work/obj/lib-$1-$2/" --output "$out" || return 1
  fi
  echo "$out/MixLib.$1.dll"
}

failed=()
while read -r host a b; do
  [ -z "$host" ] && continue
  name="$host <- A:$a B:$b"
  echo "::group::$name"
  out="$work/host-$host-$a-$b"
  if libA=$(library A "$a") && libB=$(library B "$b") &&
     checked_build "$out.log" "$here/Host/Host.csproj" "${common[@]}" -p:Tfm=$host -p:LibA="$libA" -p:LibB="$libB" \
       -p:BaseIntermediateOutputPath="$work/obj/host-$host-$a-$b/" --output "$out"; then
    if [[ "$host" == net[2-4]* ]]; then
      run=(${NETFX_RUNNER:-} "$out/Host.exe")
    else
      run=(dotnet "$out/Host.dll")
    fi
    "${run[@]}" || failed+=("$name")
  else
    failed+=("$name (build)")
  fi
  echo "::endgroup::"
done <<< "$matrix"

if [ ${#failed[@]} -gt 0 ]; then
  printf 'FAILED %s\n' "${failed[@]}"
  exit 1
fi
echo "all combinations passed"
