#!/bin/bash
# Puts the publisher key in place of the repository key before the release build.
#
# src/LuhnDotNet.snk in the repository is the key that local builds and the CI sign
# with. The released assemblies are signed with the publisher key instead. That key
# lies next to this script, GPG-encrypted, as LuhnDotNetPublisher.snk.gpg; the
# passphrase is the secret PUBLISHER_SNK.
#
# The encrypted file is identical to the one in SecretSharingDotNet: both packages are
# signed with the same publisher key. A new key changes the public key token of the
# assemblies, which breaks every consumer that references them by strong name. The key
# is therefore not rotated without need, and if it is, then in both repositories.

# Abort on the first failure and on an unset variable.
set -euo pipefail
CDIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" >/dev/null 2>&1 && pwd )"

# Fail with a clear message on a missing or empty secret, before the repository key is
# removed.
: "${PUBLISHER_SNK:?PUBLISHER_SNK is unset or empty}"

rm -f "${CDIR}/../../src/LuhnDotNet.snk"
# Decrypt the file
# --batch to prevent interactive command --yes to assume "yes" for questions
gpg --quiet --batch --yes --decrypt --passphrase="$PUBLISHER_SNK" --output "${CDIR}/../../src/LuhnDotNet.snk" "${CDIR}/LuhnDotNetPublisher.snk.gpg"
