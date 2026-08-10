#!/bin/bash

ROOT="Server/SGDS.Server.Application/Features/Common"

echo "Création de la structure CQRS Common..."

# Création des dossiers
mkdir -p "$ROOT/Commands"
mkdir -p "$ROOT/Queries"
mkdir -p "$ROOT/Handlers"


# Création des fichiers Commands
touch "$ROOT/Commands/CreateCommand.cs"
touch "$ROOT/Commands/UpdateCommand.cs"
touch "$ROOT/Commands/DeleteCommand.cs"


# Création des fichiers Queries
touch "$ROOT/Queries/GetByIdQuery.cs"
touch "$ROOT/Queries/GetAllQuery.cs"


# Création des fichiers Handlers
touch "$ROOT/Handlers/CreateHandler.cs"
touch "$ROOT/Handlers/UpdateHandler.cs"
touch "$ROOT/Handlers/DeleteHandler.cs"
touch "$ROOT/Handlers/GetByIdHandler.cs"
touch "$ROOT/Handlers/GetAllHandler.cs"


echo "Structure créée avec succès."

tree "$ROOT"
