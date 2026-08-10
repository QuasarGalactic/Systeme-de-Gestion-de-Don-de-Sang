#!/bin/bash

echo "=============================="
echo " FIX CLIENT NSwag REAL"
echo "=============================="

CLIENT=~/All_.NET_Projects/SGDS/Client/SGDS.Client

cd $CLIENT || exit

echo "[1] Nettoyage Client"

rm -rf bin obj

echo "[2] Recherche IApiClient"

grep -R "interface IApiClient" Services || true


echo "[3] Recherche Requests Shared"

cd ~/All_.NET_Projects/SGDS

find Shared -type f | grep -E "Create|Update" | grep -E "Demande|Personne|Demandeur"


echo "[4] Build Client"

cd $CLIENT

dotnet build

echo "=============================="
echo " FIN"
echo "=============================="
