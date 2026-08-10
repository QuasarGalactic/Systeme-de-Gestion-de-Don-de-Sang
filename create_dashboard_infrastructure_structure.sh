#!/bin/bash

echo "=== Création Infrastructure Dashboard SGDS ==="

BASE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/Dashboard"

mkdir -p $BASE/{Global,Demande,Donneur,DonDeSang,Stock,CentrePrelevement}

echo "Structure créée :"

tree $BASE -L 2
