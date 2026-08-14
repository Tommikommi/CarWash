#!/usr/bin/env bash
set -e

# This script downloads small placeholder assets into Assets/Placeholders/DownloadedAssets
# NOTE: Some hosts may change links; copy the URLs into a browser if curl/wget fails.
mkdir -p Assets/Placeholders/DownloadedAssets
cd Assets/Placeholders/DownloadedAssets

echo "Downloading sample low-poly car (FBX) ..."
# Placeholder link - replace with a real asset URL if you have one
# Example sources: OpenGameArt, Kenney.nl
# The script will try to download from an example OpenGameArt page; you may need to download manually.

CAR_URL="https://opengameart.org/sites/default/files/Lowpolycars.zip"
if command -v curl >/dev/null 2>&1; then
  curl -L -o lowpoly_cars.zip "$CAR_URL" || echo "Failed to download car zip; please download manually from $CAR_URL"
elif command -v wget >/dev/null 2>&1; then
  wget -O lowpoly_cars.zip "$CAR_URL" || echo "Failed to download car zip; please download manually from $CAR_URL"
fi

echo "Downloading sample splash sound (short WAV) ..."
SFX_URL="https://freesound.org/data/previews/66/66717_931655-lq.wav"
if command -v curl >/dev/null 2>&1; then
  curl -L -o splash.wav "$SFX_URL" || echo "Failed to download splash.wav; please download manually from $SFX_URL"
elif command -v wget >/dev/null 2>&1; then
  wget -O splash.wav "$SFX_URL" || echo "Failed to download splash.wav; please download manually from $SFX_URL"
fi

echo "Note: You may need to manually import downloaded FBX/PNG/WAV into Unity (Assets menu -> Import New Asset...)."

echo "Downloaded files placed in Assets/Placeholders/DownloadedAssets."
