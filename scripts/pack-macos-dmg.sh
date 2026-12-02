#!/usr/bin/env bash
# Build a .app bundle and DMG for the Semi.Avalonia demo (macOS).
#
# Usage: pack-macos-dmg.sh <arch> [publish-dir] [file-name]
#   arch        - osx target arch: arm64 or x64
#   publish-dir - directory containing `dotnet publish` output (default: publish)
#   file-name   - name of the DMG to write (default: Semi.Avalonia.Demo-<arch>.dmg)
#
# The bundle takes its names from demo/Semi.Avalonia.Demo.Desktop/Info-macOS.plist.
# The ${APP_PATH} placeholder in scripts/dmg-config.json is filled in here.
set -eu

ARCH="${1:?Usage: pack-macos-dmg.sh <arch: arm64|x64> [publish-dir] [file-name]}"
PUBLISH_DIR="${2:-publish}"

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT_DIR="${REPO_ROOT}/demo/Semi.Avalonia.Demo.Desktop"
PUBLISH_EXEC_NAME="$(basename "${PROJECT_DIR}")"
PLIST_SOURCE="${PROJECT_DIR}/Info-macOS.plist"

plist_value() { /usr/libexec/PlistBuddy -c "Print :$1" "${PLIST_SOURCE}"; }

EXEC_NAME="$(plist_value CFBundleExecutable)"
if [ -z "${EXEC_NAME}" ]; then
  echo "ERROR: no CFBundleExecutable in ${PLIST_SOURCE}" >&2
  exit 1
fi
APP_NAME="${EXEC_NAME}.app"
DMG_NAME="${3:-${EXEC_NAME}-${ARCH}.dmg}"

STAGE_ROOT="$(mktemp -d)"
trap 'rm -rf "${STAGE_ROOT}"' EXIT
APP_DIR="${STAGE_ROOT}/${APP_NAME}"
MACOS_DIR="${APP_DIR}/Contents/MacOS"
STAGE_DIR="${STAGE_ROOT}/dmg_stage"

rm -f "${DMG_NAME}"
mkdir -p "${MACOS_DIR}"
cp -R "${PUBLISH_DIR}/." "${MACOS_DIR}/"
rm -f "${MACOS_DIR}/Info-macOS.plist"
rm -rf "${MACOS_DIR}/${PUBLISH_EXEC_NAME}.dSYM"
find "${MACOS_DIR}" -name '*.pdb' -delete
mv "${MACOS_DIR}/${PUBLISH_EXEC_NAME}" "${MACOS_DIR}/${EXEC_NAME}"
chmod +x "${MACOS_DIR}/${EXEC_NAME}"
cp "${PUBLISH_DIR}/Info-macOS.plist" "${APP_DIR}/Contents/Info.plist"

ICON="$(plist_value CFBundleIconFile)"
ICNS="${REPO_ROOT}/demo/Semi.Avalonia.Demo/Assets/${ICON}.icns"
if [ -f "${ICNS}" ]; then
  mkdir -p "${APP_DIR}/Contents/Resources"
  cp "${ICNS}" "${APP_DIR}/Contents/Resources/${ICON}.icns"
fi

# Ad-hoc signature: Gatekeeper still warns on first launch.
codesign --force --deep --sign - "${APP_DIR}"

mkdir -p "${STAGE_DIR}"
ditto "${APP_DIR}" "${STAGE_DIR}/${APP_NAME}"

if ! command -v appdmg >/dev/null 2>&1; then
  npm install -g appdmg
fi

rm -f "${DMG_NAME}"
CONFIG_FILE="${REPO_ROOT}/scripts/dmg-config.json"
# BSD mktemp only randomises trailing X's, hence the appended extension.
TMP_CONFIG="$(mktemp -t dmg-config).json"
trap 'rm -rf "${STAGE_ROOT}" "${TMP_CONFIG}"' EXIT
sed "s|\${APP_PATH}|${STAGE_DIR}/${APP_NAME}|" "${CONFIG_FILE}" > "${TMP_CONFIG}"

appdmg "${TMP_CONFIG}" "${DMG_NAME}"
rm -f "${TMP_CONFIG}"

echo "Created ${DMG_NAME}"
